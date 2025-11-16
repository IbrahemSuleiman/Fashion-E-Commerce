using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Fashion.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fashion.Models
{
    public class Visitor : Person
    {               
        [DisplayName("Email")]
        public string Email { get; set; }
        [DisplayName("User role")]
        public string userRole { get; set; }
        [DisplayName("Registration date")]
        public DateTime RegistrationDate { get; set; }
        [Required]
        public string IDUser { get; set; }
    }
}