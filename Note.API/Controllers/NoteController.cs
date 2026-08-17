using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Note.API.Helper;
using Notes.Core.Common;
using Notes.Core.Dtos.RequestDtos;
using Notes.Core.Dtos.ResponseDtos;
using Notes.Core.Interfaces.Services;

namespace Note.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class NoteController : ControllerBase
    {
        private readonly INoteService _noteService;

        public NoteController(INoteService noteService)
        {
            _noteService = noteService;
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> Create(NoteRequest model)
        {
            var userId = CurrentUser.GetUserId(User);
            var result = await _noteService.CreateNote(model, userId);
            return Ok(new ApiResponse<NoteResponseDto>
            {
                Success = true,
                Message = "Note created successfully.",
                Data = result
            });
        }

        [HttpGet]
        [Route("getAll")]
        public async Task<IActionResult> GetAll()
        {
            var userId = CurrentUser.GetUserId(User);
            var result = await _noteService.GetUserNotesAsync(userId);
            return Ok(new ApiResponse<IEnumerable<NoteResponseDto>>
            {
                Success = true,
                Message = "Notes retrieved successfully.",
                Data = result
            });
        }

        [Route("update/{id}")]
        [HttpPut]
        public async Task<IActionResult> Update(int id, NoteRequest model)
        {
            var userId = CurrentUser.GetUserId(User);
            await _noteService.UpdateNote(userId, id, model);
            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Note updated successfully.",
                Data = "Updated"
            });
        }

        [Route("delete/{id}")]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = CurrentUser.GetUserId(User);
            await _noteService.DeleteAsync(userId, id);
            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Note deleted successfully.",
                Data = "Deleted"
            });
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = CurrentUser.GetUserId(User);
            var result = await _noteService.GetNoteByIdAsync(id, userId);
            return Ok(new ApiResponse<NoteResponseDto>
            {
                Success = true,
                Message = "Note retrieved successfully.",
                Data = result
            });
        }
    }
}
