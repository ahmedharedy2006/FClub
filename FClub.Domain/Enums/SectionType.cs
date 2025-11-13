using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Enums
{
    public enum SectionType
    {
        AboutUs = 1,           // من نحن
        Strategy_Goals = 2,    // الاستراتيجية
        DirectorWord = 3,      // كلمة المدير
        Slider = 4,        // السلايدر
        PhotoGallery = 5,  // معرض الصور
        VideoGallery = 6,  // معرض الفيديوهات
        Events = 7,        // الفعاليات
        News = 8,          // الأخبار (اختياري)        PrivacyPolicy = 5,     // سياسة الخصوصية
        TermsAndConditions = 9,// الشروط والأحكام
        QualityPolicy = 10,
        PrivacyPolicy=11// سياسة الجودة - أضفت قيمة صريحة
    }
}
