using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.ContactUsForm
{
    public class ContactListResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public DateTime CreatedAt { get; set; }

        public string Massage {  get; set; }
    }
}
