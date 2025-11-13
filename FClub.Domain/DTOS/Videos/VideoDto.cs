using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Videos
{
    public class VideoDto
    {
        public int Id { get; set; }
        public string Url { get; set; }
        public string TitleAr { get; set; }
        public string TitleEn { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
