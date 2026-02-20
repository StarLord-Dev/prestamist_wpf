using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace prestamist.domain.helpers.regex
{
    public sealed class InputRule
    {

        public Regex Regex { get; init; } = null!;
        public int? MacLenght { get; init; }
        public bool AllowDecimals { get; init; }
        public string ErrorMessage { get; init; } = "";

    }
}
