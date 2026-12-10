using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaDatos
{
    public class SitioWebDatos
    {
        public int AgregarSitio(WebSite sitioWeb)
        {
            using (var context = new RegisPostuContext())
            {
                context.WEB_SITE.Add(sitioWeb);
                context.SaveChanges();
            }
            return sitioWeb.id_website;
        }

        public bool ExisteWeb(string existeWeb)
        {
            using (var context = new RegisPostuContext())
            {
                return context.WEB_SITE.Any(x => x.name_website == existeWeb);

            }
        }

        public List<WebSite> ListarSitios()
        {
            using (var context = new RegisPostuContext())
            {
                return context.WEB_SITE.ToList();
            }

        }

        public bool BorrarSitioWeb(int id_web)
        {
            using (var context = new RegisPostuContext())
            {
                bool enUso = context.POSTULACION.Any(p => p.id_website == id_web);
                if (enUso)
                {
                    return false;
                }

                var deleteWeb = context.WEB_SITE.Find(id_web);
                if (deleteWeb == null)
                {
                    return false;
                }
                else
                {
                    context.WEB_SITE.Remove(deleteWeb);
                    context.SaveChanges();
                    return true;
                    
                }
            }

        }
    }
}
