using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebGimnasio.Api.Infraestructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDomainEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FechaHora",
                table: "Asistencias",
                newName: "FechaHoraEntrada");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraSalida",
                table: "Asistencias",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaHoraSalida",
                table: "Asistencias");

            migrationBuilder.RenameColumn(
                name: "FechaHoraEntrada",
                table: "Asistencias",
                newName: "FechaHora");
        }
    }
}
