using System.ComponentModel.DataAnnotations;

namespace LMS2Ctrl_Mod.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Author { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Category { get; set; }

           [Range(0, int.MaxValue)]
           public int TotalCopies { get; set; }
              [Range(0, int.MaxValue)]
              public int AvailableCopies { get; set; }
        [DataType(DataType.Date)]
        public DateTime? PublicationDate { get; set; }

        [StringLength(20)]
        public string? ISBN { get; set; }
    }
}
