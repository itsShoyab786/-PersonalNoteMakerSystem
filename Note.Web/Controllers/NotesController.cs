using Microsoft.AspNetCore.Mvc;
using Note.Web.Filters;
using Note.Web.Models;
using Note.Web.Services;

namespace Note.Web.Controllers
{
    [ServiceFilter(typeof(AuthFilter))]
    public class NotesController : Controller
    {
        private readonly ApiClient _api;
        public NotesController(ApiClient api)
        {
            _api = api;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var notes = await _api.GetAsync<List<NoteViewModel>>("Note/getAll");
            return View(notes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(NoteViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            await _api.PostAsync<object>("Note/create", model);
            TempData["Success"] = "Note created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var note = await _api.GetAsync<NoteViewModel>($"Note/{id}");
            return View(note);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, NoteViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _api.PutAsync($"Note/update/{id}", model);
            TempData["Success"] = "Note updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _api.DeleteAsync($"Note/delete/{id}");
            TempData["Success"] = "Note deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}