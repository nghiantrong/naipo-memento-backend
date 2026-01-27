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
        Task<AllUserResponse> GetMyUserAsync();
        Task<AllUserResponse> CreateUserAsync(CreateUserRequest user);
        Task UpdateUserAsync(string id, UpdateUserRequest user);
        Task UpdateMyUserAsync(UpdateUserRequest user);
        Task DeleteUserAsync(string id);
    }
}
