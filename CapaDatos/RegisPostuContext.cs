using System;
using System.Collections.Generic;
using System.Text;
using CapaEntidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.IdentityModel.Protocols;
using System.Configuration;



namespace CapaDatos
{
    public class RegisPostuContext : DbContext
    {
        public DbSet<company> company{ get; set; }
        public DbSet<WebSite> WEB_SITE { get; set; }
        public DbSet<postulacion> POSTULACION { get; set; }
        public DbSet<EstadoPostu> ESTADO_POSTU { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["CadenaDeConexionRegisPostu"].ConnectionString);
        }

    }
}
