using System.Collections.Generic;
using System.IO;
using System.Text;

string dataDirectory = "data";
string inputPath = Path.Combine(dataDirectory, "scores.txt");
string reportPath = Path.Combine(dataDirectory, "report.txt");
string historyPath = Path.Combine("data", "history.txt");

try
{
    Directory.CreateDirectory(dataDirectory);
    Console.WriteLine($"Входной файл: {Path.GetFullPath(inputPath)}");
    if (!File.Exists(inputPath))
    {
        Console.WriteLine("Входной файл не найден или недоступен");
        return;
    }

    string[] lines = File.ReadAllLines(inputPath, Encoding.UTF8);
    List<int> scores = ParseScores(lines);
    int skipped = lines.Length - scores.Count;
    List<string> report = BuildReport(scores, skipped);

    File.WriteAllLines(reportPath, report, Encoding.UTF8);

    string historyEntry =$"Сохранено: {scores.Count}; пропущено: {skipped}";
    File.AppendAllText(historyPath, historyEntry + Environment.NewLine, Encoding.UTF8);

    Console.WriteLine(">>> Отчёт по файлу <<<");

    foreach(string line in report)
    {
        Console.WriteLine(line);
    }
    Console.WriteLine($"Отчёт сохранен: {Path.GetFullPath(reportPath)}");
    Console.WriteLine($"История дополнена: {Path.GetFullPath(historyPath)}");
}
catch (FileNotFoundException)
{
    Console.WriteLine("Файл для чтения не найден");
}
catch(UnauthorizedAccessException)
{
    Console.WriteLine("нет доступа к файлу или папке");
}
catch (IOException)
{
    Console.WriteLine("Ошибка чтения или записи файла");
}

//вариант 3
string wordsPath = Path.Combine(dataDirectory, "words.txt");
string wordsReportPath = Path.Combine(dataDirectory, "words-report.txt");

if (File.Exists(wordsPath)) {
    string[] wordLines = File.ReadAllLines(wordsPath, Encoding.UTF8);
    Dictionary<string, int> wordCounts = CountWordInLines(wordLines);

    List<string> wordsReport = new List<string>();

    if(wordCounts.Count == 0) {
        wordsReport.Add("Нет слов для анализа");
    }
    else{
        foreach(KeyValuePair<string, int> pair in wordCounts) {
            wordsReport.Add($"{pair.Key}: {pair.Value}");
        }
    }
    File.WriteAllLines(wordsReportPath, wordsReport, Encoding.UTF8);

    Console.WriteLine(">>> Отчёт по частоте слов <<<");
    foreach(string line in wordsReport) {
        Console.WriteLine(line);
    }
    Console.WriteLine("Отчёт по словам сохранен: {Path.GetFullPath(wordsReportPath)}");
}
else {
    Console.WriteLine("Файл words.txt не найден");
}

//метод
int SumScores(List<int> scores) 
{
    int sum = 0;
    foreach (int score in scores)
    {
        sum += score;
    }
    return sum;
}
   
List<string> BuildReport(List<int> scores, int skipped)
{
    List < string>report = new List<string>();
    int sum = SumScores(scores);
    report.Add($"Сохранено: {scores.Count}");
    report.Add($"Пропущено: {skipped}");
    report.Add($"Сумма: {sum}");

    if (scores.Count == 0)
    {
        report.Add("Среднее не вычисляется: список пуст");
        report.Add("Результаты:");
        report.Add("Список пуст");
    }
    else
    {
        double average = (double)sum / scores.Count;
        report.Add($"Среднее : {average}");
        report.Add($"Результаты: ");
        foreach (int score in scores)
        {
            report.Add(score.ToString());
        }
    }
    return report;
}

List<int> ParseScores(string[] lines)
{
    List<int> scores = new List<int>();
    foreach (string line in lines)
    {
        if (int.TryParse(line, out int score) && score >= 0 && score <= 100)
        {
            scores.Add(score);
        }
    }
    return scores;
}

Dictionary<string, int> CountWordInLines(string[] lines){
    Dictionary<string, int> counts = new Dictionary<string, int>();

    foreach(string line in lines) {
        if (line.Trim() == "")
        {
            continue;
        }
        string lowerLine = line.ToLower();
        string[]words = lowerLine.Split(' ');

        foreach( string word in words){
            if (word == ""){
                continue;
            }

            if( counts.ContainsKey(word)){
                counts[word] = counts[word] + 1;
            }
            else {
                counts[word] = 1;
            }
        }
    }
    return counts;
}
