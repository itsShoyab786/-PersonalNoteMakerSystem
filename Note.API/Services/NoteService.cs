using AutoMapper;
using Notes.Core.Dtos.RequestDtos;
using Notes.Core.Dtos.ResponseDtos;
using Notes.Core.Entities;
using Notes.Core.Interfaces.Repository;
using Notes.Core.Interfaces.Services;

namespace Note.API.Services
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


        public async Task<NoteResponseDto> CreateNote(NoteRequest model, int userId)
        {
            var note = _mapper.Map<UserNote>(model);
            note.UserId = userId;
            note.CreatedDate = DateTime.UtcNow;
            await _unitOfWork.Notes.AddAsync(note);
            await _unitOfWork.SaveAsync();

            return _mapper.Map<NoteResponseDto>(note);
        }

        public async Task<IEnumerable<NoteResponseDto>> GetUserNotesAsync(int userId)
        {
            var notes = (await _unitOfWork.Notes.GetAllAsync()).Where(x => x.UserId == userId);
            return _mapper.Map<IEnumerable<NoteResponseDto>>(notes);

        }

        public async Task UpdateNote(int userId, int noteId, NoteRequest request)
        {
            var note = (await _unitOfWork.Notes.GetAllAsync()).FirstOrDefault(x => x.Id == noteId && x.UserId == userId);

            if (note == null)
            {
                throw new Exception("Note not found");
            }
            note.Title = request.Title;
            note.Description = request.Description;
            _unitOfWork.Notes.Update(note);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int userId, int noteId)
        {
            var note = (await _unitOfWork.Notes.FindAsync(x => x.Id == noteId && x.UserId == userId)).FirstOrDefault();

            if (note == null)
            {
                throw new Exception("Note not found");
            }
            _unitOfWork.Notes.Delete(note);
            await _unitOfWork.SaveAsync();
        }

        public async Task<IEnumerable<NoteResponseDto>> Search(string keyword, int userId)
        {
            var notes = await _unitOfWork.Notes.FindAsync(x => x.UserId == userId && x.Title.Contains(keyword));
            return _mapper.Map<IEnumerable<NoteResponseDto>>(notes);
        }

        public async Task<NoteResponseDto> GetNoteByIdAsync(int noteId, int userId)
        {
            var note = (await _unitOfWork.Notes.FindAsync(x => x.Id == noteId && x.UserId == userId)).FirstOrDefault();
            return _mapper.Map<NoteResponseDto>(note);
        }
    }
}
