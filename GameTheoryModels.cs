namespace DecisionMakingApp;

public enum GameTheoryTaskKind
{
    PairGame,
    Nature
}

public enum MatrixMeaning
{
    Payoff,
    Loss
}

public sealed class GameTheoryTemplate
{
    public string ExampleLabel { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public GameTheoryTaskKind TaskKind { get; set; }
    public MatrixMeaning MatrixMeaning { get; set; }
    public string MethodLabel { get; set; } = string.Empty;
    public string MethodNote { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RowEntityName { get; set; } = string.Empty;
    public string ColumnEntityName { get; set; } = string.Empty;
    public string[] RowStrategies { get; set; } = Array.Empty<string>();
    public string[] ColumnStrategies { get; set; } = Array.Empty<string>();
    public double[][] Matrix { get; set; } = Array.Empty<double[]>();
    public double[] DefaultProbabilities { get; set; } = Array.Empty<double>();
    public double DefaultHurwiczLambda { get; set; } = 0.6;

    public string ButtonCaption => ExampleLabel + Environment.NewLine + MethodLabel;
}

public sealed class GameTheoryProblem
{
    public string ExampleLabel { get; set; } = string.Empty;
    public string Title { get; set; } = "Задача по теории игр";
    public GameTheoryTaskKind TaskKind { get; set; }
    public MatrixMeaning MatrixMeaning { get; set; }
    public string MethodLabel { get; set; } = string.Empty;
    public string MethodNote { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RowEntityName { get; set; } = string.Empty;
    public string ColumnEntityName { get; set; } = string.Empty;
    public string[] RowStrategies { get; set; } = Array.Empty<string>();
    public string[] ColumnStrategies { get; set; } = Array.Empty<string>();
    public double[][] Matrix { get; set; } = Array.Empty<double[]>();
    public double[] StateProbabilities { get; set; } = Array.Empty<double>();
    public double HurwiczLambda { get; set; } = 0.6;
}

public sealed class CriterionRecommendation
{
    public string CriterionName { get; set; } = string.Empty;
    public int StrategyIndex { get; set; }
    public string StrategyName { get; set; } = string.Empty;
    public double CriterionValue { get; set; }
    public bool HigherIsBetter { get; set; }
    public string Explanation { get; set; } = string.Empty;
}

public sealed class PairGameResult
{
    public double[] RowMinima { get; set; } = Array.Empty<double>();
    public double[] ColumnMaxima { get; set; } = Array.Empty<double>();
    public double Maximin { get; set; }
    public double Minimax { get; set; }
    public bool HasSaddlePoint { get; set; }
    public int SaddleRowIndex { get; set; } = -1;
    public int SaddleColumnIndex { get; set; } = -1;
    public double GameValue { get; set; }
    public double ShiftAdded { get; set; }
    public double[][] ShiftedMatrix { get; set; } = Array.Empty<double[]>();
    public double[] RowMixedStrategy { get; set; } = Array.Empty<double>();
    public double[] ColumnMixedStrategy { get; set; } = Array.Empty<double>();
    public double[] ExpectedPayoffAgainstColumns { get; set; } = Array.Empty<double>();
    public double[] ExpectedPayoffForRows { get; set; } = Array.Empty<double>();
    public string Conclusion { get; set; } = string.Empty;
    public string PlainLanguageExplanation { get; set; } = string.Empty;
}

public sealed class NatureDecisionResult
{
    public MatrixMeaning MatrixMeaning { get; set; }
    public double[] WorstValues { get; set; } = Array.Empty<double>();
    public double[] BestValues { get; set; } = Array.Empty<double>();
    public double[] ColumnReferenceValues { get; set; } = Array.Empty<double>();
    public double[][] RegretMatrix { get; set; } = Array.Empty<double[]>();
    public double[] MaxRegrets { get; set; } = Array.Empty<double>();
    public double[] HurwiczScores { get; set; } = Array.Empty<double>();
    public double[] BayesScores { get; set; } = Array.Empty<double>();
    public double[] LaplaceScores { get; set; } = Array.Empty<double>();
    public double[] Probabilities { get; set; } = Array.Empty<double>();
    public CriterionRecommendation Wald { get; set; } = new();
    public CriterionRecommendation Savage { get; set; } = new();
    public CriterionRecommendation Hurwicz { get; set; } = new();
    public CriterionRecommendation Bayes { get; set; } = new();
    public CriterionRecommendation Laplace { get; set; } = new();
    public string Conclusion { get; set; } = string.Empty;
    public string PlainLanguageExplanation { get; set; } = string.Empty;
}

public sealed class GameTheoryResult
{
    public GameTheoryTaskKind TaskKind { get; set; }
    public PairGameResult PairGame { get; set; }
    public NatureDecisionResult Nature { get; set; }
    public string Conclusion { get; set; } = string.Empty;
}
