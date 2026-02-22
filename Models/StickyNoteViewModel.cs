namespace sticky_note.Models
{
    public class StickyNoteViewModel
    {
        public List<StickyNote> Notes { get; set; }
        public StickyNote NewNote { get; set; } = new StickyNote();
        public bool IsEdit { get; set; } = false;

    }
}
