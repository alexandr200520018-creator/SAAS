namespace DecisionMakingApp;

public sealed class ThreatDecisionTreeClassifier
{
    public ThreatDecisionTreeResult Evaluate(ThreatDecisionTreeProblem problem)
    {
        Validate(problem);

        var root = BuildDefaultTree();
        var rows = new List<ThreatDecisionTreeRowResult>();

        for (var attackIndex = 0; attackIndex < problem.Attacks.Length; attackIndex++)
        {
            var attack = problem.Attacks[attackIndex];
            var scores = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            for (var assetIndex = 0; assetIndex < problem.Assets.Length; assetIndex++)
                scores[problem.Assets[assetIndex]] = problem.AttackAssetMatrix[attackIndex][assetIndex];

            rows.Add(ClassifyAttack(attack, scores, root, problem.LowThreshold, problem.HighThreshold));
        }

        var primary = rows
            .OrderByDescending(x => x.RiskLevel.Severity())
            .ThenByDescending(x => x.AverageScore)
            .ThenByDescending(x => x.DecisionScore)
            .FirstOrDefault();

        var result = new ThreatDecisionTreeResult
        {
            Root = root,
            Rows = rows,
            PrimaryThreat = primary?.LeafLabel ?? string.Empty,
            PrimaryRiskLevel = primary?.RiskLevel ?? ThreatRiskLevel.Unknown,
            PrimaryScore = primary?.AverageScore ?? 0.0
        };

        result.Conclusion = BuildConclusion(result);
        return result;
    }

    public ThreatDecisionTreeNode BuildDefaultTree()
    {
        var lowFallback = Leaf("Низкая угроза", ThreatRiskLevel.Low, "мониторинг и проверка исходных данных");

        var networkNode = new ThreatDecisionTreeNode
        {
            FeatureAsset = "Сетевое оборудование",
            LowBranch = lowFallback,
            MediumBranch = Leaf("Brute force", ThreatRiskLevel.Medium, "политика сложных паролей и ограничение попыток входа"),
            HighBranch = Leaf("DDoS", ThreatRiskLevel.High, "защита от отказа в обслуживании")
        };

        var armNode = new ThreatDecisionTreeNode
        {
            FeatureAsset = "АРМ",
            LowBranch = lowFallback,
            MediumBranch = networkNode,
            HighBranch = Leaf("XSS", ThreatRiskLevel.Medium, "защита веб-интерфейсов")
        };

        return new ThreatDecisionTreeNode
        {
            FeatureAsset = "База данных",
            LowBranch = Leaf("Фишинг", ThreatRiskLevel.Low, "минимальные меры и повышение осведомлённости пользователей"),
            MediumBranch = armNode,
            HighBranch = Leaf("SQL-инъекция", ThreatRiskLevel.High, "параметризация запросов и фильтрация входных данных")
        };
    }

    private static ThreatDecisionTreeNode Leaf(string label, ThreatRiskLevel riskLevel, string recommendation)
    {
        return new ThreatDecisionTreeNode
        {
            LeafLabel = label,
            LeafRiskLevel = riskLevel,
            Recommendation = recommendation
        };
    }

    private static ThreatDecisionTreeRowResult ClassifyAttack(
        string attack,
        Dictionary<string, double> assetScores,
        ThreatDecisionTreeNode root,
        double lowThreshold,
        double highThreshold)
    {
        var current = root;
        var path = new List<ThreatDecisionPathStep>();
        var decisionScore = 0.0;

        while (!current.IsLeaf)
        {
            if (!assetScores.TryGetValue(current.FeatureAsset, out var value))
                throw new InvalidOperationException("В матрице дерева не найден признак-актив «" + current.FeatureAsset + "». Проверьте названия столбцов.");

            var branchLevel = GetBranchLevel(value, lowThreshold, highThreshold);
            path.Add(new ThreatDecisionPathStep
            {
                Asset = current.FeatureAsset,
                Value = value,
                BranchLevel = branchLevel
            });
            decisionScore = value;

            current = branchLevel switch
            {
                ThreatRiskLevel.Low => current.LowBranch,
                ThreatRiskLevel.Medium => current.MediumBranch,
                ThreatRiskLevel.High => current.HighBranch,
                _ => null
            };

            if (current == null)
            {
                current = Leaf("Не определено", ThreatRiskLevel.Unknown, "уточнить экспертные правила дерева");
                break;
            }
        }

        var averageScore = assetScores.Count == 0 ? 0.0 : assetScores.Values.Average();
        return new ThreatDecisionTreeRowResult
        {
            Attack = attack,
            LeafLabel = current.LeafLabel,
            RiskLevel = current.LeafRiskLevel,
            Recommendation = current.Recommendation,
            Path = path,
            AssetScores = assetScores,
            AverageScore = averageScore,
            DecisionScore = decisionScore,
            LeafMatchesAttack = string.Equals(NormalizeName(attack), NormalizeName(current.LeafLabel), StringComparison.OrdinalIgnoreCase)
        };
    }

