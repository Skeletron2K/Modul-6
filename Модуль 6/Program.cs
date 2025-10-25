using System;
using System.Linq;

namespace Модуль_6
{
    class Program
    {
        private static JsonTaskRepository repository = new JsonTaskRepository();

        static void Main(string[] args)
        {
            ShowMenu();
        }

        private static void ShowMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== СИСТЕМА УЧЕТА ЗАДАЧ ===");
                Console.WriteLine("1. Добавить задачу");
                Console.WriteLine("2. Удалить задачу");
                Console.WriteLine("3. Редактировать задачу");
                Console.WriteLine("4. Показать все задачи");
                Console.WriteLine("5. Поиск задач");
                Console.WriteLine("6. Выход");
                Console.Write("Выберите действие: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddTask();
                        break;
                    case "2":
                        DeleteTask();
                        break;
                    case "3":
                        UpdateTask();
                        break;
                    case "4":
                        ShowAllTasks();
                        break;
                    case "5":
                        SearchTasks();
                        break;
                    case "6":
                        Console.WriteLine("Выход из программы...");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void AddTask()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ НОВОЙ ЗАДАЧИ ===");

            Console.Write("Введите название задачи: ");
            var title = Console.ReadLine();

            Console.Write("Введите описание задачи: ");
            var description = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Ошибка: название задачи не может быть пустым!");
            }
            else
            {
                repository.AddTask(new Task
                {
                    Title = title,
                    Description = description,
                    IsCompleted = false
                });

                Console.WriteLine("Задача успешно добавлена!");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private static void DeleteTask()
        {
            Console.Clear();
            Console.WriteLine("=== УДАЛЕНИЕ ЗАДАЧИ ===");

            Console.Write("Введите ID задачи для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var task = repository.GetTaskById(id);
                if (task != null)
                {
                    Console.WriteLine($"Вы действительно хотите удалить задачу: \"{task.Title}\"? (y/n)");
                    var confirm = Console.ReadLine();

                    if (confirm?.ToLower() == "y")
                    {
                        repository.DeleteTask(id);
                        Console.WriteLine("Задача успешно удалена!");
                    }
                    else
                    {
                        Console.WriteLine("Удаление отменено.");
                    }
                }
                else
                {
                    Console.WriteLine($"Задача с ID {id} не найдена.");
                }
            }
            else
            {
                Console.WriteLine("Неверный формат ID.");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private static void UpdateTask()
        {
            Console.Clear();
            Console.WriteLine("=== РЕДАКТИРОВАНИЕ ЗАДАЧИ ===");

            Console.Write("Введите ID задачи для редактирования: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var task = repository.GetTaskById(id);
                if (task != null)
                {
                    Console.WriteLine($"Текущее название: {task.Title}");
                    Console.Write("Новое название (оставьте пустым чтобы не менять): ");
                    var newTitle = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newTitle))
                        task.Title = newTitle;

                    Console.WriteLine($"Текущее описание: {task.Description}");
                    Console.Write("Новое описание (оставьте пустым чтобы не менять): ");
                    var newDescription = Console.ReadLine();
                    if (newDescription != null)
                        task.Description = newDescription;

                    Console.WriteLine($"Текущий статус: {(task.IsCompleted ? "Завершена" : "Активная")}");
                    Console.Write("Завершена? (y/n, оставьте пустым чтобы не менять): ");
                    var completedInput = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(completedInput))
                        task.IsCompleted = completedInput.ToLower() == "y";

                    repository.UpdateTask(task);
                    Console.WriteLine("Задача успешно обновлена!");
                }
                else
                {
                    Console.WriteLine($"Задача с ID {id} не найдена.");
                }
            }
            else
            {
                Console.WriteLine("Неверный формат ID.");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private static void ShowAllTasks()
        {
            Console.Clear();
            Console.WriteLine("=== ВСЕ ЗАДАЧИ ===");

            var tasks = repository.GetAllTasks();

            if (!tasks.Any())
            {
                Console.WriteLine("Задачи не найдены.");
            }
            else
            {
                foreach (var task in tasks)
                {
                    Console.WriteLine($"ID: {task.Id}");
                    Console.WriteLine($"Название: {task.Title}");
                    Console.WriteLine($"Описание: {task.Description ?? "нет описания"}");
                    Console.WriteLine($"Создана: {task.CreatedDate:dd.MM.yyyy HH:mm}");
                    Console.WriteLine($"Статус: {(task.IsCompleted ? "Завершена" : "Активная")}");
                    Console.WriteLine(new string('-', 40));
                }

                Console.WriteLine($"Всего задач: {tasks.Count}");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private static void SearchTasks()
        {
            Console.Clear();
            Console.WriteLine("=== ПОИСК ЗАДАЧ ===");
            Console.Write("Введите текст для поиска (название или описание): ");
            var searchText = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                Console.WriteLine("Текст для поиска не может быть пустым!");
            }
            else
            {
                var tasks = repository.GetAllTasks()
                    .Where(t => t.Title.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                               (t.Description != null && t.Description.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0))
                    .ToList();

                if (!tasks.Any())
                {
                    Console.WriteLine("Задачи по вашему запросу не найдены.");
                }
                else
                {
                    Console.WriteLine($"Найдено задач: {tasks.Count}");
                    foreach (var task in tasks)
                    {
                        Console.WriteLine($"ID: {task.Id}");
                        Console.WriteLine($"Название: {task.Title}");
                        Console.WriteLine($"Описание: {task.Description ?? "нет описания"}");
                        Console.WriteLine($"Статус: {(task.IsCompleted ? "Завершена" : "Активная")}");
                        Console.WriteLine(new string('-', 30));
                    }
                }
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}