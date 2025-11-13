using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.User.Response
{
    public class UserRegistrationResponse
    {
        public string UserId { get; set; }

        public UserRegistrationResponse(string userId)
        {
            UserId = userId;
        }
    }
}
