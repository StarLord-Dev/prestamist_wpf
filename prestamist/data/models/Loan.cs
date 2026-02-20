using prestamist.data.models.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.models
{
    public class Loan
    {

        public int Id { get; set; }
        public string Ticket { get; set; } = null!;

        public LoanStatus Status { get; set; }

        public decimal PrincipalAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal InterestRate { get; set; }

        public Currency Currency { get; set; }
        public LoanTerm Term { get; set; }

        public DateTime StartDate { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; } = null!;

        public ICollection<Installment> Installments { get; set; } = new List<Installment>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();


    }
}
