using ECommerce.Shared.CommonResult;
using ECommerce.Shared.IdentityDTO;
using ECommercee.ServiceAbstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Controllers
{
    public  class AuthenticationController : APIBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }
        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var result = await _authenticationService.LoginAsync(loginDto);
            return HandleResult(result);
        }
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            var result = await _authenticationService.RegisterAsync(registerDto);
            return HandleResult(result);
        }
        [HttpGet("emailexist")]
        public async Task<ActionResult<bool>> CheckEmail(string Email)
        {
            var result =await _authenticationService.CheckEmailAsync(Email);
            return Ok(result);
        }
        [HttpGet("CurrentUser")]
        [Authorize]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var result = await _authenticationService.getUserByEmail(Email!);
            return HandleResult(result);
        }

    }
}
