using Microsoft.AspNetCore.Mvc;
using NoteApp.Application.Dto;
using NoteApp.Application.Interfaces;

namespace NoteApp.Controllers;

public class NotesController : Controller
{
    private readonly INoteService _noteService;
    private readonly ILogger<NotesController> _logger;

    public NotesController(INoteService noteService, ILogger<NotesController> logger)
    {
        _noteService = noteService;
        _logger = logger;
    }

    // GET: Notes
    public async Task<IActionResult> Index()
    {
        var notes = await _noteService.GetAllAsync();
        return View(notes.ToList());
    }

    // POST: Notes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateNoteDto createNoteDto)
    {
        if (!ModelState.IsValid)
        {
            var notes = await _noteService.GetAllAsync();
            return View("Index", notes.ToList());
        }

        try
        {
            await _noteService.CreateAsync(createNoteDto);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating note");
            ModelState.AddModelError("", "An error occurred while creating the note.");
            var notes = await _noteService.GetAllAsync();
            return View("Index", notes.ToList());
        }
    }

    // POST: Notes/Update/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, UpdateNoteDto updateNoteDto)
    {
        if (!ModelState.IsValid)
        {
            var notes = await _noteService.GetAllAsync();
            return View("Index", notes.ToList());
        }

        try
        {
            await _noteService.UpdateAsync(id, updateNoteDto);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            ModelState.AddModelError("", "Note not found.");
            var notes = await _noteService.GetAllAsync();
            return View("Index", notes.ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating note");
            ModelState.AddModelError("", "An error occurred while updating the note.");
            var notes = await _noteService.GetAllAsync();
            return View("Index", notes.ToList());
        }
    }

    // POST: Notes/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _noteService.DeleteAsync(id);
            if (!deleted)
            {
                ModelState.AddModelError("", "Note not found.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting note");
            ModelState.AddModelError("", "An error occurred while deleting the note.");
        }

        return RedirectToAction(nameof(Index));
    }
}

