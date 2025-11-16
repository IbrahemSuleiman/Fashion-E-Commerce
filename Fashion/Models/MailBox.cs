using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Fashion.Models
{
    public class MailBox
    {
        [Key]
        public int Id { get; set; }
        [DisplayName("Message")]
        public string Message { get; set; }
        [DisplayName("Subject")]
        public string Subject { get; set; }
        [DisplayName("Send To")]
        public string SendTo { get; set; }
        [DisplayName("Carbon Copy")]
        public string CarbonCopy { get; set; }
        [DisplayName("Time Stamp")]
        public string TimeStamp { get; set; }
        public string Sender { get; set; }
        public string SenderID { get; set; }
        public string DestinationID { get; set; }
    }
}