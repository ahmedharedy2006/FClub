using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Common
{
    public static class Policies
    {
        public static class Section
        {
            public const string View = "Section.View";
            public const string Create = "Section.Create";
            public const string Edit = "Section.Edit";
            public const string Delete = "Section.Delete";
        }

        public static class Event
        {
            public const string View = "Event.View";
            public const string Create = "Event.Create";
            public const string Edit = "Event.Edit";
            public const string Delete = "Event.Delete";
        }

        public static class Album
        {
            public const string View = "Album.View";
            public const string Create = "Album.Create";
            public const string Edit = "Album.Edit";
            public const string Delete = "Album.Delete";
        }

        public static class Media
        {
            public const string Upload = "Media.Upload";
            public const string Delete = "Media.Delete";
        }

        public static class User
        {
            public const string Management = "User.Management";
        }

        public static class Role
        {
            public const string Management = "Role.Management";
        }

        public static class News
        {
            public const string View = "News.View";
            public const string Create = "News.Create";
            public const string Edit = "News.Edit";
            public const string Delete = "News.Delete";
        }

        public static class Slider
        {
            public const string View = "Slider.View";
            public const string Create = "Slider.Create";
            public const string Edit = "Slider.Edit";
            public const string Delete = "Slider.Delete";
        }

        public static class WebsiteInformation
        {
            public const string View = "WebsiteInformation.View";
            public const string Create = "WebsiteInformation.Create";
            public const string Edit = "WebsiteInformation.Edit";
            public const string Delete = "WebsiteInformation.Delete";
        }

        public static class Adminstration
        {
            public const string View = "Adminstration.View";
            public const string Create = "Adminstration.Create";
            public const string Edit = "Adminstration.Edit";
            public const string Delete = "Adminstration.Delete";
        }

        public static class ContactUs
        {
            public const string View = "ContactUs.View";
            public const string Create = "ContactUs.Create";
            public const string Edit = "ContactUs.Edit";
            public const string Delete = "ContactUs.Delete";
        }

        public static class Course
        {
            public const string View = "Course.View";
            public const string Create = "Course.Create";
            public const string Edit = "Course.Edit";
            public const string Delete = "Course.Delete";
        }

        //public static class Roles
        //{
        //    public const string SuperAdmin = "SuperAdmin";
        //    public const string Admin = "Admin";
        //    public const string Editor = "Editor";
        //    public const string Viewer = "Viewer";
        //    public const string ContentManager = "ContentManager";
        //}

        public static IEnumerable<string> GetAllPolicies()
        {
            return typeof(Policies)
                .GetNestedTypes()
                //.Where(t => t.Name != nameof(Roles)) // 👈 استثناء كلاس Roles
                .SelectMany(t => t.GetFields()
                    .Select(f => f.GetValue(null)?.ToString()))
                .Where(v => v != null)!
                .Cast<string>();
        }

    }
}
