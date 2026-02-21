using System.ComponentModel.DataAnnotations;

namespace Mission06_Steele.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        [Required]
        public string? Title { get; set; }  // <- allow nullable because DB may have NULL

        [Required]
        [Range(1888, 3000, ErrorMessage = "Year must be 1888 or later.")]
        public int Year { get; set; }

        public string? Director { get; set; } // <- allow null

        public string? Rating { get; set; }   // <- allow null

        public bool Edited { get; set; }      // EF converts 0/1 int

        public string? LentTo { get; set; }

        public bool CopiedToPlex { get; set; }

        [StringLength(25)]
        public string? Notes { get; set; }
    }
}