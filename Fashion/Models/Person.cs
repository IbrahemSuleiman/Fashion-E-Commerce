using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Fashion.Models
{
    public class Person
    {
        [Key]
        public int id { get; set; }
        [DisplayName("First name")]
        public string firstName { get; set; }
        [DisplayName("Last name")]
        public string lastName { get; set; }
        [DisplayName("Gender")]
        public string gender { get; set; }
        [DisplayName("Date of birth")]
        public DateTime DOB { get; set; }
        [DisplayName("Address")]
        public string address{ get; set; }
        [DisplayName("Phone")]
        public string phoneNumber { get; set; }
        [DisplayName("National Id")]
        public string NationalId { get; set; }
        [DisplayName("Image path")]
        public string imagePath { get; set; }

    }
}