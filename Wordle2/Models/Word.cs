using System;
using System.ComponentModel.DataAnnotations;

namespace Wordle.Models
{
    public class Word
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Letters { get; set; }

        [Required]
        public int Length { get; set; }

        public DateTime Created { get; set; } = DateTime.Now;
    }
}
