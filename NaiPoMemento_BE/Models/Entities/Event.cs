using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entities
{
    public class Event : BaseEntity
    {
        public string Title { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int Status { get; set; }
        public string Location { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        public ICollection<Notification> Notifications { get; set; }
        public ICollection<Note> Notes { get; set; }

    }
}
