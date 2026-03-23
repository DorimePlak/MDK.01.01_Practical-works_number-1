using System;
using System.Collections.Generic;

namespace Практическая.работа_Классы
{

    public interface IAcceptable { void Accept(); } //можно принять
    public interface ITrackable { void UpdateProgress(); } //отслеживает прогресс
    public interface IRewardable { void GiveReward(); } //даёт награду
    public interface ITimeLimited { bool IsExpired(); } //имеет ограничение по времени


    public abstract class Quest : IAcceptable, IRewardable
    {
        public string Title { get; protected set; }
        public bool IsCompleted { get; protected set; } 

        protected Quest(string title) => Title = title;

        public abstract void Accept();
        public virtual void GiveReward() => Console.WriteLine($"Награда за '{Title}' получена!");
    }

    public class MainQuest : Quest, ITrackable
    {
        public MainQuest(string title) : base(title) { }

        public override void Accept() => Console.WriteLine($"[Сюжет] Начало главы: {Title}");
        public void UpdateProgress() => Console.WriteLine($"Прогресс сюжета '{Title}' обновлен.");
    }

    public class DailyQuest : Quest, ITrackable, ITimeLimited
    {
        public DailyQuest(string title) : base(title) { }

        public override void Accept() => Console.WriteLine($"[Ежедневное] Взято задание: {Title}");
        public void UpdateProgress() => Console.WriteLine($"Выполнение целей дня для '{Title}'.");
        public bool IsExpired() => false;
    }

    public class EventQuest : Quest, ITimeLimited
    {
        public EventQuest(string title) : base(title) { }

        public override void Accept() => Console.WriteLine($"[Событие] Участие в ивенте: {Title}");
        public bool IsExpired() => true;
    }

    class Program_15
    {
        static void Main()
        {
            List<Quest> questLog = new List<Quest>
            {
                new MainQuest("Спасение королевства"),
                new DailyQuest("Собрать 10 трав"),
                new EventQuest("Новогодний марафон")
            };

            Console.WriteLine("__Список активных квестов__");
            foreach (var quest in questLog)
            {
                quest.Accept();

                if (quest is ITrackable trackable)
                    trackable.UpdateProgress();

                if (quest is ITimeLimited timed && timed.IsExpired())
                    Console.WriteLine($"! Квест '{quest.Title}' просрочен.");

                quest.GiveReward();
                Console.WriteLine();
            }
        }
    }
} // Задание номер 15 


//Создайте систему квестов с интерфейсами:

//Реализуйте классы: основной квест, побочный квест, ежедневное задание, событийный квест, повторяемый квест.