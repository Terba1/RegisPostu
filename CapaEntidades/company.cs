using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidades
{
    public class company
    {
        [Key]
        public int id_company { get; set; }
        public string name_company { get; set; }

    }
}
