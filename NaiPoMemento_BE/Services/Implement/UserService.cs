using Models.DTOs.Request.User;
using Models.DTOs.Response.User;
using Repositories.Interfaces;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implement
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task CreateUserAsync(CreateUserRequest user)
        {
            throw new NotImplementedException();
        }

        public void DeleteUser(string id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<AllUserResponse>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.UserRepo.GetAllAsync();
            var response = users.Select(u => new AllUserResponse
            {
                Id = u.Id,
                FullName = u.FullName,
                Nickname = u.Nickname,
                Email = u.Email,
                Birthday = u.Birthday,
                Gender = u.Gender,
            });
            return response;
        }

        public Task<AllUserResponse> GetUserByIdAsync(string id)
        {
            throw new NotImplementedException();
        }

        public void UpdateUser(CreateUserRequest user)
        {
            throw new NotImplementedException();
        }
    }
}
