using NoteApp.Application.Dto;
using NoteApp.Application.Interfaces;
using NoteApp.Core.Entities;
using NoteApp.Core.Interfaces;

namespace NoteApp.Application.Services
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _noteRepository;

        public NoteService(INoteRepository noteRepository)
        {
            _noteRepository = noteRepository;
        }

        public async Task<IEnumerable<NoteDto>> GetAllAsync()
        {
            var notes = await _noteRepository.GetAllAsync();
            return notes.Select(MapToDto);
        }

        public async Task<NoteDto?> GetByIdAsync(int id)
        {
            var note = await _noteRepository.GetByIdAsync(id);
            return note == null ? null : MapToDto(note);
        }

        public async Task<NoteDto> CreateAsync(CreateNoteDto createNoteDto)
        {
            var note = new Note
            {
                Title = createNoteDto.Title,
                Content = createNoteDto.Content,
                Priority = createNoteDto.Priority,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            var createdNote = await _noteRepository.AddAsync(note);
            return MapToDto(createdNote);
        }

        public async Task<NoteDto> UpdateAsync(int id, UpdateNoteDto updateNoteDto)
        {
            var existingNote = await _noteRepository.GetByIdAsync(id);
            if (existingNote == null)
            {
                throw new KeyNotFoundException($"Note with id {id} not found.");
            }

            existingNote.Title = updateNoteDto.Title;
            existingNote.Content = updateNoteDto.Content;
            existingNote.Priority = updateNoteDto.Priority;
            existingNote.UpdatedAt = DateTime.Now;

            var updatedNote = await _noteRepository.UpdateAsync(existingNote);
            return MapToDto(updatedNote);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _noteRepository.DeleteAsync(id);
        }

        private static NoteDto MapToDto(Note note)
        {
            return new NoteDto
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                Priority = note.Priority,
                CreatedAt = note.CreatedAt,
                UpdatedAt = note.UpdatedAt
            };
        }
    }
}

