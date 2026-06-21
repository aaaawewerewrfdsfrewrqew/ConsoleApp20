using System;
using System.Collections;
using System.Collections.Generic;

namespace ConsoleApp20
{
    class Utils
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }

    public class MyStack<T>
    {
        private List<T> items = new List<T>();

        public int Count
        {
            get { return items.Count; }
        }

        public void Push(T item)
        {
            items.Add(item);
        }

        public T Pop()
        {
            if (Count == 0)
                throw new InvalidOperationException("Стек порожній!");

            T item = items[Count - 1];
            items.RemoveAt(Count - 1);

            return item;
        }

        public T Peek()
        {
            if (Count == 0)
                throw new InvalidOperationException("Стек порожній!");

            return items[Count - 1];
        }
    }

    public abstract class SeaCreature
    {
        public string Name { get; set; }

        protected SeaCreature(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return $"{GetType().Name}: {Name}";
        }
    }

    public class Shark : SeaCreature
    {
        public Shark(string name) : base(name) { }
    }

    public class Dolphin : SeaCreature
    {
        public Dolphin(string name) : base(name) { }
    }

    public class Octopus : SeaCreature
    {
        public Octopus(string name) : base(name) { }
    }

    public class Oceanarium : IEnumerable<SeaCreature>
    {
        private List<SeaCreature> creatures = new List<SeaCreature>();

        public void AddCreature(SeaCreature creature)
        {
            creatures.Add(creature);
        }

        public IEnumerator<SeaCreature> GetEnumerator()
        {
            return creatures.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class EmployeeManager
    {
        private Dictionary<string, string> employees =
            new Dictionary<string, string>();

        public void AddEmployee(string login, string password)
        {
            employees[login] = password;
        }

        public void RemoveEmployee(string login)
        {
            employees.Remove(login);
        }

        public void UpdateEmployee(string login, string newPassword)
        {
            if (employees.ContainsKey(login))
            {
                employees[login] = newPassword;
            }
        }

        public string GetPassword(string login)
        {
            if (employees.ContainsKey(login))
                return employees[login];

            return "Логін не знайдено";
        }

        public void ShowAll()
        {
            foreach (var employee in employees)
            {
                Console.WriteLine($"Логін: {employee.Key}, Пароль: {employee.Value}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Завдання 1 ===");

            int a = 10;
            int b = 20;

            Console.WriteLine($"До обміну: a = {a}, b = {b}");

            Utils.Swap(ref a, ref b);

            Console.WriteLine($"Після обміну: a = {a}, b = {b}");

            Console.WriteLine("\n=== Завдання 2 ===");

            MyStack<int> stack = new MyStack<int>();

            stack.Push(100);
            stack.Push(200);
            stack.Push(300);

            Console.WriteLine($"Кількість елементів: {stack.Count}");
            Console.WriteLine($"Верхній елемент: {stack.Peek()}");
            Console.WriteLine($"Видалено: {stack.Pop()}");
            Console.WriteLine($"Кількість після видалення: {stack.Count}");

            Console.WriteLine("\n=== Завдання 3 ===");

            Oceanarium oceanarium = new Oceanarium();

            oceanarium.AddCreature(new Shark("Біла акула"));
            oceanarium.AddCreature(new Dolphin("Фліппер"));
            oceanarium.AddCreature(new Octopus("Оскар"));

            foreach (SeaCreature creature in oceanarium)
            {
                Console.WriteLine(creature);
            }

            Console.WriteLine("\n=== Завдання 4 ===");

            EmployeeManager manager = new EmployeeManager();

            manager.AddEmployee("admin", "12345");
            manager.AddEmployee("user1", "qwerty");

            Console.WriteLine("Список співробітників:");
            manager.ShowAll();

            Console.WriteLine($"\nПароль для admin: {manager.GetPassword("admin")}");

            manager.UpdateEmployee("admin", "newpass");

            Console.WriteLine($"\nНовий пароль для admin: {manager.GetPassword("admin")}");

            manager.RemoveEmployee("user1");

            Console.WriteLine("\nПісля видалення user1:");
            manager.ShowAll();
        }
    }
}