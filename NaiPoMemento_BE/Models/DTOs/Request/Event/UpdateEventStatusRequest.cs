using Models.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs.Request.Event
{
    public class UpdateEventStatusRequest
    {
        [Range(0, 3)]
        public int Status { get; set; }
    }
}
