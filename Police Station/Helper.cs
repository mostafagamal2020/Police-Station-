using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Police_Station
{
    public static class Helper
    {
        public static string NormalizeArabic(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "";

            string text = input.Trim().ToLower();

            // توحيد الألف
            text = text.Replace("أ", "ا")
                       .Replace("إ", "ا")
                       .Replace("آ", "ا");

            // توحيد الهاء والتاء المربوطة
            text = text.Replace("ة", "ه");

            // توحيد الياء والألف المقصورة
            text = text.Replace("ى", "ي")
                       .Replace("ئ", "ي");

            // إزالة التشكيل
            string diacritics = @"[\u0617-\u061A\u064B-\u0652]";
            text = System.Text.RegularExpressions.Regex.Replace(text, diacritics, "");

            return text;
        }
    }
}
