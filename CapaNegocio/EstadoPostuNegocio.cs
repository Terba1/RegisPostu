using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaNegocio
{
    public class EstadoPostuNegocio
    {
        public List<EstadoPostu> mostrarEstados()
        {
            EstadoPostuDatos estado = new EstadoPostuDatos();
            return estado.ListarEstados();
        }
    }
}
