using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaNegocio
{
    public class CompanyNegocio
    {
        public int RegistrarCompany(string nuevaEmpresa)
        {
            company company = new company();
            company.name_company = nuevaEmpresa;
            CompanyDatos companyDatos = new CompanyDatos();
            return companyDatos.InsertCompany(company);
            
        }

        public bool EliminarCompany(int id)
        {
            CompanyDatos company = new CompanyDatos();
            bool empresaAeliminar = company.DeleteCompany(id);
            return empresaAeliminar;
        }

        public List<company> MostrarCompanys()
        {
            CompanyDatos company = new CompanyDatos();
            return company.ListarCompany();
        }

        public bool VerificaCompany(string nombreEmpresa)
        {
            CompanyDatos company = new CompanyDatos();
            return company.ExisteCompany(nombreEmpresa);
        }
    }
}
