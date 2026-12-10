using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaNegocio
{
    public class PostuNegocio
    {
        public int RegistraPostu(string cargo, DateTime date_postu, int status_postu, int idweb, int idcompany)
        {
            postulacion postuEntidad = new postulacion();
            postuEntidad.cargo_postu = cargo;
            postuEntidad.date_postu = date_postu;
            postuEntidad.id_estado_postu = status_postu;
            postuEntidad.id_website = idweb;
            postuEntidad.id_company = idcompany;

            PostuDatos postuDatos = new PostuDatos();
            return postuDatos.InsertPostu(postuEntidad);
        }

        public List<postulacion> PostuListar()
        {
            PostuDatos postu = new PostuDatos();
            return postu.ListarPostulacion();
        }

        public bool ActualizarPostu(int idPostu, string cargoPostu, int empresa, int sitioweb, DateTime fecha, int Estado)
        {
            postulacion postulacion1 = new postulacion();
            postulacion1.id_postu = idPostu;
            postulacion1.cargo_postu = cargoPostu;
            postulacion1.id_company = empresa;
            postulacion1.id_website = sitioweb;
            postulacion1.date_postu = fecha;
            postulacion1.id_estado_postu = Estado;

            PostuDatos postuDatos = new PostuDatos();
            return postuDatos.ActPostu(postulacion1);

        }

        public bool EliminarPostuNegocio(int id)
        {
            PostuDatos postu = new PostuDatos();
            return postu.ElimianrPostuDatos(id);
        }

        
    }
}
