using Entities; 
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Datos.Contexto;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AfipLog> AfipLogs { get; set; }

    public virtual DbSet<Caja> Cajas { get; set; }

    public virtual DbSet<CajaSesion> CajaSesions { get; set; }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<CondicionFiscal> CondicionFiscals { get; set; }

    public virtual DbSet<Configuracion> Configuracions { get; set; }

    public virtual DbSet<CuentaCorriente> CuentaCorrientes { get; set; }

    public virtual DbSet<DetalleVenta> DetalleVentas { get; set; }

    public virtual DbSet<Empresa> Empresas { get; set; }

    public virtual DbSet<ListaPrecio> ListaPrecios { get; set; }

    public virtual DbSet<MetodoPago> MetodoPagos { get; set; }

    public virtual DbSet<MovimientoCaja> MovimientoCajas { get; set; }

    public virtual DbSet<MovimientoStock> MovimientoStocks { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<ProductoPrecio> ProductoPrecios { get; set; }

    public virtual DbSet<Proveedor> Proveedors { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<TipoComprobante> TipoComprobantes { get; set; }

    public virtual DbSet<UnidadMedida> UnidadMedidas { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Venta> Ventas { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AfipLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AfipLog__3214EC077E7B2502");

            entity.ToTable("AfipLog");

            entity.Property(e => e.EsError).HasDefaultValue(false);
            entity.Property(e => e.Fecha).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.RequestXml).IsUnicode(false);
            entity.Property(e => e.ResponseXml).IsUnicode(false);
            entity.Property(e => e.TipoOperacion)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.AfipLogs)
                .HasForeignKey(d => d.IdVenta)
                .HasConstraintName("FK_AfipLog_Venta");
        });

        modelBuilder.Entity<Caja>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Caja__3214EC073EDED1D6");

            entity.ToTable("Caja");

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CajaSesion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CajaSesi__3214EC079B3C1F55");

            entity.ToTable("CajaSesion");

            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("ABIERTA");
            entity.Property(e => e.FechaApertura).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.MontoFinal).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.MontoInicial).HasColumnType("decimal(15, 2)");

            entity.HasOne(d => d.IdCajaNavigation).WithMany(p => p.CajaSesions)
                .HasForeignKey(d => d.IdCaja)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sesion_Caja");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.CajaSesions)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sesion_Usuario");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC079C1860FB");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cliente__3214EC07C979AAE7");

            entity.ToTable("Cliente");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LimiteCredito)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.Localidad)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NumeroDocumento)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Provincia)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.IdCondicionFiscalNavigation).WithMany(p => p.Clientes)
                .HasForeignKey(d => d.IdCondicionFiscal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cliente_CondicionFiscal");
        });

        modelBuilder.Entity<CondicionFiscal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Condicio__3214EC0785144990");

            entity.ToTable("CondicionFiscal");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LetraFiscal)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Configuracion>(entity =>
        {
            entity.HasKey(e => e.Clave).HasName("PK__Configur__E8181E10A9889AB1");

            entity.ToTable("Configuracion");

            entity.Property(e => e.Clave)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Valor).IsUnicode(false);
        });

        modelBuilder.Entity<CuentaCorriente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CuentaCo__3214EC07FFA695E2");

            entity.ToTable("CuentaCorriente");

            entity.Property(e => e.Debe)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Fecha).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Haber)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.Saldo).HasColumnType("decimal(15, 2)");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.CuentaCorrientes)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CtaCte_Cliente");

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.CuentaCorrientes)
                .HasForeignKey(d => d.IdVenta)
                .HasConstraintName("FK_CtaCte_Venta");
        });

        modelBuilder.Entity<DetalleVenta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DetalleV__3214EC0798E8CC6B");

            entity.Property(e => e.AlicuotaIva)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("AlicuotaIVA");
            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CodigoProducto)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DescripcionProducto)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(15, 2)");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.DetalleVentas)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleVenta_Producto");

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.DetalleVentas)
                .HasForeignKey(d => d.IdVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleVenta_Venta");
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
           // entity.HasKey(e => e.Id).HasName("PK__Empresa__3214EC07B3DB749E");

            entity.ToTable("Empresa");

            entity.Property(e => e.Id).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Cuit)
                .HasMaxLength(11)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Iibb)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("IIBB");
            entity.Property(e => e.Localidad)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NombreFantasia)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Provincia)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ListaPrecio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ListaPre__3214EC07E63CCFE1");

            entity.ToTable("ListaPrecio");

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PorcentajeRentabilidad)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<MetodoPago>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MetodoPa__3214EC074F0BE2CC");

            entity.ToTable("MetodoPago");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.EsCuentaCorriente).HasDefaultValue(false);
            entity.Property(e => e.EsEfectivo).HasDefaultValue(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Recargo)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<MovimientoCaja>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Movimien__3214EC070A96966A");

            entity.ToTable("MovimientoCaja");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Fecha).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Monto).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.TipoMovimiento)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.IdCajaSesionNavigation).WithMany(p => p.MovimientoCajas)
                .HasForeignKey(d => d.IdCajaSesion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovCaja_Sesion");
        });

        modelBuilder.Entity<MovimientoStock>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Movimien__3214EC0743427524");

            entity.ToTable("MovimientoStock");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Fecha).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Observacion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.TipoMovimiento)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.MovimientoStocks)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovStock_Producto");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.MovimientoStocks)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovStock_Usuario");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Producto__3214EC0721A67631");

            entity.ToTable("Producto");

            entity.HasIndex(e => e.CodigoBarra, "IX_Producto_CodigoBarra");

            entity.HasIndex(e => e.Nombre, "IX_Producto_Nombre");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.AlicuotaIva)
                .HasDefaultValue(21.00m)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("AlicuotaIVA");
            entity.Property(e => e.CodigoBarra)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CodigoInterno)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Descripcion).IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.PermiteStockNegativo).HasDefaultValue(false);
            entity.Property(e => e.PrecioCosto)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.StockActual)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.StockMinimo)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdCategoria)
                .HasConstraintName("FK_Producto_Categoria");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdProveedor)
                .HasConstraintName("FK_Producto_Proveedor");

            entity.HasOne(d => d.IdUnidadMedidaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdUnidadMedida)
                .HasConstraintName("FK_Producto_Unidad");
        });

        modelBuilder.Entity<ProductoPrecio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Producto__3214EC078F3919D5");

            entity.ToTable("ProductoPrecio");

            entity.HasIndex(e => new { e.IdProducto, e.IdListaPrecio }, "UQ_Producto_Lista").IsUnique();

            entity.Property(e => e.FechaActualizacion).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.PrecioVenta).HasColumnType("decimal(15, 2)");

            entity.HasOne(d => d.IdListaPrecioNavigation).WithMany(p => p.ProductoPrecios)
                .HasForeignKey(d => d.IdListaPrecio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProdPrecio_Lista");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.ProductoPrecios)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProdPrecio_Prod");
        });

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Proveedo__3214EC071152C1D7");

            entity.ToTable("Proveedor");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Cuit)
                .HasMaxLength(11)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones).IsUnicode(false);
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysdatetime())");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Rol__3214EC0722D382FF");

            entity.ToTable("Rol");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TipoComprobante>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TipoComp__3214EC077B5DDFEA");

            entity.ToTable("TipoComprobante");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Letra)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<UnidadMedida>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UnidadMe__3214EC07741109E9");

            entity.Property(e => e.Simbolo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Unidad)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuario__3214EC0700EDAF89");

            entity.ToTable("Usuario");

            entity.HasIndex(e => e.NombreUsuario, "UQ__Usuario__6B0F5AE08BD5ADC4").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Rol");
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Venta__3214EC0722133735");

            entity.HasIndex(e => new { e.PuntoVenta, e.IdTipoComprobante, e.NumeroComprobante }, "UQ_Factura_Unica").IsUnique();

            entity.Property(e => e.Cae)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CAE");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.DataQr)
                .IsUnicode(false)
                .HasColumnName("DataQR");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("COMPLETADA");
            entity.Property(e => e.Fecha).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.ImporteExento)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.ImporteIva)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("ImporteIVA");
            entity.Property(e => e.ImporteNeto)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.ImporteTributos)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
            entity.Property(e => e.Observaciones).IsUnicode(false);
            entity.Property(e => e.Total).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.VencimientoCae).HasColumnName("VencimientoCAE");

            entity.HasOne(d => d.IdCajaSesionNavigation).WithMany(p => p.Ventas)
                .HasForeignKey(d => d.IdCajaSesion)
                .HasConstraintName("FK_Venta_CajaSesion");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Ventas)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Venta_Cliente");

            entity.HasOne(d => d.IdMetodoPagoNavigation).WithMany(p => p.Ventas)
                .HasForeignKey(d => d.IdMetodoPago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Venta_MetodoPago");

            entity.HasOne(d => d.IdTipoComprobanteNavigation).WithMany(p => p.Ventas)
                .HasForeignKey(d => d.IdTipoComprobante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Venta_TipoComp");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Ventas)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Venta_Usuario");
        });

        modelBuilder.Seed(); // datos semillas

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
