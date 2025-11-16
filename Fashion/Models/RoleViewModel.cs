using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Fashion.Models
{
    public class RolesViewModel
    {
        public int? Id { get; set; }
        [DisplayName("Role name")]
        public string Name { get; set; }
    }
}