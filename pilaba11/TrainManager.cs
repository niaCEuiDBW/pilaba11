using pilaba11;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json; 

namespace pilaba11
{
    public class TrainManager
    {
        public List<Train> Trains { get; private set; }

        public TrainManager()
        {
            Trains = new List<Train>();
        }

        public void AddTrain(Train train)
        {
            Trains.Add(train);
        }

        public void SortByNumber()
        {
            Trains.Sort((t1, t2) => t1.TrainNumber.CompareTo(t2.TrainNumber));
        }

        public void SortByDestination()
        {
            Trains.Sort((t1, t2) => t1.Destination.CompareTo(t2.Destination));
        }

        public Train FindByNumber(int number)
        {
            foreach (var train in Trains)
            {
                if (train.TrainNumber == number)
                    return train;
            }
            return null;
        }


        public void SaveToFile(string filePath)
        {

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(Trains, options);
            File.WriteAllText(filePath, jsonString, System.Text.Encoding.UTF8);
        }

    
        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath)) return;

            string jsonString = File.ReadAllText(filePath, System.Text.Encoding.UTF8);

            try
            {
                List<Train> loadedList = JsonSerializer.Deserialize<List<Train>>(jsonString);
                if (loadedList != null)
                {
                    foreach (var train in loadedList)
                    {
                        Trains.Add(train);
                    }
                }
            }
            catch
            {
               
            }
        }

        public static string RunSelfTests()
        {
            System.Text.StringBuilder report = new System.Text.StringBuilder();
            report.AppendLine("=== РЕЗУЛЬТАТЫ МОДУЛЬНОГО ТЕСТИРОВАНИЯ ===\n");

            TrainManager tm = new TrainManager();
            tm.AddTrain(new Train("Москва", 101, "12:00"));
            tm.AddTrain(new Train("Минск", 205, "18:30"));

            Train found = tm.FindByNumber(205);
            report.AppendLine(found != null && found.Destination == "Минск"
                ? "Тест 1 (Поиск по номеру): ПРОЙДЕН"
                : "Тест 1 (Поиск по номеру): СБОЙ");

            tm.SortByNumber();
            report.AppendLine(tm.Trains[0].TrainNumber == 101
                ? "Тест 2 (Сортировка по номерам): ПРОЙДЕН"
                : "Тест 2 (Сортировка по номерам): СБОЙ");

            tm.SortByDestination();
            report.AppendLine(tm.Trains[0].Destination == "Минск"
                ? "Тест 3 (Сортировка по дестинации): ПРОЙДЕН"
                : "Тест 3 (Сортировка по дестинации): СБОЙ");

            return report.ToString();
        }
    }
}