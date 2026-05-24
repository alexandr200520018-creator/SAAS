using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;

namespace DecisionMakingApp;

public sealed class HistoryStore
{
    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    private readonly string _baseFolder;
    private readonly string _historyPath;
    private readonly string _reportsFolder;

    public HistoryStore()
    {
        _baseFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DecisionMakingApp");
        _historyPath = Path.Combine(_baseFolder, "history.json");
        _reportsFolder = Path.Combine(_baseFolder, "Reports");
        Directory.CreateDirectory(_baseFolder);
        Directory.CreateDirectory(_reportsFolder);
    }

    public IReadOnlyList<RunHistoryItem> GetRuns()
    {
        if (!File.Exists(_historyPath))
            return new List<RunHistoryItem>();

        var json = File.ReadAllText(_historyPath, Encoding.UTF8);
        var list = JsonSerializer.Deserialize<List<RunHistoryItem>>(json, _jsonOptions);
        return list ?? new List<RunHistoryItem>();
    }

    public RunHistoryItem SaveRun(MethodType method, string title, string summaryText, string htmlReport, string structureJson, string numericDataJson, string resultJson)
    {
        var runs = GetRuns().ToList();
        var nextId = runs.Count == 0 ? 1 : runs.Max(x => x.Id) + 1;
        var reportPath = Path.Combine(_reportsFolder, $"run_{nextId}_{DateTime.Now:yyyyMMdd_HHmmss}.html");
        File.WriteAllText(reportPath, htmlReport, Encoding.UTF8);

        var item = new RunHistoryItem
        {
            Id = nextId,
            Method = method,
            Title = title,
            CreatedAt = DateTime.Now,
            SummaryText = summaryText,
            ReportPath = reportPath,
            StructureJson = structureJson,
            NumericDataJson = numericDataJson,
            ResultJson = resultJson
        };

        runs.Insert(0, item);
        File.WriteAllText(_historyPath, JsonSerializer.Serialize(runs, _jsonOptions), Encoding.UTF8);
        return item;
    }

