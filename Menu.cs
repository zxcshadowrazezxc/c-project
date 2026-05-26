using System;
using WarehouseSystem.Services;

namespace WarehouseSystem
{
    class Menu
    {
        ProductService productService =
            new ProductService();

        SupplierService supplierService =
            new SupplierService();

        public void Start()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine(
"========================================");

                Console.WriteLine(
"           WAREHOUSE SYSTEM");

                Console.WriteLine(
"========================================");

                Console.WriteLine("1 - Добавить товар");
                Console.WriteLine("2 - Показать товары");
                Console.WriteLine("3 - Удалить товар");
                Console.WriteLine("4 - Поиск");
                Console.WriteLine("5 - Сортировка");
                Console.WriteLine("6 - Статистика");
                Console.WriteLine("7 - Добавить поставщика");
                Console.WriteLine("0 - Выход");

                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        productService.AddProduct();
                        break;

                    case "2":
                        productService.ShowProducts();
                        break;

                    case "3":
                        productService.DeleteProduct();
                        break;

                    case "4":
                        productService.SearchProduct();
                        break;

                    case "5":
                        productService.SortProducts();
                        break;

                    case "6":
                        productService.Summary();
                        break;

                    case "7":
                        supplierService.AddSupplier();
                        break;

                    case "0":
                        return;
                }

                Console.WriteLine(
                    "\nНажмите любую клавишу...");

                Console.ReadKey();
            }
        }
    }
}
