using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Entities
{
    public class Video
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Url { get; set; }

        [Required]
        [StringLength(255)]
        public string TitleAr { get; set; }

        [Required]
        [StringLength(255)]
        public string TitleEn { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; }

        // Constructor
        public Video()
        {
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
        }
    }
}
