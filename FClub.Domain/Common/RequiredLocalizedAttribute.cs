using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FClub.Domain.Common
{
    //public class LocalizedRequiredAttribute : RequiredAttribute
    //{
    //    private readonly string _resourceKey;

    //    public LocalizedRequiredAttribute(string resourceKey)
    //    {
    //        _resourceKey = resourceKey;
    //    }

    //    public override string FormatErrorMessage(string name)
    //    {
    //        // الحصول على الـ service provider من خلال HttpContext
    //        var httpContextAccessor = new HttpContextAccessor();
    //        var serviceProvider = httpContextAccessor.HttpContext?.RequestServices;

    //        if (serviceProvider != null)
    //        {
    //            var proxy = serviceProvider.GetService<ISharedResourceProxy>();
    //            if (proxy != null)
    //            {
    //                return proxy.GetString(_resourceKey);
    //            }
    //        }

    //        return base.FormatErrorMessage(name);
    //    }

    //    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    //    {
    //        // استخدام المنطق الأساسي للـ RequiredAttribute
    //        var result = base.IsValid(value, validationContext);

    //        if (result != ValidationResult.Success)
    //        {
    //            var proxy = validationContext.GetService(typeof(ISharedResourceProxy)) as ISharedResourceProxy;
    //            if (proxy != null)
    //            {
    //                var errorMessage = proxy.GetString(_resourceKey);
    //                return new ValidationResult(errorMessage);
    //            }
    //        }

    //        return result;
    //    }
    //}

    public class LocalizedRequiredAttribute : RequiredAttribute, IClientModelValidator
    {
        private readonly string _resourceKey;

        public LocalizedRequiredAttribute(string resourceKey)
        {
            _resourceKey = resourceKey;
        }

        public override string FormatErrorMessage(string name)
        {
            var httpContextAccessor = new HttpContextAccessor();
            var serviceProvider = httpContextAccessor.HttpContext?.RequestServices;

            if (serviceProvider != null)
            {
                var proxy = serviceProvider.GetService<ISharedResourceProxy>();
                if (proxy != null)
                {
                    return proxy.GetString(_resourceKey);
                }
            }

            return base.FormatErrorMessage(name);
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var result = base.IsValid(value, validationContext);

            if (result != ValidationResult.Success)
            {
                var proxy = validationContext.GetService(typeof(ISharedResourceProxy)) as ISharedResourceProxy;
                if (proxy != null)
                {
                    var errorMessage = proxy.GetString(_resourceKey);
                    return new ValidationResult(errorMessage);
                }
            }

            return result;
        }

        // ✅ هذا الجزء هو المهم للـ Client-side
        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");

            // نحصل على الرسالة المترجمة باستخدام الـ Proxy
            string errorMessage = GetLocalizedMessage(context);
            MergeAttribute(context.Attributes, "data-val-required", errorMessage);
        }

        private string GetLocalizedMessage(ClientModelValidationContext context)
        {
            var httpContextAccessor = new HttpContextAccessor();
            var serviceProvider = httpContextAccessor.HttpContext?.RequestServices;
            var proxy = serviceProvider?.GetService<ISharedResourceProxy>();

            if (proxy != null)
            {
                return proxy.GetString(_resourceKey);
            }

            // احتياطي إذا لم يوجد proxy
            return FormatErrorMessage(context.ModelMetadata.GetDisplayName());
        }

        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key))
                return false;

            attributes.Add(key, value);
            return true;
        }
    }
    //[LocalizedDateRange("EventDateRequired", MinDate = "2024-01-01", MaxDate = "2024-12-31")]

    public class LocalizedDateRangeAttribute : ValidationAttribute, IClientModelValidator
    {
        private readonly string _resourceKey;
        public DateTime? MinDate { get; set; }
        public DateTime? MaxDate { get; set; }

        public LocalizedDateRangeAttribute(string resourceKey)
        {
            _resourceKey = resourceKey;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return GetLocalizedError(validationContext);
            }

            if (value is DateTime dateValue)
            {
                if (dateValue == DateTime.MinValue || dateValue == DateTime.MaxValue)
                {
                    return GetLocalizedError(validationContext);
                }

                // التحقق من الحد الأدنى
                if (MinDate.HasValue && dateValue < MinDate.Value)
                {
                    return new ValidationResult($"Date must be after {MinDate.Value:yyyy-MM-dd}");
                }

                // التحقق من الحد الأقصى
                if (MaxDate.HasValue && dateValue > MaxDate.Value)
                {
                    return new ValidationResult($"Date must be before {MaxDate.Value:yyyy-MM-dd}");
                }
            }

            return ValidationResult.Success;
        }

        private ValidationResult GetLocalizedError(ValidationContext validationContext)
        {
            var proxy = validationContext.GetService(typeof(ISharedResourceProxy)) as ISharedResourceProxy;
            if (proxy != null)
            {
                var errorMessage = proxy.GetString(_resourceKey);
                return new ValidationResult(errorMessage);
            }
            return new ValidationResult("Date is required and must be valid");
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-daterange", GetLocalizedMessage(context));

            if (MinDate.HasValue)
                MergeAttribute(context.Attributes, "data-val-daterange-mindate", MinDate.Value.ToString("yyyy-MM-dd"));

            if (MaxDate.HasValue)
                MergeAttribute(context.Attributes, "data-val-daterange-maxdate", MaxDate.Value.ToString("yyyy-MM-dd"));
        }

        private string GetLocalizedMessage(ClientModelValidationContext context)
        {
            var httpContextAccessor = new HttpContextAccessor();
            var serviceProvider = httpContextAccessor.HttpContext?.RequestServices;
            var proxy = serviceProvider?.GetService<ISharedResourceProxy>();

            return proxy?.GetString(_resourceKey) ?? FormatErrorMessage(context.ModelMetadata.GetDisplayName());
        }

        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key))
                return false;

            attributes.Add(key, value);
            return true;
        }
    }
    public class LocalizedDateAttribute : ValidationAttribute, IClientModelValidator
    {
        private readonly string _resourceKey;

        public LocalizedDateAttribute(string resourceKey)
        {
            _resourceKey = resourceKey;
        }

        // استخدم Dependency Injection بدلاً من new HttpContextAccessor()
        public override string FormatErrorMessage(string name)
        {
            // هذه الدالة نادراً ما تُستخدم في الـ MVC
            return GetLocalizedErrorMessage() ?? base.FormatErrorMessage(name);
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // التحقق من أن القيمة ليست null
            if (value == null)
            {
                var errorMessage = GetLocalizedErrorMessage(validationContext);
                return new ValidationResult(errorMessage ?? "Date is required");
            }

            // التحقق من أن القيمة هي تاريخ
            if (value is DateTime dateValue)
            {
                // التحقق من أن التاريخ له قيمة (ليس default)
                if (dateValue == DateTime.MinValue || dateValue == DateTime.MaxValue)
                {
                    var errorMessage = GetLocalizedErrorMessage(validationContext);
                    return new ValidationResult(errorMessage ?? "Date must have a valid value");
                }
            }
            else
            {
                return new ValidationResult("Value must be a valid date");
            }

            return ValidationResult.Success;
        }

        // ✅ Client-side validation - أضف هذا
        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-required", GetLocalizedErrorMessageForClient(context));
            MergeAttribute(context.Attributes, "data-val-date", GetLocalizedErrorMessageForClient(context));
        }

        private string GetLocalizedErrorMessage(ValidationContext validationContext = null)
        {
            try
            {
                var serviceProvider = validationContext?.GetService(typeof(ISharedResourceProxy)) as ISharedResourceProxy;
                if (serviceProvider != null)
                {
                    return serviceProvider.GetString(_resourceKey);
                }
            }
            catch
            {
                // تجاهل الأخطاء
            }
            return null;
        }

        private string GetLocalizedErrorMessageForClient(ClientModelValidationContext context)
        {
            try
            {
                var httpContextAccessor = context.ActionContext.HttpContext.RequestServices.GetService<IHttpContextAccessor>();
                if (httpContextAccessor?.HttpContext != null)
                {
                    var proxy = httpContextAccessor.HttpContext.RequestServices.GetService<ISharedResourceProxy>();
                    if (proxy != null)
                    {
                        return proxy.GetString(_resourceKey);
                    }
                }
            }
            catch
            {
                // تجاهل الأخطاء
            }
            return "Date is required";
        }

        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key))
                return false;

            attributes.Add(key, value);
            return true;
        }
    }
    public class LocalizedStringLengthAttribute : StringLengthAttribute, IClientModelValidator
    {
        private readonly string _resourceKey;

        public LocalizedStringLengthAttribute(int maximumLength, string resourceKey) : base(maximumLength)
        {
            _resourceKey = resourceKey;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var result = base.IsValid(value, validationContext);

            if (result != ValidationResult.Success)
            {
                var errorMessage = GetLocalizedErrorMessage();
                return new ValidationResult(errorMessage);
            }

            return ValidationResult.Success;
        }

        private string GetLocalizedErrorMessage()
        {
            try
            {
                var httpContextAccessor = ServiceLocator.ServiceProvider?.GetService<IHttpContextAccessor>();
                var serviceProvider = httpContextAccessor?.HttpContext?.RequestServices;
                if (serviceProvider != null)
                {
                    var proxy = serviceProvider.GetService<ISharedResourceProxy>();
                    return proxy?.GetString(_resourceKey) ?? $"Maximum length is {MaximumLength} characters";
                }
            }
            catch { }

            return $"Maximum length is {MaximumLength} characters";
        }

        // ✅ دعم التحقق في العميل
        public void AddValidation(ClientModelValidationContext context)
        {
            var message = GetLocalizedErrorMessage();
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-length", message);
            MergeAttribute(context.Attributes, "data-val-length-max", MaximumLength.ToString());
        }

        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key)) return false;
            attributes.Add(key, value);
            return true;
        }
    }
    public class LocalizedEmailAddressAttribute : ValidationAttribute, IClientModelValidator
    {
        private readonly string _resourceKey;
        private static readonly Regex _emailRegex = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public LocalizedEmailAddressAttribute(string resourceKey)
        {
            _resourceKey = resourceKey;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return ValidationResult.Success;

            string email = value.ToString();

            if (!_emailRegex.IsMatch(email))
            {
                var errorMessage = GetLocalizedErrorMessage();
                return new ValidationResult(errorMessage);
            }

            return ValidationResult.Success;
        }

        private string GetLocalizedErrorMessage()
        {
            try
            {
                var httpContextAccessor = ServiceLocator.ServiceProvider?.GetService<IHttpContextAccessor>();
                var serviceProvider = httpContextAccessor?.HttpContext?.RequestServices;

                if (serviceProvider != null)
                {
                    var proxy = serviceProvider.GetService<ISharedResourceProxy>();
                    return proxy?.GetString(_resourceKey) ?? "Invalid email format";
                }
            }
            catch
            {
                // تجاهل الأخطاء
            }

            return "Invalid email format";
        }

        // ✅ دعم التحقق من جهة العميل
        public void AddValidation(ClientModelValidationContext context)
        {
            var errorMessage = GetLocalizedErrorMessage();

            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-email", errorMessage);
        }

        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key))
                return false;

            attributes.Add(key, value);
            return true;
        }
    }


    // Localized Url Attribute
    public class LocalizedUrlAttribute : ValidationAttribute, IClientModelValidator
    {
        private readonly string _resourceKey;

        public LocalizedUrlAttribute(string resourceKey)
        {
            _resourceKey = resourceKey;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return ValidationResult.Success;

            string url = value.ToString();

            if (!Uri.IsWellFormedUriString(url, UriKind.Absolute))
            {
                var errorMessage = GetLocalizedErrorMessage();
                return new ValidationResult(errorMessage);
            }

            return ValidationResult.Success;
        }

        private string GetLocalizedErrorMessage()
        {
            try
            {
                var httpContextAccessor = ServiceLocator.ServiceProvider?.GetService<IHttpContextAccessor>();
                var serviceProvider = httpContextAccessor?.HttpContext?.RequestServices;
                if (serviceProvider != null)
                {
                    var proxy = serviceProvider.GetService<ISharedResourceProxy>();
                    return proxy?.GetString(_resourceKey) ?? "Invalid URL format";
                }
            }
            catch { }

            return "Invalid URL format";
        }

        // ✅ دعم التحقق في جهة العميل
        public void AddValidation(ClientModelValidationContext context)
        {
            var message = GetLocalizedErrorMessage();
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-url", message);
        }

        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key)) return false;
            attributes.Add(key, value);
            return true;
        }
    }

    // Localized RegularExpression Attribute
    public class LocalizedRegularExpressionAttribute : RegularExpressionAttribute, IClientModelValidator
    {
        private readonly string _resourceKey;

        public LocalizedRegularExpressionAttribute(string pattern, string resourceKey) : base(pattern)
        {
            _resourceKey = resourceKey;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null) return ValidationResult.Success;

            var result = base.IsValid(value, validationContext);
            if (result != ValidationResult.Success)
            {
                var errorMessage = GetLocalizedErrorMessage();
                return new ValidationResult(errorMessage);
            }

            return ValidationResult.Success;
        }

        private string GetLocalizedErrorMessage()
        {
            try
            {
                var httpContextAccessor = ServiceLocator.ServiceProvider?.GetService<IHttpContextAccessor>();
                var serviceProvider = httpContextAccessor?.HttpContext?.RequestServices;
                if (serviceProvider != null)
                {
                    var proxy = serviceProvider.GetService<ISharedResourceProxy>();
                    return proxy?.GetString(_resourceKey) ?? "Invalid format";
                }
            }
            catch { }

            return "Invalid format";
        }

        // ✅ دعم التحقق من جهة العميل
        public void AddValidation(ClientModelValidationContext context)
        {
            var message = GetLocalizedErrorMessage();
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-regex", message);
            MergeAttribute(context.Attributes, "data-val-regex-pattern", Pattern);
        }

        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key)) return false;
            attributes.Add(key, value);
            return true;
        }
    }

    // Localized Range Attribute
    public class LocalizedRangeAttribute : RangeAttribute, IClientModelValidator
    {
        private readonly string _resourceKey;

        public LocalizedRangeAttribute(int minimum, int maximum, string resourceKey) : base(minimum, maximum)
        {
            _resourceKey = resourceKey;
        }

        public LocalizedRangeAttribute(double minimum, double maximum, string resourceKey) : base(minimum, maximum)
        {
            _resourceKey = resourceKey;
        }

        public LocalizedRangeAttribute(Type type, string minimum, string maximum, string resourceKey) : base(type, minimum, maximum)
        {
            _resourceKey = resourceKey;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var result = base.IsValid(value, validationContext);

            if (result != ValidationResult.Success)
            {
                var errorMessage = GetLocalizedErrorMessage();
                return new ValidationResult(errorMessage);
            }

            return ValidationResult.Success;
        }

        private string GetLocalizedErrorMessage()
        {
            try
            {
                var httpContextAccessor = ServiceLocator.ServiceProvider?.GetService<IHttpContextAccessor>();
                var serviceProvider = httpContextAccessor?.HttpContext?.RequestServices;
                if (serviceProvider != null)
                {
                    var proxy = serviceProvider.GetService<ISharedResourceProxy>();
                    return proxy?.GetString(_resourceKey) ?? $"Value must be between {Minimum} and {Maximum}";
                }
            }
            catch { }

            return $"Value must be between {Minimum} and {Maximum}";
        }

        // ✅ دعم التحقق في جهة العميل
        public void AddValidation(ClientModelValidationContext context)
        {
            var message = GetLocalizedErrorMessage();
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-range", message);
            MergeAttribute(context.Attributes, "data-val-range-min", Minimum.ToString());
            MergeAttribute(context.Attributes, "data-val-range-max", Maximum.ToString());
        }

        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key)) return false;
            attributes.Add(key, value);
            return true;
        }
    }

}
