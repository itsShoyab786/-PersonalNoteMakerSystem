using AutoMapper;
using Notes.Core.Dtos.RequestDtos;
using Notes.Core.Dtos.ResponseDtos;
using Notes.Core.Entities;

namespace Notes.Core.Mapping
{
    public class ProjectMapping : Profile
    {
        public ProjectMapping()
        {
            CreateMap<RegisterRequest, User>();
            CreateMap<User, RegisterRequest>();
            CreateMap<User, UserResponseDto>();
            CreateMap<UserNote, NoteResponseDto>();
            CreateMap<NoteRequest, UserNote>();
        }
    }
}
