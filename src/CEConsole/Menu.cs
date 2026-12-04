using libCompEmp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CEConsole
{
    public class Menu
    {
        private readonly Repository _repo;

        public Menu()
        {
            _repo = AppContextInitializer.CreateRepository();
        }

        public void Run()
        {
            while (true)
            {
                ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
                Console.WriteLine("1. Управление компаниями");
                Console.WriteLine("2. Управление сотрудниками");
                Console.WriteLine("3. Просмотр данных");
                Console.WriteLine("4. Очистка всех данных");
                Console.WriteLine("5. Выход");
                Console.Write("Выберите пункт: ");

                var choice = ConsoleInput.ReadString("");
                switch (choice)
                {
                    case "1": ManageCompanies(); break;
                    case "2": ManageEmployees(); break;
                    case "3": ViewData(); break;
                    case "4": ClearAllData(); break;
                    case "5": return;
                    default: Console.WriteLine("Выбор - неверный."); Console.ReadKey(); break;
                }
            }
        }

        private void ManageCompanies()
        {
            while (true)
            {
                ViewUtils.PrintHeader("Управление компаниями");
                Console.WriteLine("1. Добавить компанию");
                Console.WriteLine("2. Показать список компаний");
                Console.WriteLine("3. Обновить компанию");
                Console.WriteLine("4. Удалить компанию");
                Console.WriteLine("0. Назад");
                Console.Write("Выберите пункт: ");

                var choice = ConsoleInput.ReadString("");
                switch (choice)
                {
                    case "1": AddCompany(); break;
                    case "2": ShowCompanies(); break;
                    case "3": UpdateCompany(); break;
                    case "4": DeleteCompany(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор"); Console.ReadKey(); break;
                }
            }
        }

        private void AddCompany()
        {
            ViewUtils.PrintHeader("Добавление компании");
            var name = ConsoleInput.ReadString("Введите название новой компании: ");
            if (string.IsNullOrWhiteSpace(name))
            {
                ViewUtils.PrintError("Название не может быть пустым.");
                Console.ReadKey();
                return;
            }
            var comp = _repo.AddCompany(name);
            if (comp != null) ViewUtils.PrintMessage($"Компания '{comp.Name}' [ID: {comp.Id}] создана.");
            Console.ReadKey();
        }

        private void ShowCompanies()
        {
            ViewUtils.PrintHeader("Список компаний");
            var companies = _repo.GetCompanies().ToList();
            Console.WriteLine("Всего компаний: " + companies.Count);
            ViewUtils.PrintSeparator();
            foreach (var c in companies)
            {
                Console.WriteLine($"[ID: {c.Id}] {c.Name} (сотрудников: {c.Employees.Count})");
            }
            Console.ReadKey();
        }

        private void UpdateCompany()
        {
            ViewUtils.PrintHeader("Обновить компанию");
            int id = ConsoleInput.ReadInt("Введите ID компании для обновления: ");
            var company = _repo.GetCompany(id);

            if (company == null)
            {
                Console.WriteLine("Компания не найдена.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Текущее название: {company.Name}");
            var newName = ConsoleInput.ReadString("Новое название (оставьте пустым, чтобы оставить текущим): ");

            if (!string.IsNullOrWhiteSpace(newName))
            {
                company.Name = newName;
                var updated = _repo.UpdateCompany(company);
                ViewUtils.PrintMessage($"Обновлена: {updated?.Name}");
            }
            Console.ReadKey();
        }
        private void DeleteCompany()
        {
            ViewUtils.PrintHeader("Удаление компании");
            int id = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
            var comp = _repo.GetCompany(id);
            if (comp == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                Console.ReadKey();
                return;
            }
            if (ConsoleInput.Confirm($"Удалить компанию {comp.Name} и всех её сотрудников? (д/н): "))
            {
                _repo.RemoveCompany(comp);
                ViewUtils.PrintMessage("Компания удалена.");
            }
            else Console.WriteLine("Действие отменено.");
            Console.ReadKey();
        }


        private void ManageEmployees()
        {
            while (true)
            {
                ViewUtils.PrintHeader("Управление сотрудниками");
                Console.WriteLine("1. Добавить сотрудника по ID компании");
                Console.WriteLine("2. Обновить сотрудника");
                Console.WriteLine("3. Удалить сотрудника");
                Console.WriteLine("4. Получить всех сотрудников компании");
                Console.WriteLine("5. Найти сотрудника по ID и company ID");
                Console.WriteLine("0. Назад");
                Console.Write("Выберите пункт: ");

                var choice = ConsoleInput.ReadString("");
                switch (choice)
                {
                    case "1": AddEmployee(); break;
                    case "2": UpdateEmployee(); break;
                    case "3": DeleteEmployee(); break;
                    case "4": ShowAllEmployees(); break;
                    case "5": GetEmployeeByIds(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор"); Console.ReadKey(); break;
                }
            }
        }

        private void AddEmployee()
        {
            ViewUtils.PrintHeader("Добавить сотрудника");

            int compId = ConsoleInput.ReadInt("Введите ID компании: ");
            var company = _repo.GetCompany(compId);

            if (company == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                Console.ReadKey();
                return;
            }

            var name = ConsoleInput.ReadString("Введите имя сотрудника: ");
            if (string.IsNullOrWhiteSpace(name))
            {
                ViewUtils.PrintError("Имя сотрудника не может быть пустым.");
                Console.ReadKey();
                return;
            }

            var emp = _repo.AddEmployee(name, company);

            if (emp != null)
            {
                ViewUtils.PrintMessage($"Сотрудник {emp.Name} [ID: {emp.Id}] успешно добавлен в компанию '{company.Name}'.");
            }
            else
            {
                ViewUtils.PrintError("Не удалось создать сотрудника.");
            }
            Console.ReadKey();
        }


        private void UpdateEmployee()
        {
            ViewUtils.PrintHeader("Обновить сотрудника");
            int compId = ConsoleInput.ReadInt("Введите ID компании: ");
            var company = _repo.GetCompany(compId);

            if (company == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                Console.ReadKey();
                return;
            }

            int empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
            var emp = _repo.GetEmployee(empId, compId);

            if (emp == null)
            {
                ViewUtils.PrintError("Сотрудник не найден.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Текущее имя сотрудника: {emp.Name}");
            var newName = ConsoleInput.ReadString("Введите новое имя сотрудника (или оставьте пустым): ");

            if (!string.IsNullOrWhiteSpace(newName))
            {
                emp.Name = newName;
                var updated = _repo.UpdateEmployee(emp, company);
                ViewUtils.PrintMessage($"Данные сотрудника {updated?.Name} обновлены.");
            }
            Console.ReadKey();
        }

        private void DeleteEmployee()
        {
            ViewUtils.PrintHeader("Удалить сотрудника");
            int compId = ConsoleInput.ReadInt("Введите ID компании: ");
            var company = _repo.GetCompany(compId);
            if (company == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                Console.ReadKey();
                return;
            }
            int empId = ConsoleInput.ReadInt("Введите ID сотрудника для удаления: ");
            var emp = _repo.GetEmployee(empId, compId);
            if (emp == null)
            {
                ViewUtils.PrintError("Сотрудник не найден.");
                Console.ReadKey();
                return;
            }
            if (ConsoleInput.Confirm($"Удалить сотрудника {emp.Name}? (д/н): "))
            {
                _repo.RemoveEmployee(emp, company);
                ViewUtils.PrintMessage("Сотрудник удален.");
            }
            Console.ReadKey();
        }

        private void ShowAllEmployees()
        {
            ViewUtils.PrintHeader("Вывести всех сотрудников компании");
            int compId = ConsoleInput.ReadInt("Введите ID компании для просмотра сотрудников: ");
            var company = _repo.GetCompany(compId);
            if (company == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                Console.ReadKey();
                return;
            }
            ViewUtils.PrintHeader($"Сотрудники {company.Name}");
            var employees = _repo.GetEmployees(company).ToList();
            foreach (var e in employees)
            {
                Console.WriteLine($" [Emp.ID: {e.Id}] {e.Name} → Компания ID: {e.CompanyId}");
            }
            if (!employees.Any()) Console.WriteLine("В компании пока нет сотрудников.");
            Console.ReadKey();
        }


        private void GetEmployeeByIds()
        {
            ViewUtils.PrintHeader("Вывести сотрудника по ID и company ID");
            int compId = ConsoleInput.ReadInt("Введите ID компании: ");
            int empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
            var emp = _repo.GetEmployee(empId, compId);
            if (emp != null) ViewUtils.PrintMessage($"Найдено: {emp.Name} [ID: {emp.Id}] из компании ID: {emp.CompanyId}");
            else ViewUtils.PrintError("Сотрудник по указанным ID не найден.");
            Console.ReadKey();
        }


        private void ViewData()
        {
            ViewUtils.PrintHeader("Просмотр данных");
            var companies = _repo.GetCompanies().ToList();
            Console.WriteLine("Всего компаний: " + companies.Count);
            ViewUtils.PrintSeparator();
            foreach (var company in companies)
            {
                Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
                foreach (var emp in company.Employees)
                {
                    Console.WriteLine($" [Emp.ID: {emp.Id}] {emp.Name} → Компания: [{company.Name}]");
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }
        private void ClearAllData()
        {
            ViewUtils.PrintHeader("Очистка данных");
            if (ConsoleInput.Confirm("Вы уверены, что хотите БЕЗВОЗВРАТНО удалить все данные? (д/н): "))
            {
                _repo.Context.Companies.Clear();
                ViewUtils.PrintMessage("Все данные полностью стёрты.");
            }
            else Console.WriteLine("Действие отменено.");
            Console.ReadKey();
        }
    }
}