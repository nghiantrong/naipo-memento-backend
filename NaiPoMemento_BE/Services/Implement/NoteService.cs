using AutoMapper;
using Models.DTOs.Request.Note;
using Models.DTOs.Response.Note;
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
    public class NoteService : INoteService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public NoteService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AllNoteResponse> CreateNoteAsync(CreateNoteRequest request)
        {
            var note = _mapper.Map<Note>(request);
            await _unitOfWork.NoteRepo.AddAsync(note);
            await _unitOfWork.SaveChangesAsync();
            var response = _mapper.Map<AllNoteResponse>(note);
            return response;
        }

        public async Task DeleteNoteAsync(string id)
        {
            var existingNote = await _unitOfWork.NoteRepo.GetByIdAsync(id);
            if (existingNote == null)
            {
                throw new Exception("Note not found.");
            }

            _unitOfWork.NoteRepo.Delete(existingNote.Id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<AllNoteResponse>> GetAllNotesAsync()
        {
            var notes = await _unitOfWork.NoteRepo.GetAllAsync();
            var response = _mapper.Map<IEnumerable<AllNoteResponse>>(notes);
            return response;
        }

        public async Task<AllNoteResponse> GetNoteByIdAsync(string id)
        {
            var note = await _unitOfWork.NoteRepo.GetByIdAsync(id);
            if (note == null)
            {
                throw new Exception("Note not found.");
            }

            var response = _mapper.Map<AllNoteResponse>(note);
            return response;
        }

        public async Task UpdateNoteAsync(string id, UpdateNoteRequest request)
        {
            var existingNote = await _unitOfWork.NoteRepo.GetByIdAsync(id);
            if (existingNote == null)
            {
                throw new Exception("Note not found.");
            }

            _mapper.Map(request, existingNote);
            _unitOfWork.NoteRepo.Update(existingNote);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
