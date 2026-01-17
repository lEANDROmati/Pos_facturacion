using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datos.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Caja",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Caja__3214EC073EDED1D6", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Categori__3214EC079C1860FB", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CondicionFiscal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    CodigoAfip = table.Column<int>(type: "int", nullable: false),
                    LetraFiscal = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Condicio__3214EC0785144990", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Configuracion",
                columns: table => new
                {
                    Clave = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Valor = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Configur__E8181E10A9889AB1", x => x.Clave);
                });

            migrationBuilder.CreateTable(
                name: "Empresa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    RazonSocial = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    NombreFantasia = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    Cuit = table.Column<string>(type: "varchar(11)", unicode: false, maxLength: 11, nullable: false),
                    Direccion = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
                    Localidad = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Provincia = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    CondicionIva = table.Column<int>(type: "int", nullable: false),
                    IIBB = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    InicioActividades = table.Column<DateOnly>(type: "date", nullable: true),
                    Logo = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Empresa__3214EC07B3DB749E", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ListaPrecio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    PorcentajeRentabilidad = table.Column<decimal>(type: "decimal(10,2)", nullable: true, defaultValue: 0m),
                    Activa = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ListaPre__3214EC07E63CCFE1", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MetodoPago",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    EsEfectivo = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    EsCuentaCorriente = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    Recargo = table.Column<decimal>(type: "decimal(5,2)", nullable: true, defaultValue: 0m),
                    Activo = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__MetodoPa__3214EC074F0BE2CC", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Proveedor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RazonSocial = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Cuit = table.Column<string>(type: "varchar(11)", unicode: false, maxLength: 11, nullable: true),
                    Direccion = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
                    Telefono = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Observaciones = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Proveedo__3214EC071152C1D7", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Rol__3214EC0722D382FF", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoComprobante",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoAfip = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Letra = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TipoComp__3214EC077B5DDFEA", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UnidadMedidas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Unidad = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Simbolo = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__UnidadMe__3214EC07741109E9", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cliente",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RazonSocial = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    TipoDocumentoAfip = table.Column<int>(type: "int", nullable: false),
                    NumeroDocumento = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    IdCondicionFiscal = table.Column<int>(type: "int", nullable: false),
                    Direccion = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
                    Localidad = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Provincia = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Telefono = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    LimiteCredito = table.Column<decimal>(type: "decimal(15,2)", nullable: true, defaultValue: 0m),
                    Activo = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Cliente__3214EC07C979AAE7", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cliente_CondicionFiscal",
                        column: x => x.IdCondicionFiscal,
                        principalTable: "CondicionFiscal",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreUsuario = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    NombreCompleto = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    IdRol = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    UltimoLogin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Usuario__3214EC0700EDAF89", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuario_Rol",
                        column: x => x.IdRol,
                        principalTable: "Rol",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Producto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoBarra = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    CodigoInterno = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Nombre = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    IdCategoria = table.Column<int>(type: "int", nullable: true),
                    IdProveedor = table.Column<int>(type: "int", nullable: true),
                    IdUnidadMedida = table.Column<int>(type: "int", nullable: true),
                    StockActual = table.Column<decimal>(type: "decimal(10,2)", nullable: true, defaultValue: 0m),
                    StockMinimo = table.Column<decimal>(type: "decimal(10,2)", nullable: true, defaultValue: 0m),
                    PermiteStockNegativo = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    PrecioCosto = table.Column<decimal>(type: "decimal(15,2)", nullable: true, defaultValue: 0m),
                    AlicuotaIVA = table.Column<decimal>(type: "decimal(5,2)", nullable: true, defaultValue: 21.00m),
                    Activo = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Producto__3214EC0721A67631", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Producto_Categoria",
                        column: x => x.IdCategoria,
                        principalTable: "Categorias",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Producto_Proveedor",
                        column: x => x.IdProveedor,
                        principalTable: "Proveedor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Producto_Unidad",
                        column: x => x.IdUnidadMedida,
                        principalTable: "UnidadMedidas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CajaSesion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCaja = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    FechaApertura = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())"),
                    FechaCierre = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MontoInicial = table.Column<decimal>(type: "decimal(15,2)", nullable: false),
                    MontoFinal = table.Column<decimal>(type: "decimal(15,2)", nullable: true),
                    Estado = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true, defaultValue: "ABIERTA")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__CajaSesi__3214EC079B3C1F55", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sesion_Caja",
                        column: x => x.IdCaja,
                        principalTable: "Caja",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Sesion_Usuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MovimientoStock",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TipoMovimiento = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())"),
                    IdVenta = table.Column<int>(type: "int", nullable: true),
                    Observacion = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Movimien__3214EC0743427524", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovStock_Producto",
                        column: x => x.IdProducto,
                        principalTable: "Producto",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MovStock_Usuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProductoPrecio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    IdListaPrecio = table.Column<int>(type: "int", nullable: false),
                    PrecioVenta = table.Column<decimal>(type: "decimal(15,2)", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Producto__3214EC078F3919D5", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProdPrecio_Lista",
                        column: x => x.IdListaPrecio,
                        principalTable: "ListaPrecio",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProdPrecio_Prod",
                        column: x => x.IdProducto,
                        principalTable: "Producto",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MovimientoCaja",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCajaSesion = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())"),
                    TipoMovimiento = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(15,2)", nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Movimien__3214EC070A96966A", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovCaja_Sesion",
                        column: x => x.IdCajaSesion,
                        principalTable: "CajaSesion",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Ventas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())"),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    IdCajaSesion = table.Column<int>(type: "int", nullable: true),
                    IdMetodoPago = table.Column<int>(type: "int", nullable: false),
                    IdTipoComprobante = table.Column<int>(type: "int", nullable: false),
                    PuntoVenta = table.Column<int>(type: "int", nullable: false),
                    NumeroComprobante = table.Column<int>(type: "int", nullable: false),
                    CAE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    VencimientoCAE = table.Column<DateOnly>(type: "date", nullable: true),
                    DataQR = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    ImporteNeto = table.Column<decimal>(type: "decimal(15,2)", nullable: true, defaultValue: 0m),
                    ImporteIVA = table.Column<decimal>(type: "decimal(15,2)", nullable: true, defaultValue: 0m),
                    ImporteTributos = table.Column<decimal>(type: "decimal(15,2)", nullable: true, defaultValue: 0m),
                    ImporteExento = table.Column<decimal>(type: "decimal(15,2)", nullable: true, defaultValue: 0m),
                    Total = table.Column<decimal>(type: "decimal(15,2)", nullable: false),
                    Estado = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true, defaultValue: "COMPLETADA"),
                    Observaciones = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Venta__3214EC0722133735", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Venta_CajaSesion",
                        column: x => x.IdCajaSesion,
                        principalTable: "CajaSesion",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Venta_Cliente",
                        column: x => x.IdCliente,
                        principalTable: "Cliente",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Venta_MetodoPago",
                        column: x => x.IdMetodoPago,
                        principalTable: "MetodoPago",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Venta_TipoComp",
                        column: x => x.IdTipoComprobante,
                        principalTable: "TipoComprobante",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Venta_Usuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AfipLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdVenta = table.Column<int>(type: "int", nullable: true),
                    TipoOperacion = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    RequestXml = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    ResponseXml = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    EsError = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__AfipLog__3214EC077E7B2502", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AfipLog_Venta",
                        column: x => x.IdVenta,
                        principalTable: "Ventas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CuentaCorriente",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(sysdatetime())"),
                    Descripcion = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
                    Debe = table.Column<decimal>(type: "decimal(15,2)", nullable: true, defaultValue: 0m),
                    Haber = table.Column<decimal>(type: "decimal(15,2)", nullable: true, defaultValue: 0m),
                    Saldo = table.Column<decimal>(type: "decimal(15,2)", nullable: false),
                    IdVenta = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__CuentaCo__3214EC07FFA695E2", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CtaCte_Cliente",
                        column: x => x.IdCliente,
                        principalTable: "Cliente",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CtaCte_Venta",
                        column: x => x.IdVenta,
                        principalTable: "Ventas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DetalleVentas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdVenta = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    CodigoProducto = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    DescripcionProducto = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    Cantidad = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(15,2)", nullable: false),
                    AlicuotaIVA = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(15,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DetalleV__3214EC0798E8CC6B", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetalleVenta_Producto",
                        column: x => x.IdProducto,
                        principalTable: "Producto",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DetalleVenta_Venta",
                        column: x => x.IdVenta,
                        principalTable: "Ventas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AfipLog_IdVenta",
                table: "AfipLog",
                column: "IdVenta");

            migrationBuilder.CreateIndex(
                name: "IX_CajaSesion_IdCaja",
                table: "CajaSesion",
                column: "IdCaja");

            migrationBuilder.CreateIndex(
                name: "IX_CajaSesion_IdUsuario",
                table: "CajaSesion",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_IdCondicionFiscal",
                table: "Cliente",
                column: "IdCondicionFiscal");

            migrationBuilder.CreateIndex(
                name: "IX_CuentaCorriente_IdCliente",
                table: "CuentaCorriente",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_CuentaCorriente_IdVenta",
                table: "CuentaCorriente",
                column: "IdVenta");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleVentas_IdProducto",
                table: "DetalleVentas",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleVentas_IdVenta",
                table: "DetalleVentas",
                column: "IdVenta");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoCaja_IdCajaSesion",
                table: "MovimientoCaja",
                column: "IdCajaSesion");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoStock_IdProducto",
                table: "MovimientoStock",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoStock_IdUsuario",
                table: "MovimientoStock",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Producto_CodigoBarra",
                table: "Producto",
                column: "CodigoBarra");

            migrationBuilder.CreateIndex(
                name: "IX_Producto_IdCategoria",
                table: "Producto",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_Producto_IdProveedor",
                table: "Producto",
                column: "IdProveedor");

            migrationBuilder.CreateIndex(
                name: "IX_Producto_IdUnidadMedida",
                table: "Producto",
                column: "IdUnidadMedida");

            migrationBuilder.CreateIndex(
                name: "IX_Producto_Nombre",
                table: "Producto",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoPrecio_IdListaPrecio",
                table: "ProductoPrecio",
                column: "IdListaPrecio");

            migrationBuilder.CreateIndex(
                name: "UQ_Producto_Lista",
                table: "ProductoPrecio",
                columns: new[] { "IdProducto", "IdListaPrecio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_IdRol",
                table: "Usuario",
                column: "IdRol");

            migrationBuilder.CreateIndex(
                name: "UQ__Usuario__6B0F5AE08BD5ADC4",
                table: "Usuario",
                column: "NombreUsuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdCajaSesion",
                table: "Ventas",
                column: "IdCajaSesion");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdCliente",
                table: "Ventas",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdMetodoPago",
                table: "Ventas",
                column: "IdMetodoPago");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdTipoComprobante",
                table: "Ventas",
                column: "IdTipoComprobante");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdUsuario",
                table: "Ventas",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "UQ_Factura_Unica",
                table: "Ventas",
                columns: new[] { "PuntoVenta", "IdTipoComprobante", "NumeroComprobante" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AfipLog");

            migrationBuilder.DropTable(
                name: "Configuracion");

            migrationBuilder.DropTable(
                name: "CuentaCorriente");

            migrationBuilder.DropTable(
                name: "DetalleVentas");

            migrationBuilder.DropTable(
                name: "Empresa");

            migrationBuilder.DropTable(
                name: "MovimientoCaja");

            migrationBuilder.DropTable(
                name: "MovimientoStock");

            migrationBuilder.DropTable(
                name: "ProductoPrecio");

            migrationBuilder.DropTable(
                name: "Ventas");

            migrationBuilder.DropTable(
                name: "ListaPrecio");

            migrationBuilder.DropTable(
                name: "Producto");

            migrationBuilder.DropTable(
                name: "CajaSesion");

            migrationBuilder.DropTable(
                name: "Cliente");

            migrationBuilder.DropTable(
                name: "MetodoPago");

            migrationBuilder.DropTable(
                name: "TipoComprobante");

            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropTable(
                name: "Proveedor");

            migrationBuilder.DropTable(
                name: "UnidadMedidas");

            migrationBuilder.DropTable(
                name: "Caja");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "CondicionFiscal");

            migrationBuilder.DropTable(
                name: "Rol");
        }
    }
}
