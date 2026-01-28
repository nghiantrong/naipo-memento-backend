using AutoMapper;
using Microsoft.AspNetCore.Http;
using Models.DTOs.Request.Diary;
using Models.DTOs.Response.Diary;
using Models.Entities;
using Repositories.Interfaces;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implement
{
    public class DiaryService : IDiaryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DiaryService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<AllDiaryResponse> CreateDiaryAsync(CreateDiaryRequest request)
        {
            var userId = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(c => c.Type == "Id")?.Value;
            if (userId == null)
            {
                throw new Exception("User not login.");
            }
            var diary = _mapper.Map<Diary>(request);
            diary.UserId = userId;
            await _unitOfWork.DiaryRepo.AddAsync(diary);
            await _unitOfWork.SaveChangesAsync();
            var response = _mapper.Map<AllDiaryResponse>(diary);
            return response;

        }

        public async Task DeleteDiaryAsync(string id)
        {
            var existingDiary = await _unitOfWork.DiaryRepo.GetByIdAsync(id);
            if (existingDiary == null)
            {
                throw new Exception("Diary not found.");
            }

            _unitOfWork.DiaryRepo.Delete(existingDiary.Id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<AllDiaryResponse>> GetAllDiariesAsync()
        {
            var diaries = await _unitOfWork.DiaryRepo.GetAllDiariesAsync(_httpContextAccessor);
            var response = _mapper.Map<IEnumerable<AllDiaryResponse>>(diaries);
            return response;
        }

        public async Task<AllDiaryResponse> GetDiaryByIdAsync(string id)
        {
            var myDiaries = await _unitOfWork.DiaryRepo.GetAllDiariesAsync(_httpContextAccessor);
            var diary = myDiaries.FirstOrDefault(d => d.Id == id);
            if (diary == null)
            {
                throw new Exception("Diary not found.");
            }

            var response = _mapper.Map<AllDiaryResponse>(diary);
            return response;
        }

        public async Task UpdateDiaryAsync(string id, UpdateDiaryContentRequest request)
        {
            var existingDiary = await _unitOfWork.DiaryRepo.GetByIdAsync(id);
            if (existingDiary == null)
            {
                throw new Exception("Diary not found.");
            }

            _mapper.Map(request, existingDiary);
            _unitOfWork.DiaryRepo.Update(existingDiary);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
