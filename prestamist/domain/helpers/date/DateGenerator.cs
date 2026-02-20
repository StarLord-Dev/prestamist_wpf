using prestamist.data.models.enums;
using prestamist.domain.exception;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.domain.helpers.date
{
    public class DateGenerator
    {

        public static List<DateTime> GenerateInstallmentDates(DateTime start, LoanTerm term, int quant)
        {
            if (quant <= 0) 
                throw new DomainException("Installment count must be positive");
            if(start.Day > 28) 
                throw new DomainException("Start date day must be 28 or less to avoid issues with month lengths");
            
            List<DateTime> dates = new List<DateTime>();

            DateTime lastDate = start;
            var offset = term.ToOffset();


            for (int i = 0; i < quant; i++)
            {
                
                DateTime nextDate = 
                    lastDate
                    .AddMonths(offset.Months)
                    .AddDays(offset.Days);  

                lastDate = nextDate;
                dates.Add(nextDate);
            }

            return dates;
        }

    }
}
