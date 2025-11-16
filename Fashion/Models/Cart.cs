using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Fashion.Models
{
    public class Cart
    {
        [Key]
        public int id { get; set; }
        public string IDCart { get; set; }
        public virtual ICollection<Post> CartPosts { get; set; }
    }
}