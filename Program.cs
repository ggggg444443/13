//1 задание
using System;

public class Employee
{
    public string Name { get; set; }
    public string Position { get; set; }
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }

    public Employee(string name, string position, decimal salary, DateTime hireDate)
    {
        Name = name;
        Position = position;
        Salary = salary;
        HireDate = hireDate;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Имя: {Name}");
        Console.WriteLine($"Должность: {Position}");
        Console.WriteLine($"Зарплата: {Salary:C}");
        Console.WriteLine($"Дата приема: {HireDate.ToShortDateString()}");
    }
}


public class Manager : Employee
{
    public int TeamSize { get; set; }

    public Manager(string name, string position, decimal salary, DateTime hireDate, int teamSize)
        : base(name, position, salary, hireDate)
    {
        TeamSize = teamSize;
    }

    public void ConductMeeting()
    {
        Console.WriteLine($"{Name} (Менеджер) проводит собрание.");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Размер команды: {TeamSize}");
    }
}


public class Developer : Employee
{
    public string ProgrammingLanguage { get; set; }

    public Developer(string name, string position, decimal salary, DateTime hireDate, string programmingLanguage)
        : base(name, position, salary, hireDate)
    {
        ProgrammingLanguage = programmingLanguage;
    }

    public void WriteCode()
    {
        Console.WriteLine($"{Name} (Разработчик) пишет код на {ProgrammingLanguage}.");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Язык программирования: {ProgrammingLanguage}");
    }
}


public class Director : Employee
{
    public string Department { get; set; }

    public Director(string name, string position, decimal salary, DateTime hireDate, string department)
        : base(name, position, salary, hireDate)
    {
        Department = department;
    }

    public void ApproveBudget()
    {
        Console.WriteLine($"{Name} (Директор) утверждает бюджет.");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Отдел: {Department}");
    }
}


public class Program
{
    public static void Main(string[] args)
    {

        Employee employee1 = new Employee("Иван Петров", "Специалист", 50000, new DateTime(2022, 5, 15));
        Manager manager1 = new Manager("Анна Сидорова", "Руководитель отдела", 75000, new DateTime(2020, 1, 10), 10);
        Developer developer1 = new Developer("Сергей Иванов", "Программист", 60000, new DateTime(2021, 8, 20), "C#");
        Director director1 = new Director("Елена Кузнецова", "Генеральный директор", 120000, new DateTime(2018, 3, 1), "Общее управление");


        Console.WriteLine("Информация о сотрудниках");
        employee1.DisplayInfo();
        Console.WriteLine();

        manager1.DisplayInfo();
        manager1.ConductMeeting();
        Console.WriteLine();

        developer1.DisplayInfo();
        developer1.WriteCode();
        Console.WriteLine();

        director1.DisplayInfo();
        director1.ApproveBudget();
        Console.WriteLine();
    }
}


//2 задание
using System;

public class Employee
{
    public string Name { get; set; }
    public string Position { get; set; }
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }

    public Employee(string name, string position, decimal salary, DateTime hireDate)
    {
        Name = name;
        Position = position;
        Salary = salary;
        HireDate = hireDate;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Имя: {Name}");
        Console.WriteLine($"Должность: {Position}");
        Console.WriteLine($"Зарплата: {Salary:C}");
        Console.WriteLine($"Дата приема: {HireDate.ToShortDateString()}");
    }
}


public class Manager : Employee
{
    public int TeamSize { get; set; }

    public Manager(string name, string position, decimal salary, DateTime hireDate, int teamSize)
        : base(name, position, salary, hireDate)
    {
        TeamSize = teamSize;
    }

    public void ConductMeeting()
    {
        Console.WriteLine($"{Name} (Менеджер) проводит собрание.");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Размер команды: {TeamSize}");
    }
}


public class Developer : Employee
{
    public string ProgrammingLanguage { get; set; }

    public Developer(string name, string position, decimal salary, DateTime hireDate, string programmingLanguage)
        : base(name, position, salary, hireDate)
    {
        ProgrammingLanguage = programmingLanguage;
    }

    public void WriteCode()
    {
        Console.WriteLine($"{Name} (Разработчик) пишет код на {ProgrammingLanguage}.");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Язык программирования: {ProgrammingLanguage}");
    }
}


public class Director : Employee
{
    public string Department { get; set; }

    public Director(string name, string position, decimal salary, DateTime hireDate, string department)
        : base(name, position, salary, hireDate)
    {
        Department = department;
    }

    public void ApproveBudget()
    {
        Console.WriteLine($"{Name} (Директор) утверждает бюджет.");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Отдел: {Department}");
    }
}


