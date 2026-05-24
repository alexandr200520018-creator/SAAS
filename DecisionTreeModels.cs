namespace DecisionMakingApp;

public enum ThreatRiskLevel
{
    Low = 0,
    Medium = 1,
    High = 2,
    Unknown = 3
}

public static class ThreatRiskLevelText
{
    public static string ToRussian(this ThreatRiskLevel level)
    {
        return level switch
        {
            ThreatRiskLevel.Low => "НИЗКАЯ",
            ThreatRiskLevel.Medium => "СРЕДНЯЯ",
            ThreatRiskLevel.High => "ВЫСОКАЯ",
            ThreatRiskLevel.Unknown => "НЕ ОПРЕДЕЛЕНА",
            _ => level.ToString()
        };
    }

    public static string ToRangeLabel(this ThreatRiskLevel level, double lowThreshold, double highThreshold)
    {
        return level switch
        {
            ThreatRiskLevel.Low => "низкая (< " + Numeric.Format(lowThreshold) + ")",
            ThreatRiskLevel.Medium => "средняя (" + Numeric.Format(lowThreshold) + "–" + Numeric.Format(highThreshold) + ")",
            ThreatRiskLevel.High => "высокая (> " + Numeric.Format(highThreshold) + ")",
            ThreatRiskLevel.Unknown => "не определена",
            _ => level.ToString()
        };
    }

    public static int Severity(this ThreatRiskLevel level)
    {
        return level switch
        {
            ThreatRiskLevel.High => 3,
            ThreatRiskLevel.Medium => 2,
            ThreatRiskLevel.Low => 1,
            _ => 0
        };
    }
}

public sealed class ThreatDecisionTreeNode
{
    public string FeatureAsset { get; set; } = string.Empty;
    public ThreatDecisionTreeNode LowBranch { get; set; }
    public ThreatDecisionTreeNode MediumBranch { get; set; }
    public ThreatDecisionTreeNode HighBranch { get; set; }
    public string LeafLabel { get; set; } = string.Empty;
    public ThreatRiskLevel LeafRiskLevel { get; set; } = ThreatRiskLevel.Unknown;
    public string Recommendation { get; set; } = string.Empty;
    public bool IsLeaf => !string.IsNullOrWhiteSpace(LeafLabel);
}

public sealed class ThreatDecisionTreeProblem
{
    public string Title { get; set; } = "Дерево решений для классификации кибератак";
    public string TaskDescription { get; set; } = string.Empty;
    public string SourceDescription { get; set; } = string.Empty;
    public string[] Attacks { get; set; } = Array.Empty<string>();
    public string[] Assets { get; set; } = Array.Empty<string>();

    // Строки — атаки, столбцы — признаки-активы.
    public double[][] AttackAssetMatrix { get; set; } = Array.Empty<double[]>();

    public double LowThreshold { get; set; } = 0.4;
    public double HighThreshold { get; set; } = 0.7;
}

public sealed class ThreatDecisionPathStep
{
    public string Asset { get; set; } = string.Empty;
    public double Value { get; set; }
    public ThreatRiskLevel BranchLevel { get; set; }
}

public sealed class ThreatDecisionTreeRowResult
{
    public string Attack { get; set; } = string.Empty;
    public string LeafLabel { get; set; } = string.Empty;
    public ThreatRiskLevel RiskLevel { get; set; }
    public string Recommendation { get; set; } = string.Empty;
    public List<ThreatDecisionPathStep> Path { get; set; } = new();
    public Dictionary<string, double> AssetScores { get; set; } = new();
    public double AverageScore { get; set; }
    public double DecisionScore { get; set; }
    public bool LeafMatchesAttack { get; set; }

    public string PathText
    {
        get
        {
            if (Path.Count == 0)
                return string.Empty;
            return string.Join(" → ", Path.Select(x => x.Asset + "=" + Numeric.Format(x.Value) + " (" + x.BranchLevel.ToRussian().ToLowerInvariant() + ")"));
        }
    }
}

public sealed class ThreatDecisionTreeResult
{
    public ThreatDecisionTreeNode Root { get; set; } = new();
    public List<ThreatDecisionTreeRowResult> Rows { get; set; } = new();
    public string PrimaryThreat { get; set; } = string.Empty;
    public ThreatRiskLevel PrimaryRiskLevel { get; set; }
    public double PrimaryScore { get; set; }
    public string Conclusion { get; set; } = string.Empty;
}
