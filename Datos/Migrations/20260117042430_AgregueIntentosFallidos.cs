using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datos.Migrations
{
    /// <inheritdoc />
    public partial class AgregueIntentosFallidos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IntentosFallidos",
                table: "Usuario",
                type: "int",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Usuario",
                columns: new[] { "Id", "Activo", "CreatedAt", "Email", "IdRol", "IntentosFallidos", "NombreCompleto", "NombreUsuario", "PasswordHash", "UltimoLogin" },
                values: new object[] { 1, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, "Administrador del Sistema", "admin", "$2a$11$Pv/6k/6k/6k/6k/6k/6k/Oe1y2t3r4e5w6q7a8s9d0fghjklzxc", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuario",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "IntentosFallidos",
                table: "Usuario");
        }
    }
}
