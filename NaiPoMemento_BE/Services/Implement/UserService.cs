using AutoMapper;
using Microsoft.AspNetCore.Http;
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
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<AllUserResponse> CreateUserAsync(CreateUserRequest user)
        {
            var userResponse = _mapper.Map<User>(user);
            await _unitOfWork.UserRepo.AddAsync(userResponse);
            await _unitOfWork.SaveChangesAsync();
            var response = _mapper.Map<AllUserResponse>(userResponse);
            return response;
        }

        public async Task DeleteUserAsync(string id)
        {
            var existingUser = await _unitOfWork.UserRepo.GetByIdAsync(id);
            if (existingUser == null)
            {
                throw new Exception("User not found.");
            }

            _unitOfWork.UserRepo.Delete(existingUser.Id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<AllUserResponse>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.UserRepo.GetAllAsync();
            var response = _mapper.Map<IEnumerable<AllUserResponse>>(users);
            return response;
        }

        public async Task<AllUserResponse> GetMyUserAsync()
        {
            var claim = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(c => c.Type == "Id");
            var userId = claim?.Value;
            if (userId == null)
            {
                return null;
            }

            var user = await _unitOfWork.UserRepo.GetByIdAsync(userId);
            if (user == null)
            {
                return null;
            }
            var response = _mapper.Map<AllUserResponse>(user);
            return response;
        }

        public async Task<AllUserResponse> GetUserByIdAsync(string id)
        {
            var user = await _unitOfWork.UserRepo.GetByIdAsync(id);
            if (user == null)
            {
                throw new Exception("User not found."); ;
            }
            var response = _mapper.Map<AllUserResponse>(user);
            return response;
        }

        public async Task UpdateMyUserAsync(UpdateUserRequest user)
        {
            var claim = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(c => c.Type == "Id");
            var userId = claim?.Value;
            if (userId == null)
            {
                throw new Exception("CLaim Id not found.");
            }

            var currentUser = await _unitOfWork.UserRepo.GetByIdAsync(userId);
            if (currentUser == null)
            {
                throw new Exception("User not found");
            }

            _mapper.Map(user, currentUser);
            _unitOfWork.UserRepo.Update(currentUser);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(string id, UpdateUserRequest user)
        {
            var existingUser = await _unitOfWork.UserRepo.GetByIdAsync(id);
            if (existingUser == null)
            {
                throw new Exception("User not found.");
            }

            _mapper.Map(user, existingUser);
            _unitOfWork.UserRepo.Update(existingUser);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
