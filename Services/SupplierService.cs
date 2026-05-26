using System;
using System.Collections.Generic;
using WarehouseSystem.Structures;

namespace WarehouseSystem.Services
{
    class SupplierService
    {
        string fileName = "Data/suppliers.dat";

        // ===== ДОБАВЛЕНИЕ ПОСТАВЩИКА =====
        public void AddSupplier()
        {
            List<Supplier> suppliers =
                FileManager.Load<Supplier>(fileName);

            Supplier s = new Supplier();

            Console.Write("ID: ");
            s.Id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Название: ");
            s.Name = Console.ReadLine();

            Console.Write("Адрес: ");
            s.Address = Console.ReadLine();

            suppliers.Add(s);

            FileManager.Save(fileName, suppliers);

            Console.WriteLine("Поставщик добавлен!");
        }
    }
}
