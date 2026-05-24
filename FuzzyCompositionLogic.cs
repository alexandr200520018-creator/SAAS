namespace DecisionMakingApp;

public sealed class FuzzyCompositionSolver
{
    public FuzzyCompositionResult Solve(FuzzyCompositionProblem problem)
    {
        Validate(problem);

        var characteristicCount = problem.Characteristics.Length;
        var assetCount = problem.Assets.Length;
        var attackCount = problem.Attacks.Length;

        var maxMin = CreateMatrix(assetCount, attackCount);
        var maxProd = CreateMatrix(assetCount, attackCount);
        var combined = CreateMatrix(assetCount, attackCount);
        var minTrace = CreateTraceMatrix(assetCount, attackCount);
        var prodTrace = CreateTraceMatrix(assetCount, attackCount);

        for (var assetIndex = 0; assetIndex < assetCount; assetIndex++)
        {
            for (var attackIndex = 0; attackIndex < attackCount; attackIndex++)
            {
                var bestMin = double.NegativeInfinity;
                var bestProd = double.NegativeInfinity;
                var bestMinCharacteristic = 0;
                var bestProdCharacteristic = 0;

                for (var characteristicIndex = 0; characteristicIndex < characteristicCount; characteristicIndex++)
                {
                    var left = problem.AssetCharacteristicMatrix[characteristicIndex][assetIndex];
                    var right = problem.CharacteristicAttackMatrix[characteristicIndex][attackIndex];

                    var minValue = Math.Min(left, right);
                    if (minValue > bestMin)
                    {
                        bestMin = minValue;
                        bestMinCharacteristic = characteristicIndex;
                    }

                    var prodValue = left * right;
                    if (prodValue > bestProd)
                    {
                        bestProd = prodValue;
                        bestProdCharacteristic = characteristicIndex;
                    }
                }

                maxMin[assetIndex][attackIndex] = bestMin;
                maxProd[assetIndex][attackIndex] = bestProd;
                combined[assetIndex][attackIndex] = (bestMin + bestProd) / 2.0;

                minTrace[assetIndex][attackIndex] = new FuzzyCompositionCellTrace
                {
                    Value = bestMin,
                    CharacteristicIndex = bestMinCharacteristic,
                    CharacteristicCode = problem.Characteristics[bestMinCharacteristic].Code
                };

                prodTrace[assetIndex][attackIndex] = new FuzzyCompositionCellTrace
                {
                    Value = bestProd,
                    CharacteristicIndex = bestProdCharacteristic,
                    CharacteristicCode = problem.Characteristics[bestProdCharacteristic].Code
                };
            }
        }

        var attackScores = new Dictionary<string, double>();
        for (var attackIndex = 0; attackIndex < attackCount; attackIndex++)
        {
            var sum = 0.0;
            for (var assetIndex = 0; assetIndex < assetCount; assetIndex++)
                sum += combined[assetIndex][attackIndex];
            attackScores[problem.Attacks[attackIndex]] = sum / assetCount;
        }

        var bestAttack = attackScores.OrderByDescending(x => x.Value).First();

        var criticalAssetIndex = 0;
        var criticalAttackIndex = 0;
        var criticalScore = double.NegativeInfinity;
        for (var assetIndex = 0; assetIndex < assetCount; assetIndex++)
        {
            for (var attackIndex = 0; attackIndex < attackCount; attackIndex++)
            {
                if (combined[assetIndex][attackIndex] > criticalScore)
                {
                    criticalScore = combined[assetIndex][attackIndex];
                    criticalAssetIndex = assetIndex;
                    criticalAttackIndex = attackIndex;
                }
            }
        }

        var result = new FuzzyCompositionResult
        {
            MaxMinMatrix = maxMin,
            MaxProdMatrix = maxProd,
            CombinedMatrix = combined,
            MaxMinTrace = minTrace,
            MaxProdTrace = prodTrace,
            AttackScores = attackScores,
            MostProbableThreat = bestAttack.Key,
            MostProbableThreatScore = bestAttack.Value,
            CriticalAsset = problem.Assets[criticalAssetIndex],
            CriticalThreat = problem.Attacks[criticalAttackIndex],
            CriticalPairScore = criticalScore
        };

        result.Conclusion =
            "Наибольшая средняя оценка соответствия по всем активам получена для угрозы «" +
            result.MostProbableThreat + "» (" + Numeric.Format(result.MostProbableThreatScore) + "). " +
            "Самая критичная пара актив–угроза: «" + result.CriticalAsset + " — " + result.CriticalThreat +
            "» (" + Numeric.Format(result.CriticalPairScore) + ").";

        return result;
    }

