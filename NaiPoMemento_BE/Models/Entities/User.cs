using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; }
        public string Nickname { get; set; }
        public string Email { get; set; }
        public DateTimeOffset Birthday { get; set; }
        public string Gender { get; set; }
        public ICollection<AnniversaryUser> AnniversaryUsers { get; set; }
        public ICollection<Event> Events { get; set; }
        public ICollection<Diary> Diaries { get; set; }
    }
}
