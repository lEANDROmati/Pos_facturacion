using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Datos.Migrations
{
    /// <inheritdoc />
    public partial class DatosSemilla : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK__Empresa__3214EC07B3DB749E",
                table: "Empresa");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Empresa",
                table: "Empresa",
                column: "Id");

            migrationBuilder.InsertData(
                table: "CondicionFiscal",
                columns: new[] { "Id", "CodigoAfip", "Descripcion", "LetraFiscal" },
                values: new object[,]
                {
                    { 1, 1, "Responsable Inscripto", "A" },
                    { 2, 6, "Monotributo", "B" },
                    { 3, 4, "Exento", "B" },
                    { 4, 5, "Consumidor Final", "B" }
                });

            migrationBuilder.InsertData(
                table: "Empresa",
                columns: new[] { "Id", "CondicionIva", "CreatedAt", "Cuit", "Direccion", "IIBB", "InicioActividades", "Localidad", "Logo", "NombreFantasia", "Provincia", "RazonSocial" },
                values: new object[] { 1, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "20000000001", "Calle Falsa 123", null, null, null, null, null, null, "MI EMPRESA S.A." });

            migrationBuilder.InsertData(
                table: "ListaPrecio",
                columns: new[] { "Id", "Activa", "Nombre", "PorcentajeRentabilidad" },
                values: new object[] { 1, true, "Minorista", 0m });

            migrationBuilder.InsertData(
                table: "MetodoPago",
                columns: new[] { "Id", "Activo", "EsCuentaCorriente", "EsEfectivo", "Nombre" },
                values: new object[,]
                {
                    { 1, true, false, true, "Efectivo" },
                    { 2, true, false, false, "Tarjeta Débito" },
                    { 3, true, false, false, "Tarjeta Crédito" },
                    { 4, true, true, false, "Cuenta Corriente" }
                });

            migrationBuilder.InsertData(
                table: "Rol",
                columns: new[] { "Id", "Activo", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Administrador" },
                    { 2, true, "Vendedor" }
                });

            migrationBuilder.InsertData(
                table: "TipoComprobante",
                columns: new[] { "Id", "CodigoAfip", "Descripcion", "Letra" },
                values: new object[,]
                {
                    { 1, 1, "Factura A", "A" },
                    { 2, 6, "Factura B", "B" },
                    { 3, 11, "Factura C", "C" },
                    { 4, 2, "Nota de Débito A", "A" },
                    { 5, 3, "Nota de Crédito A", "A" },
                    { 6, 7, "Nota de Débito B", "B" },
                    { 7, 8, "Nota de Crédito B", "B" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Empresa",
                table: "Empresa");

            migrationBuilder.DeleteData(
                table: "CondicionFiscal",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CondicionFiscal",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CondicionFiscal",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CondicionFiscal",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Empresa",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ListaPrecio",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MetodoPago",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MetodoPago",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MetodoPago",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MetodoPago",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rol",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TipoComprobante",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TipoComprobante",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TipoComprobante",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TipoComprobante",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TipoComprobante",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TipoComprobante",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TipoComprobante",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.AddPrimaryKey(
                name: "PK__Empresa__3214EC07B3DB749E",
                table: "Empresa",
                column: "Id");
        }
    }
}
