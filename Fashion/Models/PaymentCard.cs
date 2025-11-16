using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Fashion.Models
{
    public class PaymentCard
    {
        [Key]
        public int id { get; set; }
        [DisplayName("Balance")]
        public float Balance { get; set; }
        [DisplayName("Card Number")]
        public string CardNumber { get; set; }
        public string IDPaymentCard { get; set; }
        public virtual ICollection<Transaction> Transactions { get; set; }
 
    }
}