    private static double[][] CreateMatrix(int rows, int columns)
    {
        var result = new double[rows][];
        for (var i = 0; i < rows; i++)
            result[i] = new double[columns];
        return result;
    }

    private static FuzzyCompositionCellTrace[][] CreateTraceMatrix(int rows, int columns)
    {
        var result = new FuzzyCompositionCellTrace[rows][];
        for (var i = 0; i < rows; i++)
            result[i] = new FuzzyCompositionCellTrace[columns];
        return result;
    }

    private static void Validate(FuzzyCompositionProblem problem)
    {
        if (problem.Characteristics.Length == 0)
            throw new InvalidOperationException("Не заданы характеристики угрозы.");
        if (problem.Assets.Length == 0)
            throw new InvalidOperationException("Не заданы элементы инфраструктуры.");
        if (problem.Attacks.Length == 0)
            throw new InvalidOperationException("Не заданы виды атак.");

        ValidateMatrix(problem.AssetCharacteristicMatrix, problem.Characteristics.Length, problem.Assets.Length, "таблица активов");
        ValidateMatrix(problem.CharacteristicAttackMatrix, problem.Characteristics.Length, problem.Attacks.Length, "таблица атак");
    }

    private static void ValidateMatrix(double[][] matrix, int expectedRows, int expectedColumns, string name)
    {
        if (matrix.Length != expectedRows)
            throw new InvalidOperationException("Неверное количество строк в матрице «" + name + "».");

        for (var i = 0; i < expectedRows; i++)
        {
            if (matrix[i].Length != expectedColumns)
                throw new InvalidOperationException("Неверное количество столбцов в матрице «" + name + "», строка " + (i + 1) + ".");

            for (var j = 0; j < expectedColumns; j++)
            {
                var value = matrix[i][j];
                if (double.IsNaN(value) || double.IsInfinity(value) || value < 0.0 || value > 1.0)
                    throw new InvalidOperationException("Все значения должны быть в диапазоне [0;1]. Ошибка в матрице «" + name + "», строка " + (i + 1) + ", столбец " + (j + 1) + ".");
            }
        }
    }
}

