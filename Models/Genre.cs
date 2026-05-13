using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Genre
    {
        [Key]
        public int GenreID { get; set; }

        [Required]
        [StringLength(100)]
        public string GenreName { get; set; }

        // Many-to-many relationship with Book
        public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
    }
}