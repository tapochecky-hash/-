using System;
using System.Collections.Generic;

// описание класса Employee
class Employee
{
    public int ID { get; set; }
    public string FIO { get; set; }
    public string Position { get; set; }
    public decimal Salary { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        // создаем коллекцию объектов Employee
        List<Employee> Company = new List<Employee>();

        // заносим объекты в коллекцию
        Employee e1 = new Employee()
        {
            ID = 1,
            FIO = "Махотина А.",
            Position = "Инженер",
            Salary = 38000
        };
        Company.Add(e1);
        Company.Add(new Employee()
        {
            ID = 2,
            FIO = "Гуськов Б.",
            Position = "Менеджер",
            Salary = 45000
        });
        Company.Add(new Employee()
        {
            ID = 3,
            FIO = "Луценко А.",
            Position = "Директор",
            Salary = 60000
        });
        Company.Add(new Employee()
        {
            ID = 4,
            FIO = "Кемаев А.",
            Position = "Инженер",
            Salary = 38000
        });
        Company.Add(new Employee()
        {
            ID = 5,
            FIO = "Антонова С.",
            Position = "Менеджер",
            Salary = 40000
        });

        Show(Company, "Начальное содержание");

        // вставляем перед объектом с ID = 3 новый объект
        Employee e2 = new Employee()
        {
            ID = 6,
            FIO = "Семенов Б.",
            Position = "Менеджер",
            Salary = 58000
        };

        // Находим индекс элемента с ID = 3
        int index = Company.FindIndex(emp => emp.ID == 3);
        if (index != -1)
        {
            Company.Insert(index, e2);
            Show(Company, "Добавлен новый сотрудник перед ID=3");
        }

        // ищем в коллекции объект с ID == 4
        Employee e4 = Company.Find(z => z.ID == 4);
        if (e4 != null)  // проверка: такой объект найден?
        {
            // удаляем этот объект из коллекции
            Company.Remove(e4);
            Show(Company, "Удален сотрудник с ID=4");
        }

        // ищем в коллекции всех менеджеров
        List<Employee> CompManagers = Company.FindAll(x => x.Position == "Менеджер");
        Show(CompManagers, "Все менеджеры компании");

        // сортировка объектов коллекции по зарплате
        Company.Sort(CompareSalary);
        Show(Company, "Сортировка по зарплате");

        // сортировка объектов коллекции по ФИО
        Company.Sort(CompareFIO);
        Show(Company, "Сортировка по ФИО");

        // Вывод информации о выполненной работе
        Console.WriteLine("Выполнила Галстян 21 ИС ");

        Console.ReadKey();
    }

    // метод – показывает свойства объектов коллекции
    static void Show(List<Employee> col, string comment)
    {
        Console.Write("//////////////");
        Console.Write(" " + comment + " ");
        Console.WriteLine("//////////////");
        // цикл по объектам коллекции
        foreach (Employee emp in col)
        {
            Console.Write($"ID = {emp.ID}; ");
            Console.WriteLine($"Сотрудник: ФИО {emp.FIO}, должность {emp.Position}, зарплата {emp.Salary}");
        }
        Console.WriteLine();
    }

    // метод сравнения объектов класса Employee по зарплате:
    static int CompareSalary(Employee emp1, Employee emp2)
    {
        if (emp1.Salary < emp2.Salary) return -1;
        if (emp1.Salary == emp2.Salary) return 0;
        else return 1;
    }

    // метод сравнения объектов класса Employee по ФИО:
    static int CompareFIO(Employee emp1, Employee emp2)
    {
        // используем стандартный метод сравнения строк по алфавиту
        int n = emp1.FIO.CompareTo(emp2.FIO);
        return n;
    }
}
