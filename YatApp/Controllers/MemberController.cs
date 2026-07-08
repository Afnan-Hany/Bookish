using Microsoft.AspNetCore.Mvc;
using YatApp.Api;
using Library.Models;
using Interface;
using Dto;

namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MemberController : BaseApiController
{
    public MemberController(IUnitofWork unitofWork) : base(unitofWork)
    {
    }

    #region Get
    [HttpGet("GetAll")]
    public IActionResult GetAll()
    {
        var res = _unitofWork.Members.GetAll();
        return Ok(res);
    }

    [HttpGet("GetAllAsync")]
    public async Task<IActionResult> GetAllAsync()
    {
        var res = await _unitofWork.Members.GetAllAsync();
        return Ok(res);
    }

    [HttpGet("GetById/{id}")]
    public IActionResult GetById(int id)
    {
        var res = _unitofWork.Members.GetById(id);
        if (res == null)
            return NotFound();
        return Ok(res);
    }

    [HttpGet("GetByIdAsync/{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var res = await _unitofWork.Members.GetByIdAsync(id);
        if (res == null)
            return NotFound();
        return Ok(res);
    }

    [HttpGet("GetByRoleAsync/{roleId}")]
    public async Task<IActionResult> GetByRoleAsync(int roleId)
    {
        var members = await _unitofWork.Members.GetMembersByRoleAsync(roleId);
        if (members == null || !members.Any())
        {
            return NotFound("No members found for this role.");
        }
        return Ok(members);
    }

    [HttpGet("GetMemberByUsernameAsync/{username}")]
    public async Task<IActionResult> GetMemberByUsernameAsync(string username)
    {
        var member = await _unitofWork.Members.GetMemberByUsernameAsync(username);
        if (member == null)
        {
            return NotFound();
        }
        return Ok(member);
    }
    #endregion

    #region Add
    [HttpPost("Add")]
    public IActionResult Add(MemberDto dto)
    {
        var member = ToEntity(dto);
        _unitofWork.Members.Add(member);
        _unitofWork.Save();
        return Ok(member);
    }

    [HttpPost("AddAsync")]
    public async Task<IActionResult> AddAsync(MemberDto dto)
    {
        // Reject duplicate usernames up front — login looks members up by username.
        if (_unitofWork.Members.IsExist(m => m.Username == dto.Username))
        {
            return Conflict("Username is already taken.");
        }

        var member = ToEntity(dto);
        await _unitofWork.Members.AddAsync(member);
        _unitofWork.Save();
        return Ok(member);
    }
    #endregion

    #region Update
    [HttpPut("UpdateAsync/{id}")]
    public async Task<IActionResult> UpdateAsync(int id, MemberDto dto)
    {
        var existing = await _unitofWork.Members.GetByIdAsync(id);
        if (existing == null)
            return NotFound();

        existing.MemberName = dto.MemberName;
        existing.Email = dto.Email;
        existing.PhoneNumber = dto.PhoneNumber;
        existing.Password = dto.Password;
        existing.Username = dto.Username;
        existing.MembershipDate = dto.MembershipDate;
        if (dto.RoleId != 0)
            existing.RoleId = dto.RoleId;

        _unitofWork.Members.Update(existing);
        _unitofWork.Save();
        return Ok(existing);
    }
    #endregion

    #region Delete
    [HttpDelete("DeleteAsync/{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var member = await _unitofWork.Members.GetByIdAsync(id);
        if (member == null)
            return NotFound();

        _unitofWork.Members.Delete(member);
        _unitofWork.Save();
        return Ok("Deleted");
    }
    #endregion

    private static Member ToEntity(MemberDto dto) => new Member()
    {
        MemberName = dto.MemberName,
        Email = dto.Email,
        PhoneNumber = dto.PhoneNumber,
        Password = dto.Password,
        MembershipDate = dto.MembershipDate,
        RoleId = dto.RoleId,
        Username = dto.Username
    };
}