    public static ThreatRiskLevel GetBranchLevel(double value, double lowThreshold, double highThreshold)
    {
        if (value < lowThreshold)
            return ThreatRiskLevel.Low;
        if (value <= highThreshold)
            return ThreatRiskLevel.Medium;
        return ThreatRiskLevel.High;
    }

    private static string NormalizeName(string value)
    {
        return (value ?? string.Empty)
            .Replace(" ", string.Empty)
            .Replace("-", string.Empty)
            .Replace("_", string.Empty)
            .Trim();
    }

    private static string BuildConclusion(ThreatDecisionTreeResult result)
    {
        if (result.Rows.Count == 0)
            return "Дерево решений не получило объектов для классификации.";

        var sb = new System.Text.StringBuilder();
        sb.Append("По результатам дерева решений первоочередная угроза: «");
        sb.Append(result.PrimaryThreat);
        sb.Append("». Уровень: ");
        sb.Append(result.PrimaryRiskLevel.ToRussian());
        sb.Append(". Средняя оценка объекта по признакам: ");
        sb.Append(Numeric.Format(result.PrimaryScore));
        sb.Append('.');

        var highRows = result.Rows.Where(x => x.RiskLevel == ThreatRiskLevel.High).ToList();
        if (highRows.Count > 0)
        {
            sb.Append(" Высокий уровень также получен для: ");
            sb.Append(string.Join(", ", highRows.Select(x => x.Attack + " → " + x.LeafLabel).Distinct()));
            sb.Append('.');
        }

        return sb.ToString();
    }

    private static void Validate(ThreatDecisionTreeProblem problem)
    {
        if (problem.Attacks.Length == 0)
            throw new InvalidOperationException("Не заданы объекты дерева решений — атаки.");
        if (problem.Assets.Length == 0)
            throw new InvalidOperationException("Не заданы признаки дерева решений — элементы инфраструктуры.");
        if (problem.LowThreshold < 0 || problem.HighThreshold > 1 || problem.LowThreshold >= problem.HighThreshold)
            throw new InvalidOperationException("Пороги должны быть в диапазоне [0;1], причём нижний порог должен быть меньше верхнего.");
        if (problem.AttackAssetMatrix.Length != problem.Attacks.Length)
            throw new InvalidOperationException("Неверное количество строк в матрице дерева решений.");

        for (var i = 0; i < problem.AttackAssetMatrix.Length; i++)
        {
            if (problem.AttackAssetMatrix[i].Length != problem.Assets.Length)
                throw new InvalidOperationException("Неверное количество столбцов в матрице дерева решений, строка " + (i + 1) + ".");

            for (var j = 0; j < problem.Assets.Length; j++)
            {
                var value = problem.AttackAssetMatrix[i][j];
                if (double.IsNaN(value) || double.IsInfinity(value) || value < 0.0 || value > 1.0)
                    throw new InvalidOperationException("Все значения матрицы дерева должны быть в диапазоне [0;1]. Ошибка: строка " + (i + 1) + ", столбец " + (j + 1) + ".");
            }
        }

        var requiredAssets = new[] { "База данных", "АРМ", "Сетевое оборудование" };
        foreach (var requiredAsset in requiredAssets)
        {
            if (!problem.Assets.Any(x => string.Equals(x, requiredAsset, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Для экспертного дерева нужен столбец «" + requiredAsset + "».");
        }
    }
}

public static class ThreatDecisionTreeDemoData
{
    public static ThreatDecisionTreeProblem CreateDefault()
    {
        var assets = new[] { "Сервер", "АРМ", "Сетевое оборудование", "База данных", "АСУ ТП" };
        var attacks = new[] { "DDoS", "SQL-инъекция", "XSS", "Фишинг", "Brute force" };

        // Строки — атаки, столбцы — активы. Значения подобраны так, чтобы показать дерево из примера:
        // корень — «База данных», затем «АРМ», затем «Сетевое оборудование».
        var matrix = new[]
        {
            new[] { 0.72, 0.51, 0.85, 0.54, 0.66 },
            new[] { 0.86, 0.66, 0.64, 0.94, 0.67 },
            new[] { 0.70, 0.79, 0.60, 0.63, 0.58 },
            new[] { 0.45, 0.35, 0.30, 0.38, 0.40 },
            new[] { 0.62, 0.58, 0.49, 0.47, 0.55 }
        };

        return new ThreatDecisionTreeProblem
        {
            Title = "Дерево решений — классификация кибератак",
            TaskDescription = "Объекты классификации — виды атак, признаки — оценки связи атаки с элементами инфраструктуры. По порогам <0.4, 0.4–0.7 и >0.7 дерево относит объект к листу и формирует рекомендацию.",
            SourceDescription = "Демонстрационная матрица по схеме дерева из примера; значения можно менять вручную или загрузить из вкладки «Нечёткая логика».",
            Assets = assets,
            Attacks = attacks,
            AttackAssetMatrix = matrix,
            LowThreshold = 0.4,
            HighThreshold = 0.7
        };
    }
}
