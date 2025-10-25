namespace Модуль_6
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    namespace Модуль_6
    {
        public class SimpleTaskRepository
        {
            private string filePath = "tasks.json";
            private List<Task> tasks;
            private int nextId;

            public SimpleTaskRepository()
            {
                tasks = LoadTasks();
                nextId = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
            }

            public void AddTask(Task task)
            {
                task.Id = nextId++;
                task.CreatedDate = DateTime.Now;
                tasks.Add(task);
                SaveTasks();
            }

            public void DeleteTask(int id)
            {
                var task = tasks.FirstOrDefault(t => t.Id == id);
                if (task != null)
                {
                    tasks.Remove(task);
                    SaveTasks();
                }
            }

            public void UpdateTask(Task updatedTask)
            {
                var existingTask = tasks.FirstOrDefault(t => t.Id == updatedTask.Id);
                if (existingTask != null)
                {
                    existingTask.Title = updatedTask.Title;
                    existingTask.Description = updatedTask.Description;
                    existingTask.IsCompleted = updatedTask.IsCompleted;
                    SaveTasks();
                }
            }

            public List<Task> GetAllTasks()
            {
                return tasks.OrderBy(t => t.Id).ToList();
            }

            public Task GetTaskById(int id)
            {
                return tasks.FirstOrDefault(t => t.Id == id);
            }

            private List<Task> LoadTasks()
            {
                if (!File.Exists(filePath))
                    return new List<Task>();

                try
                {
                    var json = File.ReadAllText(filePath, Encoding.UTF8);
                    return SimpleJsonSerializer.Deserialize<List<Task>>(json) ?? new List<Task>();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка загрузки задач: {ex.Message}");
                    return new List<Task>();
                }
            }

            private void SaveTasks()
            {
                try
                {
                    var json = SimpleJsonSerializer.Serialize(tasks);
                    File.WriteAllText(filePath, json, Encoding.UTF8);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка сохранения задач: {ex.Message}");
                }
            }
        }

        public static class SimpleJsonSerializer
        {
            public static string Serialize(object obj)
            {
                if (obj == null) return "null";

                if (obj is string str)
                {
                    return "\"" + EscapeString(str) + "\"";
                }

                if (obj is bool b)
                {
                    return b ? "true" : "false";
                }

                if (obj is int || obj is long || obj is double || obj is float || obj is decimal)
                {
                    return obj.ToString();
                }

                if (obj is DateTime date)
                {
                    return "\"" + date.ToString("yyyy-MM-ddTHH:mm:ss") + "\"";
                }

                if (obj is System.Collections.IEnumerable enumerable && !(obj is string))
                {
                    var items = new List<string>();
                    foreach (var item in enumerable)
                    {
                        items.Add(Serialize(item));
                    }
                    return "[" + string.Join(",", items) + "]";
                }

                var properties = new List<string>();
                var type = obj.GetType();
                foreach (var prop in type.GetProperties())
                {
                    if (prop.CanRead)
                    {
                        var value = prop.GetValue(obj);
                        properties.Add($"\"{prop.Name}\":{Serialize(value)}");
                    }
                }
                return "{" + string.Join(",", properties) + "}";
            }

            public static T Deserialize<T>(string json)
            {
                return (T)Deserialize(json, typeof(T));
            }

            private static object Deserialize(string json, Type type)
            {
                if (string.IsNullOrWhiteSpace(json)) return null;

                json = json.Trim();

                if (json == "null") return null;

                if (type == typeof(string))
                {
                    return UnescapeString(json.Trim('"'));
                }

                if (type == typeof(bool))
                {
                    return json == "true";
                }

                if (type == typeof(int))
                {
                    return int.Parse(json);
                }

                if (type == typeof(DateTime))
                {
                    return DateTime.Parse(UnescapeString(json.Trim('"')));
                }

                if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
                {
                    var itemType = type.GetGenericArguments()[0];
                    var list = (System.Collections.IList)Activator.CreateInstance(type);

                    if (json.StartsWith("[") && json.EndsWith("]"))
                    {
                        json = json.Substring(1, json.Length - 2);
                        var items = SplitJsonArray(json);
                        foreach (var item in items)
                        {
                            list.Add(Deserialize(item, itemType));
                        }
                    }
                    return list;
                }

                if (json.StartsWith("{") && json.EndsWith("}"))
                {
                    json = json.Substring(1, json.Length - 2);
                    var obj = Activator.CreateInstance(type);
                    var properties = type.GetProperties();

                    var pairs = SplitJsonObject(json);
                    foreach (var pair in pairs)
                    {
                        var colonIndex = pair.IndexOf(':');
                        if (colonIndex > 0)
                        {
                            var propName = UnescapeString(pair.Substring(0, colonIndex).Trim().Trim('"'));
                            var propValue = pair.Substring(colonIndex + 1).Trim();

                            var prop = properties.FirstOrDefault(p =>
                                string.Equals(p.Name, propName, StringComparison.OrdinalIgnoreCase));
                            if (prop != null && prop.CanWrite)
                            {
                                prop.SetValue(obj, Deserialize(propValue, prop.PropertyType));
                            }
                        }
                    }
                    return obj;
                }

                return null;
            }

            private static string EscapeString(string str)
            {
                return str.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");
            }

            private static string UnescapeString(string str)
            {
                return str.Replace("\\\"", "\"").Replace("\\\\", "\\").Replace("\\n", "\n").Replace("\\r", "\r").Replace("\\t", "\t");
            }

            private static List<string> SplitJsonArray(string json)
            {
                var result = new List<string>();
                var current = new StringBuilder();
                var depth = 0;
                var inString = false;

                foreach (char c in json)
                {
                    if (c == '"' && (current.Length == 0 || current[current.Length - 1] != '\\'))
                    {
                        inString = !inString;
                    }

                    if (!inString)
                    {
                        if (c == '{' || c == '[') depth++;
                        if (c == '}' || c == ']') depth--;
                    }

                    if (c == ',' && depth == 0 && !inString)
                    {
                        result.Add(current.ToString().Trim());
                        current.Clear();
                    }
                    else
                    {
                        current.Append(c);
                    }
                }

                if (current.Length > 0)
                {
                    result.Add(current.ToString().Trim());
                }

                return result;
            }

            private static List<string> SplitJsonObject(string json)
            {
                return SplitJsonArray(json);
            }
        }
    }
}