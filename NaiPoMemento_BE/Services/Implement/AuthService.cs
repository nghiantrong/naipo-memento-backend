using AutoMapper;
using Models.DTOs.Request.Auth;
using Models.DTOs.Response.Auth;
using Models.Entities;
using Repositories.Interfaces;
using Services.Interfaces;
using Services.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implement
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ValidateUser _validateUser;
        private readonly TokenService _tokenService;
        private readonly IMapper _mapper;
        public AuthService(IUnitOfWork unitOfWork, ValidateUser validateUser, TokenService tokenService, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _validateUser = validateUser;
            _tokenService = tokenService;
            _mapper = mapper;
        }

        public async Task<string> LoginAsync(LoginRequest loginRequest)
        {
            var user = await _validateUser.Validate(loginRequest, _unitOfWork);
            if (user != null)
            {
                var token = _tokenService.GenerateToken(user);
                return token;
            }
            return null;
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest registerRequest)
        {
            try
            {
                var user = await _unitOfWork.UserRepo.GetSingle(u => u.Email == registerRequest.Email);
                if (user != null)
                {
                    throw new Exception("User with this email already exists.");
                }

                string passwordHash = BCrypt.Net.BCrypt.HashPassword(registerRequest.Password);

                var newUser = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    Email = registerRequest.Email,
                    Password = passwordHash,
                    FullName = registerRequest.FullName,
                    Nickname = registerRequest.Nickname,
                    Birthday = registerRequest.Birthday,
                    Gender = registerRequest.Gender,
                    Role = "User"
                };

                await _unitOfWork.UserRepo.AddAsync(newUser);
                await _unitOfWork.SaveChangesAsync();

                var response = _mapper.Map<RegisterResponse>(newUser);

                return response;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
