using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Gestionar_Almacen_Mejorado.ModelosPrueba;

public partial class AlmacenamientoContexto : DbContext
{
    public AlmacenamientoContexto()
    {
    }

    public AlmacenamientoContexto(DbContextOptions<AlmacenamientoContexto> options)
        : base(options)
    {
    }

    public virtual DbSet<DetMovimiento> DetMovimientos { get; set; }

    public virtual DbSet<DetalleMercancium> DetalleMercancia { get; set; }

    public virtual DbSet<HistorialFam> HistorialFams { get; set; }

    public virtual DbSet<HistorialMer> HistorialMers { get; set; }

    public virtual DbSet<HistorialMov> HistorialMovs { get; set; }

    public virtual DbSet<HistorialSubfam> HistorialSubfams { get; set; }

    public virtual DbSet<Mercancium> Mercancia { get; set; }

    public virtual DbSet<OrigenDestino> OrigenDestinos { get; set; }

    public virtual DbSet<TxFamilium> TxFamilia { get; set; }

    public virtual DbSet<TxSubfamilium> TxSubfamilia { get; set; }

    public virtual DbSet<TxTiposUnidade> TxTiposUnidades { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=inventario_obra;Integrated Security=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DetMovimiento>(entity =>
        {
            entity.ToTable("Det_Movimientos");

            entity.Property(e => e.SwControlBorrado).HasColumnName("Sw_ControlBorrado");

            entity.HasOne(d => d.IdDestinoNavigation).WithMany(p => p.DetMovimientoIdDestinoNavigations)
                .HasForeignKey(d => d.IdDestino)
                .HasConstraintName("FK_Det_Movimientos_OrigenDestino1");

            entity.HasOne(d => d.IdDetalleMovimientoNavigation).WithMany(p => p.DetMovimientos)
                .HasForeignKey(d => d.IdDetalleMovimiento)
                .HasConstraintName("FK_Det_Movimientos_DetalleMercancia");

            entity.HasOne(d => d.IdOrigenNavigation).WithMany(p => p.DetMovimientoIdOrigenNavigations)
                .HasForeignKey(d => d.IdOrigen)
                .HasConstraintName("FK_Det_Movimientos_OrigenDestino");
        });

        modelBuilder.Entity<DetalleMercancium>(entity =>
        {
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NumeroDeSerie)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SwControlBorrado).HasColumnName("Sw_ControlBorrado");

            entity.HasOne(d => d.IdDetalleMercanciaNavigation).WithMany(p => p.DetalleMercancia)
                .HasForeignKey(d => d.IdDetalleMercancia)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_DetalleMercancia_Mercancia");
        });

        modelBuilder.Entity<HistorialFam>(entity =>
        {
            entity.ToTable("Historial_Fam");

            entity.Property(e => e.Cambios).IsUnicode(false);
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("Fecha/Hora");

            entity.HasOne(d => d.IdFamiliaNavigation).WithMany(p => p.HistorialFams)
                .HasForeignKey(d => d.IdFamilia)
                .HasConstraintName("FK_Historial_Fam_Tx_Familia");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.HistorialFams)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_Historial_Fam_Usuario");
        });

        modelBuilder.Entity<HistorialMer>(entity =>
        {
            entity.ToTable("Historial_Mer");

            entity.Property(e => e.Cambios).IsUnicode(false);
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("Fecha/Hora");

            entity.HasOne(d => d.IdMercanciaNavigation).WithMany(p => p.HistorialMers)
                .HasForeignKey(d => d.IdMercancia)
                .HasConstraintName("FK_Historial_Mer_Mercancia");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.HistorialMers)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_Historial_Mer_Usuario");
        });

        modelBuilder.Entity<HistorialMov>(entity =>
        {
            entity.ToTable("Historial_Mov");

            entity.Property(e => e.Cambios).IsUnicode(false);
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("Fecha/Hora");

            entity.HasOne(d => d.IdMovimientoNavigation).WithMany(p => p.HistorialMovs)
                .HasForeignKey(d => d.IdMovimiento)
                .HasConstraintName("FK_Historial_Mov_Det_Movimientos");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.HistorialMovs)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_Historial_Mov_Usuario");
        });

        modelBuilder.Entity<HistorialSubfam>(entity =>
        {
            entity.ToTable("Historial_Subfam");

            entity.Property(e => e.Cambios).IsUnicode(false);
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("Fecha/Hora");

            entity.HasOne(d => d.IdSubfamiliaNavigation).WithMany(p => p.HistorialSubfams)
                .HasForeignKey(d => d.IdSubfamilia)
                .HasConstraintName("FK_Historial_Subfam_Tx_Subfamilia");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.HistorialSubfams)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_Historial_Subfam_Usuario");
        });

        modelBuilder.Entity<Mercancium>(entity =>
        {
            entity.Property(e => e.IdUnidad).HasColumnName("idUnidad");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SwControlBorrado).HasColumnName("Sw_ControlBorrado");
            entity.Property(e => e.SwControlExistencias).HasColumnName("Sw_ControlExistencias");

            entity.HasOne(d => d.IdTipoMercanciaNavigation).WithMany(p => p.Mercancia)
                .HasForeignKey(d => d.IdTipoMercancia)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Mercancia_Tx_Subfamilia");

            entity.HasOne(d => d.IdUnidadNavigation).WithMany(p => p.Mercancia)
                .HasForeignKey(d => d.IdUnidad)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Mercancia_Tx_TiposUnidades");
        });

        modelBuilder.Entity<OrigenDestino>(entity =>
        {
            entity.ToTable("OrigenDestino");

            entity.Property(e => e.NombreOrigenDestino)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TxFamilium>(entity =>
        {
            entity.ToTable("Tx_Familia");

            entity.Property(e => e.NombreFamilia)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SwControlBorrado).HasColumnName("Sw_ControlBorrado");
        });

        modelBuilder.Entity<TxSubfamilium>(entity =>
        {
            entity.ToTable("Tx_Subfamilia");

            entity.Property(e => e.NombreSubfamilia)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.SwControlBorrado).HasColumnName("Sw_ControlBorrado");

            entity.HasOne(d => d.IdFamiliaNavigation).WithMany(p => p.TxSubfamilia)
                .HasForeignKey(d => d.IdFamilia)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Tx_Subfamilia_Tx_Familia1");
        });

        modelBuilder.Entity<TxTiposUnidade>(entity =>
        {
            entity.ToTable("Tx_TiposUnidades");

            entity.Property(e => e.NombreUnidad)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario");

            entity.Property(e => e.Apellido)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Contraseña)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SwAdministrador).HasColumnName("Sw_Administrador");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
