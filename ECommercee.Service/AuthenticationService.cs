using ECommerce.Shared.CommonResult;
using ECommerce.Shared.IdentityDTO;
using ECommercee.Domain.Entity.IdentityModule;
using ECommercee.ServiceAbstraction;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Service
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        public AuthenticationService(UserManager<ApplicationUser> userManager,IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        public async Task<bool> CheckEmailAsync(string email)
        {
            var User= await _userManager.FindByEmailAsync(email);
            return User != null;
        }

        public async Task<Result<UserDto>> getUserByEmail(string email)
        {
            var User = await _userManager.FindByEmailAsync(email);
            if (User is null)
                return Error.NotFound();

            return new UserDto(User.Email!, User.DisPlayName,await CreateTokenAsync(User));

        }

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
                return Error.InvalidCridinals("User.InvalidCred");
            var IsPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!IsPasswordValid)
                return Error.InvalidCridinals("User.InvalidCred");

            var Token = await CreateTokenAsync(user);
           return new UserDto(user.Email!, user.DisPlayName, Token);
        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto)
        {
            var user = new ApplicationUser()
            {
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber,
                DisPlayName = registerDto.DisPlayName,
                UserName = registerDto.UserName,
                
            };
            var IdentityResultr = await _userManager.CreateAsync(user, registerDto.Password);
            if (IdentityResultr.Succeeded)
            {
                var Token = await CreateTokenAsync(user);
                return new UserDto(user.Email!, user.DisPlayName, Token);
            }
            return IdentityResultr.Errors.Select(E => Error.Validation(E.Code, E.Description)).ToList();
        }
        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            var Claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Email,user.Email!),
                new Claim(JwtRegisteredClaimNames.Name,user.UserName!),

            };
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in  roles)
            {
                Claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var SecretKey = _configuration["JwtOptions:SecretKey"];
            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));  
            var cred = new SigningCredentials(Key,SecurityAlgorithms.HmacSha256);
            var Token = new JwtSecurityToken(
                issuer: _configuration["JwtOptions:Issure"],
                audience: _configuration["JwtOptions:Audience"],
                expires: DateTime.UtcNow.AddHours(1),
                claims: Claims,
                signingCredentials: cred
                );
            return new JwtSecurityTokenHandler().WriteToken(Token);
        }
    }
}
