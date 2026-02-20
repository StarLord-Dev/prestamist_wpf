using prestamist.data.models.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.models
{
    public class InstallmentHistory
    {
        public int Id { get; set; }

        public int InstallmentId { get; set; }
        public Installment Installment { get; set; } = null!;

        public decimal PreviousPending { get; set; }
        public decimal NewPending { get; set; }

        public InstallmentStatus PreviousStatus { get; set; }
        public InstallmentStatus NewStatus { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
