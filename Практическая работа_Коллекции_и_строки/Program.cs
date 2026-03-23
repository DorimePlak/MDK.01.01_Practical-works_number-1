using System;
using System.Collections.Generic;
using System.Linq;

namespace Практическая.работа_Коллекции
{
    class Comment
    {
        public string Author { get; set; }
        public string Text { get; set; }
        public DateTime Date { get; set; }

        public Comment(string author, string text)
        {
            Author = author;
            Text = text;
            Date = DateTime.Now;
        }

        public int GetWordCount()
        {
            if (string.IsNullOrWhiteSpace(Text)) return 0;
            return Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public string GetFormattedPreview()
        {
            string processed = Text.Replace("плохое_слово", "***");

            if (processed.Contains("важно"))
            {
                processed = processed.ToUpper();
            }

            return processed.Length > 10
                ? processed.Substring(0, 10) + "..."
                : processed.ToLower();
        }
    }

    class Program_15
    {
        static void Main(string[] args)
        {

            List<Comment> comments = new List<Comment>
            {
                new Comment("Ivan", "Это отличный пост про программирование"),
                new Comment("Anna", "Очень важно: обратите внимание на этот код"),
                new Comment("Ivan", "Согласен с предыдущим оратором")
            };

            string searchName = "Ivan";
            Console.WriteLine($"Комментарии автора {searchName}:");

            foreach (var c in comments)
            {
                if (c.Author.Equals(searchName, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"- {c.Text} (Слов: {c.GetWordCount()})");
                }
            }

            Console.WriteLine($"\nВсего комментариев в системе: {comments.Count}");

            Console.WriteLine($"Превью последнего комментария: {comments[1].GetFormattedPreview()}");
        }
    }
} // Задание номер 15


// Тема: Комментарии
// Класс Comment: Author, Text, Date
// Коллекция: List<Comment>
// Методы: Поиск комментариев по автору, Подсчёт комментариев
// Строки: Подсчёт количества слов в тексте
