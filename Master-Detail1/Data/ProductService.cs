using Master_Detail1.Models;
using System.Collections.Generic;
using System.Linq;
namespace Master_Detail1.Data
{
    public class ProductService
    {
        private List<Product> products = new()
        {
            new Product { Id = 1, Nombre = "Laptop", Categoria = "Electrónica", Precio = 1200, ImagenUrl = "images/laptop.jpg" },
            new Product { Id = 2, Nombre = "Teléfono", Categoria = "Electrónica", Precio = 800, ImagenUrl = "images/phone.jpg" },
            new Product { Id = 3, Nombre = "Mesa", Categoria = "Muebles", Precio = 150, ImagenUrl = "images/table.jpg" }
        };

        public List<Product> GetProducts() => products;

        public Product? GetProductById(int id) => products.FirstOrDefault(p => p.Id == id);
    }
}