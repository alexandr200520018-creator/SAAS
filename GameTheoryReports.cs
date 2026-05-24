using System.Net;
using System.Text;

namespace DecisionMakingApp;

public static class GameTheoryHtmlReportBuilder
{
    public static string Build(GameTheoryProblem problem, GameTheoryResult result)
    {
        return problem.TaskKind switch
        {
            GameTheoryTaskKind.PairGame => BuildPairReport(problem, result.PairGame),
            GameTheoryTaskKind.Nature => BuildNatureReport(problem, result.Nature),
            _ => throw new InvalidOperationException("Неизвестный тип отчёта по теории игр.")
        };
    }

    private static string BuildPairReport(GameTheoryProblem problem, PairGameResult result)
    {
        var sb = new StringBuilder();

        AppendCard(sb,
            "<h1>Отчёт по теории игр: парная игра</h1>" +
            Paragraph("Пример", problem.ExampleLabel) +
            Paragraph("Название задачи", problem.Title) +
            Paragraph("Тип модели", problem.MethodLabel) +
            Paragraph("Краткое описание", problem.Description) +
            Paragraph("Метод решения", problem.MethodNote));

        AppendCard(sb,
            "<h2>Исходная платёжная матрица</h2>" +
            "<p>Числа в матрице показывают выигрыш первого игрока: чем число больше, тем лучше для игрока по строкам и тем хуже для игрока по столбцам.</p>" +
            MatrixTable(problem.RowEntityName, problem.ColumnEntityName, problem.RowStrategies, problem.ColumnStrategies, problem.Matrix));

        var rowMinTable = OneMetricTable("Стратегия первого игрока", problem.RowStrategies, "Минимум по строке", result.RowMinima);
        var columnMaxTable = OneMetricTable("Стратегия второго игрока", problem.ColumnStrategies, "Максимум по столбцу", result.ColumnMaxima);
        AppendCard(sb,
            "<h2>Проверка решения в чистых стратегиях</h2>" +
            "<p>Сначала для каждого варианта первого игрока ищется минимум по строке, а для каждого варианта второго игрока — максимум по столбцу.</p>" +
            rowMinTable + columnMaxTable +
            "<p><strong>Максимин:</strong> " + E(Numeric.Format(result.Maximin)) + "</p>" +
            "<p><strong>Минимакс:</strong> " + E(Numeric.Format(result.Minimax)) + "</p>");

        if (result.HasSaddlePoint)
        {
            AppendCard(sb,
                "<h2>Решение</h2>" +
                "<p>Так как максимин совпадает с минимаксом, игра имеет седловую точку.</p>" +
                "<p><strong>Оптимальная стратегия первого игрока:</strong> " + E(problem.RowStrategies[result.SaddleRowIndex]) + "</p>" +
                "<p><strong>Оптимальная стратегия второго игрока:</strong> " + E(problem.ColumnStrategies[result.SaddleColumnIndex]) + "</p>" +
                "<p><strong>Цена игры:</strong> " + E(Numeric.Format(result.GameValue)) + "</p>" +
                "<p>Это устойчивое решение: ни одной стороне не выгодно менять свой выбор в одиночку.</p>");
        }
        else
        {
            var shiftedBlock = result.ShiftAdded > 0.0
                ? "<p>Для перехода к линейному программированию ко всем элементам матрицы добавлена константа " + E(Numeric.Format(result.ShiftAdded)) + ", чтобы получить положительную матрицу.</p>" +
                  MatrixTable(problem.RowEntityName, problem.ColumnEntityName, problem.RowStrategies, problem.ColumnStrategies, result.ShiftedMatrix)
                : "<p>Дополнительный сдвиг матрицы не понадобился: все элементы уже положительны.</p>";

            AppendCard(sb,
                "<h2>Переход к смешанным стратегиям</h2>" +
                "<p>Так как максимин и минимакс не совпадают, устойчивого решения в чистых стратегиях нет. Поэтому стороны должны использовать смешанные стратегии.</p>" +
                shiftedBlock +
                "<p>После решения линейных программ получены вероятности использования стратегий и цена игры.</p>");

            AppendCard(sb,
                "<h2>Смешанные стратегии</h2>" +
                ProbabilityTable(problem.RowEntityName, problem.RowStrategies, result.RowMixedStrategy, "Вероятность выбора") +
                ProbabilityTable(problem.ColumnEntityName, problem.ColumnStrategies, result.ColumnMixedStrategy, "Вероятность выбора") +
                "<p><strong>Цена игры:</strong> " + E(Numeric.Format(result.GameValue)) + "</p>");

            AppendCard(sb,
                "<h2>Проверка найденного решения</h2>" +
                OneMetricTable("Стратегия второго игрока", problem.ColumnStrategies, "Ожидаемый выигрыш первого игрока", result.ExpectedPayoffAgainstColumns) +
                OneMetricTable("Стратегия первого игрока", problem.RowStrategies, "Ожидаемый выигрыш при стратегии второго игрока", result.ExpectedPayoffForRows) +
                "<p>Значения около цены игры подтверждают, что стороны нашли устойчивые вероятности применения своих стратегий.</p>");
        }

        AppendCard(sb,
            "<h2>Понятный вывод</h2>" +
            "<p>" + E(result.Conclusion) + "</p>" +
            "<p>" + E(result.PlainLanguageExplanation) + "</p>");

        return WrapPage("Отчёт по теории игр — парная игра", sb.ToString());
    }

