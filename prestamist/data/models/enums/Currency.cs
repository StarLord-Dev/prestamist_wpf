using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.models.enums
{
    public enum Currency
    {
        [Description("Guaraní (PYG)")]
        PYG,
        [Description("Real (BRL)")]
        BRL,
        [Description("Dólar (USD)")]
        USD 
    }

}
