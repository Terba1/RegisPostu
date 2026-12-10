using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CapaEntidades
{
    public class EstadoPostu
    {
        [Key]
        public int id_postu { get; set; }
        public string estado { get; set; }
    }
}
