using prestamist.domain.helpers.date;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.models.enums
{
    public enum LoanTerm
    {
        [Description("Diario")]
        DAILY,
        [Description("Semanal")]
        WEEKLY, 
        [Description("Quincenal")]
        BIWEEKLY, 
        [Description("Mensual")]
        MONTHLY, 
        [Description("Bimestral")]
        BIMONTHLY, 
        [Description("Trimestral")]
        QUARTERLY
    }

    public static class LoanTermExtensions
    {
        public static DateOffset ToOffset(this LoanTerm term)
        {
            return term switch
            {
                LoanTerm.DAILY => new DateOffset(0, 1),
                LoanTerm.WEEKLY => new DateOffset(0, 7),
                LoanTerm.BIWEEKLY => new DateOffset(0, 14),
                LoanTerm.MONTHLY => new DateOffset(1, 0),
                LoanTerm.BIMONTHLY => new DateOffset(2, 0),
                LoanTerm.QUARTERLY => new DateOffset(3, 0),
                _ => throw new ArgumentOutOfRangeException(nameof(term), $"Not expected loan term value: {term}")
            };
        }
    }

}
