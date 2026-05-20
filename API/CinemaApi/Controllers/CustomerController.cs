using Azure.Core;
using CinamaDataAccessLayer.Data;
using CinamaDataAccessLayer.Models;
using CinemaBusinessLayer;
using CinemaBusinessLayer.Services;
using Hangfire;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using System.Threading.Tasks;
using TMDbLib.Objects.Authentication;
using Utility;
using static clsMovieData;

namespace CinemaApi.Controllers
{
    [Route("api/Customer")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly UserManager<Customer> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly SignInManager<Customer> _signInManager;
        private readonly ICustomerTokenService _customerTokenService;
        private readonly clsMovieRepo _movieBusiness;

        public CustomerController(UserManager<Customer> userManager, IEmailSender emailSender,
            SignInManager<Customer> signInManager, ICustomerTokenService customerTokenService,
            clsMovieRepo movieBusiness)
        {
            this._userManager = userManager;
            this._emailSender = emailSender;
            this._signInManager = signInManager;
            this._customerTokenService = customerTokenService;
            this._movieBusiness = movieBusiness;
        }


        public class CustomerRegisterRequestDTO
        {
            public string UserName { get; set; }
            public string Password { get; set; }
            public string Email { get; set; }
            public System.DateOnly DateOfBirth { get; set; }
        }


        async Task<IdentityResult> SendEmailConfirmationEmail(Customer customer)
        {
            if (customer == null) return IdentityResult.Failed(new IdentityError { Description = "Customer is null"});
            if (customer.EmailConfirmed) return IdentityResult.Failed(new IdentityError { Description = "Customer is already confirmed" });

            var Token = await _userManager.GenerateEmailConfirmationTokenAsync(customer);
            if (Token == null) return IdentityResult.Failed(new IdentityError { Description = "can't generate token right now" });


            var confirmationLink = Url.Action(
        nameof(ConfirmEmail),
        "Customer",
        new { Email = customer.Email, Code = Token },
        Request.Scheme);

            BackgroundJob.Enqueue(() => _emailSender.SendEmailAsync(customer.Email, "Confirm your email",
        $"Please confirm your account by clicking <a href='{confirmationLink}'>here</a>."));

            return IdentityResult.Success;



        }

        [HttpPost("Register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        async public Task<ActionResult<CustomerDTO>> Register([FromBody] CustomerRegisterRequestDTO Request)
        {
            var customer = new Customer
            {
                UserName = Request.UserName,
                BirthDate = Request.DateOfBirth,
                Email = Request.Email


            };
            var Result = await _userManager.CreateAsync(customer, Request.Password);
            if (Result.Succeeded)
            {

                var Token = await _userManager.GenerateEmailConfirmationTokenAsync(customer);

                var EmailResult = await SendEmailConfirmationEmail(customer);
                if (EmailResult.Succeeded)
                {

                    return CreatedAtRoute("GetCustomerByID", new { CustomerID = customer.CustomerID }, new CustomerDTO
                    {
                        UserName = customer.UserName,
                        CustomerID = customer.CustomerID,
                        DateOfBirth = customer.BirthDate,
                        Email = customer.Email
                    });
                }
                else return BadRequest(EmailResult.Errors.Select(s=>s.Description));
            }
            else return BadRequest(Result.Errors.Select(e=>e.Description));
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        [HttpGet("ResendConfirmationEmail/{Email}")]
        async public Task<ActionResult> ResendConfirmationEmail(string Email)
        {
            var Customer = await _userManager.FindByEmailAsync(Email.ToString());
            if (Customer == null) return NotFound("Can't find Customer");

            var EmailResult = await SendEmailConfirmationEmail(Customer);
            if(EmailResult.Succeeded)
                return Ok("code send successfully");
            else return BadRequest(EmailResult.Errors.First().Description);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpGet("GetCustomerByID/{CustomerID}", Name = "GetCustomerByID")]
        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        async public Task<ActionResult<CustomerDTO>> GetCustomer(int CustomerID)
        {
            var Customer = await _userManager.FindByIdAsync(CustomerID.ToString());
            if (Customer == null)
                return NotFound("Can't find customer");
            else return Ok(new CustomerDTO
            {
                CustomerID = CustomerID,
                Email = Customer.Email,
                DateOfBirth = Customer.BirthDate,
                UserName = Customer.UserName
            });
        }


        


        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpGet("GetCustomer")]
        [Authorize(Roles = "Customer")]
        async public Task<ActionResult<CustomerDTO>> GetCustomer()
        {

            int? CustomerID = CustomerService.GetCustomerID(User);



            if (CustomerID == null) return Unauthorized();

            var Customer = await _userManager.FindByIdAsync(CustomerID.ToString());
            if (Customer == null)
                return NotFound("Can't find customer");
            else return Ok(new CustomerDTO
            {
                CustomerID = CustomerID.Value,
                Email = Customer.Email,
                DateOfBirth = Customer.BirthDate,
                UserName = Customer.UserName
            });
        }


        [HttpGet("ConfirmEmail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> ConfirmEmail(string Email, string Code)
        {
            var User = await _userManager.FindByEmailAsync(Email.ToString());
            if (User == null)
                return NotFound("can't find customer");

            var Result = await _userManager.ConfirmEmailAsync(User, Code);
            if (Result.Succeeded) return Ok("customer confirmed successfully");
            else return BadRequest(Result.Errors);
        }

        public class CustomerLoginRequest
        {
            public string UserName { get; set; }
            public string Password { get; set; }
        }


        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [HttpPost("Login")]
        [EnableRateLimiting("AuthLimiter")]
        async public Task<ActionResult<AccessTokenResponse>> Login(CustomerLoginRequest Request)
        {
            var Customer = await _userManager.FindByNameAsync(Request.UserName);
            if (Customer == null) return NotFound("username or password is incorrect");
            if (!await _userManager.CheckPasswordAsync(Customer, Request.Password))
                return NotFound("username or password is incorrect");

            if (!await _signInManager.CanSignInAsync(Customer))
                return BadRequest("email is not confirmed");

            var Token = await _customerTokenService.GenerateToken(Customer);
            if (Token != null)
                return Ok(Token);
            else return BadRequest("Can't generate token");
        }


        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [HttpPost("Refresh")]
        [EnableRateLimiting("AuthLimiter")]
        async public Task<ActionResult<AccessTokenResponse>> Refresh([FromBody] string RefreshToken)
        {
            var Token = await _customerTokenService.GenerateToken(RefreshToken);
            if (Token != null)
                return Ok(Token);
            else return Unauthorized();
        }

        public class ChangePasswordRequestDTO
        {
            public string OldPassword { get; set; }
            public string NewPassword { get; set; }
        }


        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("ChangePassword")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult> ChangePassword(ChangePasswordRequestDTO Request)
        {
            int? CustomerID = CustomerService.GetCustomerID(User);

            if (CustomerID==null) return Unauthorized();

            var Customer = await _userManager.FindByIdAsync(CustomerID.Value.ToString());
            if (Customer == null) return Unauthorized();

            var Result = await _userManager.ChangePasswordAsync(Customer, Request.OldPassword, Request.NewPassword);

            if (Result.Succeeded) return Ok("Password changed successfully");
            else return BadRequest(Result.Errors.Select(e=>e.Description));

        }

        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("SendResetPasswordCode/{Email}")]

        public async Task<ActionResult> SendResetPasswordCode(string Email)
        {
            var Custoemr = await _userManager.FindByEmailAsync(Email);
            if (Custoemr == null) return NotFound("Can't find customer with this email");

            var Token = await _userManager.GeneratePasswordResetTokenAsync(Custoemr);


            BackgroundJob.Enqueue(() => _emailSender.SendEmailAsync(Custoemr.Email, "Reset password",
        $"Reset password code:  {Token}"));

            return Ok("code send successfully");

        }
        public class ResetPasswordRequestDTO
        {
            public string Email { get; set; }
            public string Code { get; set; }
            public string NewPassword { get; set; }
        }



        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        [HttpPut("ResetPassword")]

        public async Task<ActionResult> ResetPassword(ResetPasswordRequestDTO Request)
        {
            var Customer = await _userManager.FindByEmailAsync(Request.Email);
            if (Customer == null) return NotFound("can't find email");

            var Result = await _userManager.ResetPasswordAsync(Customer, Request.Code, Request.NewPassword);
            if (Result.Succeeded) return Ok("Password changed successfully");
            else return BadRequest(Result.Errors.Select(e => e.Description));
        }



        [HttpGet("GetFavoriteMovies")]
        [Authorize(Roles ="Customer")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<ActionResult<ListContainer<MovieDTO>>> GetFavoriteMovies(int Page = 1)
        {
            int? CustomerID = CustomerService.GetCustomerID(User);
            if (CustomerID == null) return Unauthorized();

            var Movies = await _movieBusiness.GetCustomerFavoriteMovies(CustomerID.Value,Page);
            if (Movies != null) return Ok(Movies);
            else return BadRequest("Can't find movies");
        }

        


        [HttpPost("AddMovieToFavorite")]
        [Authorize(Roles = "Customer")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> AddMovieToFavorite([FromBody]long MovieID)
        {
            int? CustomerID = CustomerService.GetCustomerID(User);
            if (CustomerID == null)
                return Unauthorized();
            var Result = await _movieBusiness.AddMovieToCustomerFavorite(CustomerID.Value, MovieID);
            if (Result.Succeeded)
            {
                return Ok();
            }
            else
            {
                return BadRequest(Result.Errors.Select(e=>e.Description));
            }
        }


        [HttpGet("IsMovieInFavorite/{MovieID}")]
        [Authorize(Roles ="Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<ActionResult<bool>> IsMovieInFavorite(long MovieID)
        {

            int? CustomerID = CustomerService.GetCustomerID(User);
            if (CustomerID == null)
                return Unauthorized();
            var Result = await _movieBusiness.IsCustomerHasThisMovieInFavorite(CustomerID.Value, MovieID);

            return Ok(Result);
        }


        [HttpDelete("RemoveMovieFromFavorite/{MovieID}")]
        [Authorize(Roles="Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<ActionResult> RemoveMovieFromFavorite(long MovieID)
        {

            int? CustomerID = CustomerService.GetCustomerID(User);
            if (CustomerID == null)
                return Unauthorized();

            var Result = await _movieBusiness.RemoveMovieFromCustomerFavorite(CustomerID.Value, MovieID);
            if (Result.Succeeded) return Ok();
            else return BadRequest(Result.Errors.Select(e => e.Description));
        }

    }
}
