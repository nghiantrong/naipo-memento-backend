using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entities
{
    public class Notification : BaseEntity
    {
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
        public string Method { get; set; }
        public bool IsSent { get; set; }
        public string Note { get; set; }
        public string Type { get; set; }
        public string AnniversaryId { get; set; }
        public Anniversary Anniversary { get; set; }
        public string EventId { get; set; }
        public Event Event { get; set; }
    }
}
