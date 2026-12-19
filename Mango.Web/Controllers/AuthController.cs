using Mango.Web.Models;
using Mango.Web.Service;
using Mango.Web.Service.IService;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;

namespace Mango.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ITokenService _tokenService;
        private IEnumerable<Claim>? cookieAuthonticationDefault;

        public AuthController(IAuthService authService, ITokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;
        }


        [HttpGet]
        public IActionResult Login(string? returnUrl=null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            LoginRequestDto loginRequestDto = new();

            return View(loginRequestDto);
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequestDto obj, string? returnUrl=null )
        {
            ViewData["ReturnUrl"] = returnUrl;
            ResponseDto? responseDto = await _authService.LoginAsync(obj);         

            if (responseDto != null && responseDto.IsSuccess)
            {
                LoginResponseDto? loginResponseDto = responseDto.GetResult<LoginResponseDto>();
                await SignInUser(loginResponseDto!);
                _tokenService.SetToken(loginResponseDto!.Token);

                if(!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }
            else
            {
                TempData["error"] = responseDto?.ErrorMessage;
                return View(obj);
            } 
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl=null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            RegistrationRequestDto registrationRequestDto = new();
            return View(registrationRequestDto);
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegistrationRequestDto obj, string? returnUrl=null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            ResponseDto? responseDto = await _authService.RegisterAsync(obj);

            if (responseDto != null && responseDto.IsSuccess)
            {
                TempData["success"] = "Registration Successful";
                return RedirectToAction(nameof(Login), new { returnUrl });
            }
            else
            {
                TempData["error"] = responseDto?.ErrorMessage;
                return View(obj);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            _tokenService.ClearToken();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private async Task SignInUser(LoginResponseDto model)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwt = tokenHandler.ReadJwtToken(model.Token);

            var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
            identity.AddClaim(new Claim(JwtRegisteredClaimNames.Sub, jwt.Claims.FirstOrDefault(u => u.Type == JwtRegisteredClaimNames.Sub).Value));
            identity.AddClaim(new Claim(JwtRegisteredClaimNames.Email, jwt.Claims.FirstOrDefault(u => u.Type == JwtRegisteredClaimNames.Email).Value));
            identity.AddClaim(new Claim(JwtRegisteredClaimNames.PhoneNumber, jwt.Claims.FirstOrDefault(u => u.Type == JwtRegisteredClaimNames.PhoneNumber).Value));
            identity.AddClaim(new Claim(JwtRegisteredClaimNames.Name, jwt.Claims.FirstOrDefault(u => u.Type == JwtRegisteredClaimNames.Name).Value));
            identity.AddClaim(new Claim(JwtRegisteredClaimNames.GivenName, jwt.Claims.FirstOrDefault(u => u.Type == JwtRegisteredClaimNames.GivenName).Value));

            identity.AddClaim(new Claim(ClaimTypes.Role, jwt.Claims.FirstOrDefault(u => u.Type == "role").Value));

            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);



        }
    }
}