    private static string BuildNatureReport(GameTheoryProblem problem, NatureDecisionResult result)
    {
        var sb = new StringBuilder();
        var matrixModeText = result.MatrixMeaning == MatrixMeaning.Payoff
            ? "Матрица интерпретируется как выигрыши, прибыль или полезность: большее значение лучше."
            : "Матрица интерпретируется как потери или затраты: меньшее значение лучше.";

        AppendCard(sb,
            "<h1>Отчёт по теории игр: игра с природой</h1>" +
            Paragraph("Пример", problem.ExampleLabel) +
            Paragraph("Название задачи", problem.Title) +
            Paragraph("Тип модели", problem.MethodLabel) +
            Paragraph("Краткое описание", problem.Description) +
            Paragraph("Метод решения", problem.MethodNote) +
            "<p>" + E(matrixModeText) + "</p>");

        AppendCard(sb,
            "<h2>Исходная матрица состояний</h2>" +
            MatrixTable(problem.RowEntityName, problem.ColumnEntityName, problem.RowStrategies, problem.ColumnStrategies, problem.Matrix) +
            "<p><strong>Используемые вероятности состояний для критерия Байеса:</strong> " + E(string.Join("; ", problem.ColumnStrategies.Select((name, index) => name + " = " + Numeric.Format(result.Probabilities[index])))) + "</p>" +
            "<p><strong>Коэффициент Гурвица λ:</strong> " + E(Numeric.Format(problem.HurwiczLambda)) + "</p>");

        AppendCard(sb,
            "<h2>Промежуточные расчёты по стратегиям</h2>" +
            NatureMetricsTable(problem, result));

        AppendCard(sb,
            "<h2>Матрица сожалений / рисков</h2>" +
            "<p>Для каждого состояния природы берётся лучший возможный результат по столбцу, после чего вычисляется потеря от того, что была выбрана не лучшая стратегия для данного состояния.</p>" +
            OneMetricTable("Состояние природы", problem.ColumnStrategies, result.MatrixMeaning == MatrixMeaning.Payoff ? "Лучший выигрыш по столбцу" : "Наименьшая потеря по столбцу", result.ColumnReferenceValues) +
            MatrixTable(problem.RowEntityName, problem.ColumnEntityName, problem.RowStrategies, problem.ColumnStrategies, result.RegretMatrix) +
            OneMetricTable("Стратегия", problem.RowStrategies, "Максимальное сожаление", result.MaxRegrets));

        AppendCard(sb,
            "<h2>Рекомендации по критериям</h2>" +
            RecommendationsTable(result) +
            "<p>Критерии не заменяют друг друга: они показывают один и тот же выбор с разных управленческих позиций — от осторожности до опоры на вероятности.</p>");

        AppendCard(sb,
            "<h2>Понятный вывод</h2>" +
            "<p>" + E(result.Conclusion) + "</p>" +
            "<p>" + E(result.PlainLanguageExplanation) + "</p>");

        return WrapPage("Отчёт по теории игр — игра с природой", sb.ToString());
    }

