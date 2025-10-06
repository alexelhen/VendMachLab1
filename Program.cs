using vendmach.Services;

namespace vendmach
{
    class Program
    {
        static void Main(string[] args)
        {
            var vendMachine = new VendMachCore();
            var adminService = new AdminService(vendMachine);

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("ФРЕШ АВТОМАТ");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Cyan;
                                
                Console.WriteLine("Номиналы: 10, 50, 100, 200, 500 руб.");

                Console.WriteLine("1 - Посмотреть товары");
                Console.WriteLine("2 - Вставить денюжку");
                Console.WriteLine("3 - Купить товар");
                Console.WriteLine("4 - Вернуть сдачу");
                Console.WriteLine("5 - Админ-панель");
                Console.WriteLine("0 - Выйти");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Что хотите?: ");
                Console.ResetColor();

                
                string choice = Console.ReadLine() ?? string.Empty;

                switch (choice)
                {
                    case "1":
                        vendMachine.ShowProducts();
                        break;
                    case "2":
                        Console.Write("Введите номинал монеты (10, 50, 100, 200, 500): ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal coin))
                        {
                            vendMachine.InsertCoin(coin);
                        }
                        else
                        {
                            Console.WriteLine("Неправильный ввод! Введите число.");
                        }
                        break;
                    case "3":
                        vendMachine.ShowProducts();
                        Console.Write("\nВведите название товара: ");
                        string productName = Console.ReadLine() ?? string.Empty;
                        if (!string.IsNullOrWhiteSpace(productName))
                        {
                            vendMachine.PurchaseProduct(productName);
                        }
                        else
                        {
                            Console.WriteLine("Название товара не пустое!");
                        }
                        break;
                    case "4":
                        vendMachine.ReturnChange();
                        break;
                    case "5":
                        EnterAdminMode(adminService);
                        break;
                    case "0":
                        Console.WriteLine("Пока!");
                        return;
                    default:
                        Console.WriteLine("Неверно! Попробуйте снова.");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу");
                Console.ReadKey();
            }
        }


        private static void EnterAdminMode(AdminService adminService)
        {
            Console.Write("\nВведите пароль администратора: ");
            string password = Console.ReadLine() ?? string.Empty;

            if (adminService.Authenticate(password))
            {
                adminService.ShowAdminMenu();
            }
            else
            {
                Console.WriteLine("Неверный пароль!");
                Console.ReadKey();
            }
        }
    }
}
