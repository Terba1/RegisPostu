using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaDatos
{
    public class EstadoPostuDatos
    {
        public List<EstadoPostu> ListarEstados()
        {
            using (var context = new RegisPostuContext())
            {
                return context.ESTADO_POSTU.ToList();
            }
        }
    }
}
