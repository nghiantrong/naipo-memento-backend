using BCrypt.Net;
using Models.DTOs.Request.Auth;
using Models.Entities;
using Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Utils
{
    public class ValidateUser
    {
        public async Task<User> Validate(LoginRequest loginRequest, IUnitOfWork unitOfWork)
        {
            var user = await unitOfWork.UserRepo.GetSingle(u => u.Email == loginRequest.Email);
            if (user != null)
            {
                if (BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.Password))
                {
                    return user;
                }
                else
                {
                    throw new Exception("Invalid password.");
                }
            }
            return null;
        }
    }
}
