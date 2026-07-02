using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ExamenParcial2.Migrations
{
    /// <inheritdoc />
    public partial class InicioBD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Producto",
                columns: table => new
                {
                    idProducto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Precio = table.Column<double>(type: "float", nullable: true),
                    Imagen = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Categoria = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Producto", x => x.idProducto);
                });

            migrationBuilder.InsertData(
                table: "Producto",
                columns: new[] { "idProducto", "Categoria", "Descripcion", "Imagen", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, "Espada", "Ligera, rápida y letal en manos expertas.", "assets/img/Espada1.png", "Espada delgada", 149.0 },
                    { 2, "Espada", "Forjada en las minas del reino perdido.", "assets/img/Espada2.png", "Espada Ancestral", 199.0 },
                    { 3, "Espada", "Le gusta el maiz, pica a los enemigos.", "assets/img/Espada3.png", "Gallina", 219.0 },
                    { 4, "Consumible", "Te convierte en un gigante por 10 segundos.", "assets/img/Consumible3.png", "Sandwich", 599.0 },
                    { 5, "Consumible", "Te cura si estas herido.", "assets/img/Consumible2.png", "Pocion", 79.0 },
                    { 6, "Consumible", "Estalla al contacto, ideal para abrir puertas... o enemigos.", "assets/img/Consumible1.png", "Bomba", 49.0 },
                    { 7, "Mascota", "Cacarea al detectar peligro cercano.", "assets/img/Mascota2.png", "Paco", 179.0 },
                    { 8, "Mascota", "Embiste a todo lo que se cruce en su camino.", "assets/img/Mascota1.png", "Carnero", 379.0 },
                    { 9, "Mascota", "Es una agradable compañia.", "assets/img/Mascota3.png", "Foca", 249.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Producto");
        }
    }
}
