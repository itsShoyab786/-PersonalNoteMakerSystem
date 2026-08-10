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

        public async Task<IActionResult> Index()
        {
            var notes = await _api.GetAsync<List<NoteViewModel>>("notes");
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
            await _api.PostAsync<object>("notes", model);
            TempData["Success"] = "Note created successfully..";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _api.DeleteAsync($"notes/{id}");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var note = await _api.GetAsync<NoteViewModel>($"notes/{id}");
            return View(note);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, NoteViewModel model)
        {
            await _api.PutAsync($"notes/{id}", model);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Index(string search)
        {
            var notes = await _api.GetAsync<List<NoteViewModel>>($"notes?search={search}");
            return View(notes);
        }
    }
}
