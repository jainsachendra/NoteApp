using NoteApp.Application.Dto;

namespace NoteApp.Application.Interfaces
{
    public interface INoteService
    {
        Task<IEnumerable<NoteDto>> GetAllAsync();
        Task<NoteDto?> GetByIdAsync(int id);
        Task<NoteDto> CreateAsync(CreateNoteDto createNoteDto);
        Task<NoteDto> UpdateAsync(int id, UpdateNoteDto updateNoteDto);
        Task<bool> DeleteAsync(int id);
    }
}
