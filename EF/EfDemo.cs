using DataManagementP47.EF.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace DataManagementP47.EF
{
    internal class EfDemo
    {
        private EfContext context = new();
        private Random random = new();

        public void Run()
        {
            Console.WriteLine($"Статистика БД: Товарів-{context.Products.Count()}, Співробітників-{context.Employees.Count()}, Фірм-{context.Firms.Count()}, Продажів-{context.Sales.Count()}");

            GenerateSales();     // 🔥 генерація
            ShowRandomSale();    // 🔥 показ випадкового продажу

            Console.WriteLine("Done");
        }

        // 🔥 ГЕНЕРАЦІЯ 10000 ПРОДАЖІВ
        private void GenerateSales()
        {
            Console.WriteLine("Generating...\n");

            var products = context.Products.ToList();
            var employees = context.Employees.ToList();

            var avgPrice = products.Average(p => p.Price);

            DateTime startDate = new(2025, 1, 1);
            DateTime endDate = DateTime.Now;

            int days = (endDate - startDate).Days;

            for (int i = 0; i < 10000; i++)
            {
                var product = products[random.Next(products.Count)];
                var employee = employees[random.Next(employees.Count)];

                DateTime moment = startDate
                    .AddDays(random.Next(days))
                    .AddHours(random.Next(9, 18))
                    .AddMinutes(random.Next(60));

                int quantity = product.Price > avgPrice
                    ? 1
                    : random.Next(1, 6);

                context.Sales.Add(new Sale
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    EmployeeId = employee.Id,
                    Quantity = quantity,
                    Moment = moment
                });

                // 🔥 ВИВІД ЯК У ЗАВДАННІ
                Console.WriteLine($"Товар: {product.Name} в асортименті");
                Console.WriteLine($"{product.Price:F2} × {quantity} = {(product.Price * quantity):F2}");
                Console.WriteLine($"Співробітник: {employee.Name}");
                Console.WriteLine($"Фірма: {context.Firms.Find(employee.FirmId)!.Name}");
                Console.WriteLine($"Дата: {moment:dd.MM.yyyy HH:mm}");
                Console.WriteLine("----------------------------------");
            }

            context.SaveChanges();
        }

        // 🔥 ВИПАДКОВИЙ ПРОДАЖ (КРАСИВО)
        private void ShowRandomSale()
        {
            var result = context.Sales
                .OrderBy(_ => Guid.NewGuid())
                .Join(
                    context.Products,
                    s => s.ProductId,
                    p => p.Id,
                    (Sale, Product) => new { Sale, Product }
                )
                .Join(
                    context.Employees,
                    r => r.Sale.EmployeeId,
                    e => e.Id,
                    (r, Employee) => new { r.Sale, r.Product, Employee }
                )
                .Join(
                    context.Firms,
                    r => r.Employee.FirmId,
                    f => f.Id,
                    (r, Firm) => new { r.Sale, r.Product, r.Employee, Firm }
                )
                .First();

            Console.WriteLine("\nВипадковий продаж:\n");

            Console.WriteLine($"Товар: {result.Product.Name} в асортименті");
            Console.WriteLine($"{result.Product.Price:F2} × {result.Sale.Quantity} = {(result.Product.Price * result.Sale.Quantity):F2}");
            Console.WriteLine($"Співробітник: {result.Employee.Name}");
            Console.WriteLine($"Фірма: {result.Firm.Name}");
            Console.WriteLine($"Дата: {result.Sale.Moment:dd.MM.yyyy HH:mm}");
            Console.WriteLine("----------------------------------");
        }

        // (залишив твій метод без змін)
        private String HideCenter(String input)
        {
            if (input.Length < 5) return "****";
            else return $"{input[..2]}**{input[^2..]}";
        }
    }
}
/* Entity Framework .NET Core
 * Універсальний інструмент для роботи з різними СУБД єдиним способом.
 * Замість SQL, який має різні діалекти для різних СУБД, EF вживає LINQ розширення
 * 
 * Встановлення: пакети NuGet
 * - Microsoft.EntityFrameworkCore - вибираємо версію з першою цифрою як у платформи .NET програми (10)
 *    ядро фреймворка, основні класи, типи, розширення
 * - Microsoft.EntityFrameworkCore.SqlServer - драйвери для MS SQL - реалізація базових типів
 *    під MSSQL Server
 * - Microsoft.EntityFrameworkCore.Tools - інструменти командного рядка, що спрощують перехідні процеси
 * 
 * Режими роботи
 * - Data First - початок роботи за умови, що існує раніше створена БД і необхідно її використовувати
 * - Code First - коли БД немає і можна почати розробку так, щоб БД була створенна у відповідності до коду
 * 
 * Data First - у проєкті є рядок підключення до БД, неохідно її опрацювати
 * - Відкриваємо РМС (Project Management Console) Tools - NuGet - PM Console
 * - Вводимо команду Scaffold-DbContext 'Data Source=(localdb)\MSSQLLocalDB;...' Microsoft.EntityFrameworkCore.SqlServer
 * (замість ... підставляємо реальний рядок підключення)
 * (деталі: https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/?tabs=vs)
 * - В результаті утворюються файли-сутності (класи) та контекст (клас нащадок DbContext)
 * 
 * Code First
 * Навпаки, ми самі створюємо класи-сутності та контекст (або копіюємо їх з Scaffold)
 * Підготувавши контекст створюємо міграції - спосіб внесення змін до БД схожий з комітами
 * 
 * PM> Add-Migration Initial
 * В результаті додається директорія Migrations
 * Сама міграція - це лише код, який дозволяє відновити стан БД або поверненням до 
 * попереднього стану, або для ініціалізації нової БД. Запуск міграцій - команда
 * PM> Update-Database
 * Після чого у БД має зафіксуватись відображення контексту
 * Для підключення до БД:
 * - копіюємо назву сервера (localdb)\MSSQLLocalDB
 * - Tools - Connect to database - (якщо запитує вибираємо MS SQL SERVER) - вставляємо назву сервера і вибираємо БД (EfDmP47)
 * 
 * Будь-які зміни у контексті даних вимагають створення та впровадження міграції
 * Наприклад, після того, як було додано дані сідування, знов створюємо міграцію
 * PM> Add-Migration Seeding
 * PM> Update-Database
 */