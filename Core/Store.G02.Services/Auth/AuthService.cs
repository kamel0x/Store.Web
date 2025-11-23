using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Store.G02.Domain.Entities.Identity;
using Store.G02.Domain.Exceptions;
using Store.G02.Domain.Exceptions.UnAuthorized;
using Store.G02.Services.Abstractions.Auth;
using Store.G02.Shared;
using Store.G02.Shared.Dtos.Auth;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services.Auth
{
    public class AuthService(UserManager<AppUser> _usermanager, /*IConfiguration config*/ IOptions<JwtOptions> opt, IMapper _map) : IAuthService
    {
        public async Task<bool> CheckEmailExistAsync(string email)
        {
            return await _usermanager.FindByEmailAsync(email) != null;
        }

        public async Task<AddressDto?> GetCurrentUserAddressAsync(string email)
        {
            var user = await _usermanager.Users.Include(q => q.Address).FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            if(user is  null) throw new UserNotFoundException(email);
            return _map.Map<AddressDto>(user.Address);
        }

        public async Task<UserResponse?> GetCurrentUserAsync(string email)
        {
            var user = await _usermanager.FindByEmailAsync(email);
            if(user is null) throw new UserNotFoundException(email);

            return new UserResponse()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await GenerateTokenAsync(user),
            };
        }
        public async Task<AddressDto?> UpdateCurrentUserAddressAsync(AddressDto request, string email)
        {
            var user = await _usermanager.Users.Include(q => q.Address).FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            if (user is null) throw new UserNotFoundException(email);

            if (user.Address is null)
            {
                user.Address = _map.Map<Address>(request);
            }
            else
            {
                user.Address.FirstName = request.FirstName;
                user.Address.LastName = request.LastName;
                user.Address.city = request.city;
                user.Address.street = request.street;
                user.Address.country = request.country;
            }
            await _usermanager.UpdateAsync(user);
            return _map.Map<AddressDto>(user.Address);
        }

        public async Task<UserResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _usermanager.FindByEmailAsync(request.Email);
            if (user is null) throw new UserNotFoundException(request.Email);
            var flag = await _usermanager.CheckPasswordAsync(user, request.Password);
            if (!flag) throw new UnAuthorizedException();

            return new UserResponse()
            { 
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await GenerateTokenAsync(user)
            };
        }

        public async Task<UserResponse?> RegisterAsync(RegisterRequest request)
        {
            var user = new AppUser()
            {
                UserName = request.UserName,
                Email = request.Email,
                DisplayName = request.DisplayName,  
                PhoneNumber = request.PhoneNumber,
            };
            var result = await _usermanager.CreateAsync(user, request.Password);
            if (!result.Succeeded) throw new RegistrationBadRequestException(result.Errors.Select(e => e.Description).ToList());

            return new UserResponse()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await GenerateTokenAsync(user)
            };
        }


        private async Task<string> GenerateTokenAsync(AppUser user)
        {
            var authclaims = new List<Claim>()
            { 
                new Claim(ClaimTypes.GivenName, user.DisplayName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.MobilePhone, user.PhoneNumber)
            };

            var roles = await _usermanager.GetRolesAsync(user);
            foreach(var role in roles)
            {
                authclaims.Add(new Claim(ClaimTypes.Role, role));
            }

            var jwtoptions = opt.Value;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes( jwtoptions.SecurityKey /*config["JwtOptions:SecurityKey"]*/));

            var token = new JwtSecurityToken(
                issuer: jwtoptions.issuer  /*config["JwtOptions:issuer"]*/,
                audience: jwtoptions.audience,
                claims: authclaims,
                expires: DateTime.Now.AddDays(jwtoptions.DurationInDays   /*double.Parse(config["JwtOptions:DurationInDays"])*/),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
