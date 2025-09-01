using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectBanHang.Models.Enum
{
    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }

    public enum PaymentMethod
    {
        Cash,
        CreditCard,
        BankTransfer,
        OnlinePayment
    }

    public enum PaymentStatus
    {
        Pending,
        Completed,
        Failed
    }
}