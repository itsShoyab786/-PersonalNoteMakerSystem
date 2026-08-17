using Notes.Core.Dtos.RequestDtos;
using Notes.Core.Dtos.ResponseDtos;

namespace Notes.Core.Interfaces.Services
{
    public interface INoteService
    {
        Task<IEnumerable<NoteResponseDto>> GetUserNotesAsync(int userId);
        Task<NoteResponseDto> CreateNote(NoteRequest model, int userId);
        Task UpdateNote(int userId, int noteId, NoteRequest request);
        Task DeleteAsync(int userId, int noteId);
        Task<IEnumerable<NoteResponseDto>> Search(string keyword, int userId);
        Task<NoteResponseDto> GetNoteByIdAsync(int noteId, int userId);
    }
}
