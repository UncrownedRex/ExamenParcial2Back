using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace ExamenParcial2.Models;

public partial class ProductosContext : DbContext
{
    public ProductosContext()
    {
    }

    public ProductosContext(DbContextOptions<ProductosContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Producto> Productos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // Igual que en tu ejemplo: esto solo se usa si el DbContext se instancia
        // sin pasarle opciones desde Program.cs (por ejemplo al correr migraciones
        // desde la consola). En tiempo de ejecución normal, Program.cs inyecta la
        // cadena de conexión leída de appsettings.json, así que esta línea es un respaldo.
        => optionsBuilder.UseSqlServer("Server=localhost; Initial Catalog=CastleStoreDB; user id=sa; password=root;TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>(entity =>
        {
            // idProducto no sigue la convención "Id"/"ProductoId" que EF Core
            // detecta automáticamente, por eso se declara la llave a mano.
            entity.HasKey(e => e.idProducto);

            entity.ToTable("Producto");

            entity.Property(e => e.idProducto).HasColumnName("idProducto");

            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("Nombre");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("Descripcion");

            entity.Property(e => e.Precio)
                .HasColumnName("Precio");

            entity.Property(e => e.Imagen)
                .HasMaxLength(200)
                .HasColumnName("Imagen");

            entity.Property(e => e.Categoria)
                .HasMaxLength(50)
                .HasColumnName("Categoria");

            // Seed de 9 productos (3 Espada, 3 Consumible, 3 Mascota).
            // Con HasData, EF Core inserta estas filas automáticamente
            // la primera vez que corres las migraciones.
            entity.HasData(
                new Producto { idProducto = 1, Nombre = "Espada delgada", Descripcion = "Ligera, rápida y letal en manos expertas.", Precio = 149, Imagen = "assets/img/Espada1.png", Categoria = "Espada" },
                new Producto { idProducto = 2, Nombre = "Espada Ancestral", Descripcion = "Forjada en las minas del reino perdido.", Precio = 199, Imagen = "assets/img/Espada2.png", Categoria = "Espada" },
                new Producto { idProducto = 3, Nombre = "Gallina", Descripcion = "Le gusta el maiz, pica a los enemigos.", Precio = 219, Imagen = "assets/img/Espada3.png", Categoria = "Espada" },
                new Producto { idProducto = 4, Nombre = "Sandwich", Descripcion = "Te convierte en un gigante por 10 segundos.", Precio = 599, Imagen = "assets/img/Consumible3.png", Categoria = "Consumible" },
                new Producto { idProducto = 5, Nombre = "Pocion", Descripcion = "Te cura si estas herido.", Precio = 79, Imagen = "assets/img/Consumible2.png", Categoria = "Consumible" },
                new Producto { idProducto = 6, Nombre = "Bomba", Descripcion = "Estalla al contacto, ideal para abrir puertas... o enemigos.", Precio = 49, Imagen = "assets/img/Consumible1.png", Categoria = "Consumible" },
                new Producto { idProducto = 7, Nombre = "Paco", Descripcion = "Cacarea al detectar peligro cercano.", Precio = 179, Imagen = "assets/img/Mascota2.png", Categoria = "Mascota" },
                new Producto { idProducto = 8, Nombre = "Carnero", Descripcion = "Embiste a todo lo que se cruce en su camino.", Precio = 379, Imagen = "assets/img/Mascota1.png", Categoria = "Mascota" },
                new Producto { idProducto = 9, Nombre = "Foca", Descripcion = "Es una agradable compañia.", Precio = 249, Imagen = "assets/img/Mascota3.png", Categoria = "Mascota" }
            );
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
