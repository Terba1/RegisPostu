using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace CapaEntidades
{
    public class postulacion
    {
        [Key]
        public int id_postu { get; set; }
        public string cargo_postu { get; set; }
        public DateTime date_postu { get; set; }
        public int id_estado_postu { get; set; }
        public int id_website { get; set; }
        public int id_company { get; set; }

        [ForeignKey("id_company")]
        public company Empresa { get; set; }
        [ForeignKey("id_website")]
        public WebSite SitioWeb { get; set; }
        [ForeignKey("id_estado_postu")]
        public EstadoPostu estado_postulacion { get; set; }
    }
}


