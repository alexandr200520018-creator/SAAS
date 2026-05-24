namespace DecisionMakingApp;

public sealed class FuzzyCharacteristic
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
}

public sealed class FuzzyCompositionProblem
{
    public string Title { get; set; } = "Оценка угроз ИБ методом нечётких композиций";
    public string TaskDescription { get; set; } = string.Empty;
    public string ScaleDescription { get; set; } = string.Empty;
    public FuzzyCharacteristic[] Characteristics { get; set; } = Array.Empty<FuzzyCharacteristic>();
    public string[] Assets { get; set; } = Array.Empty<string>();
    public string[] Attacks { get; set; } = Array.Empty<string>();
    public double[][] AssetCharacteristicMatrix { get; set; } = Array.Empty<double[]>();
    public double[][] CharacteristicAttackMatrix { get; set; } = Array.Empty<double[]>();
}

public sealed class FuzzyCompositionCellTrace
{
    public double Value { get; set; }
    public int CharacteristicIndex { get; set; }
    public string CharacteristicCode { get; set; } = string.Empty;
}

public sealed class FuzzyCompositionResult
{
    public double[][] MaxMinMatrix { get; set; } = Array.Empty<double[]>();
    public double[][] MaxProdMatrix { get; set; } = Array.Empty<double[]>();
    public double[][] CombinedMatrix { get; set; } = Array.Empty<double[]>();
    public FuzzyCompositionCellTrace[][] MaxMinTrace { get; set; } = Array.Empty<FuzzyCompositionCellTrace[]>();
    public FuzzyCompositionCellTrace[][] MaxProdTrace { get; set; } = Array.Empty<FuzzyCompositionCellTrace[]>();
    public Dictionary<string, double> AttackScores { get; set; } = new();
    public string MostProbableThreat { get; set; } = string.Empty;
    public double MostProbableThreatScore { get; set; }
    public string CriticalAsset { get; set; } = string.Empty;
    public string CriticalThreat { get; set; } = string.Empty;
    public double CriticalPairScore { get; set; }
    public string Conclusion { get; set; } = string.Empty;
}