    private static string NatureMetricsTable(GameTheoryProblem problem, NatureDecisionResult result)
    {
        var headers = new[]
        {
            "Стратегия",
            result.MatrixMeaning == MatrixMeaning.Payoff ? "Худший выигрыш" : "Худшая потеря",
            result.MatrixMeaning == MatrixMeaning.Payoff ? "Лучший выигрыш" : "Лучшая потеря",
            "Гурвиц",
            "Байес",
            "Лаплас"
        };

        var rows = new List<string[]>();
        for (var i = 0; i < problem.RowStrategies.Length; i++)
        {
            rows.Add(new[]
            {
                problem.RowStrategies[i],
                Numeric.Format(result.WorstValues[i]),
                Numeric.Format(result.BestValues[i]),
                Numeric.Format(result.HurwiczScores[i]),
                Numeric.Format(result.BayesScores[i]),
                Numeric.Format(result.LaplaceScores[i])
            });
        }

        return Table(headers, rows);
    }

    private static string RecommendationsTable(NatureDecisionResult result)
    {
        var rows = new List<string[]>
        {
            RecommendationRow(result.Wald),
            RecommendationRow(result.Savage),
            RecommendationRow(result.Hurwicz),
            RecommendationRow(result.Bayes),
            RecommendationRow(result.Laplace)
        };
        return Table(new[] { "Критерий", "Рекомендуемая стратегия", "Значение", "Пояснение" }, rows);
    }

    private static string[] RecommendationRow(CriterionRecommendation value)
    {
        return new[]
        {
            value.CriterionName,
            value.StrategyName,
            Numeric.Format(value.CriterionValue),
            value.Explanation
        };
    }

    private static string ProbabilityTable(string entityName, IReadOnlyList<string> strategies, IReadOnlyList<double> probabilities, string metricName)
    {
        var rows = new List<string[]>();
        for (var i = 0; i < strategies.Count; i++)
            rows.Add(new[] { strategies[i], Numeric.Format(probabilities[i]) });

        return "<h3>" + E(entityName) + "</h3>" + Table(new[] { "Стратегия", metricName }, rows);
    }

    private static string OneMetricTable(string nameHeader, IReadOnlyList<string> names, string metricHeader, IReadOnlyList<double> values)
    {
        var rows = new List<string[]>();
        for (var i = 0; i < names.Count; i++)
            rows.Add(new[] { names[i], Numeric.Format(values[i]) });
        return Table(new[] { nameHeader, metricHeader }, rows);
    }

    private static string MatrixTable(string rowHeader, string columnHeader, IReadOnlyList<string> rowNames, IReadOnlyList<string> columnNames, double[][] matrix)
    {
        var headers = new List<string> { rowHeader + " / " + columnHeader };
        headers.AddRange(columnNames);

        var rows = new List<string[]>();
        for (var i = 0; i < rowNames.Count; i++)
        {
            var current = new List<string> { rowNames[i] };
            current.AddRange(matrix[i].Select(Numeric.Format));
            rows.Add(current.ToArray());
        }

        return Table(headers, rows);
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

    private static string Paragraph(string label, string value)
    {
        return "<p><strong>" + E(label) + ":</strong> " + E(value) + "</p>";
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
               "th{background:#ebe8ff;}p{line-height:1.55;}ul{margin:8px 0 4px 20px;}</style></head><body>" +
               body + "</body></html>";
    }

    private static string E(string value)
    {
        return WebUtility.HtmlEncode(value ?? string.Empty);
    }
}
