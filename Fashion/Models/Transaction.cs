using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Fashion.Models
{
    public class Transaction
    {
        public int id { get; set; }
        public int cash { get; set; }
        public DateTime transactionDate { get; set; }
        public PaymentCard sourceCard { get; set; }
        public PaymentCard targetCard { get; set; }
        public string IDTransaction { get; set; }
        public virtual PaymentCard PaymentCard { get; set; }
    }
}