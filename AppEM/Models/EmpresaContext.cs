using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AppEM.Models;

public partial class EmpresaContext : DbContext
{
    public EmpresaContext()
    {
    }

    public EmpresaContext(DbContextOptions<EmpresaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Actividade> Actividades { get; set; }

    public virtual DbSet<Administrador> Administradors { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<Evaluacion> Evaluacions { get; set; }

    public virtual DbSet<Gerente> Gerentes { get; set; }

    public virtual DbSet<Horario> Horarios { get; set; }

    public virtual DbSet<HorarioDescanso> HorarioDescansos { get; set; }

    public virtual DbSet<Puesto> Puestos { get; set; }

    public virtual DbSet<Reporte> Reportes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Actividade>(entity =>
        {
            entity.HasKey(e => e.IdActivity).HasName("PK__Activida__F38A17308DF1FB8C");

            entity.Property(e => e.IdActivity).HasColumnName("Id_activity");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Evidencia)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.FechaAsignada).HasColumnName("Fecha_asignada");
            entity.Property(e => e.FechaLimite).HasColumnName("Fecha_limite");
            entity.Property(e => e.IdEmpleado).HasColumnName("Id_empleado");
            entity.Property(e => e.IdGerente).HasColumnName("Id_gerente");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Actividades)
                .HasForeignKey(d => d.IdEmpleado)
                .HasConstraintName("fk_empleados");

            entity.HasOne(d => d.IdGerenteNavigation).WithMany(p => p.Actividades)
                .HasForeignKey(d => d.IdGerente)
                .HasConstraintName("fk_gerentes");
        });

        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdmin).HasName("PK__Administ__89472E950253348F");

            entity.ToTable("Administrador");

            entity.Property(e => e.IdAdmin).HasColumnName("id_admin");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado).HasName("PK__Empleado__01AC282987EB7EE9");

            entity.ToTable("Empleado");

            entity.Property(e => e.IdEmpleado).HasColumnName("Id_empleado");
            entity.Property(e => e.ApMaterno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Ap_materno");
            entity.Property(e => e.ApPaterno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Ap_paterno");
            entity.Property(e => e.Calle)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Ciudad)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Cp)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("CP");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Estatus).HasDefaultValue(true);
            entity.Property(e => e.IdGerente).HasColumnName("idGerente");
            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.IdGerenteNavigation).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.IdGerente)
                .HasConstraintName("fk_gerente");

            entity.HasOne(d => d.IdPuestoNavigation).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.IdPuesto)
                .HasConstraintName("fk_puesto");
        });

        modelBuilder.Entity<Evaluacion>(entity =>
        {
            entity.HasKey(e => e.Clave).HasName("PK__Evaluaci__E8181E10C48653F5");

            entity.ToTable("Evaluacion");

            entity.Property(e => e.Calificacion).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Comentarios)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FechaEvaluacion).HasColumnName("Fecha_evaluacion");

            entity.HasOne(d => d.ActividadNavigation).WithMany(p => p.Evaluacions)
                .HasForeignKey(d => d.Actividad)
                .HasConstraintName("fk_Actividades");
        });

        modelBuilder.Entity<Gerente>(entity =>
        {
            entity.HasKey(e => e.IdGerente).HasName("PK__Gerente__9C75E72138991922");

            entity.ToTable("Gerente");

            entity.Property(e => e.IdGerente).HasColumnName("Id_gerente");
            entity.Property(e => e.ApMaterno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Ap_materno");
            entity.Property(e => e.ApPaterno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Ap_paterno");
            entity.Property(e => e.Departamento)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.FechaContratacion).HasColumnName("Fecha_contratacion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Horario>(entity =>
        {
            entity.HasKey(e => e.IdHorario).HasName("PK__Horario__BBE02583B9FBF538");

            entity.ToTable("Horario");

            entity.Property(e => e.IdHorario).HasColumnName("Id_horario");
            entity.Property(e => e.HoraEntrada).HasColumnName("Hora_entrada");
            entity.Property(e => e.HoraSalida).HasColumnName("Hora_salida");
            entity.Property(e => e.IdEmpleado).HasColumnName("Id_Empleado");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Horarios)
                .HasForeignKey(d => d.IdEmpleado)
                .HasConstraintName("fk_Empleado");
        });

        modelBuilder.Entity<HorarioDescanso>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HorarioD__3214EC07F145F66A");

            entity.ToTable("HorarioDescanso");

            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.IdEmpleado).HasColumnName("idEmpleado");
            entity.Property(e => e.TiempoDescanso)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("tiempoDescanso");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.HorarioDescansos)
                .HasForeignKey(d => d.IdEmpleado)
                .HasConstraintName("fk_employ");
        });

        modelBuilder.Entity<Puesto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Puesto__3214EC077D0A1D3C");

            entity.ToTable("Puesto");

            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Salario).HasColumnType("money");
        });

        modelBuilder.Entity<Reporte>(entity =>
        {
            entity.HasKey(e => e.Folio).HasName("PK__Reporte__BAB84EF6460828A9");

            entity.ToTable("Reporte");

            entity.Property(e => e.FechaGeneracion).HasColumnName("Fecha_generacion");

            entity.HasOne(d => d.EvaluacionNavigation).WithMany(p => p.Reportes)
                .HasForeignKey(d => d.Evaluacion)
                .HasConstraintName("fk_Evaluacion");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Users__EF59F7626D5AF79A");

            entity.Property(e => e.IdUsuario).HasColumnName("Id_usuario");
            entity.Property(e => e.Contrasena).HasMaxLength(255);
            entity.Property(e => e.IdEmpleado).HasColumnName("idEmpleado");
            entity.Property(e => e.IdGerente).HasColumnName("idGerente");
            entity.Property(e => e.Rol).HasMaxLength(20);
            entity.Property(e => e.Usuario).HasMaxLength(40);

            entity.HasOne(d => d.IdAdminNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdAdmin)
                .HasConstraintName("fk_admin");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdEmpleado)
                .HasConstraintName("fk_user");

            entity.HasOne(d => d.IdGerenteNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdGerente)
                .HasConstraintName("fk_manager");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
