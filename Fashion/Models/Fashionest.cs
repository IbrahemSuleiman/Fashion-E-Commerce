using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Fashion.Models
{
    public class Fashionest : Person
    {
        [DisplayName("Work Location")]
        public string WorkLocation { get; set; }
        [DisplayName("Blog")]
        public string Blog { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
        [DisplayName("User role")]
        public string userRole { get; set; }
        [DisplayName("Registration date")]
        public DateTime RegistrationDate { get; set; }
        [Required]
        public string IDFashionest { get; set; }

        public virtual ICollection<Post> Posts { get; set; }
    }
}