public class Program
{
    public static void Main(string[] args)
    {

        Employee employee1 = new Employee("Иван Петров", "Специалист", 50000, new DateTime(2022, 5, 15));
        Manager manager1 = new Manager("Анна Сидорова", "Руководитель отдела", 75000, new DateTime(2020, 1, 10), 10);
        Developer developer1 = new Developer("Сергей Иванов", "Программист", 60000, new DateTime(2021, 8, 20), "C#");
        Director director1 = new Director("Елена Кузнецова", "Генеральный директор", 120000, new DateTime(2018, 3, 1), "Общее управление");


        Console.WriteLine("Информация о сотрудниках");
        employee1.DisplayInfo();
        Console.WriteLine();

        manager1.DisplayInfo();
        manager1.ConductMeeting();
        Console.WriteLine();

        developer1.DisplayInfo();
        developer1.WriteCode();
        Console.WriteLine();

        director1.DisplayInfo();
        director1.ApproveBudget();
        Console.WriteLine();
    }
}
//3 задание
using System;

class LibraryItem
{
    public string Title { get; protected set; }
    public string Author { get; protected set; }
    public int Year { get; protected set; }
    public bool IsAvailable { get; protected set; }

    public LibraryItem(string title, string author, int year, bool isAvailable)
    {
        Title = title;
        Author = author;
        Year = year;
        IsAvailable = isAvailable;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Название: {Title}, Автор: {Author}, Год: {Year}, Доступна: {IsAvailable}");
    }
}

class Book : LibraryItem
{
    public int Pages { get; private set; }
    public string ISBN { get; private set; }

    public Book(string title, string author, int year, bool isAvailable, int pages, string isbn)
        : base(title, author, year, isAvailable)
    {
        Pages = pages;
        ISBN = isbn;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Страниц: {Pages}, ISBN: {ISBN}");
    }
}

class Magazine : LibraryItem
{
    public int IssueNumber { get; private set; }
    public string Frequency { get; private set; }

    public Magazine(string title, string author, int year, bool isAvailable, int issueNumber, string frequency)
        : base(title, author, year, isAvailable)
    {
        IssueNumber = issueNumber;
        Frequency = frequency;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Номер выпуска: {IssueNumber}, Периодичность: {Frequency}");
    }
}

class DVD : LibraryItem
{
    public double Duration { get; private set; }
    public string Rating { get; private set; }

    public DVD(string title, string author, int year, bool isAvailable, double duration, string rating)
        : base(title, author, year, isAvailable)
    {
        Duration = duration;
        Rating = rating;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Продолжительность: {Duration} ч, Рейтинг: {Rating}");
    }
}

class Audiobook : LibraryItem
{
    public double Duration { get; private set; }
    public string Narrator { get; private set; }

    public Audiobook(string title, string author, int year, bool isAvailable, double duration, string narrator)
        : base(title, author, year, isAvailable)
    {
        Duration = duration;
        Narrator = narrator;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Длительность: {Duration} ч, Диктор: {Narrator}");
    }
}

class Program
{
    static void Main()
    {
        LibraryItem b = new Book("Война и мир", "Толстой", 1869, true, 1225, "978-5-17-084002-3");
        LibraryItem m = new Magazine("National Geographic", "Разные", 2024, true, 3, "Ежемесячно");
        LibraryItem d = new DVD("Начало", "Нолан", 2010, false, 2.5, "PG-13");
        LibraryItem a = new Audiobook("1984", "Орвелл", 1949, true, 11.5, "Джон Смит");

        b.DisplayInfo();
        Console.WriteLine();
        m.DisplayInfo();
        Console.WriteLine();
        d.DisplayInfo();
        Console.WriteLine();
        a.DisplayInfo();
    }
}

//4 задание
using System;

public class Course
{
    public string Название { get; }
    public string Описание { get; }
    public string Автор { get; }
    public decimal Цена { get; }

    public Course(string название, string описание, string автор, decimal цена)
    {
        Название = название;
        Описание = описание;
        Автор = автор;
        Цена = цена;
    }

    public virtual void Display()
    {
        Console.WriteLine($"Курс: {Название}, Описание: {Описание}, Автор: {Автор}, Цена: {Цена} руб.");
    }
}

public class VideoCourse : Course
{
    public int КоличествоВидео { get; }
    public double ОбщаяДлительность { get; }

    public VideoCourse(string название, string описание, string автор, decimal цена, int количествоВидео, double общаяДлительность)
        : base(название, описание, автор, цена)
    {
        КоличествоВидео = количествоВидео;
        ОбщаяДлительность = общаяДлительность;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine($"Видео: {КоличествоВидео} штук, Общая длительность: {ОбщаяДлительность} ч");
    }
}

public class TextCourse : Course
{
    public int КоличествоГлав { get; }
    public int ОбъемТекста { get; }

