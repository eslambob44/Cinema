using Azure.Core;
using CinemaApi.Options;
using CinemaBusinessLayer;
using CinemaBusinessLayer.Services;
using Hangfire;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using static clsRoleData;
using static clsUserData;

namespace CinemaApi.Controllers
{
    [Route("api/User")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IOptions<MainAdminOption> mainAdmin;
        private readonly IEmailSender _emailServices;

        public IOptions<EmailSettings> EmailSettings { get; }
        public IUserTokenService JwtService { get; }

        public UserController(IOptions<EmailSettings> emailSettings 
            , IUserTokenService JwtService
            , IOptions<MainAdminOption> mainAdmin,IEmailSender emailServices)
        {
            EmailSettings = emailSettings;
            this.JwtService = JwtService;

            this.mainAdmin = mainAdmin;
            this._emailServices = emailServices;
        }

        public class InsertedUser
        {
            public UserDTO DTO { get; set; }
            public string Password { get; set; }
            public int Code { get; set; }
        }
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPost]
        [Authorize(Roles ="Admin")]
        [Authorize(Policy ="IsActive")]
        public ActionResult<UserDTO> AddUser([FromBody] InsertedUser DTO)
        {
            clsUser User = new clsUser();
            User.CopyFromDTO(DTO.DTO);
            User.Password = DTO.Password;
            User.Code = DTO.Code;

            bool IsSaved = User.Save();
            if (!IsSaved) return BadRequest("Cannot Add User");
            else return CreatedAtRoute("GetUserByID",new { UserID = User.UserID },User.DTO);
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet ("ValidateEmail/{Email}")]


        public IActionResult ValidateEmail(string Email)
        {
            if (EmailServices.ValidateEmailRegex(Email))
            {
                EmailServices service = new EmailServices(EmailSettings);
                int Code = Random.Shared.Next(100000, 999999);
                BackgroundJob.Enqueue(() => service.SendVerificationEmail(Email, Code));
                return Ok();
            }
            else return BadRequest("Email is not true");
        }
        public class LoginDTO
        {
            public string UserName { get;set; }
            public string Password { get;set; }    
        }

        public class Tokens
        {
            public string JwtToken { get; set; }    
            public string RefreshToken { get; set; }
        }
        [ProducesResponseType (StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [HttpPost("Login")]
        [EnableRateLimiting("AuthLimiter")]
        async public Task<ActionResult<Tokens>>Login(LoginDTO LoginDTO)
        {
            clsUser User = clsUser.Login(LoginDTO.UserName, LoginDTO.Password);
            if (User != null)
            {
                if (User.IsActive)
                {
                    Tokens tokens = new Tokens();
                    AccessTokenResponse Token = 
                    Token = await JwtService.GenerateToken(User);
                    if (Token == null)
                        return BadRequest("can't generate tokens right now");

                    tokens.JwtToken = Token.AccessToken;
                    tokens.RefreshToken = Token.RefreshToken;
                    return Ok(tokens);
                }
                else return BadRequest("User is not active! , Please contact your admin");
            }
            else return Unauthorized("User name or pasword incorrect");
        }

        public class ResponseUserDTO
        {
            public UserDTO DTO { get; set; }
            public string Role { get; set; }
        }

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles ="Staff,Admin")]
        [HttpGet("GetCurrentUser")]
        
       
        public ActionResult<ResponseUserDTO> GetCurrentUser()
        {
            int UserID;
            if (int.TryParse(User.Claims.FirstOrDefault(claim => claim.Type == ClaimTypes.NameIdentifier).Value, out int Temp))
                UserID = Temp;
            else return Unauthorized();

            clsUser CurrentUser = clsUser.Find((short)UserID);
            return Ok(new ResponseUserDTO { DTO=CurrentUser.DTO , Role = CurrentUser.Role.Role});

        }


        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Admin")]
        [Authorize(Policy = "IsActive")]
        [HttpGet("GetUser/{UserID}",Name ="GetUserByID")]

        public ActionResult<ResponseUserDTO> GetUser(int UserID)
        {
            clsUser User = clsUser.Find((short)UserID);
            if (User != null) return Ok(new ResponseUserDTO { DTO=User.DTO,Role=User.Role.Role});
            else return NotFound("Cannot find User");

        }




        

