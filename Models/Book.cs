using System.ComponentModel.DataAnnotations;

namespace SecondAPI.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [MaxLength(50, ErrorMessage = "Title can't exceed 50 characters")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        [MaxLength(50, ErrorMessage = "Author can't exceed 50 characters")]
        public string? Author { get; set; }

        [Range(0, 3000, ErrorMessage = "Year must be a valid number")]
        public int YearPublished { get; set; }
    }
}
