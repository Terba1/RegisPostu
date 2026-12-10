using CapaEntidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaDatos
{
    public class PostuDatos
    {
        public int InsertPostu(postulacion postu)
        {
            using (var context = new RegisPostuContext())
            {
                context.POSTULACION.Add(postu);
                context.SaveChanges();
                
            }
            return postu.id_postu;
        }

        public List<postulacion> ListarPostulacion()
        {
            using (var context = new RegisPostuContext())
            {
                var lista = context.POSTULACION.Include(x => x.Empresa)
                                    .Include(x => x.SitioWeb)
                                    .Include(x => x.estado_postulacion)
                                    .ToList();
                return lista;
            }
        }

        public bool ActPostu(postulacion postulacion1)
        {
            using (var context = new RegisPostuContext())
            {
                var postuOLD = context.POSTULACION.Find(postulacion1.id_postu);

                if (postuOLD != null)
                {
                    postuOLD.cargo_postu = postulacion1.cargo_postu;
                    postuOLD.id_company = postulacion1.id_company;
                    postuOLD.id_website = postulacion1.id_website;
                    postuOLD.date_postu = postulacion1.date_postu;
                    postuOLD.id_estado_postu = postulacion1.id_estado_postu;
                    context.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public bool  ElimianrPostuDatos(int id)
        {
            using (var context = new RegisPostuContext())
            {
                var idDelete = context.POSTULACION.Find(id);
                if (idDelete != null)
                {
                    context.POSTULACION.Remove(idDelete);
                    context.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        
    }
}
