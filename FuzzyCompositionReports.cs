using System.Net;
using System.Text;

namespace DecisionMakingApp;

public static class FuzzyCompositionHtmlReportBuilder
{
    public static string Build(FuzzyCompositionProblem problem, FuzzyCompositionResult result)
    {
        var sb = new StringBuilder();

        AppendCard(sb,
            "<h1>Отчёт по нечётким композициям max-min и max-prod</h1>" +
            Paragraph("Название задачи", problem.Title) +
            Paragraph("Суть задачи", problem.TaskDescription) +
            Paragraph("Шкала", problem.ScaleDescription) +
            "<p>Первая таблица задаёт отношение <strong>актив — характеристика</strong>, вторая — отношение <strong>характеристика — атака</strong>. Итоговые таблицы показывают степень соответствия каждого актива каждому типу атаки.</p>");

        AppendCard(sb,
            "<h2>Входные параметры</h2>" +
            "<p><strong>Количество характеристик:</strong> " + problem.Characteristics.Length + "</p>" +
            "<p><strong>Активы:</strong> " + E(string.Join("; ", problem.Assets)) + "</p>" +
            "<p><strong>Атаки:</strong> " + E(string.Join("; ", problem.Attacks)) + "</p>" +
            CharacteristicsTable(problem));

        AppendCard(sb,
            "<h2>Исходная таблица 1: характеристика — элемент инфраструктуры</h2>" +
            MatrixTable("Характеристика / актив", problem.Characteristics.Select(x => x.Code).ToArray(), problem.Assets, problem.AssetCharacteristicMatrix));

        AppendCard(sb,
            "<h2>Исходная таблица 2: характеристика — атака</h2>" +
            MatrixTable("Характеристика / атака", problem.Characteristics.Select(x => x.Code).ToArray(), problem.Attacks, problem.CharacteristicAttackMatrix));

        AppendCard(sb,
            "<h2>Композиция max-min</h2>" +
            "<p>Для каждой пары актив–атака берётся максимум по всем характеристикам от минимального значения двух отношений.</p>" +
            MatrixTable("Актив / атака", problem.Assets, problem.Attacks, result.MaxMinMatrix));

        AppendCard(sb,
            "<h2>Композиция max-prod</h2>" +
            "<p>Для каждой пары актив–атака берётся максимум по всем характеристикам от произведения двух значений.</p>" +
            MatrixTable("Актив / атака", problem.Assets, problem.Attacks, result.MaxProdMatrix));

        AppendCard(sb,
            "<h2>Общая оценка</h2>" +
            "<p>Общая матрица рассчитана как среднее значение двух композиций: (max-min + max-prod) / 2.</p>" +
            MatrixTable("Актив / атака", problem.Assets, problem.Attacks, result.CombinedMatrix) +
            AttackScoresTable(result));

        AppendCard(sb,
            "<h2>Вывод</h2>" +
            "<p>" + E(result.Conclusion) + "</p>" +
            "<p>Важно: итоговая оценка является нечёткой экспертной оценкой соответствия, а не статистической вероятностью в строгом смысле.</p>");

        AppendCard(sb,
            "<h2>Ведущие характеристики для максимумов</h2>" +
            "<p>В таблицах ниже указано, какая характеристика дала максимум в соответствующей композиции.</p>" +
            TraceTable("max-min", problem.Assets, problem.Attacks, result.MaxMinTrace) +
            TraceTable("max-prod", problem.Assets, problem.Attacks, result.MaxProdTrace));

        return WrapPage("Отчёт по нечётким композициям", sb.ToString());
    }

    private static string CharacteristicsTable(FuzzyCompositionProblem problem)
    {
        var rows = new List<string[]>();
        foreach (var characteristic in problem.Characteristics)
            rows.Add(new[] { characteristic.Code, characteristic.Name, characteristic.ShortDescription });
        return Table(new[] { "Код", "Смысл", "Короткое описание" }, rows);
    }

    private static string AttackScoresTable(FuzzyCompositionResult result)
    {
        var rows = result.AttackScores
            .OrderByDescending(x => x.Value)
            .Select(x => new[] { x.Key, Numeric.Format(x.Value) })
            .ToList();

        return "<h3>Средняя общая оценка по атакам</h3>" + Table(new[] { "Атака", "Оценка" }, rows);
    }

    private static string MatrixTable(string cornerHeader, IReadOnlyList<string> rowNames, IReadOnlyList<string> columnNames, double[][] matrix)
    {
        var headers = new List<string> { cornerHeader };
        headers.AddRange(columnNames);

        var rows = new List<string[]>();
        for (var i = 0; i < rowNames.Count; i++)
        {
            var row = new List<string> { rowNames[i] };
            for (var j = 0; j < columnNames.Count; j++)
                row.Add(Numeric.Format(matrix[i][j]));
            rows.Add(row.ToArray());
        }

        return Table(headers, rows);
    }

    private static string TraceTable(string title, IReadOnlyList<string> rowNames, IReadOnlyList<string> columnNames, FuzzyCompositionCellTrace[][] trace)
    {
        var headers = new List<string> { "Актив / атака" };
        headers.AddRange(columnNames);

        var rows = new List<string[]>();
        for (var i = 0; i < rowNames.Count; i++)
        {
            var row = new List<string> { rowNames[i] };
            for (var j = 0; j < columnNames.Count; j++)
                row.Add(trace[i][j].CharacteristicCode + " = " + Numeric.Format(trace[i][j].Value));
            rows.Add(row.ToArray());
        }

        return "<h3>" + E(title) + "</h3>" + Table(headers, rows);
    }

    private static string Paragraph(string label, string value)
    {
        return "<p><strong>" + E(label) + ":</strong> " + E(value) + "</p>";
    }

    private static void AppendCard(StringBuilder sb, string content)
    {
        sb.AppendLine("<div class='card'>" + content + "</div>");
    }

    private static string Table(IReadOnlyList<string> headers, IReadOnlyList<string[]> rows)
    {
        var sb = new StringBuilder();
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

    private static string WrapPage(string title, string body)
    {
        return "<!DOCTYPE html>\n<html lang='ru'><head><meta charset='utf-8'><title>" + E(title) + "</title>" +
               "<style>body{font-family:Segoe UI,Arial,sans-serif;margin:24px;color:#1f2937;background:#f6f8fc;}h1,h2,h3{color:#222b45;}" +
               ".card{background:white;padding:18px 20px;border-radius:16px;box-shadow:0 8px 24px rgba(86,96,128,.10);margin-bottom:18px;}" +
               ".table-wrap{overflow-x:auto;}table{border-collapse:collapse;width:100%;margin:10px 0 18px 0;background:white;}" +
               "th,td{border:1px solid #dfe5f0;padding:8px 10px;text-align:center;white-space:nowrap;}" +
               "th{background:#ebe8ff;}p{line-height:1.45;}hr{border:none;border-top:1px solid #e2e8f0;margin:16px 0;}</style></head><body>" +
               body + "</body></html>";
    }

    private static string E(string value)
    {
        return WebUtility.HtmlEncode(value ?? string.Empty);
    }
}
