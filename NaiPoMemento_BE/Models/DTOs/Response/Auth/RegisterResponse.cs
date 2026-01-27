using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.Response.Auth
{
    public class RegisterResponse
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Nickname { get; set; }
        public string Email { get; set; }
        public DateOnly Birthday { get; set; }
        public string Gender { get; set; }
        public string Role { get; set; }
    }
}
