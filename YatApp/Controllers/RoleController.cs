using Microsoft.AspNetCore.Mvc;
using YatApp.Api;
using Interface;

namespace Library.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RoleController : BaseApiController
{
    public RoleController(IUnitofWork unitofWork) : base(unitofWork)
    {
    }

    [HttpGet("GetAll")]
    public IActionResult GetAll()
    {
        var res = _unitofWork.Roles.GetAll();
        return Ok(res);
    }

    [HttpGet("GetById/{id}")]
    public IActionResult GetById(int id)
    {
        var res = _unitofWork.Roles.GetById(id);
        if (res == null)
            return NotFound();
        return Ok(res);
    }
}
