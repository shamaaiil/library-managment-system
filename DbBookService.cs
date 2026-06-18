namespace App.Core.Models
{
    public enum BookGenre
    {
        Technology,
        Fiction,
        History,
        Science,
        Biography,
        Other
    }

    public class Book
    {
        public string Id           { get; set; } = "";
        public string Title        { get; set; } = "";
        public string Author       { get; set; } = "";
        public BookGenre Genre     { get; set; } = BookGenre.Other;
        public string ISBN         { get; set; } = "";
        public int TotalCopies     { get; set; } = 1;
        public int Available       { get; set; } = 1;
        public DateTime AddedOn    { get; set; } = DateTime.Now;

        // Derived — not stored in DB, shown in UI
        public string AvailabilityDisplay => $"{Available} / {TotalCopies}";
    }
}
