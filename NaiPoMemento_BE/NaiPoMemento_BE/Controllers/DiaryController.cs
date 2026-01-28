using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.Request.Diary;
using Services.Interfaces;

namespace NaiPoMemento_BE.Controllers
{
    [Route("api/diary")]
    [ApiController]

    public class DiaryController : ControllerBase
    {
        private readonly IDiaryService _diaryService;

        public DiaryController(IDiaryService diaryService)
        {
            _diaryService = diaryService;
        }

        [HttpGet("get-all-diaries")]
        public async Task<IActionResult> GetAllDiaries()
        {
            var diaries = await _diaryService.GetAllDiariesAsync();
            return Ok(diaries);
        }

        [HttpGet("get-diary-by-id/{id}")]
        public async Task<IActionResult> GetDiaryById(string id)
        {
            var diary = await _diaryService.GetDiaryByIdAsync(id);
            if (diary == null)
            {
                return NotFound();
            }
            return Ok(diary);
        }

        [HttpPost("create-diary")]
        public async Task<IActionResult> CreateDiary([FromBody] CreateDiaryRequest diaryRequest)
        {
            try
            {
                var createdDiary = await _diaryService.CreateDiaryAsync(diaryRequest);
                return CreatedAtAction(nameof(GetDiaryById), new { id = createdDiary.Id }, createdDiary);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            
        }

        [HttpPut("update-diary/{id}")]
        public async Task<IActionResult> UpdateDiary(string id, [FromBody] UpdateDiaryContentRequest diaryRequest)
        {
            try
            {
                await _diaryService.UpdateDiaryAsync(id, diaryRequest);
                return Ok();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("delete-diary/{id}")]
        public async Task<IActionResult> DeleteDiary(string id)
        {
            try
            {
                await _diaryService.DeleteDiaryAsync(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
