using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliaAuditoria.Migrations
{
    /// <inheritdoc />
    public partial class AgregarTablasAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CategoriasControl",
                columns: table => new
                {
                    IdCategoria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriasControl", x => x.IdCategoria);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Normas",
                columns: table => new
                {
                    IdNorma = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Edicion = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descripcion = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Normas", x => x.IdNorma);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PalabrasClave",
                columns: table => new
                {
                    IdPalabraClave = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Termino = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PalabrasClave", x => x.IdPalabraClave);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ControlesAuditoria",
                columns: table => new
                {
                    IdControl = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Codigo = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Titulo = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Objetivo = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Evidencia = table.Column<string>(type: "varchar(1500)", maxLength: 1500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Prueba = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Riesgo = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NormaId = table.Column<int>(type: "int", nullable: false),
                    CategoriaControlId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlesAuditoria", x => x.IdControl);
                    table.ForeignKey(
                        name: "FK_ControlesAuditoria_CategoriasControl_CategoriaControlId",
                        column: x => x.CategoriaControlId,
                        principalTable: "CategoriasControl",
                        principalColumn: "IdCategoria",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ControlesAuditoria_Normas_NormaId",
                        column: x => x.NormaId,
                        principalTable: "Normas",
                        principalColumn: "IdNorma",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ControlAuditoriaPalabraClave",
                columns: table => new
                {
                    ControlesIdControl = table.Column<int>(type: "int", nullable: false),
                    PalabrasClaveIdPalabraClave = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlAuditoriaPalabraClave", x => new { x.ControlesIdControl, x.PalabrasClaveIdPalabraClave });
                    table.ForeignKey(
                        name: "FK_ControlAuditoriaPalabraClave_ControlesAuditoria_ControlesIdC~",
                        column: x => x.ControlesIdControl,
                        principalTable: "ControlesAuditoria",
                        principalColumn: "IdControl",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ControlAuditoriaPalabraClave_PalabrasClave_PalabrasClaveIdPa~",
                        column: x => x.PalabrasClaveIdPalabraClave,
                        principalTable: "PalabrasClave",
                        principalColumn: "IdPalabraClave",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_ControlAuditoriaPalabraClave_PalabrasClaveIdPalabraClave",
                table: "ControlAuditoriaPalabraClave",
                column: "PalabrasClaveIdPalabraClave");

            migrationBuilder.CreateIndex(
                name: "IX_ControlesAuditoria_CategoriaControlId",
                table: "ControlesAuditoria",
                column: "CategoriaControlId");

            migrationBuilder.CreateIndex(
                name: "IX_ControlesAuditoria_NormaId",
                table: "ControlesAuditoria",
                column: "NormaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ControlAuditoriaPalabraClave");

            migrationBuilder.DropTable(
                name: "ControlesAuditoria");

            migrationBuilder.DropTable(
                name: "PalabrasClave");

            migrationBuilder.DropTable(
                name: "CategoriasControl");

            migrationBuilder.DropTable(
                name: "Normas");
        }
    }
}
