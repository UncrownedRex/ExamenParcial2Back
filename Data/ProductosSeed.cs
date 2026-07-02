using ExamenParcial2.Models;

namespace ExamenParcial2.Data
{
    public static class ProductosSeed
    {
        public static List<Producto> Productos = new List<Producto>
        {
            // Espadas
            new Producto
            {
                idProducto = 1,
                Nombre = "Espada delgada",
                Descripcion = "Ligera, rápida y letal en manos expertas.",
                Precio = 149,
                Imagen = "assets/img/Espada1.png",
                Categoria = "Espada"
            },
            new Producto
            {
                idProducto = 2,
                Nombre = "Espada Ancestral",
                Descripcion = "Forjada en las minas del reino perdido.",
                Precio = 199,
                Imagen = "assets/img/Espada3.png",
                Categoria = "Espada"
            },
            new Producto
            {
                idProducto = 3,
                Nombre = "Gallina",
                Descripcion = "Le gusta el maiz, pica a los enemigos.",
                Precio = 219,
                Imagen = "assets/img/Espada2.png",
                Categoria = "Espada"
            },

            // Consumibles
            new Producto
            {
                idProducto = 4,
                Nombre = "Sandwich",
                Descripcion = "Te convierte en un gigante por 10 segundos.",
                Precio = 599,
                Imagen = "assets/img/Consumible3.png",
                Categoria = "Consumible"
            },
            new Producto
            {
                idProducto = 5,
                Nombre = "Pocion",
                Descripcion = "Te cura si estas herido.",
                Precio = 79,
                Imagen = "assets/img/Consumible2.png",
                Categoria = "Consumible"
            },
            new Producto
            {
                idProducto = 6,
                Nombre = "Bomba",
                Descripcion = "Estalla al contacto, ideal para abrir puertas... o enemigos.",
                Precio = 49,
                Imagen = "assets/img/Consumible1.png",
                Categoria = "Consumible"
            },

            // Mascotas
            new Producto
            {
                idProducto = 7,
                Nombre = "Paco",
                Descripcion = "Cacarea al detectar peligro cercano.",
                Precio = 179,
                Imagen = "assets/img/Mascota2.png",
                Categoria = "Mascota"
            },
            new Producto
            {
                idProducto = 8,
                Nombre = "Carnero",
                Descripcion = "Embiste a todo lo que se cruce en su camino.",
                Precio = 379,
                Imagen = "assets/img/Mascota1.png",
                Categoria = "Mascota"
            },
            new Producto
            {
                idProducto = 9,
                Nombre = "Foca",
                Descripcion = "Es una gradable compañia.",
                Precio = 249,
                Imagen = "assets/img/Mascota3.png",
                Categoria = "Mascota"
            }
        };
    }
}
