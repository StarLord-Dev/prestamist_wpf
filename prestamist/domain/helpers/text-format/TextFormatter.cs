using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace prestamist.domain.helpers.text_format
{
    public static class TextFormatter 
    {

        public static string ToCamelCase(this string input)
        {
            if(string.IsNullOrEmpty(input))
                return input;

            var cultureInfo = new CultureInfo("es-ES");

            input = Regex.Replace(input.Trim(), @"\s+", " ");
            input = input.ToLower(cultureInfo);

            return cultureInfo.TextInfo.ToTitleCase(input);

        }

    }
}
