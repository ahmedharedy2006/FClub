using FClub.Domain.Common;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.User
{
    public class UpdateUserDTO
    {
        // معلومات الحساب الأساسية
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? CreationDate { get; set; }
        public string? Gender { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public bool? isActive { get; set; }

        // كلمة المرور الجديدة (اختيارية - إزالة Required)
        [LocalizedStringLength(100, "PasswordLengthValidation", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }



        public string? SelectedRole { get; set; }
    }

}
