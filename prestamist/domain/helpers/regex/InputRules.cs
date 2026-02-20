using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace prestamist.domain.helpers.regex
{
    public static class InputRules
    {

        public static readonly Dictionary<RegexType, InputRule> rules = new()
        {
            [RegexType.Money] = new InputRule()
            {
                Regex = new Regex(@"^\d*\.?\d{0,2}$"),
                AllowDecimals = true,
                ErrorMessage = "Monto Inválido."
            },
            [RegexType.Percentage] = new InputRule()
            {
                Regex = new Regex(@"^\d{1,3}([.,])\d{0,2}?$"),
                AllowDecimals = true,
                ErrorMessage = "Porcentaje Inválido."
            },
            [RegexType.Integer] = new InputRule()
            {
                Regex = new Regex(@"^\d+$")
            },
            [RegexType.Email] = new InputRule()
            {
                Regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]{1,24}?$"),
                AllowDecimals = false,
                ErrorMessage = "Correo Eléctronico Inválido."
            }
        };

    }
}
