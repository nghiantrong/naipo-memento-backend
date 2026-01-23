using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entities
{
    public class Note : BaseEntity
    {
        public string Content { get; set; }
        public string Mood { get; set; }
        public string EventId { get; set; }
        public Event Event { get; set; }
    }
}
