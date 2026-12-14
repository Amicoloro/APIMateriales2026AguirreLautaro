using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIMateriales2026AguirreLautaro.Migrations
{
    /// <inheritdoc />
    public partial class Agregamoslastablasdeordendeproduccion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrdenesProduccion",
                columns: table => new
                {
                    OrdenProduccionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductoID = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    FechaProduccion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CostoEstimado = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesProduccion", x => x.OrdenProduccionID);
                    table.ForeignKey(
                        name: "FK_OrdenesProduccion_Productos_ProductoID",
                        column: x => x.ProductoID,
                        principalTable: "Productos",
                        principalColumn: "ProductoID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesProduccionDetalles",
                columns: table => new
                {
                    OrdenProduccionDetalleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenProduccionID = table.Column<int>(type: "int", nullable: false),
                    MaterialID = table.Column<int>(type: "int", nullable: false),
                    CantidadNecesaria = table.Column<int>(type: "int", nullable: false),
                    PrecioCostoUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesProduccionDetalles", x => x.OrdenProduccionDetalleID);
                    table.ForeignKey(
                        name: "FK_OrdenesProduccionDetalles_Materiales_MaterialID",
                        column: x => x.MaterialID,
                        principalTable: "Materiales",
                        principalColumn: "MaterialID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrdenesProduccionDetalles_OrdenesProduccion_OrdenProduccionID",
                        column: x => x.OrdenProduccionID,
                        principalTable: "OrdenesProduccion",
                        principalColumn: "OrdenProduccionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesProduccion_ProductoID",
                table: "OrdenesProduccion",
                column: "ProductoID");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesProduccionDetalles_MaterialID",
                table: "OrdenesProduccionDetalles",
                column: "MaterialID");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesProduccionDetalles_OrdenProduccionID",
                table: "OrdenesProduccionDetalles",
                column: "OrdenProduccionID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrdenesProduccionDetalles");

            migrationBuilder.DropTable(
                name: "OrdenesProduccion");
        }
    }
}
