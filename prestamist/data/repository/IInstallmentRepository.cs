using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.repository
{
    public interface IInstallmentRepository
    {

        Task ApplyPaymentToInstallmentAsync();

    }
}
                                                                                                                           