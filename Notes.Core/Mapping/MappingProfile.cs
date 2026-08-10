using AutoMapper;
using Notes.Core.Dtos.RequestDtos;
using Notes.Core.Dtos.ResponseDtos;
using Notes.Core.Entities;

namespace Notes.Core.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegisterRequest, User>();
            CreateMap<User, RegisterRequest>();
            CreateMap<UserNote, NoteResponseDto>();
        }
    }
}
