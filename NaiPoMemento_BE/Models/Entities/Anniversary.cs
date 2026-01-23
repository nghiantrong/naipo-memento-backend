using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entities
{
    public class Anniversary : BaseEntity
    {
        public string Title { get; set; }
        public DateOnly StartDate { get; set; }
        public string Type { get; set; }
        public int Status { get; set; }
        public ICollection<AnniversaryUser> AnniversaryUsers { get; set; }
        public ICollection<Notification> Notifications { get; set; }
    }
}
