using Shared.DataTransferObject.IdentityDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IAuthenticationService
    {
        // Login
        Task<UserDto> LoginAsync(LoginDto loginDto);

        //Register
        Task<UserDto> RegisterAsync(RegisterDto registerDto);

        //Check Email
        Task<bool> CheckEmailAsync(string email);
        //Get Current User Address
        Task<AddressDto> GetCurrentUserAddressAsync(string email);
        // Update Current Address
        Task<AddressDto> UpdateCurrentUserAddressAsync(string email, AddressDto addressDto);

        //Get Current User
        Task<UserDto> GetCurrentUserAsync(string email);

    }
}
