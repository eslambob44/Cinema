using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static clsSeatTypeData;

namespace CinemaApi.Controllers
{
    [Route("api/SeatType")]
    [ApiController]
    public class SeatTypeController : ControllerBase
    {

        [HttpGet("FindSeatTypeByID/{SeatTypeID}",Name= "GetSeatTypeByID")]
        [Authorize(Roles ="Admin,Staff")]
        [Authorize(Policy ="IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<SeatTypeDTO> FindSeatType(byte SeatTypeID)
        {
            clsSeatType SeatType = clsSeatType.Find(SeatTypeID);
            if (SeatType == null) return NotFound("Cant find seat type");
            else return Ok(SeatType.DTO);   
        }

        [HttpGet("FindSeatTypeByName/{SeatTypeName}")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<SeatTypeDTO> FindSeatType(string SeatTypeName)
        {
            clsSeatType SeatType = clsSeatType.Find(SeatTypeName);
            if (SeatType == null) return NotFound("Cant find seat type");
            else return Ok(SeatType.DTO);
        }


        [HttpGet("ListSeatTypes")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<SeatTypeDTO>> ListSeatTypes()
        {
            return clsSeatType.List();
        }



        [HttpPost("AddNewSeatType")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<SeatTypeDTO> AddNewSeatType(SeatTypeDTO DTO)
        {
            clsSeatType SeatType = new clsSeatType();

            SeatType.CopyFromDTO(DTO);

            if (SeatType.Save())
            {
                return CreatedAtRoute("GetSeatTypeByID",new {SeatTypeID = DTO.id}, SeatType.DTO);
            }
            else return BadRequest("Cannot add new seat type!");
        }


        [HttpPut("UpdateSeatType")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<SeatTypeDTO> UpdateSeatType(SeatTypeDTO DTO)
        {
            clsSeatType SeatType = clsSeatType.Find(DTO.id);
            if (SeatType == null) return NotFound("Cannot find seat type to update!");

            if (SeatType.SeatType != DTO.SeatType) return BadRequest("Cannot update name");

            SeatType.CopyFromDTO(DTO);
            if (SeatType.Save())
            {
                return Ok(SeatType.DTO);

            }
            else return BadRequest("Cannot update seat type!");



        }

        [HttpGet("IsSeatTypeUsed/{SeatTypeName}")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<bool> IsSeatTypeUsedBefore(string SeatTypeName)
        {
            bool IsUsed = clsSeatType.IsSeatTypeUsedBefore(SeatTypeName);
            return Ok(IsUsed);
        }



    }
}
