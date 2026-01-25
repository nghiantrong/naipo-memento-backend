using Models.DTOs.Request.User;
using Models.DTOs.Response.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<AllUserResponse>> GetAllUsersAsync();
        Task<AllUserResponse> GetUserByIdAsync(string id);
        Task<AllUserResponse> CreateUserAsync(CreateUserRequest user);
        void UpdateUser(CreateUserRequest user);
        void DeleteUser(string id);
    }
}