    public static void OpenReport(RunHistoryItem item)
    {
        if (File.Exists(item.ReportPath))
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = item.ReportPath,
                UseShellExecute = true
            });
        }
        else
        {
            MessageBox.Show("Файл отчёта не найден: " + item.ReportPath, "Отчёт", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

public static class HtmlReportBuilder
{
    public static string BuildAhp(AhpProblem problem, AhpResult result)
    {
        var sb = new StringBuilder();
        AppendCard(sb, "<h1>Отчёт по методу анализа иерархий</h1>" +
                       "<p><strong>Название задачи:</strong> " + E(problem.Title) + "</p>" +
                       "<p><strong>Цель:</strong> " + E(problem.Goal) + "</p>" +
                       "<p><strong>Лучшая альтернатива:</strong> " + E(result.BestAlternative) + "</p>");

        AppendCard(sb, "<h2>Вывод</h2><p>" + E(result.Conclusion) + "</p>");

        sb.AppendLine("<div class='card'><h2>Итоговые веса критериев</h2><ul>");
        for (var i = 0; i < problem.Criteria.Length; i++)
            sb.AppendLine("<li>" + E(problem.Criteria[i]) + " — " + E(Numeric.Format(result.CriteriaAnalysis.RowAverages[i])) + "</li>");
        sb.AppendLine("</ul></div>");

        sb.AppendLine("<div class='card'><h2>Итоговый рейтинг альтернатив</h2><ul>");
        foreach (var pair in result.GlobalScores.OrderByDescending(x => x.Value))
            sb.AppendLine("<li>" + E(pair.Key) + " — " + E(Numeric.Format(pair.Value)) + "</li>");
        sb.AppendLine("</ul></div>");

        AddAnalysisBlock(sb, "Критерии", result.CriteriaAnalysis);
        for (var i = 0; i < problem.Criteria.Length; i++)
            AddAnalysisBlock(sb, "Альтернативы по критерию " + problem.Criteria[i], result.AlternativeAnalyses[i]);

        return WrapPage("Отчёт по МАИ", sb.ToString());
    }

    public static string BuildSequential(SequentialConcessionsProblem problem, SequentialConcessionsResult result)
    {
        var sb = new StringBuilder();
        AppendCard(sb, "<h1>Отчёт по методу последовательных уступок</h1>" +
                       "<p><strong>Название задачи:</strong> " + E(problem.Title) + "</p>");

        sb.AppendLine("<div class='card'><h2>Итоговое решение</h2><table><thead><tr><th>Переменная</th><th>Значение</th></tr></thead><tbody>");
        foreach (var pair in result.FinalSolution)
            sb.AppendLine("<tr><td>" + E(pair.Key) + "</td><td>" + E(Numeric.Format(pair.Value)) + "</td></tr>");
        sb.AppendLine("</tbody></table></div>");

        return WrapPage("Отчёт по МПУ", sb.ToString());
    }

    public static string BuildCompare(RunHistoryItem first, RunHistoryItem second)
    {
        var sb = new StringBuilder();
        AppendCard(sb, "<h1>Сравнение двух запусков</h1>" +
                       "<p><strong>Первый запуск:</strong> " + E(first.Title) + " — " + E(first.CreatedAt.ToString("dd.MM.yyyy HH:mm")) + "</p>" +
                       "<p><strong>Второй запуск:</strong> " + E(second.Title) + " — " + E(second.CreatedAt.ToString("dd.MM.yyyy HH:mm")) + "</p>");
        AppendCard(sb, "<h2>Краткие выводы</h2><p>" + E(first.SummaryText) + "</p><hr/><p>" + E(second.SummaryText) + "</p>");
        return WrapPage("Сравнение запусков", sb.ToString());
    }

    private static void AddAnalysisBlock(StringBuilder sb, string title, MatrixAnalysis analysis)
    {
        var originalRows = new List<string[]>();
        for (var i = 0; i < analysis.Names.Length; i++)
            originalRows.Add(new[] { analysis.Names[i] }.Concat(analysis.Matrix[i].Select(Numeric.Format)).ToArray());

        var normalizedRows = new List<string[]>();
        for (var i = 0; i < analysis.Names.Length; i++)
            normalizedRows.Add(new[] { analysis.Names[i] }.Concat(analysis.Normalized[i].Select(Numeric.Format)).Append(Numeric.Format(analysis.RowAverages[i])).ToArray());

        var sumRows = new List<string[]> { new[] { "Σ столбца" }.Concat(analysis.ColumnSums.Select(Numeric.Format)).ToArray() };

        sb.AppendLine("<div class='card'>");
        sb.AppendLine(TableToHtml("Исходная матрица: " + title, new[] { "Объект" }.Concat(analysis.Names).ToArray(), originalRows));
        sb.AppendLine(TableToHtml("Суммы по столбцам: " + title, new[] { "Показатель" }.Concat(analysis.Names).ToArray(), sumRows));
        sb.AppendLine(TableToHtml("Нормированная матрица и средние значения: " + title, new[] { "Объект" }.Concat(analysis.Names).Append("СРЗНАЧ по строке").ToArray(), normalizedRows));
        sb.AppendLine("</div>");
    }

    private static string TableToHtml(string title, IReadOnlyList<string> headers, IReadOnlyList<string[]> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<h3>" + E(title) + "</h3>");
        sb.AppendLine("<div class='table-wrap'><table><thead><tr>");
        foreach (var header in headers)
            sb.AppendLine("<th>" + E(header) + "</th>");
        sb.AppendLine("</tr></thead><tbody>");
        foreach (var row in rows)
        {
            sb.AppendLine("<tr>");
            foreach (var cell in row)
                sb.AppendLine("<td>" + E(cell) + "</td>");
            sb.AppendLine("</tr>");
        }
        sb.AppendLine("</tbody></table></div>");
        return sb.ToString();
    }

    private static void AppendCard(StringBuilder sb, string content)
    {
        sb.AppendLine("<div class='card'>" + content + "</div>");
    }

    private static string WrapPage(string title, string body)
    {
        return "<!DOCTYPE html>\n<html lang='ru'><head><meta charset='utf-8'><title>" + E(title) + "</title>" +
               "<style>body{font-family:Segoe UI,Arial,sans-serif;margin:24px;color:#1f2937;background:#f6f8fc;}h1,h2,h3{color:#222b45;}" +
               ".card{background:white;padding:18px 20px;border-radius:16px;box-shadow:0 8px 24px rgba(86,96,128,.10);margin-bottom:18px;}" +
               ".table-wrap{overflow-x:auto;}table{border-collapse:collapse;width:100%;margin:10px 0 18px 0;background:white;}" +
               "th,td{border:1px solid #dfe5f0;padding:8px 10px;text-align:center;white-space:nowrap;}" +
               "th{background:#ebe8ff;}ul{margin:8px 0 4px 20px;}hr{border:none;border-top:1px solid #e2e8f0;margin:16px 0;}</style></head><body>" +
               body + "</body></html>";
    }

    private static string E(string value)
    {
        return WebUtility.HtmlEncode(value ?? string.Empty);
    }
}