public static class FuzzyCompositionDemoData
{
    public static FuzzyCompositionProblem CreateDefault()
    {
        var characteristics = new[]
        {
            new FuzzyCharacteristic { Code = "Confidentiality", Name = "ущерб конфиденциальности", ShortDescription = "потери при утечке данных" },
            new FuzzyCharacteristic { Code = "Integrity", Name = "ущерб целостности", ShortDescription = "потери при изменении данных/системы" },
            new FuzzyCharacteristic { Code = "Availability", Name = "ущерб доступности", ShortDescription = "потери при отказе сервиса" },
            new FuzzyCharacteristic { Code = "PublicExposure", Name = "внешняя доступность", ShortDescription = "доступность актива из внешней сети" },
            new FuzzyCharacteristic { Code = "PatchGap", Name = "уровень непропатченности", ShortDescription = "чем выше, тем хуже состояние патчей" },
            new FuzzyCharacteristic { Code = "AccessLevel", Name = "уровень доступа", ShortDescription = "уровень доступа злоумышленника" },
            new FuzzyCharacteristic { Code = "Exploitability", Name = "эксплуатируемость", ShortDescription = "доступность рабочих способов атаки" },
            new FuzzyCharacteristic { Code = "AttackEase", Name = "простота атаки", ShortDescription = "чем выше, тем легче выполнить атаку" },
            new FuzzyCharacteristic { Code = "UserInteraction", Name = "участие пользователя", ShortDescription = "нужны ли действия пользователя" },
            new FuzzyCharacteristic { Code = "NetworkPosition", Name = "позиция в сети", ShortDescription = "близость к периметру и сетевым путям атаки" },
            new FuzzyCharacteristic { Code = "InternalExposure", Name = "внутренняя доступность", ShortDescription = "доступность для внутренних угроз" },
            new FuzzyCharacteristic { Code = "WeakMFA", Name = "слабость MFA", ShortDescription = "недостаточность многофакторной защиты" },
            new FuzzyCharacteristic { Code = "PhishingSusceptibility", Name = "подверженность фишингу", ShortDescription = "вероятность успешного фишингового воздействия" },
            new FuzzyCharacteristic { Code = "ThreatFrequency", Name = "частота атак", ShortDescription = "как часто атакуют такой тип актива/угрозы" },
            new FuzzyCharacteristic { Code = "ZeroDayProbability", Name = "вероятность zero-day", ShortDescription = "вероятность неизвестных уязвимостей" }
        };

        var assets = new[] { "Сервер", "АРМ", "Сетевое оборудование", "База данных", "АСУ ТП" };
        var attacks = new[] { "DDoS", "SQL-инъекция", "XSS", "Фишинг", "Brute force" };

        var assetCharacteristicMatrix = new[]
        {
            new[] { 0.9, 0.5, 0.6, 1.0, 0.7 },
            new[] { 0.8, 0.6, 0.9, 0.9, 0.8 },
            new[] { 0.7, 0.4, 1.0, 0.5, 0.9 },
            new[] { 0.6, 0.3, 0.8, 0.4, 0.2 },
            new[] { 0.9, 0.7, 0.9, 0.8, 0.9 },
            new[] { 0.8, 0.6, 0.5, 0.7, 0.4 },
            new[] { 0.8, 0.7, 0.9, 0.6, 0.9 },
            new[] { 0.8, 0.6, 0.7, 0.5, 0.9 },
            new[] { 0.3, 0.5, 0.2, 0.4, 0.3 },
            new[] { 0.6, 0.4, 0.5, 0.7, 0.3 },
            new[] { 0.6, 0.8, 0.7, 0.5, 0.4 },
            new[] { 0.3, 0.5, 0.2, 0.7, 0.1 },
            new[] { 0.2, 0.8, 0.1, 0.3, 0.2 },
            new[] { 0.9, 0.6, 0.8, 0.5, 0.7 },
            new[] { 0.6, 0.3, 0.8, 0.4, 0.9 }
        };

        var characteristicAttackMatrix = new[]
        {
            new[] { 0.1, 1.0, 0.8, 0.9, 0.6 },
            new[] { 0.2, 1.0, 0.9, 0.5, 0.4 },
            new[] { 1.0, 0.3, 0.2, 0.1, 0.2 },
            new[] { 0.9, 0.7, 0.7, 0.8, 0.6 },
            new[] { 0.6, 0.9, 0.8, 0.2, 0.5 },
            new[] { 0.3, 0.7, 0.6, 0.4, 0.8 },
            new[] { 0.8, 0.9, 0.9, 0.7, 0.9 },
            new[] { 0.9, 0.7, 0.7, 0.3, 0.9 },
            new[] { 0.1, 0.3, 0.4, 1.0, 0.2 },
            new[] { 0.8, 0.6, 0.6, 0.4, 0.5 },
            new[] { 0.3, 0.5, 0.5, 0.6, 0.4 },
            new[] { 0.1, 0.3, 0.2, 0.4, 0.9 },
            new[] { 0.1, 0.2, 0.2, 1.0, 0.3 },
            new[] { 1.0, 0.8, 0.7, 0.9, 0.9 },
            new[] { 0.3, 0.4, 0.4, 0.1, 0.3 }
        };

        return new FuzzyCompositionProblem
        {
            Title = "Оценка угроз ИБ методом max-min и max-prod",
            TaskDescription = "По двум нечётким отношениям строится итоговое соответствие элементов инфраструктуры типам атак.",
            ScaleDescription = "0 — признак не выражен, 1 — признак выражен максимально; значения являются экспертными степенями принадлежности.",
            Characteristics = characteristics,
            Assets = assets,
            Attacks = attacks,
            AssetCharacteristicMatrix = assetCharacteristicMatrix,
            CharacteristicAttackMatrix = characteristicAttackMatrix
        };
    }
}
