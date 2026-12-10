using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaNegocio
{
    public class SitioWebNegocio
    {
        public int InsertSitioWeb(string nuevoSitioWeb)
        {
            WebSite sitioweb = new WebSite();
            sitioweb.name_website = nuevoSitioWeb;
            SitioWebDatos sitioWebDatos = new SitioWebDatos();
            return sitioWebDatos.AgregarSitio(sitioweb);
        }

        public bool ConfirmaWEB(string existeWEB)
        {
            SitioWebDatos website = new SitioWebDatos();
            return website.ExisteWeb(existeWEB);
        }

        public List<WebSite> MostrarSitioWeb()
        {
            SitioWebDatos website = new SitioWebDatos();
            return website.ListarSitios();
        }

        public bool RemoveWebSite(int id_web)
        {
            SitioWebDatos website = new SitioWebDatos();
            return website.BorrarSitioWeb(id_web);
        }
    }
}
