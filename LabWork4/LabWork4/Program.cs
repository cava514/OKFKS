namespace LabWork4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var sets = new Dictionary<string, double[]>
            {
                ["A"] = new double[] { 20, 21, 20, 22, 21, 20, 21, 22, 20, 21, 20, 22 },
                ["B"] = new double[] { 20, 21, 20, 22, 21, 29, 21, 22, 20, 21, 20, 22 }
            };

            foreach (var pair in sets)
            {
                string name = pair.Key;
                double[] data = pair.Value;

                double meanStat = StatisticalFilteredMean(data);
                double meanRange = RangeFilteredMean(data, 15, 30);

                Console.WriteLine($"Набор {name}:");
                Console.WriteLine($"  Алгоритм 1 — статистическая проверка: {meanStat:F2} °C");
                Console.WriteLine($"  Алгоритм 2 — допустимый диапазон:    {meanRange:F2} °C");

                if (Math.Abs(meanStat - meanRange) > 1.0)
                {
                    Console.WriteLine(
                        "  Средние отличаются более чем на 1 °C — " +
                        "в данных присутствуют выбросы.");
                }
                else
                {
                    Console.WriteLine(
                        "  Средние отличаются не более чем на 1 °C.");
                }

                Console.WriteLine();
            }

            var storage = new MirroredStorage(
                primaryDir: "C:\\Users\\221\\students\\.ispp45\\OKFKS\\LabWork4\\LabWork4\\storage\\primary\\",
                mirrorDir: "C:\\Users\\221\\students\\.ispp45\\OKFKS\\LabWork4\\LabWork4\\storage\\mirror\\");

            bool saved = storage.AddFile("C:\\Users\\221\\students\\.ispp45\\OKFKS\\LabWork4\\LabWork4\\data.bin");

            Console.WriteLine(saved
                ? "Файл сохранён и обе копии проверены."
                : "Ошибка проверки одной или обеих копий.");

            bool extracted = storage.TryGetFile(
                "data.bin",
                "output/data.bin");

            Console.WriteLine(extracted
                ? "Получена валидная копия файла."
                : "Валидная копия не найдена.");
        }

        static double StatisticalFilteredMean(double[] x)
        {
            int n = x.Length;
            double mean = x.Average();

            double sigma = Math.Sqrt(
                x.Sum(v => (v - mean) * (v - mean)) / n);

            if (sigma == 0)
                return mean;

            double[] filtered = x
                .Where(v => Math.Abs(v - mean) <= 2 * sigma)
                .ToArray();

            if (filtered.Length == 0)
                return mean;

            return filtered.Average();
        }

        static double RangeFilteredMean(double[] x, double min, double max)
        {
            double[] filtered = x
                .Where(v => v >= min && v <= max)
                .ToArray();

            return filtered.Length == 0
                ? double.NaN
                : filtered.Average();
        }
    }
}
