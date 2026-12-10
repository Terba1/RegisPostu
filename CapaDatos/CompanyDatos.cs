using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaDatos
{
    public class CompanyDatos
    {
        public int InsertCompany(company nuevaEmpresa)
        {
            using (var context = new RegisPostuContext())
            {
                context.company.Add(nuevaEmpresa);
                context.SaveChanges();
            }

            return nuevaEmpresa.id_company;
        }

        public bool DeleteCompany(int id)
        {
            using (var context = new RegisPostuContext())
            {
                bool enUso = context.POSTULACION.Any(p => p.id_company == id);
                if (enUso)
                {
                    return false;
                }

                var CompanyDelete = context.company.Find(id);
                if (CompanyDelete == null)
                {
                    return false;
                } else { 
                context.company.Remove(CompanyDelete);
                context.SaveChanges();
                    return true;
                }

            }
        }
        
        public List<company> ListarCompany()
        {
            using (var context = new RegisPostuContext())
            {
                return context.company.ToList();
            }
        }

        public bool ExisteCompany(string nombreEmpresa)
        {
            using (RegisPostuContext context = new RegisPostuContext())
            {
                bool existe = context.company.Any(c => c.name_company == nombreEmpresa);
                return existe;
            }
        }
    }
}
