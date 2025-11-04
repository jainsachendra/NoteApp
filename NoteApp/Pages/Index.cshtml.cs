using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NoteApp.Application.Dto;
using NoteApp.Application.Interfaces;
using NoteApp.Core.Enum;

namespace NoteApp.Pages;

public class IndexModel : PageModel
{
    private readonly INoteService _noteService;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(INoteService noteService, ILogger<IndexModel> logger)
    {
        _noteService = noteService;
        _logger = logger;
    }

    [BindProperty]
    public List<NoteDto> Notes { get; set; } = new();

    [BindProperty]
    public CreateNoteDto CreateNoteDto { get; set; } = new();

    [BindProperty]
    public UpdateNoteDto UpdateNoteDto { get; set; } = new();

    [BindProperty]
    public int EditNoteId { get; set; }

    public async Task OnGetAsync()
    {
        Notes = (await _noteService.GetAllAsync()).ToList();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (!ModelState.IsValid)
        {
            Notes = (await _noteService.GetAllAsync()).ToList();
            return Page();
        }

        try
        {
            await _noteService.CreateAsync(CreateNoteDto);
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating note");
            ModelState.AddModelError("", "An error occurred while creating the note.");
            Notes = (await _noteService.GetAllAsync()).ToList();
            return Page();
        }
    }

    public async Task<IActionResult> OnPostUpdateAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            Notes = (await _noteService.GetAllAsync()).ToList();
            return Page();
        }

        try
        {
            await _noteService.UpdateAsync(id, UpdateNoteDto);
            return RedirectToPage();
        }
        catch (KeyNotFoundException)
        {
            ModelState.AddModelError("", "Note not found.");
            Notes = (await _noteService.GetAllAsync()).ToList();
            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating note");
            ModelState.AddModelError("", "An error occurred while updating the note.");
            Notes = (await _noteService.GetAllAsync()).ToList();
            return Page();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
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

        return RedirectToPage();
    }
}
