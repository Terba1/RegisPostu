using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CapaEntidades
{
    public class WebSite
    {
        [Key]
        public int id_website { get; set; }
        public string name_website { get; set; }

    }
}
