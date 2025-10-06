using System;
using System.Collections.Generic;
using System.Linq;
using vendmach.Models;

namespace vendmach.Services
{
    public class VendMachCore
    {
        private List<Product> products = new List<Product>();
        private decimal currentBalance;
        private decimal totalRevenue;

        
        private readonly decimal[] validCoins = { 10, 50, 100, 200, 500 };

        public VendMachCore()
        {
            InitializeProducts();
            currentBalance = 0;
            totalRevenue = 0;
        }

        private void InitializeProducts()
        {
            
            products.AddRange(new[]
            {
                new Product { Name = "Вода", Price = 60m, Quantity = 15 },
                new Product { Name = "Орехи", Price = 120m, Quantity = 10 },
                new Product { Name = "Смузи", Price = 180m, Quantity = 8 },
                new Product { Name = "Сэндвич", Price = 200m, Quantity = 6 },
                new Product { Name = "Батончик", Price = 80m, Quantity = 20 }
            });
        }

        
        public void ShowProducts()
        {
            Console.WriteLine("\nФРЕШ АВТОМАТ - ТОВАРЫ");
            foreach (var product in products)
            {
                Console.WriteLine(product.ToString());
            }
            Console.WriteLine($"\nВаша сумма: {currentBalance} руб.");
        }

        public void InsertCoin(decimal coin)
        {
            if (validCoins.Contains(coin))
            {
                currentBalance += coin;
                Console.WriteLine($"Внесено: {coin} руб. Общий баланс: {currentBalance} руб.");
            }
            else
            {
                Console.WriteLine("Недопустимый номинал! Допустимые: 10, 50, 100, 200, 500 руб.");
            }
        }

        public void PurchaseProduct(string productName)
        {
            var product = products.FirstOrDefault(p => 
                p.Name.Equals(productName, StringComparison.OrdinalIgnoreCase));

            if (product == null)
            {
                Console.WriteLine("Товар не найден!");
                return;
            }

            if (product.Quantity == 0)
            {
                Console.WriteLine("Товар закончился!");
                return;
            }

            if (currentBalance < product.Price)
            {
                Console.WriteLine($"Не хватает денег! Нужно {product.Price} руб., а внесено {currentBalance} руб.");
                return;
            }

            
            currentBalance -= product.Price;
            totalRevenue += product.Price;
            product.Quantity--;
            Console.WriteLine($"Вы успешно купили {product.Name}!");
            
            if (currentBalance > 0)
            {
                Console.WriteLine($"Ваша сдача: {currentBalance} руб.");
            }
        }

        public decimal ReturnChange()
        {
            decimal change = currentBalance;
            currentBalance = 0;
            Console.WriteLine($"Возвращено: {change} руб.");
            return change;
        }

        
        public bool RestockProduct(string productName, int quantity)
        {
            var product = products.FirstOrDefault(p => 
                p.Name.Equals(productName, StringComparison.OrdinalIgnoreCase));

            if (product != null)
            {
                product.Quantity += quantity;
                return true;
            }
            return false;
        }

        public bool AddNewProduct(string name, decimal price, int quantity)
        {
            
            if (products.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            products.Add(new Product { Name = name, Price = price, Quantity = quantity });
            return true;
        }

        public decimal GetTotalRevenue()
        {
            return totalRevenue;
        }

        public decimal CollectMoney()
        {
            decimal collected = totalRevenue;
            totalRevenue = 0;
            return collected;
        }

        public void ShowProductsAdmin()
        {
            Console.WriteLine("\nВСЕ ТОВАРЫ (АДМИН)");
            foreach (var product in products)
            {
                Console.WriteLine(product.ToString());
            }
            Console.ReadKey();
        }

        
        public decimal CurrentBalance => currentBalance;
    }
}