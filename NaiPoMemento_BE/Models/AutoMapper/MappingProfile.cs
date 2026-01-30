using AutoMapper;
using Models.DTOs.Request.Diary;
using Models.DTOs.Request.Event;
using Models.DTOs.Request.Note;
using Models.DTOs.Request.User;
using Models.DTOs.Response.Auth;
using Models.DTOs.Response.Diary;
using Models.DTOs.Response.Event;
using Models.DTOs.Response.Note;
using Models.DTOs.Response.User;
using Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, AllUserResponse>().ReverseMap();
            CreateMap<User, CreateUserRequest>().ReverseMap();
            CreateMap<User, UpdateUserRequest>().ReverseMap();

            CreateMap<User, RegisterResponse>().ReverseMap();

            CreateMap<Diary, AllDiaryResponse>().ReverseMap();
            CreateMap<Diary, CreateDiaryRequest>().ReverseMap();
            CreateMap<Diary, UpdateDiaryContentRequest>().ReverseMap();

            CreateMap<Event, AllEventResponse>().ReverseMap();
            CreateMap<Event, CreateEventRequest>().ReverseMap();
            CreateMap<Event, UpdateEventRequest>().ReverseMap();

            CreateMap<Note, AllNoteResponse>().ReverseMap();
            CreateMap<Note, CreateNoteRequest>().ReverseMap();
            CreateMap<Note, UpdateNoteRequest>().ReverseMap();

        }
    }
}
