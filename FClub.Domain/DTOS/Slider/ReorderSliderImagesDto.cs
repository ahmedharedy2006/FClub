using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Slider
{
    public class ReorderSliderImagesDto
    {
        public List<int> AlbumIdsInOrder { get; set; } = new List<int>();
    }
}
