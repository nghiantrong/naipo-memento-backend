using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.Response.User
{
    public class AllUserResponse
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Nickname { get; set; }
        public string Email { get; set; }
        public DateTimeOffset Birthday { get; set; }
        public string Gender { get; set; }
    }
}
