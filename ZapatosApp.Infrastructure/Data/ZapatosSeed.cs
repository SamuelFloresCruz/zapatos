using ZapatosApp.Domain.Entities;

namespace ZapatosApp.Infrastructure.Data;

public static class ZapatosSeed
{
    public static async Task SeedAsync(ZapatosContext context)
    {
        if (context.Categorias.Any())
            return;

        var categorias = new List<Categoria>
        {
            new Categoria { Nombre = "Deportivos", Descripcion = "Zapatos para deportes y actividades físicas" },
            new Categoria { Nombre = "Formales", Descripcion = "Zapatos elegantes para ocasiones especiales" },
            new Categoria { Nombre = "Casuales", Descripcion = "Zapatos cómodos para el día a día" },
            new Categoria { Nombre = "Botas", Descripcion = "Botas para diferentes ocasiones" }
        };

        context.Categorias.AddRange(categorias);
        await context.SaveChangesAsync();

        var zapatos = new List<Zapato>
        {
            new Zapato
            {
                Nombre = "Nike Air Max",
                Marca = "Nike",
                Precio = 450.00m,
                Talla = "42",
                Color = "Negro",
                Stock = 15,
                Descripcion = "Zapatillas deportivas con tecnología Air Max",
                CategoriaId = 1
            },
            new Zapato
            {
                Nombre = "Adidas Superstar",
                Marca = "Adidas",
                Precio = 380.00m,
                Talla = "41",
                Color = "Blanco",
                Stock = 20,
                Descripcion = "Clásicas zapatillas Adidas",
                CategoriaId = 1
            },
            new Zapato
            {
                Nombre = "Mocasín Elegante",
                Marca = "Clarks",
                Precio = 520.00m,
                Talla = "43",
                Color = "Marrón",
                Stock = 8,
                Descripcion = "Zapato formal de cuero genuino",
                CategoriaId = 2
            },
            new Zapato
            {
                Nombre = "Converse Chuck Taylor",
                Marca = "Converse",
                Precio = 320.00m,
                Talla = "40",
                Color = "Rojo",
                Stock = 25,
                Descripcion = "Zapatillas casuales icónicas",
                CategoriaId = 3
            },
            new Zapato
            {
                Nombre = "Timberland Boot",
                Marca = "Timberland",
                Precio = 680.00m,
                Talla = "44",
                Color = "Camel",
                Stock = 10,
                Descripcion = "Botas resistentes de cuero",
                CategoriaId = 4
            }
        };

        context.Zapatos.AddRange(zapatos);
        await context.SaveChangesAsync();
    }
}