using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseSystem.Structures;

namespace WarehouseSystem.Services
{
    class ProductService
    {
        string fileName = "Data/products.dat";

        // ===== ДОБАВЛЕНИЕ =====
        public void AddProduct()
        {
            List<Product> products =
                FileManager.Load<Product>(fileName);

            Product p = new Product();

            Console.Write("ID товара: ");
            p.Id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Название: ");
            p.Name = Console.ReadLine();

            Console.Write("Единица измерения: ");
            p.Unit = Console.ReadLine();

            Console.Write("Цена: ");
            p.Price = Convert.ToDouble(Console.ReadLine());

            Console.Write("Количество: ");
            p.Quantity = Convert.ToInt32(Console.ReadLine());

            Console.Write("ID поставщика: ");
            p.SupplierId = Convert.ToInt32(Console.ReadLine());

            products.Add(p);

            FileManager.Save(fileName, products);

            Console.WriteLine("\nТовар добавлен!");
        }

        // ===== ВЫВОД =====
        public void ShowProducts()
        {
            List<Product> products =
                FileManager.Load<Product>(fileName);

            Console.WriteLine("===== СПИСОК ТОВАРОВ =====\n");

            foreach (Product p in products)
            {
                Console.WriteLine($"ID: {p.Id}");
                Console.WriteLine($"Название: {p.Name}");
                Console.WriteLine($"Цена: {p.Price}");
                Console.WriteLine($"Количество: {p.Quantity}");
                Console.WriteLine("----------------------");
            }
        }

        // ===== УДАЛЕНИЕ =====
        public void DeleteProduct()
        {
            List<Product> products =
                FileManager.Load<Product>(fileName);

            Console.Write("Введите ID товара: ");

            int id = Convert.ToInt32(Console.ReadLine());

            products.RemoveAll(x => x.Id == id);

            FileManager.Save(fileName, products);

            Console.WriteLine("Товар удален!");
        }

        // ===== ПОИСК =====
        public void SearchProduct()
        {
            List<Product> products =
                FileManager.Load<Product>(fileName);

            Console.Write("Введите название: ");

            string name = Console.ReadLine();

            var result =
                products.Where(x => x.Name == name);

            foreach (Product p in result)
            {
                Console.WriteLine($"{p.Name} | {p.Price}");
            }
        }

        // ===== СОРТИРОВКА =====
        public void SortProducts()
        {
            List<Product> products =
                FileManager.Load<Product>(fileName);

            var sorted =
                products.OrderBy(x => x.Price);

            Console.WriteLine("\n===== СОРТИРОВКА =====\n");

            foreach (Product p in sorted)
            {
                Console.WriteLine($"{p.Name} | {p.Price}");
            }
        }

        // ===== СТАТИСТИКА =====
        public void Summary()
        {
            List<Product> products =
                FileManager.Load<Product>(fileName);

            Console.WriteLine(
                $"Всего товаров: {products.Count}");

            int total =
                products.Sum(x => x.Quantity);

            Console.WriteLine(
                $"Общее количество: {total}");
        }
    }
}
