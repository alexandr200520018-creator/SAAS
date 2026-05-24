using System.Globalization;
using System.Text.Json.Serialization;

namespace DecisionMakingApp;

public enum MethodType
{
    Ahp,
    SequentialConcessions,
    GameTheory,
    FuzzyComposition,
    DecisionTree
}

public enum OptimizationSense
{
    Maximize,
    Minimize
}

public enum RelationOperator
{
    LessOrEqual,
    GreaterOrEqual,
    Equal
}

public enum IntegerizationMode
{
    None,
    RoundToNearest,
    FeasibleRepair
}

public static class EnumText
{
    public static string ToRussian(this MethodType value)
    {
        return value switch
        {
            MethodType.Ahp => "МАИ",
            MethodType.SequentialConcessions => "МПУ",
            MethodType.GameTheory => "Теория игр",
            MethodType.FuzzyComposition => "Нечёткая логика",
            MethodType.DecisionTree => "Дерево решений",
            _ => value.ToString()
        };
    }

    public static string ToRussian(this OptimizationSense value)
    {
        return value == OptimizationSense.Maximize ? "максимизация" : "минимизация";
    }

    public static string ToRussian(this IntegerizationMode value)
    {
        return value switch
        {
            IntegerizationMode.None => "Без округления",
            IntegerizationMode.RoundToNearest => "Округлить до ближайших целых",
            IntegerizationMode.FeasibleRepair => "Округлить и починить допустимость",
            _ => value.ToString()
        };
    }

    public static string ToSymbol(this RelationOperator value)
    {
        return value switch
        {
            RelationOperator.LessOrEqual => "<=",
            RelationOperator.GreaterOrEqual => ">=",
            RelationOperator.Equal => "=",
            _ => value.ToString()
        };
    }
}

public static class Numeric
{
    public static string Format(double value)
    {
        return value.ToString("0.####", CultureInfo.InvariantCulture);
    }
}

public sealed class AhpProblem
{
    public string Title { get; set; } = "Задача МАИ";
    public string Goal { get; set; } = "Выбрать лучшую альтернативу";
    public string[] Criteria { get; set; } = Array.Empty<string>();
    public string[] Alternatives { get; set; } = Array.Empty<string>();
    public double[][] CriteriaMatrix { get; set; } = Array.Empty<double[]>();
    public double[][][] AlternativeMatrices { get; set; } = Array.Empty<double[][]>();
}

public sealed class MatrixAnalysis
{
    public string[] Names { get; set; } = Array.Empty<string>();
    public double[][] Matrix { get; set; } = Array.Empty<double[]>();
    public double[] ColumnSums { get; set; } = Array.Empty<double>();
    public double[][] Normalized { get; set; } = Array.Empty<double[]>();
    public double[] RowAverages { get; set; } = Array.Empty<double>();
}

public sealed class AhpResult
{
    public MatrixAnalysis CriteriaAnalysis { get; set; } = new();
    public List<MatrixAnalysis> AlternativeAnalyses { get; set; } = new();
    public Dictionary<string, double> GlobalScores { get; set; } = new();
    public string BestAlternative { get; set; } = string.Empty;
    public double BestScore { get; set; }
    public string Conclusion { get; set; } = string.Empty;
}

public sealed class LinearCriterion
{
    public string Name { get; set; } = string.Empty;
    public OptimizationSense Sense { get; set; }
    public double[] Coefficients { get; set; } = Array.Empty<double>();

    public double Evaluate(IReadOnlyList<double> point)
    {
        return MathHelpers.Dot(Coefficients, point);
    }
}

public sealed class LinearConstraint
{
    public string Label { get; set; } = string.Empty;
    public double[] Coefficients { get; set; } = Array.Empty<double>();
    public RelationOperator Relation { get; set; }
    public double RightHandSide { get; set; }

    public bool IsSatisfied(IReadOnlyList<double> point)
    {
        var left = MathHelpers.Dot(Coefficients, point);
        return Relation switch
        {
            RelationOperator.LessOrEqual => left <= RightHandSide + 1e-7,
            RelationOperator.GreaterOrEqual => left >= RightHandSide - 1e-7,
            RelationOperator.Equal => Math.Abs(left - RightHandSide) <= 1e-7,
            _ => false
        };
    }
}

public sealed class IntegerizationSettings
{
    public IntegerizationMode Mode { get; set; }
}

public sealed class IntegerizationResult
{
    public IntegerizationMode Mode { get; set; }
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, double> Solution { get; set; }
}

public sealed class SequentialConcessionsProblem
{
    public string Title { get; set; } = "Задача МПУ";
    public string[] VariableNames { get; set; } = Array.Empty<string>();
    public LinearCriterion[] Criteria { get; set; } = Array.Empty<LinearCriterion>();
    public double[] Deltas { get; set; } = Array.Empty<double>();
    public LinearConstraint[] BaseConstraints { get; set; } = Array.Empty<LinearConstraint>();
    public IntegerizationSettings IntegerizationSettings { get; set; } = new();
}

public sealed class SequentialConcessionsStep
{
    public int StepIndex { get; set; }
    public string Criterion { get; set; } = string.Empty;
    public OptimizationSense Sense { get; set; }
    public double[] ObjectiveCoefficients { get; set; } = Array.Empty<double>();
    public Dictionary<string, double> Solution { get; set; } = new();
    public double Optimum { get; set; }
    public Dictionary<string, double> CriterionValues { get; set; } = new();
    public int FeasibleVerticesCount { get; set; }
    public List<LinearConstraint> ConstraintsUsed { get; set; } = new();
    public LinearConstraint AddedConcession { get; set; }
    public string AddedConcessionExplanation { get; set; }
}

public sealed class SequentialConcessionsResult
{
    public List<SequentialConcessionsStep> Steps { get; set; } = new();
    public Dictionary<string, double> FinalSolution { get; set; } = new();
    public Dictionary<string, double> FinalCriterionValues { get; set; } = new();
    public IntegerizationResult Integerization { get; set; }
    public string Conclusion { get; set; } = string.Empty;
}

public sealed class VertexEnumerationResult
{
    public double[] BestSolution { get; set; }
    public double? BestValue { get; set; }
    public List<double[]> FeasibleVertices { get; set; } = new();
}

public sealed class RunHistoryItem
{
    public long Id { get; set; }
    public MethodType Method { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string SummaryText { get; set; } = string.Empty;
    public string ReportPath { get; set; } = string.Empty;
    public string StructureJson { get; set; } = string.Empty;
    public string NumericDataJson { get; set; } = string.Empty;
    public string ResultJson { get; set; } = string.Empty;

    [JsonIgnore]
    public string DisplayText => $"[{CreatedAt:dd.MM.yyyy HH:mm}] {Title} ({Method.ToRussian()})";
}
