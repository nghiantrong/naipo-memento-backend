using Models.DTOs.Request.Note;
using Models.DTOs.Response.Note;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface INoteService
    {
        Task<IEnumerable<AllNoteResponse>> GetAllNotesAsync();
        Task<AllNoteResponse> GetNoteByIdAsync(string id);
        Task<AllNoteResponse> CreateNoteAsync(CreateNoteRequest request);
        Task UpdateNoteAsync(string id, UpdateNoteRequest request);
        Task DeleteNoteAsync(string id);
    }
}
