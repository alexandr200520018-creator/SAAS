using System.Net;
using System.Text;

namespace DecisionMakingApp;

public static class ThreatDecisionTreeHtmlReportBuilder
{
    public static string Build(ThreatDecisionTreeProblem problem, ThreatDecisionTreeResult result)
    {
        var sb = new StringBuilder();

        AppendCard(sb,
            "<h1>Отчёт по дереву решений</h1>" +
            Paragraph("Название задачи", problem.Title) +
            Paragraph("Суть задачи", problem.TaskDescription) +
            Paragraph("Источник данных", problem.SourceDescription) +
            "<p><strong>Пороги:</strong> низкая ветвь &lt; " + E(Numeric.Format(problem.LowThreshold)) +
            "; средняя ветвь от " + E(Numeric.Format(problem.LowThreshold)) + " до " + E(Numeric.Format(problem.HighThreshold)) +
            "; высокая ветвь &gt; " + E(Numeric.Format(problem.HighThreshold)) + ".</p>");

        AppendCard(sb,
            "<h2>Матрица объектов и признаков</h2>" +
            "<p>Строки — атаки, столбцы — элементы инфраструктуры. Значение показывает степень связи атаки с активом.</p>" +
            MatrixTable("Атака / признак", problem.Attacks, problem.Assets, problem.AttackAssetMatrix));

        AppendCard(sb,
            "<h2>Структура дерева</h2>" +
            "<p>В программе используется экспертное дерево: корень — «База данных», затем для средней ветви анализируется «АРМ», затем «Сетевое оборудование».</p>" +
            TreeAsHtml(result.Root, problem.LowThreshold, problem.HighThreshold));

        AppendCard(sb,
            "<h2>Классификация объектов</h2>" +
            ClassificationTable(result));

        AppendCard(sb,
            "<h2>Вывод</h2>" +
            "<p>" + E(result.Conclusion) + "</p>" +
            "<p>Дерево является элементарным экспертным классификатором: структура и пороги заданы заранее, а численные значения берутся из редактируемой таблицы.</p>");

        return WrapPage("Отчёт по дереву решений", sb.ToString());
    }

    private static string ClassificationTable(ThreatDecisionTreeResult result)
    {
        var headers = new[] { "Объект", "Лист дерева", "Уровень", "Средняя оценка", "Решающий путь", "Рекомендация" };
        var rows = result.Rows.Select(row => new[]
        {
            row.Attack,
            row.LeafLabel,
            row.RiskLevel.ToRussian(),
            Numeric.Format(row.AverageScore),
            row.PathText,
            row.Recommendation
        }).ToList();

        return Table(headers, rows);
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

    private static string TreeAsHtml(ThreatDecisionTreeNode node, double lowThreshold, double highThreshold)
    {
        if (node == null)
            return string.Empty;
        if (node.IsLeaf)
            return "<ul><li><strong>" + E(node.LeafLabel) + "</strong> — " + E(node.LeafRiskLevel.ToRussian()) + ". " + E(node.Recommendation) + "</li></ul>";

        var sb = new StringBuilder();
        sb.AppendLine("<ul>");
        sb.AppendLine("<li><strong>" + E(node.FeatureAsset) + "</strong>");
        sb.AppendLine("<ul>");
        sb.AppendLine("<li>" + E(ThreatRiskLevel.Low.ToRangeLabel(lowThreshold, highThreshold)) + TreeAsHtml(node.LowBranch, lowThreshold, highThreshold) + "</li>");
        sb.AppendLine("<li>" + E(ThreatRiskLevel.Medium.ToRangeLabel(lowThreshold, highThreshold)) + TreeAsHtml(node.MediumBranch, lowThreshold, highThreshold) + "</li>");
        sb.AppendLine("<li>" + E(ThreatRiskLevel.High.ToRangeLabel(lowThreshold, highThreshold)) + TreeAsHtml(node.HighBranch, lowThreshold, highThreshold) + "</li>");
        sb.AppendLine("</ul>");
        sb.AppendLine("</li>");
        sb.AppendLine("</ul>");
        return sb.ToString();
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
               "th{background:#ebe8ff;}p{line-height:1.45;}ul{margin:8px 0 8px 20px;}hr{border:none;border-top:1px solid #e2e8f0;margin:16px 0;}</style></head><body>" +
               body + "</body></html>";
    }

    private static string E(string value)
    {
        return WebUtility.HtmlEncode(value ?? string.Empty);
    }
}
