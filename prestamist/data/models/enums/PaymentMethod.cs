using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data.models.enums
{
    public enum PaymentMethod
    {

        CASH = 1,
        QR = 2,
        PIX = 3,
        CREDIT_CARD = 4,
        DEBIT_CARD = 5,
        BANK_TRANSFER = 6,
        CHECK = 7

    }

    public static class PaymentMethodExtensions
    {
        public static string ToFriendlyString(this PaymentMethod method)
        {
            return method switch
            {
                PaymentMethod.CASH => "Efectivo",
                PaymentMethod.QR => "Código QR",
                PaymentMethod.PIX => "PIX",
                PaymentMethod.CREDIT_CARD => "Tarjeta de Crédito",
                PaymentMethod.DEBIT_CARD => "Tarjeta de Débito",
                PaymentMethod.BANK_TRANSFER => "Transferencia Bancaria",
                PaymentMethod.CHECK => "Cheque",
                _ => "Unknown"
            };
        }
    }
}
