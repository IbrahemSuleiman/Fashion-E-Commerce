using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Fashion.Models
{
    public class Post
    {
        [Key]
        public int id { get; set; }
        public string Title { get; set; }
        public string Owner { get; set; }
        public string imagePath { get; set; }
        public DateTime date { get; set; }
        public string Notes { get; set; }
        public int Price { get; set; }
        public string Category { get; set; }
        public string Label { get; set; }
        public string IDPost { get; set; }

        public virtual Tailor Tailor { get; set; }
        public virtual Company Company { get; set; }
        public virtual Salesman Salesman { get; set; }
        public virtual Fashionest Fashionest { get; set; }
        public virtual Cart Cart { get; set; }

    }
}