        [Authorize(Roles ="Admin")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpGet("List")]
        public ActionResult<List<ResponseUserDTO>> List()
        {
            List < UserDTO > liUsers = clsUser.List();
            if (liUsers.Count > 0)
            {
                List<ResponseUserDTO> liResponse = new List<ResponseUserDTO>();
                List<RoleDTO> Roles = clsRole.List();
                Parallel.ForEach(liUsers, (user) =>
                {
                    liResponse.Add(new ResponseUserDTO { DTO =user, Role =Roles.Find(role => role.RoleID == user.RoleID).Role});
                });

                return Ok(liResponse);
            }
            else return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [HttpPost("ExchangeRefreshToken")]
        [EnableRateLimiting("AuthLimiter")]

        async public Task<ActionResult<Tokens>> ExchangeRefreshTokens([FromBody] string RefreshToken)
        {
            clsUserRefreshToken token = clsUserRefreshToken.Find(RefreshToken);
            if (token == null) return Unauthorized("token not found");

            if (DateTime.Now > token.ExpirationDate) return Unauthorized("token expired!");

            if (!token.IsActive) return Unauthorized("token is not active!");

            clsUser User = clsUser.Find(token.UserID);
            if (User == null) return NotFound("cannot find the user linked to this token");
            else if (!User.IsActive) return BadRequest("User is not active");
                clsUserRefreshToken.Delete(token.UserID);

            Tokens tokens = new Tokens();
            var Token = await JwtService.GenerateToken(User);
            if (Token == null) return BadRequest("can't generate token right now");
            tokens.RefreshToken = Token.RefreshToken;
            tokens.JwtToken = Token.AccessToken;

            return Ok(tokens);
        }

        //[HttpDelete ("DeleteByID/{UserID}")]
        //[Authorize(Roles ="Admin")]
        //[Authorize(Policy = "IsActive")]
        //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(StatusCodes.Status403Forbidden)]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public ActionResult DeleteUser(short UserID)
        //{
        //    if (UserID == short.Parse(User.Claims.First(claim => claim.Type == ClaimTypes.NameIdentifier).Value.ToString()))
        //        return BadRequest("Cannot delete yourself");
        //    bool IsDeleted = clsUser.Delete(UserID);
        //    if (IsDeleted) return Ok("User deleted successfully");
        //    else return NotFound("User not found");
        //}


        [HttpPut("DiactivateUser/{UserID}")]
        [Authorize(Roles = "Admin")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public ActionResult DiactivateUser(short UserID)
        {
            short AdminUserID = short.Parse(User.Claims.First(claim => claim.Type == ClaimTypes.NameIdentifier).Value.ToString());
            if (AdminUserID == UserID)
                return StatusCode(403,"User cannot Diactivate himself");

            clsUser CurrentUser = clsUser.Find(UserID);
            if (CurrentUser == null)
                return NotFound("Cannot find user with this id!");
            

            if(CurrentUser.Role.Role == "Admin" && AdminUserID != mainAdmin.Value.MainAdminID  )
            {
                return StatusCode(403,"Cannot Diactivate this admin unless from the main admin");
            }

            CurrentUser.IsActive = false;
            if (CurrentUser.Save())
            {

                BackgroundJob.Enqueue
                    (() => _emailServices.SendEmailAsync
                    (CurrentUser.Email, "Diactivated account"
                    , "your account is diactivated , Please contact your admin"));
                return Ok("User diactivated successfully");

            }
            else return StatusCode(500,"Cannot disactivate this user!");
        }

        [Authorize(Roles ="Admin")]
        [Authorize(Policy ="IsActive")]
        [HttpPut("ActiveateUser/{UserID}")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public ActionResult ActivateUser(short UserID)
        {
            short CurrentAdmin = short.Parse(User.Claims.First(claim => claim.Type == ClaimTypes.NameIdentifier).Value.ToString());
            clsUser CurrentUser = clsUser.Find(UserID);
            if (CurrentUser == null) return NotFound("Cannot find user with this id");

            if (CurrentUser.Role.Role == "Admin" && mainAdmin.Value.MainAdminID != CurrentAdmin)
                return StatusCode(403, "Cannot active admins unless from the main admin!");

            CurrentUser.IsActive = true;
            if (CurrentUser.Save())
            {
                return Ok("User Activated successfully");
            }
            else return StatusCode(500, "Cannot activate user");

        }


        [HttpGet("IsUserNameUsedBefore/{UserName}")]
        [Authorize(Roles ="Admin")]
        [Authorize(Policy ="IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]

        public ActionResult<bool> IsUserNameUsedBefore(string UserName)
        {
            return Ok(clsUser.IsUserNameUsedBefore(UserName));
        }


        [HttpGet("IsEmailUsedBefore/{Email}")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]

        public ActionResult<bool> IsEmailUsedBefore(string Email)
        {
            if (EmailServices.ValidateEmailRegex(Email))
                return Ok(clsUser.IsEmailUsedBefore(Email));
            else return false;
        }


        public class PasswordsDTO
        {
            public string OldPassword {  get; set; }
            public string NewPassword { get; set; }
        }

        [HttpPut("ChangePassword")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize]

        public ActionResult ChangePassword([FromBody] PasswordsDTO passwords)
        {
            short UserID = short.Parse(User.Claims.First(claim => claim.Type == ClaimTypes.NameIdentifier).Value.ToString());

            if(clsUser.ChangePassword(UserID , passwords.OldPassword, passwords.NewPassword))
                return Ok();

            else if(!clsUser.IsUserIDExists(UserID)) return NotFound();

            else return BadRequest("Old Password Is Incorrect");
        }

        public class ChangePasswordByEmailDTO
        {
            public string Email { get; set; }   
            public int Code { get; set; }
            public string NewPassword { get; set; }
        }

        [HttpPut("ChangePasswordByEmail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public ActionResult ChangePassword([FromBody] ChangePasswordByEmailDTO DTO)
        {
            if (clsUser.ChangePassword(DTO.Email, DTO.Code, DTO.NewPassword))
            {
                return Ok();

            }
            else return BadRequest("Invalid code or email");
        }





        //[HttpDelete("DeleteByEmail/{Email}")]
        //[Authorize(Roles = "Admin")]
        //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(StatusCodes.Status403Forbidden)]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public ActionResult DeleteUser(string Email)
        //{
        //    clsUser DeletedUser = clsUser.FindEmail(Email);
        //    if (DeletedUser == null) return NotFound("User not found");
        //    if (DeletedUser.UserID == short.Parse(User.Claims.First(claim => claim.Type == ClaimTypes.NameIdentifier).Value.ToString()))
        //        return BadRequest("Cannot delete yourself");
        //    bool IsDeleted = clsUser.Delete(Email);
        //    if (IsDeleted) return Ok("User deleted successfully");
        //    else return NotFound("User not found");
        //}

    }
}
