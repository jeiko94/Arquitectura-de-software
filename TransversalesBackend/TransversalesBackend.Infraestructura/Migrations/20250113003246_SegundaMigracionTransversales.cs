using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransversalesBackend.Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class SegundaMigracionTransversales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pedidos_Clientes_ClienteId",
                table: "Pedidos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Pedidos",
                table: "Pedidos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clientes",
                table: "Clientes");

            migrationBuilder.RenameTable(
                name: "Pedidos",
                newName: "PedidosTransversales");

            migrationBuilder.RenameTable(
                name: "Clientes",
                newName: "ClientesTransversales");

            migrationBuilder.RenameIndex(
                name: "IX_Pedidos_ClienteId",
                table: "PedidosTransversales",
                newName: "IX_PedidosTransversales_ClienteId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PedidosTransversales",
                table: "PedidosTransversales",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClientesTransversales",
                table: "ClientesTransversales",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PedidosTransversales_ClientesTransversales_ClienteId",
                table: "PedidosTransversales",
                column: "ClienteId",
                principalTable: "ClientesTransversales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PedidosTransversales_ClientesTransversales_ClienteId",
                table: "PedidosTransversales");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PedidosTransversales",
                table: "PedidosTransversales");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClientesTransversales",
                table: "ClientesTransversales");

            migrationBuilder.RenameTable(
                name: "PedidosTransversales",
                newName: "Pedidos");

            migrationBuilder.RenameTable(
                name: "ClientesTransversales",
                newName: "Clientes");

            migrationBuilder.RenameIndex(
                name: "IX_PedidosTransversales_ClienteId",
                table: "Pedidos",
                newName: "IX_Pedidos_ClienteId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Pedidos",
                table: "Pedidos",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clientes",
                table: "Clientes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Pedidos_Clientes_ClienteId",
                table: "Pedidos",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
