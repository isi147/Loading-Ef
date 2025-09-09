using ConsoleApp18.Context;
using ConsoleApp18.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp18
{
    internal class Program
    {
        static void Main(string[] args)
        {

            KontaktHomeDbContex context = new KontaktHomeDbContex();

            //Category category1 = new Category() { Name = "Elektronika" };
            //Category category2 = new Category() { Name = "Mebel" };
            //Category category3 = new Category() { Name = "Neqliyyat" };

            //Product product1 = new Product() { Name = "Televizor", Price = 1500, Category = category1 };
            //Product product2 = new Product() { Name = "Ayfon", Price = 2500, Category = category1 };
            //Product product3 = new Product() { Name = "Blender", Price = 500, Category = category1 };
            //Product product4 = new Product() { Name = "Kreslo", Price = 300, Category = category2 };
            //Product product5 = new Product() { Name = "Skuter", Price = 1200, Category = category3 };
            //context.Categories.AddRange(category1, category2, category3);
            //context.Products.AddRange(product1, product2, product3);

            //context.Products.AddRange(product4, product5);

            //context.SaveChanges();

            // Elaqeli entitilerde navigation properti vasitesi ile elaqe saxlamaq olar
            // Bu elaqeleri yaratmagin 3 yolu var  Eager loading, Lazy loading,Expilicit loading 
            //var categories = context.Categories.ToList();

            //foreach (var category in categories)
            //{
            //    Console.WriteLine($"{category.Id} - {category.Name}");
            //}

            //var products = context.Products.ToList();

            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.Id} - {product.Name} - {product.Price} - {product.Category?.Name}");
            //}

            //Expilicit loading 2 entiti arasinda elaqe oldugu ucun eger 1 entiti icerisindeki diger entitnin datalarina catmaq istiyirikse
            //diger entininide databseden select etmeliyik

            //var products = context.Products.ToList();

            //way 1    1 ci yolda probel oduki 1 entiti ucun diger entitilerin hamisini cekib getirik ve bu lazimsiz yuklenme hesab edilir
            //var categories = context.Categories.ToList();

            //foreach (var product in products)
            //{
            //    var category = categories.FirstOrDefault(c => c.Id == product.CategoryId);
            //    Console.WriteLine($"{product.Id} - {product.Name} - {product.Price} - {category?.Name}");
            //}

            //way 2  yalniz lazim olan entitini cek getir

            //var product = context.Products.FirstOrDefault(p => p.Id == 2);
            //if (product != null)
            //{
            //    context.Entry(product).Reference(p => p.Category).Load();
            //    Console.WriteLine($"{product.Id} - {product.Name} - {product.Price} - {product.Category?.Name}");
            //}


            //Eager loading  Sql de olan joinler mentiq ile islesir

            //var products = context.Products.Include(p => p.Category).ToList();

            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.Id} - {product.Name} - {product.Price} - {product.Category?.Name}");
            //}




            //Lazy loading  bu usuldan istifade etmek ucun entitilerde virtual yazmaq lazimdir navigation propertilerine
            //Lazry loading ede bilmek ucun bize Microsoft.EntityFrameworkCore.Proxies nuget paketini yuklemek lazimdir

            //var products = context.Products.ToList();
            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.Id} - {product.Name} - {product.Price} - {product.Category?.Name}");
            //}

            //var category =  context.Categories.ToList();
            //foreach (var cat in category)
            //{
            //    Console.WriteLine($"{cat.Id} - {cat.Name}");
            //    foreach (var prod in cat.Products)
            //    {
            //        Console.WriteLine($"\t {prod.Id} - {prod.Name} - {prod.Price}");
            //    }
            //}



        }
    }
}
