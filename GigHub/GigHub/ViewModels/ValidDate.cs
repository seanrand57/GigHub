using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace GigHub.ViewModels
{
    public class ValidDate : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var str = Convert.ToString(value);
            if (string.IsNullOrWhiteSpace(str))
                return true; // optional; controller enforces required-if-presale
            DateTime dateTime;
            return DateTime.TryParseExact(str, "d MMM yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime);
        }
    }
}
