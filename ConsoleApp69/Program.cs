using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        // Настройка кодировки для корректного ввода и вывода кириллицы
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        int mainChoice = -1;

        while (mainChoice != 0)
        {
            Console.WriteLine("\n=== ВЫБЕРИТЕ ЗАДАНИЕ ===");
            Console.WriteLine("1. Задание 1 — Список чисел (List<int>)");
            Console.WriteLine("2. Задание 2 — Телефонная книга (Dictionary)");
            Console.WriteLine("3. Задание 3 — Система обслуживания клиентов (Queue и Stack)");
            Console.WriteLine("0. Выход из программы");
            Console.Write("Введите номер задания: ");

            if (!int.TryParse(Console.ReadLine(), out mainChoice))
            {
                mainChoice = -1;
            }

            switch (mainChoice)
            {
                case 1:
                    Task1();
                    break;
                case 2:
                    Task2();
                    break;
                case 3:
                    Task3();
                    break;
                case 0:
                    Console.WriteLine("Программа завершена.");
                    break;
                default:
                    Console.WriteLine("Неверный выбор! Введите число от 0 до 3.");
                    break;
            }
        }
    }

    static void Task1()
    {
        List<int> numbers = new List<int>();
        Console.WriteLine("\n--- Задание 1: Список чисел ---");
        Console.WriteLine("Введите 10 целых чисел:");

        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Число {i + 1}: ");
            int x;
            while (!int.TryParse(Console.ReadLine(), out x))
            {
                Console.Write("Ошибка! Введите корректное целое число: ");
            }
            numbers.Add(x);
        }

        Console.Write("\nИсходный список: ");
        foreach (int num in numbers)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine();

        int max = numbers[0];
        int min = numbers[0];
        int sum = 0;

        foreach (int num in numbers)
        {
            if (num > max) max = num;
            if (num < min) min = num;
            sum += num;
        }

        double average = (double)sum / numbers.Count;

        Console.WriteLine($"Максимум: {max}");
        Console.WriteLine($"Минимум: {min}");
        Console.WriteLine($"Сумма: {sum}");
        Console.WriteLine($"Среднее арифметическое: {average:F2}");
    }

    static void Task2()
    {
        // Словарь создается ДО цикла while, чтобы данные сохранялись между действиями.
        // StringComparer.OrdinalIgnoreCase позволяет искать имена без учета регистра (Иван = иван).
        Dictionary<string, string> phoneBook = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine("\n--- Задание 2: Телефонная книга ---");
            Console.WriteLine("1. Добавить контакт");
            Console.WriteLine("2. Удалить контакт");
            Console.WriteLine("3. Найти контакт по имени");
            Console.WriteLine("4. Изменить номер телефона");
            Console.WriteLine("5. Вывести все контакты");
            Console.WriteLine("0. Выйти из программы (в главное меню)");
            Console.Write("Выберите действие: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                choice = -1;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Введите имя контакта: ");
                    string addName = Console.ReadLine()?.Trim();

                    if (string.IsNullOrEmpty(addName))
                    {
                        Console.WriteLine("Ошибка: имя не может быть пустым.");
                    }
                    else if (phoneBook.ContainsKey(addName))
                    {
                        Console.WriteLine("Контакт с таким именем уже существует.");
                    }
                    else
                    {
                        Console.Write("Введите номер телефона: ");
                        string addPhone = Console.ReadLine()?.Trim();
                        phoneBook.Add(addName, addPhone ?? "");
                        Console.WriteLine($"Контакт '{addName}' успешно добавлен.");
                    }
                    break;

                case 2:
                    Console.Write("Введите имя контакта для удаления: ");
                    string removeName = Console.ReadLine()?.Trim();

                    if (!string.IsNullOrEmpty(removeName) && phoneBook.Remove(removeName))
                    {
                        Console.WriteLine("Контакт успешно удален.");
                    }
                    else
                    {
                        Console.WriteLine("Контакт не найден.");
                    }
                    break;

                case 3:
                    Console.Write("Введите имя для поиска: ");
                    string searchName = Console.ReadLine()?.Trim();

                    if (!string.IsNullOrEmpty(searchName) && phoneBook.TryGetValue(searchName, out string foundPhone))
                    {
                        Console.WriteLine($"Найден контакт -> {searchName}: {foundPhone}");
                    }
                    else
                    {
                        Console.WriteLine("Контакт не найден.");
                    }
                    break;

                case 4:
                    Console.Write("Введите имя контакта для изменения номера: ");
                    string editName = Console.ReadLine()?.Trim();

                    if (!string.IsNullOrEmpty(editName) && phoneBook.ContainsKey(editName))
                    {
                        Console.Write("Введите новый номер телефона: ");
                        string newPhone = Console.ReadLine()?.Trim();
                        phoneBook[editName] = newPhone ?? "";
                        Console.WriteLine("Номер телефона обновлен.");
                    }
                    else
                    {
                        Console.WriteLine("Контакт не найден.");
                    }
                    break;

                case 5:
                    if (phoneBook.Count == 0)
                    {
                        Console.WriteLine("Телефонная книга пуста.");
                    }
                    else
                    {
                        Console.WriteLine("\nСписок всех контактов:");
                        foreach (var contact in phoneBook)
                        {
                            Console.WriteLine($"- {contact.Key}: {contact.Value}");
                        }
                    }
                    break;

                case 0:
                    Console.WriteLine("Возврат в главное меню...");
                    break;

                default:
                    Console.WriteLine("Неверный выбор! Введите число от 0 до 5.");
                    break;
            }
        }
    }

    static void Task3()
    {
        Queue<string> clientQueue = new Queue<string>();
        Stack<string> servedHistory = new Stack<string>();
        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine("\n--- Задание 3: Система обслуживания клиентов ---");
            Console.WriteLine("1. Добавить клиента в очередь");
            Console.WriteLine("2. Обслужить следующего клиента");
            Console.WriteLine("3. Показать текущую очередь");
            Console.WriteLine("4. Показать историю обслуженных (последний сверху)");
            Console.WriteLine("0. Выйти в главное меню");
            Console.Write("Выберите действие: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                choice = -1;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Введите имя клиента: ");
                    string client = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrEmpty(client))
                    {
                        clientQueue.Enqueue(client);
                        Console.WriteLine($"Клиент '{client}' добавлен в очередь.");
                    }
                    break;

                case 2:
                    if (clientQueue.Count > 0)
                    {
                        string served = clientQueue.Dequeue();
                        servedHistory.Push(served);
                        Console.WriteLine($"Клиент '{served}' обслужен.");
                    }
                    else
                    {
                        Console.WriteLine("Очередь пуста.");
                    }
                    break;

                case 3:
                    Console.WriteLine(clientQueue.Count == 0
                        ? "Очередь пуста."
                        : "В очереди: " + string.Join(", ", clientQueue));
                    break;

                case 4:
                    Console.WriteLine(servedHistory.Count == 0
                        ? "История пуста."
                        : "Обслужены (от последнего к первому): " + string.Join(", ", servedHistory));
                    break;

                case 0:
                    Console.WriteLine("Возврат в главное меню...");
                    break;

                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }
}
