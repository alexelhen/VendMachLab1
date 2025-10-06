using System;
using System.Linq;
using vendmach.Models;

namespace vendmach.Services
{
    public class AdminService
    {
        private const string AdminPassword = "admin"; 
        private readonly VendMachCore vendMach;

        public AdminService(VendMachCore vendMach)
        {
            this.vendMach = vendMach;
        }

        public bool Authenticate(string password)
        {
            return password == AdminPassword;
        }


        public void ShowAdminMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("АДМИН-ПАНЕЛЬ");
                Console.WriteLine("1 - Пополнить товар");
                Console.WriteLine("2 - Добавить новый товар");
                Console.WriteLine("3 - Показать общую выручку");
                Console.WriteLine("4 - Собрать кэш");
                Console.WriteLine("5 - Показать все товары");
                Console.WriteLine("0 - Выйти в главное меню");
                Console.Write("Что хотите?: ");

                string choice = Console.ReadLine() ?? string.Empty;

                switch (choice)
                {
                    case "1":
                        RestockProduct();
                        break;
                    case "2":
                        AddNewProduct();
                        break;
                    case "3":
                        ShowTotalRevenue();
                        break;
                    case "4":
                        CollectMoney();
                        break;
                    case "5":
                        ShowAllProducts();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        Console.ReadKey();
                        break;
                }
            }
        }


        private void RestockProduct()
        {
            ShowAllProducts();
            Console.Write("\nЧто пополнить?: ");
            string productName = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(productName))
            {
                Console.WriteLine("Не может быть пустым!");
                Console.ReadKey();
                return;
            }

            Console.Write("Введите количество: ");
            if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
            {
                if (vendMach.RestockProduct(productName, quantity))
                {
                    Console.WriteLine("Товар успешно пополнен!");
                }
                else
                {
                    Console.WriteLine("Товар не найден!");
                }
            }
            else
            {
                Console.WriteLine("Некорректное количество!");
            }
            Console.ReadKey();
        }


        private void AddNewProduct()
        {
            Console.Write("Введите название нового товара: ");
            string name = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Название товара не может быть пустым!");
                Console.ReadKey();
                return;
            }

            Console.Write("Введите цену товара: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal price) && price > 0)
            {
                Console.Write("Введите начальное количество: ");
                if (int.TryParse(Console.ReadLine(), out int quantity) && quantity >= 0)
                {
                    if (vendMach.AddNewProduct(name, price, quantity))
                    {
                        Console.WriteLine("Новый товар успешно добавлен!");
                    }
                    else
                    {
                        Console.WriteLine("Товар с таким названием уже существует!");
                    }
                }
                else
                {
                    Console.WriteLine("Некорректное количество!");
                }
            }
            else
            {
                Console.WriteLine("Некорректная цена!");
            }
            Console.ReadKey();
        }

        private void ShowTotalRevenue()
        {
            decimal revenue = vendMach.GetTotalRevenue();
            Console.WriteLine($"Общая выручка: {revenue} руб.");
            Console.ReadKey();
        }

        private void CollectMoney()
        {
            decimal collected = vendMach.CollectMoney();
            Console.WriteLine($"Собрано денег: {collected} руб.");
            Console.ReadKey();
        }

        private void ShowAllProducts()
        {
            vendMach.ShowProductsAdmin();
        }
    }
}