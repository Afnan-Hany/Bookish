using Microsoft.AspNetCore.Mvc;
using ApiConsume;
using Library.Models;
using Dto;
using YatApp.UI_presentationLayer.Base;

namespace Library.Controllers
{
    public class MemberController : BaseUiController
    {
        private const string HostRoleId = "1";

        public MemberController(IApiCall api) : base(api)
        {
        }

        #region Index
        // Landing point for links that just say "Index": route by role.
        public IActionResult Index()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction(nameof(Login));
            }

            return IsUserHost()
                ? RedirectToAction(nameof(IndexForHost))
                : RedirectToAction(nameof(IndexForMember));
        }
        #endregion

        #region IndexForHost
        public async Task<IActionResult> IndexForHost(int roleId)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction(nameof(Login));
            }
            if (!IsUserHost())
            {
                return View("AccessDenied");
            }

            if (roleId == 0) roleId = 1;
            var members = await _api.GetByRoleAsync<MemberDto>("Member/GetByRoleAsync", roleId);
            return View("IndexForHost", members);
        }
        #endregion

        #region IndexForMember
        public async Task<IActionResult> IndexForMember()
        {
            var memberId = HttpContext.Session.GetString("MemberId");
            if (string.IsNullOrEmpty(memberId))
            {
                return RedirectToAction(nameof(Login));
            }

            var member = await _api.GetByIdAsync<MemberDto>("Member/GetByIdAsync", int.Parse(memberId));
            if (member == null)
            {
                return RedirectToAction(nameof(Login));
            }
            return View("IndexForMember", member);
        }
        #endregion

        #region Details
        public async Task<ActionResult> Details(int id)
        {
            var member = await _api.GetByIdAsync<MemberDto>("Member/GetByIdAsync", id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }
        #endregion

        #region Create
        public ActionResult Create()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction(nameof(Login));
            }
            if (!IsUserHost())
            {
                return View("AccessDenied");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MemberDto dto)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction(nameof(Login));
            }
            if (!IsUserHost())
            {
                return View("AccessDenied");
            }

            if (ModelState.IsValid)
            {
                // Members created from the host screen get the Host role.
                var roles = await _api.GetAllAsync<Role>("Role/GetAll");
                var hostRole = roles.FirstOrDefault(r => r.RoleName == "Host");
                dto.RoleId = hostRole?.RoleId ?? 1;

                var created = await _api.CreateAsync("Member/AddAsync", dto);
                if (!created)
                {
                    ModelState.AddModelError(string.Empty, "Could not create the member — username may already be taken.");
                    return View(dto);
                }
                return RedirectToAction(nameof(IndexForHost));
            }

            return View(dto);
        }
        #endregion

        #region Edit
        public async Task<ActionResult> Edit(int id)
        {
            var member = await _api.GetByIdAsync<MemberDto>("Member/GetByIdAsync", id);
            if (member == null)
            {
                return NotFound();
            }
            ViewBag.UserRole = IsUserHost() ? "Host" : "Member";
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MemberDto dto)
        {
            // Merge the form over the existing record so fields the form
            // doesn't post (RoleId, Password) aren't wiped by the update.
            var existing = await _api.GetByIdAsync<MemberDto>("Member/GetByIdAsync", id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.MemberName = dto.MemberName;
            existing.Email = dto.Email;
            existing.PhoneNumber = dto.PhoneNumber;
            existing.Username = dto.Username;
            if (dto.MembershipDate != default)
                existing.MembershipDate = dto.MembershipDate;

            var updated = await _api.UpdateAsync("Member/UpdateAsync", id, existing);
            if (!updated)
            {
                ModelState.AddModelError(string.Empty, "Could not save the changes.");
                ViewBag.UserRole = IsUserHost() ? "Host" : "Member";
                return View(dto);
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete
        public async Task<ActionResult> Delete(int id)
        {
            var member = await _api.GetByIdAsync<MemberDto>("Member/GetByIdAsync", id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            await _api.DeleteAsync<MemberDto>("Member/DeleteAsync", id);
            return RedirectToAction(nameof(IndexForHost));
        }
        #endregion

        #region Login
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(MemberDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Password))
            {
                ModelState.AddModelError(string.Empty, "Username and password are required.");
                return View(dto);
            }

            var member = await _api.GetMemberByUsernameAsync<MemberDto>(
                "Member/GetMemberByUsernameAsync", dto.Username);

            if (member == null || !VerifyPassword(dto.Password, member.Password))
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(dto);
            }

            SignIn(member);

            return member.RoleId == 1
                ? RedirectToAction(nameof(IndexForHost))
                : RedirectToAction(nameof(IndexForMember));
        }

        // TODO(Phase 5): replace with PasswordHasher — plaintext compare is temporary.
        private bool VerifyPassword(string inputPassword, string storedPassword)
        {
            return inputPassword == storedPassword;
        }
        #endregion

        #region Register
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(MemberDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            dto.RoleId = 2; // self-registered users are Members
            dto.MembershipDate = DateTime.UtcNow;

            var created = await _api.CreateAsync("Member/AddAsync", dto);
            if (!created)
            {
                ModelState.AddModelError(string.Empty, "Registration failed — that username may already be taken.");
                return View(dto);
            }

            // Fetch the stored record to get its MemberId, then sign in.
            var member = await _api.GetMemberByUsernameAsync<MemberDto>(
                "Member/GetMemberByUsernameAsync", dto.Username);
            if (member != null)
            {
                SignIn(member);
                return RedirectToAction(nameof(IndexForMember));
            }

            return RedirectToAction(nameof(Login));
        }
        #endregion

        #region Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
        #endregion

        #region Session helpers
        private void SignIn(MemberDto member)
        {
            HttpContext.Session.SetString("MemberId", member.MemberId.ToString());
            HttpContext.Session.SetString("Username", member.Username);
            HttpContext.Session.SetString("RoleId", member.RoleId.ToString());
        }

        private bool IsUserLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("MemberId"));
        }

        private bool IsUserHost()
        {
            return HttpContext.Session.GetString("RoleId") == HostRoleId;
        }
        #endregion
    }
}
