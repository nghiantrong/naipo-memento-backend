using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.Response.Note
{
    public class AllNoteResponse
    {
        public string Id { get; set; }
        public string Content { get; set; }
        public string Mood { get; set; }
        public string EventId { get; set; }
    }
}
