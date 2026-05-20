using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static clsGenraData;

namespace CinemaApi.Controllers
{
    [Route("api/Genras")]
    [ApiController]
    public class GenraController : ControllerBase
    {

        [HttpGet("List")]


        [ProducesResponseType(StatusCodes.Status200OK)]

        public ActionResult<List<GenraDTO>> ListGenras()
        {
            return Ok(clsGenra.List());
        }


        [HttpGet("GetGenraByName/{GenraName}")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<GenraDTO> GetGenra(string GenraName)
        {
            clsGenra Genra = clsGenra.Find(GenraName);
            if (Genra == null) return NotFound("Cant Find Genra");
            else return Ok(Genra.DTO);
        }





    }
}
