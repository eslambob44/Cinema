using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using  static clsRoleData;

namespace CinemaApi.Controllers
{
    [Route("api/Role")]
    [ApiController]
    public class RoleController : ControllerBase
    {

        [HttpGet("GetRoleByName/{Role}")]
        [Authorize(Roles ="Admin")]
        [Authorize(Policy ="IsActive")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<RoleDTO> Find(string Role)
        {
            clsRole role = clsRole.Find(Role);
            if (role == null) return NotFound("Cannot find role");
            else return Ok(role);
        }

        [HttpGet("GetRoleByID/{RoleID}")]
        [Authorize(Roles = "Admin")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<RoleDTO> Find(short RoleID)
        {
            clsRole role = clsRole.Find(RoleID);
            if (role == null) return NotFound("Cannot find role");
            else return Ok(role);
        }


        [HttpGet("List")]
        [Authorize(Roles = "Admin")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<RoleDTO>> List()
        {
            return Ok(clsRole.List());
        }



    }
}
