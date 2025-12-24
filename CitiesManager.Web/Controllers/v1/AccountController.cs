//using Asp.Versioning;
//using CitiesManager.Core.DTO;
//using CitiesManager.Core.Identity;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using System.Linq.Expressions;

//namespace CitiesManager.Web.Controllers.v1
//{

//    [AllowAnonymous]
//    [ApiVersion("1.0")]
//    public class AccountController : CoustomControllerBase
//    {
//        public readonly UserManager<ApplicationUser> _userManager;
//        public readonly SignInManager<ApplicationUser> _signInManager;
//        public readonly RoleManager<IdentityRole> _roleManager;


//        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole>  roleManager)
//        {
//            _userManager = userManager;
//            _signInManager = signInManager;
//            _roleManager = roleManager;
//        }

//        [HttpPost("Register")]
//        public async Task<ActionResult<ApplicationUser>> PostRegister(RegisterDTO dto)
//        {
//            if (!ModelState.IsValid)
//            {
//                string errorMessage = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
//                return Problem(errorMessage);
//            }

//            //Create user
//            ApplicationUser user = new ApplicationUser
//            {
//                Email = dto.Email,
//                PhoneNumber = dto.PhoneNumber,
//                UserName = dto.Email,
//                PersonName = dto.PersonName,

//            };

//            IdentityResult result = await _userManager.CreateAsync(user, dto.Password);

//            if (result.Succeeded)
//            {
//                await _signInManager.SignInAsync(user, isPersistent: false);
//                return Ok(user);
//            }
//            else
//            {
//                string errorMessage = string.Join(" | ", result.Errors.Select(e => e.Description));
//                return Problem(errorMessage);
//            }

//        }

//        [HttpGet]
//        public async Task<ActionResult> IsEmailAlreadyRegister([FromForm] string email)
//        {
//            var user = await _userManager.FindByEmailAsync(email);
//            if (user == null)
//            {
//                return Ok(true);
//            }
//            else
//            {
//                return Ok(false);
//            }
//        }
//    }
//}
using Asp.Versioning;
using CitiesManager.Core.DTO;
using CitiesManager.Core.Identity;
using CitiesManager.Core.ServiceContracts;
using CitiesManager.Web.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CitiesManager.WebAPI.Controllers.v1
{
    [AllowAnonymous]
    [ApiVersion("1.0")]
    public class AccountController : CoustomControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IJwtService _jwtServices;


        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<ApplicationRole> roleManager, IJwtService jwtServices)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _jwtServices = jwtServices;
        }


        [HttpPost("register")]
        public async Task<ActionResult<ApplicationUser>> PostRegister(RegisterDTO registerDTO)
        {
            //Validation
            if (ModelState.IsValid == false)
            {
                string errorMessage = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return Problem(errorMessage);
            }


            //Create user
            ApplicationUser user = new ApplicationUser()
            {
                Email = registerDTO.Email,
                PhoneNumber = registerDTO.PhoneNumber,
                UserName = registerDTO.Email,
                PersonName = registerDTO.PersonName
            };

            IdentityResult result = await _userManager.CreateAsync(user, registerDTO.Password);

            if (result.Succeeded)
            {
                //sign-in
                await _signInManager.SignInAsync(user, isPersistent: false);

                var authenticationResponce =_jwtServices.CreateJwtToken(user);

                user.RefreshToken= authenticationResponce.RefreshToken;
                user.RefreshTokenExpirationDateTime = authenticationResponce.RefreshTokenExpirationDateTime;
                await _userManager.UpdateAsync(user);

                return Ok(authenticationResponce);
            }
            else
            {
                string errorMessage = string.Join(" | ", result.Errors.Select(e => e.Description)); //error1 | error2
                return Problem(errorMessage);
            }
        }


        [HttpGet]
        public async Task<IActionResult> IsEmailAlreadyRegistered(string email)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                return Ok(true);
            }
            else
            {
                return Ok(false);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="login"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public async Task<ActionResult> Login(LoginDTO login)
        {
            //Validation
            if (ModelState.IsValid == false)
            {
                string errorMessage = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return Problem(errorMessage);
            }

           var result =await _signInManager.PasswordSignInAsync(login.Email,login.Password,isPersistent:false,lockoutOnFailure:false);

            if(result.Succeeded)
            {
                ApplicationUser? user = await _userManager.FindByEmailAsync(login.Email);
                if (user == null) { 
                    return NoContent();
                }


                //sign-in
                await _signInManager.SignInAsync(user, isPersistent: false);

                var authenticationResponse = _jwtServices.CreateJwtToken(user);
                user.RefreshToken = authenticationResponse.RefreshToken;

                user.RefreshTokenExpirationDateTime = authenticationResponse.RefreshTokenExpirationDateTime;
                await _userManager.UpdateAsync(user);


                return Ok(authenticationResponse);
            }
            else
            {
                return Problem("Invalid email or password");
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="logout"></param>
        /// <returns></returns>
        [HttpGet("logout")]
        public async Task<ActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return NoContent();
        }

        [HttpPost("generate-new-jwt-token")]
        public async Task<IActionResult> GenerateNewJwtToken(TokenModel tokenModel)
        {
            if (tokenModel == null)
            {
                return BadRequest("Invalid client request");
            }



            ClaimsPrincipal claimsPrincipal= _jwtServices.GetPrincipleFromJwtToken(tokenModel.Token);

            if (claimsPrincipal == null) {
                return BadRequest("Invalid jwt access Token");
            }

            string email = claimsPrincipal.FindFirstValue(ClaimTypes.Email);

           ApplicationUser user = await _userManager.FindByEmailAsync(email);

            if(user==null || user.RefreshToken != tokenModel.RefreshToken || user.RefreshTokenExpirationDateTime<=DateTime.Now)
            {
                return BadRequest("Invalid refresh token");
            }

           AuthenticationResponce authenticationResponce =_jwtServices.CreateJwtToken(user);

            user.RefreshToken=authenticationResponce.RefreshToken;
            user.RefreshTokenExpirationDateTime = authenticationResponce.RefreshTokenExpirationDateTime;

            await _userManager.UpdateAsync(user);

            return Ok(authenticationResponce);

        }
    }
}