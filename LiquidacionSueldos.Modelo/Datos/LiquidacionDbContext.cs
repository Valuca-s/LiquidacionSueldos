using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using LiquidacionSueldos.Modelo.Entidades;

namespace LiquidacionSueldos.Modelo.Datos
{
    public class LiquidacionDbContext : DbContext
    {
        // Tablas de la base.
        public DbSet<Area> Areas { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Concepto> Conceptos { get; set; }
        public DbSet<EmpleadoConcepto> EmpleadosConceptos { get; set; }
        public DbSet<Feriado> Feriados { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }
        public DbSet<Liquidacion> Liquidaciones { get; set; }
        public DbSet<LiquidacionDetalle> LiquidacionesDetalles { get; set; }

        // Conexión a SQL Server. "." = esta PC, así anda igual en las 3 PCs del grupo.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=.\SQLEXPRESS;Database=LiquidacionSueldos;" +
                "Trusted_Connection=True;TrustServerCertificate=True;");
        }

        // Todos los decimal se guardan como decimal(18,2).
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        }

        // Reglas de la base: largos, fechas sin hora, índices únicos y borrado.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Nombre de área único entre las activas.
            modelBuilder.Entity<Area>(e =>
            {
                e.Property(a => a.Nombre).HasMaxLength(100).IsRequired();
                e.HasIndex(a => a.Nombre).IsUnique().HasFilter("[Activa] = 1");
            });

            // Nombre de rol único dentro de cada área (entre los activos).
            modelBuilder.Entity<Rol>(e =>
            {
                e.Property(r => r.Nombre).HasMaxLength(100).IsRequired();
                e.HasIndex(r => new { r.AreaId, r.Nombre }).IsUnique().HasFilter("[Activo] = 1");
            });

            // Legajo y DNI únicos.
            modelBuilder.Entity<Empleado>(e =>
            {
                e.HasIndex(x => x.Legajo).IsUnique();
                e.Property(x => x.Dni).HasMaxLength(15).IsRequired();
                e.HasIndex(x => x.Dni).IsUnique();
                e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
                e.Property(x => x.Apellido).HasMaxLength(100).IsRequired();
                e.Property(x => x.FechaIngreso).HasColumnType("date");
            });

            modelBuilder.Entity<Concepto>(e =>
            {
                e.Property(c => c.Nombre).HasMaxLength(100).IsRequired();
                e.Property(c => c.Descripcion).HasMaxLength(250);
            });

            // Un concepto no se asigna dos veces al mismo empleado.
            modelBuilder.Entity<EmpleadoConcepto>()
                .HasIndex(ec => new { ec.EmpleadoId, ec.ConceptoId }).IsUnique();

            // Un feriado por fecha.
            modelBuilder.Entity<Feriado>(e =>
            {
                e.Property(f => f.Fecha).HasColumnType("date");
                e.HasIndex(f => f.Fecha).IsUnique();
            });

            // Un registro de asistencia por empleado por día.
            modelBuilder.Entity<Asistencia>(e =>
            {
                e.Property(a => a.Fecha).HasColumnType("date");
                e.HasIndex(a => new { a.EmpleadoId, a.Fecha }).IsUnique();
            });

            // Una sola liquidación por empleado y período (lo pide el enunciado).
            modelBuilder.Entity<Liquidacion>()
                .HasIndex(l => new { l.EmpleadoId, l.Anio, l.Mes }).IsUnique();

            // Clave indicada a mano porque EF no reconoce "DetalleLiquidacionId" solo.
            modelBuilder.Entity<LiquidacionDetalle>(e =>
            {
                e.HasKey(d => d.DetalleLiquidacionId);
                e.Property(d => d.Concepto).HasMaxLength(150);
                e.Property(d => d.Tipo).HasConversion<string>().HasMaxLength(30);
            });

            // Ninguna relación borra en cascada (usamos baja lógica).
            // También evita el error "multiple cascade paths" de SQL Server.
            foreach (var relacion in modelBuilder.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
            {
                relacion.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
