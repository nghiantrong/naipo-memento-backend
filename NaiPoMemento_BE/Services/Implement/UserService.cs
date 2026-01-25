using AutoMapper;
using Models.DTOs.Request.User;
using Models.DTOs.Response.User;
using Models.Entities;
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
        private readonly IMapper _mapper;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AllUserResponse> CreateUserAsync(CreateUserRequest user)
        {
            var userResponse = _mapper.Map<User>(user);
            await _unitOfWork.UserRepo.AddAsync(userResponse);
            await _unitOfWork.SaveChangesAsync();
            var response = _mapper.Map<AllUserResponse>(userResponse);
            return response;
        }

        public void DeleteUser(string id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<AllUserResponse>> GetAllUsersAsync()
        {
            //var users = await _unitOfWork.UserRepo.GetAllAsync();
            //var response = users.Select(u => new AllUserResponse
            //{
            //    Id = u.Id,
            //    FullName = u.FullName,
            //    Nickname = u.Nickname,
            //    Email = u.Email,
            //    Birthday = u.Birthday,
            //    Gender = u.Gender,
            //});
            //return response;
            var users = await _unitOfWork.UserRepo.GetAllAsync();
            var response = _mapper.Map<IEnumerable<AllUserResponse>>(users);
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
