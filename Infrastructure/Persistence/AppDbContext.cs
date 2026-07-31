using System;
using System.Collections.Generic;
using Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Almacene> Almacenes { get; set; }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Compra> Compras { get; set; }

    public virtual DbSet<CompraDetalle> CompraDetalles { get; set; }

    public virtual DbSet<Comprobante> Comprobantes { get; set; }

    public virtual DbSet<Correlativo> Correlativos { get; set; }

    public virtual DbSet<Empresa> Empresas { get; set; }

    public virtual DbSet<HistorialCambio> HistorialCambios { get; set; }

    public virtual DbSet<Inventario> Inventarios { get; set; }

    public virtual DbSet<InventarioConteo> InventarioConteos { get; set; }

    public virtual DbSet<InventarioDetalle> InventarioDetalles { get; set; }

    public virtual DbSet<LogsSistema> LogsSistemas { get; set; }

    public virtual DbSet<Marca> Marcas { get; set; }

    public virtual DbSet<MovimientosInventario> MovimientosInventarios { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Permiso> Permisos { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Proveedore> Proveedores { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SesionesUsuario> SesionesUsuarios { get; set; }

    public virtual DbSet<StockAlmacen> StockAlmacens { get; set; }

    public virtual DbSet<Tienda> Tiendas { get; set; }

    public virtual DbSet<Traslado> Traslados { get; set; }

    public virtual DbSet<TrasladoDetalle> TrasladoDetalles { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Venta> Ventas { get; set; }

    public virtual DbSet<VentaDetalle> VentaDetalles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Almacene>(entity =>
        {
            entity.HasKey(e => e.IdAlmacen).HasName("almacenes_pkey");

            entity.ToTable("almacenes", "administracion");

            entity.HasIndex(e => e.IdTienda, "idx_almacenes_tienda");

            entity.HasIndex(e => e.Abreviatura, "uq_almacenes_abreviatura").IsUnique();

            entity.HasIndex(e => e.Codigo, "uq_almacenes_codigo")
                .IsUnique()
                .HasFilter("(codigo IS NOT NULL)");

            entity.Property(e => e.IdAlmacen)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_almacen");
            entity.Property(e => e.Abreviatura)
                .HasMaxLength(5)
                .HasColumnName("abreviatura");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .HasColumnName("codigo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(250)
                .HasColumnName("descripcion");
            entity.Property(e => e.Direccion).HasColumnName("direccion");
            entity.Property(e => e.EsPrincipal)
                .HasDefaultValue(false)
                .HasColumnName("es_principal");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.FechaActualizacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_actualizacion");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.IdTienda).HasColumnName("id_tienda");
            entity.Property(e => e.IdUsuarioCreacion).HasColumnName("id_usuario_creacion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.PermiteVenta)
                .HasDefaultValue(true)
                .HasColumnName("permite_venta");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .HasColumnName("tipo");

            entity.HasOne(d => d.IdTiendaNavigation).WithMany(p => p.Almacenes)
                .HasForeignKey(d => d.IdTienda)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_almacen_tienda");

            entity.HasOne(d => d.IdUsuarioCreacionNavigation).WithMany(p => p.Almacenes)
                .HasForeignKey(d => d.IdUsuarioCreacion)
                .HasConstraintName("fk_almacen_usuario_creacion");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("categorias_pkey");

            entity.ToTable("categorias", "inventario");

            entity.Property(e => e.IdCategoria)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_categoria");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("clientes_pkey");

            entity.ToTable("clientes", "ventas");

            entity.Property(e => e.IdCliente)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_cliente");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.Nombres)
                .HasMaxLength(150)
                .HasColumnName("nombres");
            entity.Property(e => e.NumeroDocumento)
                .HasMaxLength(20)
                .HasColumnName("numero_documento");
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .HasColumnName("telefono");
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(20)
                .HasColumnName("tipo_documento");
        });

        modelBuilder.Entity<Compra>(entity =>
        {
            entity.HasKey(e => e.IdCompra).HasName("compras_pkey");

            entity.ToTable("compras", "compras");

            entity.HasIndex(e => e.IdProveedor, "idx_compras_proveedor");

            entity.Property(e => e.IdCompra)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_compra");
            entity.Property(e => e.CostoEnvio)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("costo_envio");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .HasDefaultValueSql("'REGISTRADA'::character varying")
                .HasColumnName("estado");
            entity.Property(e => e.FechaCompra).HasColumnName("fecha_compra");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.IdProveedor).HasColumnName("id_proveedor");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Impuestos)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("impuestos");
            entity.Property(e => e.Total)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Compras)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_compra_proveedor");
        });

        modelBuilder.Entity<CompraDetalle>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("compra_detalle_pkey");

            entity.ToTable("compra_detalle", "compras");

            entity.HasIndex(e => e.IdCompra, "idx_compra_detalle_compra");

            entity.HasIndex(e => e.IdProducto, "idx_compra_detalle_producto");

            entity.Property(e => e.IdDetalle)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_detalle");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.CostoUnitario)
                .HasPrecision(10, 2)
                .HasColumnName("costo_unitario");
            entity.Property(e => e.IdCompra).HasColumnName("id_compra");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Subtotal)
                .HasPrecision(10, 2)
                .HasColumnName("subtotal");

            entity.HasOne(d => d.IdCompraNavigation).WithMany(p => p.CompraDetalles)
                .HasForeignKey(d => d.IdCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_detalle_compra");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.CompraDetalles)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_detalle_producto_compra");
        });

        modelBuilder.Entity<Comprobante>(entity =>
        {
            entity.HasKey(e => e.IdComprobante).HasName("comprobantes_pkey");

            entity.ToTable("comprobantes", "ventas");

            entity.Property(e => e.IdComprobante)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_comprobante");
            entity.Property(e => e.EstadoSunat)
                .HasMaxLength(50)
                .HasColumnName("estado_sunat");
            entity.Property(e => e.FechaEmision)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_emision");
            entity.Property(e => e.IdVenta).HasColumnName("id_venta");
            entity.Property(e => e.Numero)
                .HasMaxLength(20)
                .HasColumnName("numero");
            entity.Property(e => e.Serie)
                .HasMaxLength(10)
                .HasColumnName("serie");
            entity.Property(e => e.TipoComprobante)
                .HasMaxLength(20)
                .HasColumnName("tipo_comprobante");

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.Comprobantes)
                .HasForeignKey(d => d.IdVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_comprobante_venta");
        });

        modelBuilder.Entity<Correlativo>(entity =>
        {
            entity.HasKey(e => new { e.TipoDocumento, e.Abreviatura, e.Anio }).HasName("pk_correlativos");

            entity.ToTable("correlativos", "administracion");

            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(30)
                .HasColumnName("tipo_documento");
            entity.Property(e => e.Abreviatura)
                .HasMaxLength(5)
                .HasColumnName("abreviatura");
            entity.Property(e => e.Anio).HasColumnName("anio");
            entity.Property(e => e.FechaActualizacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_actualizacion");
            entity.Property(e => e.UltimoNumero)
                .HasDefaultValue(0L)
                .HasColumnName("ultimo_numero");
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.HasKey(e => e.IdEmpresa).HasName("empresa_pkey");

            entity.ToTable("empresa", "administracion");

            entity.HasIndex(e => e.Ruc, "empresa_ruc_key").IsUnique();

            entity.Property(e => e.IdEmpresa)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_empresa");
            entity.Property(e => e.Direccion).HasColumnName("direccion");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.NombreComercial)
                .HasMaxLength(150)
                .HasColumnName("nombre_comercial");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(150)
                .HasColumnName("razon_social");
            entity.Property(e => e.Ruc)
                .HasMaxLength(20)
                .HasColumnName("ruc");
            entity.Property(e => e.Telefono)
                .HasMaxLength(30)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<HistorialCambio>(entity =>
        {
            entity.HasKey(e => e.IdHistorial).HasName("historial_cambios_pkey");

            entity.ToTable("historial_cambios", "auditoria");

            entity.HasIndex(e => e.TablaAfectada, "idx_historial_tabla");

            entity.Property(e => e.IdHistorial)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_historial");
            entity.Property(e => e.Accion)
                .HasMaxLength(50)
                .HasColumnName("accion");
            entity.Property(e => e.DatosAnteriores)
                .HasColumnType("jsonb")
                .HasColumnName("datos_anteriores");
            entity.Property(e => e.DatosNuevos)
                .HasColumnType("jsonb")
                .HasColumnName("datos_nuevos");
            entity.Property(e => e.FechaCambio)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_cambio");
            entity.Property(e => e.IdRegistro).HasColumnName("id_registro");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.TablaAfectada)
                .HasMaxLength(100)
                .HasColumnName("tabla_afectada");
        });

        modelBuilder.Entity<Inventario>(entity =>
        {
            entity.HasKey(e => e.IdInventario).HasName("inventarios_pkey");

            entity.ToTable("inventarios", "inventario");

            entity.HasIndex(e => e.NumeroInventario, "inventarios_numero_inventario_key").IsUnique();

            entity.HasIndex(e => e.Estado, "ix_inventarios_estado");

            entity.HasIndex(e => e.IdAlmacen, "ix_inventarios_id_almacen");

            entity.Property(e => e.IdInventario).HasColumnName("id_inventario");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValueSql("'ABIERTO'::character varying")
                .HasColumnName("estado");
            entity.Property(e => e.FechaAprobacion)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_aprobacion");
            entity.Property(e => e.FechaCierre)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_cierre");
            entity.Property(e => e.FechaInicio)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_inicio");
            entity.Property(e => e.IdAlmacen).HasColumnName("id_almacen");
            entity.Property(e => e.NumeroInventario)
                .HasMaxLength(30)
                .HasColumnName("numero_inventario");
            entity.Property(e => e.Observacion)
                .HasMaxLength(500)
                .HasColumnName("observacion");
            entity.Property(e => e.TipoInventario)
                .HasMaxLength(20)
                .HasDefaultValueSql("'TOTAL'::character varying")
                .HasColumnName("tipo_inventario");
            entity.Property(e => e.UsuarioAprobacion)
                .HasMaxLength(50)
                .HasColumnName("usuario_aprobacion");
            entity.Property(e => e.UsuarioCierre)
                .HasMaxLength(50)
                .HasColumnName("usuario_cierre");
            entity.Property(e => e.UsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("usuario_creacion");

            entity.HasOne(d => d.IdAlmacenNavigation).WithMany(p => p.Inventarios)
                .HasForeignKey(d => d.IdAlmacen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_inventarios_almacen");
        });

        modelBuilder.Entity<InventarioConteo>(entity =>
        {
            entity.HasKey(e => e.IdConteo).HasName("inventario_conteos_pkey");

            entity.ToTable("inventario_conteos", "inventario");

            entity.HasIndex(e => e.IdInventarioDetalle, "ix_inventario_conteos_id_detalle");

            entity.HasIndex(e => new { e.IdInventarioDetalle, e.NumeroConteo }, "uq_inventario_conteos").IsUnique();

            entity.Property(e => e.IdConteo).HasColumnName("id_conteo");
            entity.Property(e => e.CantidadContada)
                .HasPrecision(18, 2)
                .HasColumnName("cantidad_contada");
            entity.Property(e => e.FechaConteo)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_conteo");
            entity.Property(e => e.IdInventarioDetalle).HasColumnName("id_inventario_detalle");
            entity.Property(e => e.NumeroConteo).HasColumnName("numero_conteo");
            entity.Property(e => e.Observacion)
                .HasMaxLength(300)
                .HasColumnName("observacion");
            entity.Property(e => e.UsuarioConteo)
                .HasMaxLength(50)
                .HasColumnName("usuario_conteo");

            entity.HasOne(d => d.IdInventarioDetalleNavigation).WithMany(p => p.InventarioConteos)
                .HasForeignKey(d => d.IdInventarioDetalle)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_inventario_conteos_detalle");
        });

        modelBuilder.Entity<InventarioDetalle>(entity =>
        {
            entity.HasKey(e => e.IdInventarioDetalle).HasName("inventario_detalle_pkey");

            entity.ToTable("inventario_detalle", "inventario");

            entity.HasIndex(e => e.IdInventario, "ix_inventario_detalle_id_inventario");

            entity.HasIndex(e => e.IdProducto, "ix_inventario_detalle_id_producto");

            entity.HasIndex(e => new { e.IdInventario, e.IdProducto }, "uq_inventario_detalle").IsUnique();

            entity.Property(e => e.IdInventarioDetalle).HasColumnName("id_inventario_detalle");
            entity.Property(e => e.CantidadFinal)
                .HasPrecision(18, 2)
                .HasColumnName("cantidad_final");
            entity.Property(e => e.Diferencia)
                .HasPrecision(18, 2)
                .HasColumnName("diferencia");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDIENTE'::character varying")
                .HasColumnName("estado");
            entity.Property(e => e.IdInventario).HasColumnName("id_inventario");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.StockSistema)
                .HasPrecision(18, 2)
                .HasColumnName("stock_sistema");

            entity.HasOne(d => d.IdInventarioNavigation).WithMany(p => p.InventarioDetalles)
                .HasForeignKey(d => d.IdInventario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_inventario_detalle_inventario");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.InventarioDetalles)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_inventario_detalle_producto");
        });

        modelBuilder.Entity<LogsSistema>(entity =>
        {
            entity.HasKey(e => e.IdLog).HasName("logs_sistema_pkey");

            entity.ToTable("logs_sistema", "auditoria");

            entity.HasIndex(e => e.IdUsuario, "idx_logs_usuario");

            entity.Property(e => e.IdLog)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_log");
            entity.Property(e => e.Accion)
                .HasMaxLength(100)
                .HasColumnName("accion");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.FechaLog)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_log");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Modulo)
                .HasMaxLength(100)
                .HasColumnName("modulo");
        });

        modelBuilder.Entity<Marca>(entity =>
        {
            entity.HasKey(e => e.IdMarca).HasName("marcas_pkey");

            entity.ToTable("marcas", "inventario");

            entity.Property(e => e.IdMarca)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_marca");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<MovimientosInventario>(entity =>
        {
            entity.HasKey(e => e.IdMovimiento).HasName("movimientos_inventario_pkey");

            entity.ToTable("movimientos_inventario", "inventario");

            entity.HasIndex(e => e.IdAlmacen, "idx_movimientos_almacen");

            entity.HasIndex(e => e.IdProducto, "idx_movimientos_producto");

            entity.Property(e => e.IdMovimiento)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_movimiento");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.FechaMovimiento)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_movimiento");
            entity.Property(e => e.IdAlmacen).HasColumnName("id_almacen");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Motivo).HasColumnName("motivo");
            entity.Property(e => e.TipoMovimiento)
                .HasMaxLength(50)
                .HasColumnName("tipo_movimiento");

            entity.HasOne(d => d.IdAlmacenNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdAlmacen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_mov_almacen");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_mov_producto");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("fk_mov_usuario");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("pagos_pkey");

            entity.ToTable("pagos", "ventas");

            entity.Property(e => e.IdPago)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_pago");
            entity.Property(e => e.FechaPago)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_pago");
            entity.Property(e => e.IdVenta).HasColumnName("id_venta");
            entity.Property(e => e.MetodoPago)
                .HasMaxLength(50)
                .HasColumnName("metodo_pago");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasColumnName("monto");

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_pago_venta");
        });

        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.HasKey(e => e.IdPermiso).HasName("permisos_pkey");

            entity.ToTable("permisos", "seguridad");

            entity.HasIndex(e => e.Nombre, "idx_permisos_nombre");

            entity.Property(e => e.IdPermiso).HasColumnName("id_permiso");
            entity.Property(e => e.Codigo)
                .HasMaxLength(100)
                .HasColumnName("codigo");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("productos_pkey");

            entity.ToTable("productos", "inventario");

            entity.HasIndex(e => e.IdCategoria, "idx_productos_categoria");

            entity.HasIndex(e => e.CodigoBarra, "idx_productos_codigo_barra");

            entity.HasIndex(e => e.IdMarca, "idx_productos_marca");

            entity.HasIndex(e => e.CodigoBarra, "productos_codigo_barra_key").IsUnique();

            entity.HasIndex(e => e.Sku, "productos_sku_key").IsUnique();

            entity.Property(e => e.IdProducto)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_producto");
            entity.Property(e => e.CodigoBarra)
                .HasMaxLength(100)
                .HasColumnName("codigo_barra");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.IdMarca).HasColumnName("id_marca");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
            entity.Property(e => e.PrecioCompra)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("precio_compra");
            entity.Property(e => e.PrecioVenta)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("precio_venta");
            entity.Property(e => e.Sku)
                .HasMaxLength(100)
                .HasColumnName("sku");
            entity.Property(e => e.StockMinimo)
                .HasDefaultValue(0)
                .HasColumnName("stock_minimo");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdCategoria)
                .HasConstraintName("fk_producto_categoria");

            entity.HasOne(d => d.IdMarcaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdMarca)
                .HasConstraintName("fk_producto_marca");
        });

        modelBuilder.Entity<Proveedore>(entity =>
        {
            entity.HasKey(e => e.IdProveedor).HasName("proveedores_pkey");

            entity.ToTable("proveedores", "compras");

            entity.Property(e => e.IdProveedor)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_proveedor");
            entity.Property(e => e.Contacto)
                .HasMaxLength(100)
                .HasColumnName("contacto");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
            entity.Property(e => e.Pais)
                .HasMaxLength(100)
                .HasColumnName("pais");
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("roles_pkey");

            entity.ToTable("roles", "seguridad");

            entity.HasIndex(e => e.Nombre, "idx_roles_nombre").IsUnique();

            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");

            entity.HasMany(d => d.IdPermisos).WithMany(p => p.IdRols)
                .UsingEntity<Dictionary<string, object>>(
                    "RolPermiso",
                    r => r.HasOne<Permiso>().WithMany()
                        .HasForeignKey("IdPermiso")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_rol_permisos_permisos"),
                    l => l.HasOne<Role>().WithMany()
                        .HasForeignKey("IdRol")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_rol_permisos_roles"),
                    j =>
                    {
                        j.HasKey("IdRol", "IdPermiso").HasName("rol_permisos_pkey");
                        j.ToTable("rol_permisos", "seguridad");
                        j.HasIndex(new[] { "IdPermiso" }, "idx_rol_permisos_id_permiso");
                        j.HasIndex(new[] { "IdRol" }, "idx_rol_permisos_id_rol");
                        j.IndexerProperty<int>("IdRol").HasColumnName("id_rol");
                        j.IndexerProperty<int>("IdPermiso").HasColumnName("id_permiso");
                    });
        });

        modelBuilder.Entity<SesionesUsuario>(entity =>
        {
            entity.HasKey(e => e.IdSesion).HasName("sesiones_usuario_pkey");

            entity.ToTable("sesiones_usuario", "auditoria");

            entity.Property(e => e.IdSesion)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_sesion");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.FechaFin)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_inicio");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Ip)
                .HasMaxLength(50)
                .HasColumnName("ip");
            entity.Property(e => e.Navegador).HasColumnName("navegador");
            entity.Property(e => e.Token).HasColumnName("token");
        });

        modelBuilder.Entity<StockAlmacen>(entity =>
        {
            entity.HasKey(e => e.IdStock).HasName("stock_almacen_pkey");

            entity.ToTable("stock_almacen", "inventario");

            entity.HasIndex(e => e.IdAlmacen, "idx_stock_almacen");

            entity.HasIndex(e => e.IdProducto, "idx_stock_producto");

            entity.HasIndex(e => new { e.IdProducto, e.IdAlmacen }, "uq_stock_almacen_producto").IsUnique();

            entity.HasIndex(e => new { e.IdProducto, e.IdAlmacen }, "uq_stock_producto_almacen").IsUnique();

            entity.Property(e => e.IdStock)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_stock");
            entity.Property(e => e.Cantidad)
                .HasDefaultValue(0)
                .HasColumnName("cantidad");
            entity.Property(e => e.FechaActualizacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_actualizacion");
            entity.Property(e => e.IdAlmacen).HasColumnName("id_almacen");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");

            entity.HasOne(d => d.IdAlmacenNavigation).WithMany(p => p.StockAlmacens)
                .HasForeignKey(d => d.IdAlmacen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_stock_almacen");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.StockAlmacens)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_stock_producto");
        });

        modelBuilder.Entity<Tienda>(entity =>
        {
            entity.HasKey(e => e.IdTienda).HasName("tiendas_pkey");

            entity.ToTable("tiendas", "administracion");

            entity.HasIndex(e => e.IdEmpresa, "idx_tiendas_empresa");

            entity.Property(e => e.IdTienda)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_tienda");
            entity.Property(e => e.Direccion).HasColumnName("direccion");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.IdEmpresa).HasColumnName("id_empresa");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Telefono)
                .HasMaxLength(30)
                .HasColumnName("telefono");

            entity.HasOne(d => d.IdEmpresaNavigation).WithMany(p => p.Tienda)
                .HasForeignKey(d => d.IdEmpresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tienda_empresa");
        });

        modelBuilder.Entity<Traslado>(entity =>
        {
            entity.HasKey(e => e.IdTraslado).HasName("traslados_pkey");

            entity.ToTable("traslados", "inventario");

            entity.Property(e => e.IdTraslado)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_traslado");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .HasDefaultValueSql("'PENDIENTE'::character varying")
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.FechaRecepcion)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_recepcion");
            entity.Property(e => e.IdAlmacenDestino).HasColumnName("id_almacen_destino");
            entity.Property(e => e.IdAlmacenOrigen).HasColumnName("id_almacen_origen");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");

            entity.HasOne(d => d.IdAlmacenDestinoNavigation).WithMany(p => p.TrasladoIdAlmacenDestinoNavigations)
                .HasForeignKey(d => d.IdAlmacenDestino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_traslado_destino");

            entity.HasOne(d => d.IdAlmacenOrigenNavigation).WithMany(p => p.TrasladoIdAlmacenOrigenNavigations)
                .HasForeignKey(d => d.IdAlmacenOrigen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_traslado_origen");
        });

        modelBuilder.Entity<TrasladoDetalle>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("traslado_detalle_pkey");

            entity.ToTable("traslado_detalle", "inventario");

            entity.Property(e => e.IdDetalle)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_detalle");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.IdTraslado).HasColumnName("id_traslado");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.TrasladoDetalles)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_detalle_producto");

            entity.HasOne(d => d.IdTrasladoNavigation).WithMany(p => p.TrasladoDetalles)
                .HasForeignKey(d => d.IdTraslado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_detalle_traslado");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("usuarios_pkey");

            entity.ToTable("usuarios", "seguridad");

            entity.HasIndex(e => e.Estado, "idx_usuarios_estado");

            entity.HasIndex(e => e.FechaCreacion, "idx_usuarios_fecha_creacion");

            entity.HasIndex(e => e.IdRol, "idx_usuarios_id_rol");

            entity.HasIndex(e => e.Email, "usuarios_email_key").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .HasColumnName("apellido");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .HasConstraintName("fk_usuarios_roles");
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.IdVenta).HasName("ventas_pkey");

            entity.ToTable("ventas", "ventas");

            entity.HasIndex(e => e.IdCliente, "idx_ventas_cliente");

            entity.HasIndex(e => e.IdTienda, "idx_ventas_tienda");

            entity.Property(e => e.IdVenta)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_venta");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .HasDefaultValueSql("'EMITIDA'::character varying")
                .HasColumnName("estado");
            entity.Property(e => e.FechaVenta)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_venta");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdTienda).HasColumnName("id_tienda");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Igv)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("igv");
            entity.Property(e => e.Subtotal)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("subtotal");
            entity.Property(e => e.Total)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("total");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Venta)
                .HasForeignKey(d => d.IdCliente)
                .HasConstraintName("fk_venta_cliente");

            entity.HasOne(d => d.IdTiendaNavigation).WithMany(p => p.Venta)
                .HasForeignKey(d => d.IdTienda)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_venta_tienda");
        });

        modelBuilder.Entity<VentaDetalle>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("venta_detalle_pkey");

            entity.ToTable("venta_detalle", "ventas");

            entity.HasIndex(e => e.IdProducto, "idx_venta_detalle_producto");

            entity.HasIndex(e => e.IdVenta, "idx_venta_detalle_venta");

            entity.Property(e => e.IdDetalle)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id_detalle");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.IdVenta).HasColumnName("id_venta");
            entity.Property(e => e.PrecioUnitario)
                .HasPrecision(10, 2)
                .HasColumnName("precio_unitario");
            entity.Property(e => e.Subtotal)
                .HasPrecision(10, 2)
                .HasColumnName("subtotal");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.VentaDetalles)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_detalle_producto_venta");

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.VentaDetalles)
                .HasForeignKey(d => d.IdVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_detalle_venta");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
