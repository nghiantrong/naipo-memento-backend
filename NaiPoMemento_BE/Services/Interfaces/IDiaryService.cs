using Models.DTOs.Request.Diary;
using Models.DTOs.Response.Diary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IDiaryService
    {
        Task<IEnumerable<AllDiaryResponse>> GetAllDiariesAsync();
        Task<AllDiaryResponse> GetDiaryByIdAsync(string id);
        Task<AllDiaryResponse> CreateDiaryAsync(CreateDiaryRequest request);
        Task UpdateDiaryAsync(string id, UpdateDiaryContentRequest request);
        Task DeleteDiaryAsync(string id);
    }
}
