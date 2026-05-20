using CinemaBusinessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static clsDiscountData;
using static clsDiscountTypeData;
using static clsGenraBasedDiscountData;
using static clsGenraData;
using static clsMovieBasedDiscountData;
using static clsMovieData;
using static clsShowTimeBasedDiscountData;

namespace CinemaApi.Controllers
{
    [Route("api/Discounts")]
    [ApiController]
    public class DiscountsController : ControllerBase
    {

        private ActionResult AddNewDiscount(clsDiscount Discount)
        {
            if (Discount == null) return BadRequest("Discount is null");

            if (Discount.DiscountID != 0) return BadRequest("Discount is Found");

            if (Discount.Save()) return Ok(Discount.DTO);
            else return BadRequest("Cannot add discount!");
        }


        [HttpPost("AddNewGlobalDiscount")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<DiscountDTO> AddNewGlobalDiscount(DiscountDTO DTO)
        {
            clsGlobalDiscount Discount = new clsGlobalDiscount();
            Discount.CopyFromDTO(DTO);
            return AddNewDiscount(Discount);
        }

        [HttpPost("AddNewMovieBasedDiscount")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<DiscountDTO> AddNewMovieBasedDiscount(MovieBasedDiscountDTO DTO)
        {
            clsMovieBasedDiscount Discount = new clsMovieBasedDiscount();
            Discount.CopyFromDTO(DTO);
            return AddNewDiscount(Discount);
        }



        [HttpGet("ListActiveDiscounts")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<ListDiscountDTO>> ListActiveDiscounts()
        {
            return Ok(clsDiscount.List());
        }



        [HttpPut("UpdateGlobalDiscount")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult UpdateGlobalDiscount(DiscountDTO DTO)
        {
            clsGlobalDiscount Discount = clsGlobalDiscount.Find(DTO.DiscountID);
            if (Discount != null) Discount.CopyFromDTO(DTO);
            return UpdateDiscounts(Discount);
        }


        [HttpPut("UpdateMovieBasedDiscount")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult UpdateMovieBasedDiscount(MovieBasedDiscountDTO DTO)
        {
            clsMovieBasedDiscount Discount = clsMovieBasedDiscount.FindByDiscountID(DTO.DiscountID);
            if (Discount != null) Discount.CopyFromDTO(DTO);
            return UpdateDiscounts(Discount);
        }


        private ActionResult UpdateDiscounts(clsDiscount discount)
        {
            if (discount == null) return BadRequest("Discount is null");
            else if (discount.DiscountID == 0) return BadRequest("No Discount to update");
            else if (discount.Save()) return Ok("Discount Updated Successfully");
            else return BadRequest("Cannot update discount");
        }

        [HttpGet("GetGlobalDiscount/{DiscountID}")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public ActionResult<DiscountDTO> GetGlobalDiscount(int DiscountID)
        {
            clsGlobalDiscount Discount = clsGlobalDiscount.Find(DiscountID);
            if (Discount == null) return NotFound("Cannot find discount");
            else return Ok(Discount.DTO);
        }


        public class MovieBasedDiscountFindResponse : MovieBasedDiscountDTO
        {
            public MovieDTO Movie { get; set; }
        }

        [HttpGet("GetMovieBasedDiscount/{DiscountID}")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public ActionResult<MovieBasedDiscountDTO> GetMovieBasedDiscount(int DiscountID)
        {
            clsMovieBasedDiscount Discount = clsMovieBasedDiscount.FindByDiscountID(DiscountID);
            if (Discount == null) return NotFound("Cannot find discount");


            else
            {
                MovieBasedDiscountFindResponse DTO  = new MovieBasedDiscountFindResponse();
                DTO.id = Discount.id;
                DTO.Description = Discount.Description;
                DTO.DiscountType = Discount.DiscountType;
                DTO.DiscountID = DiscountID;
                DTO.DiscountPercentage = Discount.DiscountPercentage;
                DTO.From = Discount.From;
                DTO.To = Discount.To;
                DTO.MovieID = Discount.MovieID;
                DTO.Movie = Discount.Movie?.DTO;
                return Ok(DTO);

            }
        }


        [HttpPost("AddNewGenraBasedDiscount")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<GenraBasedDiscountDTO> AddNewGenraBasedDiscount(GenraBasedDiscountDTO DTO)
        {
            clsGenraBasedDiscount Discount = new clsGenraBasedDiscount();
            Discount.CopyFromDTO(DTO);
            return AddNewDiscount(Discount);
        }

        [HttpPut("UpdateGenraBasedDiscount")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult UpdateGenraBasedDiscount(GenraBasedDiscountDTO DTO)
        {
            clsGenraBasedDiscount Discount = clsGenraBasedDiscount.FindByDiscountID(DTO.DiscountID);
            if (Discount != null) Discount.CopyFromDTO(DTO);
            return UpdateDiscounts(Discount);
        }


        public class GenraBasedDiscountFindResponse : GenraBasedDiscountDTO
        {
            public GenraDTO Genra { get; set; }
        }

        [HttpGet("GetGenraBasedDiscount/{DiscountID}")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]



        public ActionResult<GenraBasedDiscountFindResponse> GetGenraBasedDiscount(int DiscountID)
        {
            clsGenraBasedDiscount Discount = clsGenraBasedDiscount.FindByDiscountID(DiscountID);
            if (Discount == null) return NotFound("Cannot find discount");
            else
            {
                GenraBasedDiscountDTO DTO = Discount.DTO;
                return Ok(new GenraBasedDiscountFindResponse()
                {
                    Description = DTO.Description,
                    DiscountID = DTO.DiscountID,
                    DiscountType = DTO.DiscountType,
                    DiscountPercentage = DTO.DiscountPercentage,
                    From = DTO.From,
                    To = DTO.To,
                    GenraID = DTO.GenraID,
                    id = DTO.id,
                    Genra = Discount.Genra.DTO
                });
            }
        }

        [HttpPost("AddNewShowTimeBasedDiscount")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ShowTimeBasedDiscountDTO> AddNewShowTimeBasedDiscount(ShowTimeBasedDiscountDTO DTO)
        {
            clsShowTimeBasedDiscount Discount = new clsShowTimeBasedDiscount();
            Discount.CopyFromDTO(DTO);
            return AddNewDiscount(Discount);
        }

        [HttpPut("UpdateShowTimeBasedDiscount")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult UpdateShowTimeBasedDiscount(ShowTimeBasedDiscountDTO DTO)
        {
            clsShowTimeBasedDiscount Discount = clsShowTimeBasedDiscount.FindByDiscountID(DTO.DiscountID);
            if (Discount != null) Discount.CopyFromDTO(DTO);
            return UpdateDiscounts(Discount);
        }




        [HttpGet("GetShowTimeBasedDiscount/{DiscountID}")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]



        public ActionResult<ShowTimeBasedDiscountDTO> GetShowTimeBasedDiscount(int DiscountID)
        {
            clsShowTimeBasedDiscount Discount = clsShowTimeBasedDiscount.FindByDiscountID(DiscountID);
            if (Discount == null) return NotFound("Cannot find discount");
            else
            {
                return Ok(Discount.DTO);
            }
        }


        [HttpGet("ListDiscountTypes")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<DiscountTypeDTO>> ListDiscountTypes()
        {
            return Ok(clsDiscountType.List());
        }



        [HttpGet("GetBasicDiscount/{DiscountID}")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]



        public ActionResult<ShowTimeBasedDiscountDTO> GetBasicDiscount(int DiscountID)
        {
            DiscountDTO Discount = clsDiscount.Find(DiscountID);
            if (Discount == null) return NotFound("Cannot find discount");
            else
            {
                return Ok(Discount);
            }
        }


        [HttpDelete("DeleteDiscount/{DiscountID}")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public ActionResult DeleteDiscount(int DiscountID)
        {
            bool IsDeleted = clsDiscount.Delete(DiscountID);
            if (IsDeleted) return Ok();
            else return BadRequest("Can't delete discount!");
        }

    }
}
