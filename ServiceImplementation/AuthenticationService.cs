using AutoMapper;
using DomainLayer.Exceptions;
using DomainLayer.Model.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServiceAbstraction;
using Shared.DataTransferObject.IdentityDtos;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text; 
namespace ServiceImplementation
{
    public class AuthenticationService(UserManager<ApplicationUser> _userManager, IConfiguration _configuration , IMapper _mapper) : IAuthenticationService
    {
        public async Task<bool> CheckEmailAsync(string email)
        {
           var user = await _userManager.FindByEmailAsync(email);
            return user is not null;
        }
        public async Task<UserDto> GetCurrentUserAsync(string email)
        {
            var user =await _userManager.FindByEmailAsync(email) ?? throw new UserNotFoundException(email);
            return new UserDto() { DisplayName = user.DisplayName, Email = email , Token = await CreateTokenAsync(user)};
        }

        public async Task<AddressDto> GetCurrentUserAddressAsync(string email)
        {
            var user = await _userManager.Users.Include(A => A.Address)
                                                        .FirstOrDefaultAsync() ?? throw new UserNotFoundException(email);
            if (user.Address != null)
                return _mapper.Map<Address, AddressDto>(user.Address);
            else
                throw new AddressNotFoundException(user.UserName!);
        }

        public async Task<AddressDto> UpdateCurrentUserAddressAsync(string email, AddressDto addressDto)
        {
            var user = await _userManager.Users.Include(A => A.Address)
                                                        .FirstOrDefaultAsync() ?? throw new UserNotFoundException(email);
            if(user.Address != null) // Update
            {
                user.Address.FirstName = addressDto.FirstName;
                user.Address.LastNameName = addressDto.LastName;
                user.Address.City = addressDto.City;
                user.Address.Country = addressDto.Country;
                user.Address.Street= addressDto.Street; 
            }
            else
            {
                user.Address = _mapper.Map<AddressDto , Address>(addressDto);
            }
           await _userManager.UpdateAsync(user);
            return _mapper.Map<AddressDto>(user.Address);
        }
        public async Task<UserDto> LoginAsync(LoginDto loginDto)
        {

            //Check Email Exists
            var User = await _userManager.FindByEmailAsync(loginDto.Email);
            if (User is null) throw new UserNotFoundException(loginDto.Email);
            // Check Password
            var isValidPassword = await _userManager.CheckPasswordAsync(User, loginDto.Password);
            if (isValidPassword)
            {
                return new UserDto()
                {
                    DisplayName = User.DisplayName,
                    Email = User.Email!,
                    Token = await CreateTokenAsync(User)
                };

            }
            else
                throw new UnauthorizedException();
        }

        public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
        {
            //Convert RegisterDto to ApplicationUser
            var user = new ApplicationUser()
            {
                Email = registerDto.Email,
                UserName = registerDto.UserName,
                DisplayName = registerDto.DisplayName,
                PhoneNumber = registerDto.PhoneNumber
            };
            //Create User
            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (result.Succeeded)
                return new UserDto()
                {
                    DisplayName = user.DisplayName,
                    Email = user.Email,
                    Token = await CreateTokenAsync(user)
                };

            else
            {
                var error = result.Errors.Select(e => e.Description).ToList();
                throw new BadRequestException(error);
            }
        }

   

        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            var Claims = new List<Claim>
            {
                new (ClaimTypes.Email , user.Email!),
                new (ClaimTypes.Name , user.UserName!),
                new (ClaimTypes.NameIdentifier , user.Id!),
            };

            var Role = await _userManager.GetRolesAsync(user);
            foreach (var role in Role)
            {
                Claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var SecurityKey = _configuration.GetSection("JWTOptions")["SecurityKey"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecurityKey!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _configuration.GetSection("JWTOptions")["Issuer"],
                audience: _configuration.GetSection("JWTOptions")["Audience"],
                claims : Claims,
                signingCredentials: creds,
                expires: DateTime.Now.AddHours(1)
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}



















