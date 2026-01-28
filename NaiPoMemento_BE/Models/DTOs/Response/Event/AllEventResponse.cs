using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.Response.Event
{
    public class AllEventResponse
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int Status { get; set; }
        public string Location { get; set; }
        public string UserId { get; set; }
    }
}
