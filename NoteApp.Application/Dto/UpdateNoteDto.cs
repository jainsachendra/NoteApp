using NoteApp.Core.Enum;

namespace NoteApp.Application.Dto
{
    public class UpdateNoteDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public Priority Priority { get; set; } = Priority.Medium;
    }
}

