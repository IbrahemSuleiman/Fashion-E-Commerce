using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Fashion.Models
{
    public class Company
    {
        [Key]
        public int Id { get; set; }
        [DisplayName("Name")]
        public string Name { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
        [DisplayName("Location")]
        public string Location { get; set; }
        [DisplayName("Fax")]
        public string Fax { get; set; }
        [DisplayName("Phone")]
        public string Phone { get; set; }
        [DisplayName("Logo")]
        public string Logo { get; set; }

        [DisplayName("About")]
        public string About { get; set; }
        [DisplayName("Registration date")]
        public DateTime RegistrationDate { get; set; }
        public string CompanyID { get; set; }

        public virtual ICollection<Post> Posts { get; set; }
    }
}