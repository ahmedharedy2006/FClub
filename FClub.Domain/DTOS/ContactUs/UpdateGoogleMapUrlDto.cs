using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.ContactUs
{
    public class UpdateGoogleMapUrlDto
    {
        public int? Id { get; set; }
        [Url(ErrorMessage = "Invalid Google Map URL format")]
        [StringLength(500, ErrorMessage = "Google Map URL cannot exceed 500 characters")]
        public string GoogleMapUrl { get; set; } = string.Empty;
    }
}
