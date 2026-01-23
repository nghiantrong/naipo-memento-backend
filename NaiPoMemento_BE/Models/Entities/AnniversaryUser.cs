using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entities
{
    public class AnniversaryUser : BaseEntity
    {
        public string AnniversaryId { get; set; }
        public Anniversary Anniversary { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        public string Role { get; set; }
    }
}