    public TextCourse(string название, string описание, string автор, decimal цена, int количествоГлав, int объемТекста)
        : base(название, описание, автор, цена)
    {
        КоличествоГлав = количествоГлав;
        ОбъемТекста = объемТекста;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine($"Глав: {КоличествоГлав}, Объем текста: {ОбъемТекста} тыс. слов");
    }
}

public class InteractiveCourse : Course
{
    public int КоличествоУпражнений { get; }
    public string СистемаПроверки { get; }

    public InteractiveCourse(string название, string описание, string автор, decimal цена, int количествоУпражнений, string системаПроверки)
        : base(название, описание, автор, цена)
    {
        КоличествоУпражнений = количествоУпражнений;
        СистемаПроверки = системаПроверки;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine($"Упражнений: {КоличествоУпражнений}, Система проверки: {СистемаПроверки}");
    }
}

class Program
{
    static void Main()
    {
        Course video = new VideoCourse("Видео курс C#", "Программирование на C#", "Иван Иванов", 2500, 20, 15.5);
        Course text = new TextCourse("Текстовый курс Python", "Изучение Python", "Мария Петрова", 1800, 10, 50);
        Course interactive = new InteractiveCourse("Интерактивный курс JavaScript", "Практика JavaScript", "Анна Смирнова", 3000, 25, "Автоматическая проверка");

        video.Display();
        Console.WriteLine();
        text.Display();

        Console.WriteLine();
        interactive.Display();
    }
}

//5 задание 
using System;

public class Animal
{
    public string Вид { get; }
    public int Возраст { get; }
    public string СредаОбитания { get; }
    public string Рацион { get; }

    public Animal(string вид, int возраст, string средаОбитания, string рацион)
    {
        Вид = вид;
        Возраст = возраст;
        СредаОбитания = средаОбитания;
        Рацион = рацион;
    }

    public virtual void Display()
    {
        Console.WriteLine($"Вид: {Вид}, Возраст: {Возраст} лет, Среда обитания: {СредаОбитания}, Рацион: {Рацион}");
    }
}

public class Mammal : Animal
{
    public string ТипМеха { get; }
    public int ПродолжительностьБеременности { get; }

    public Mammal(string вид, int возраст, string средаОбитания, string рацион, string типМеха, int продолжительностьБеременности)
        : base(вид, возраст, средаОбитания, рацион)
    {
        ТипМеха = типМеха;
        ПродолжительностьБеременности = продолжительностьБеременности;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine($"Тип меха: {ТипМеха}, Продолжительность беременности: {ПродолжительностьБеременности} дней");
    }
}

public class Bird : Animal
{
    public double РазмахКрыльев { get; }
    public string ТипГнездования { get; }

    public Bird(string вид, int возраст, string средаОбитания, string рацион, double размахКрыльев, string типГнездования)
        : base(вид, возраст, средаОбитания, рацион)
    {
        РазмахКрыльев = размахКрыльев;
        ТипГнездования = типГнездования;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine($"Размах крыльев: {РазмахКрыльев} м, Тип гнездования: {ТипГнездования}");
    }
}

public class Reptile : Animal
{
    public string ТипКожи { get; }
    public double ТемператураСреды { get; }

    public Reptile(string вид, int возраст, string средаОбитания, string рацион, string типКожи, double температураСреды)
        : base(вид, возраст, средаОбитания, рацион)
    {
        ТипКожи = типКожи;
        ТемператураСреды = температураСреды;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine($"Тип кожи: {ТипКожи}, Температура среды: {ТемператураСреды} °C");
    }
}

public class Fish : Animal
{
    public string ТипЧешуи { get; }
    public double ГлубинаОбитания { get; }

    public Fish(string вид, int возраст, string средаОбитания, string рацион, string типЧешуи, double глубинаОбитания)
        : base(вид, возраст, средаОбитания, рацион)
    {
        ТипЧешуи = типЧешуи;
        ГлубинаОбитания = глубинаОбитания;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine($"Тип чешуи: {ТипЧешуи}, Глубина обитания: {ГлубинаОбитания} м");
    }
}

class Program
{
    static void Main()
    {
        Animal mammal = new Mammal("Тигр", 5, "Леса", "Мясо", "Короткий", 105);
        Animal bird = new Bird("Орёл", 3, "Горы", "Птицы и мелкие животные", 2.3, "Гнездится на скалах");
        Animal reptile = new Reptile("Крокодил", 12, "Речные берега", "Рыба", "Чешуйчатая", 28.5);
        Animal fish = new Fish("Сом", 4, "Пресная вода", "Рыбная добыча", "Ганноидная", 15);

        mammal.Display();
        Console.WriteLine();
        bird.Display();
        Console.WriteLine();
        reptile.Display();
        Console.WriteLine();
        fish.Display();
    }
}
