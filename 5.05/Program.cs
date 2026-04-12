using System;
using System.Collections.Generic;
using System.Linq;

namespace MovieShowApp
{
    // Структура "Показ фильма"
    struct MovieShow
    {
        public string Title { get; set; }
        public string Hall { get; set; }
        public DateTime DateTime { get; set; }
        public int SeatCount { get; set; }
        public decimal TicketPrice { get; set; }

        // Свойство Info
        public string Info =>
            $"Фильм: {Title}\nЗал: {Hall}\nДата/время: {DateTime}\nМест: {SeatCount}\nЦена билета: {TicketPrice:C}";

        // Метод для расчёта выручки
        public decimal CalculateRevenue(int? actualVisitors = null)
        {
            int visitors = actualVisitors ?? SeatCount;
            return visitors * TicketPrice;
        }
    }

    class Program
    {
        static void Main()
        {
            List<MovieShow> shows = new List<MovieShow>
            {
                new MovieShow { Title = "Inception", Hall = "A", DateTime = new DateTime(2025,4,15,19,0,0), SeatCount = 100, TicketPrice = 10m },
                new MovieShow { Title = "Titanic", Hall = "B", DateTime = new DateTime(2025,4,16,20,0,0), SeatCount = 80, TicketPrice = 12m },
                new MovieShow { Title = "Avatar", Hall = "C", DateTime = new DateTime(2025,4,17,18,30,0), SeatCount = 120, TicketPrice = 15m },
                new MovieShow { Title = "Gladiator", Hall = "A", DateTime = new DateTime(2025,4,18,21,0,0), SeatCount = 90, TicketPrice = 11m },
                new MovieShow { Title = "Interstellar", Hall = "B", DateTime = new DateTime(2025,4,19,17,0,0), SeatCount = 110, TicketPrice = 13m }
            };

            // Добавление нового показа с клавиатуры
            Console.WriteLine("Введите данные нового показа:");
            Console.Write("Название фильма: ");
            string title = Console.ReadLine();
            Console.Write("Зал: ");
            string hall = Console.ReadLine();
            Console.Write("Дата и время (гггг-мм-дд чч:мм): ");
            DateTime dateTime = DateTime.Parse(Console.ReadLine());
            Console.Write("Количество мест: ");
            int seats = int.Parse(Console.ReadLine());
            Console.Write("Стоимость билета: ");
            decimal price = decimal.Parse(Console.ReadLine());

            shows.Add(new MovieShow { Title = title, Hall = hall, DateTime = dateTime, SeatCount = seats, TicketPrice = price });

            // Сортировка по названию
            var sorted = shows.OrderBy(s => s.Title).ToList();
            Console.WriteLine("\nОтсортированный список по названию:");
            foreach (var show in sorted)
                Console.WriteLine($"{show.Title} - {show.DateTime}");

            // Поиск и удаление по названию и дате+времени
            Console.Write("\nВведите название фильма для удаления: ");
            string delTitle = Console.ReadLine();
            Console.Write("Введите дату и время (гггг-мм-дд чч:мм): ");
            DateTime delDateTime = DateTime.Parse(Console.ReadLine());

            var toRemove = shows.FirstOrDefault(s => s.Title.Equals(delTitle, StringComparison.OrdinalIgnoreCase) && s.DateTime == delDateTime);
            if (toRemove.Title != null)
            {
                shows.Remove(toRemove);
                Console.WriteLine("Запись удалена.");
            }
            else
                Console.WriteLine("Запись не найдена.");
        }
    }
}