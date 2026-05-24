namespace DecisionMakingApp;

public static class GameTheoryTemplateCatalog
{
    public static IReadOnlyList<GameTheoryTemplate> Create()
    {
        return new List<GameTheoryTemplate>
        {
            new GameTheoryTemplate
            {
                ExampleLabel = "Пример 1",
                Title = "Выбор IDS против хакерских атак",
                TaskKind = GameTheoryTaskKind.PairGame,
                MatrixMeaning = MatrixMeaning.Payoff,
                MethodLabel = "Парная игра",
                MethodNote = "Метод решения: парная антагонистическая игра двух сторон. Компания выбирает стратегию защиты, а хакер — тип атаки. Сначала сравниваются максимин и минимакс. Если седловой точки нет, задача решается в смешанных стратегиях через линейное программирование.",
                Description = "Данный шаблон помогает выбрать оптимальную стратегию защиты от хакерских атак и показать, почему в кибербезопасности важно учитывать действия противника, а не только свои возможности.",
                RowEntityName = "Компания (защита)",
                ColumnEntityName = "Хакер (атака)",
                RowStrategies = new[] { "A1 — сигнатурный анализ", "A2 — поведенческий анализ", "A3 — гибридная система" },
                ColumnStrategies = new[] { "B1 — DoS-атака", "B2 — SQL-инъекция", "B3 — фишинг" },
                Matrix = Rows(
                    new[] { 70.0, 40.0, 30.0 },
                    new[] { 50.0, 80.0, 20.0 },
                    new[] { 60.0, 60.0, 70.0 })
            },
            new GameTheoryTemplate
            {
                ExampleLabel = "Пример 2",
                Title = "Выбор рекламной кампании двумя брендами",
                TaskKind = GameTheoryTaskKind.PairGame,
                MatrixMeaning = MatrixMeaning.Payoff,
                MethodLabel = "Парная игра",
                MethodNote = "Метод решения: парная конкурентная игра. Первая фирма выбирает рекламный канал, а вторая фирма — ответный ход. Сначала ищется решение в чистых стратегиях. Если его нет, находятся смешанные стратегии, которые страхуют фирму от самого сильного ответа конкурента.",
                Description = "Данный шаблон помогает выбрать рекламную стратегию в конкурентной борьбе и наглядно показывает, как действия одного бренда меняют эффективность рекламы другого бренда.",
                RowEntityName = "Фирма A",
                ColumnEntityName = "Фирма B",
                RowStrategies = new[] { "A1 — ТВ", "A2 — интернет", "A3 — соцсети" },
                ColumnStrategies = new[] { "B1 — скидки", "B2 — улучшение сервиса", "B3 — агрессивная реклама" },
                Matrix = Rows(
                    new[] { 40.0, 30.0, 50.0 },
                    new[] { 55.0, 45.0, 35.0 },
                    new[] { 45.0, 50.0, 40.0 })
            },
            new GameTheoryTemplate
            {
                ExampleLabel = "Пример 3",
                Title = "Выбор стратегии резервного копирования",
                TaskKind = GameTheoryTaskKind.Nature,
                MatrixMeaning = MatrixMeaning.Loss,
                MethodLabel = "Игра с природой",
                MethodNote = "Метод решения: игра с природой. Здесь нет разумного противника, а неопределённость задаётся состояниями среды: сбоями, вирусами, пожаром и другими событиями. Решение оценивается по критериям Вальда, Сэвиджа, Гурвица, Байеса и Лапласа.",
                Description = "Данный шаблон помогает выбрать стратегию резервного копирования при разных типах сбоев. Матрица трактуется как потери: чем меньше значение, тем лучше решение для администратора.",
                RowEntityName = "Администратор",
                ColumnEntityName = "Состояния среды",
                RowStrategies = new[] { "A1 — ежедневное полное резервирование", "A2 — еженедельное инкрементное", "A3 — облачное резервирование" },
                ColumnStrategies = new[] { "P1 — сбой диска", "P2 — вирус-шифровальщик", "P3 — пожар в ЦОД" },
                Matrix = Rows(
                    new[] { 5.0, 20.0, 80.0 },
                    new[] { 15.0, 10.0, 90.0 },
                    new[] { 8.0, 25.0, 30.0 }),
                DefaultProbabilities = new[] { 0.50, 0.30, 0.20 },
                DefaultHurwiczLambda = 0.60
            },
            new GameTheoryTemplate
            {
                ExampleLabel = "Пример 4",
                Title = "Выбор локации для открытия кафе",
                TaskKind = GameTheoryTaskKind.Nature,
                MatrixMeaning = MatrixMeaning.Payoff,
                MethodLabel = "Игра с природой",
                MethodNote = "Метод решения: игра с природой. Предприниматель выбирает локацию, а итог зависит от будущей экономической ситуации, которую нельзя контролировать напрямую. Решение оценивается сразу несколькими критериями: осторожным, риск-ориентированным и вероятностным.",
                Description = "Данный шаблон помогает выбрать локацию для кафе при неопределённой экономической ситуации. Матрица трактуется как прибыль: чем больше значение, тем лучше вариант для предпринимателя.",
                RowEntityName = "Предприниматель",
                ColumnEntityName = "Экономическая ситуация",
                RowStrategies = new[] { "A1 — центр города", "A2 — спальный район", "A3 — вокзал" },
                ColumnStrategies = new[] { "P1 — рост доходов населения", "P2 — стагнация", "P3 — кризис" },
                Matrix = Rows(
                    new[] { 12.0, 6.0, 2.0 },
                    new[] { 8.0, 7.0, 5.0 },
                    new[] { 15.0, 3.0, 1.0 }),
                DefaultProbabilities = new[] { 0.20, 0.55, 0.25 },
                DefaultHurwiczLambda = 0.60
            }
        };
    }

    private static double[][] Rows(params double[][] rows) => rows;
}

public sealed class GameTheorySolver
{
    private readonly VertexEnumerationSolver _vertexSolver = new();

    public GameTheoryResult Solve(GameTheoryProblem problem)
    {
        Validate(problem);

        return problem.TaskKind switch
        {
            GameTheoryTaskKind.PairGame => SolvePair(problem),
            GameTheoryTaskKind.Nature => SolveNature(problem),
            _ => throw new InvalidOperationException("Неизвестный тип задачи по теории игр.")
        };
    }

    private static void Validate(GameTheoryProblem problem)
    {
        if (problem.RowStrategies.Length == 0)
            throw new InvalidOperationException("Нужно задать хотя бы одну стратегию по строкам.");
        if (problem.ColumnStrategies.Length == 0)
            throw new InvalidOperationException("Нужно задать хотя бы одну стратегию по столбцам.");
        if (problem.Matrix.Length != problem.RowStrategies.Length)
            throw new InvalidOperationException("Число строк матрицы не совпадает с числом стратегий по строкам.");

        var expectedColumns = problem.ColumnStrategies.Length;
        for (var i = 0; i < problem.Matrix.Length; i++)
        {
            if (problem.Matrix[i].Length != expectedColumns)
                throw new InvalidOperationException("Матрица должна быть прямоугольной: у всех строк должно быть одинаковое число столбцов.");
        }

        if (problem.TaskKind == GameTheoryTaskKind.Nature)
        {
            if (problem.HurwiczLambda < 0.0 || problem.HurwiczLambda > 1.0)
                throw new InvalidOperationException("Коэффициент Гурвица должен лежать в диапазоне от 0 до 1.");
            if (problem.StateProbabilities.Length > 0 && problem.StateProbabilities.Length != problem.ColumnStrategies.Length)
                throw new InvalidOperationException("Число вероятностей состояний должно совпадать с числом столбцов матрицы.");
        }
    }

    private GameTheoryResult SolvePair(GameTheoryProblem problem)
    {
        var matrix = problem.Matrix;
        var rows = matrix.Length;
        var cols = problem.ColumnStrategies.Length;

        var rowMinima = new double[rows];
        for (var i = 0; i < rows; i++)
            rowMinima[i] = matrix[i].Min();

        var columnMaxima = new double[cols];
        for (var j = 0; j < cols; j++)
            columnMaxima[j] = matrix.Max(row => row[j]);

        var maximin = rowMinima.Max();
        var minimax = columnMaxima.Min();

        var hasSaddle = Math.Abs(maximin - minimax) <= 1e-7;
        var saddleRow = -1;
        var saddleColumn = -1;
        if (hasSaddle)
        {
            for (var i = 0; i < rows && saddleRow < 0; i++)
            {
                if (Math.Abs(rowMinima[i] - maximin) > 1e-7)
                    continue;

                for (var j = 0; j < cols; j++)
                {
                    if (Math.Abs(columnMaxima[j] - minimax) <= 1e-7 && Math.Abs(matrix[i][j] - maximin) <= 1e-7)
                    {
                        saddleRow = i;
                        saddleColumn = j;
                        break;
                    }
                }
            }
        }

        double[] rowStrategy;
        double[] columnStrategy;
        double value;
        var shift = 0.0;
        double[][] shiftedMatrix;

        if (hasSaddle && saddleRow >= 0 && saddleColumn >= 0)
        {
            rowStrategy = UnitVector(rows, saddleRow);
            columnStrategy = UnitVector(cols, saddleColumn);
            value = matrix[saddleRow][saddleColumn];
            shiftedMatrix = CloneMatrix(matrix);
        }
        else
        {
            var minEntry = matrix.Min(row => row.Min());
            shift = minEntry <= 0.0 ? 1.0 - minEntry : 0.0;
            shiftedMatrix = matrix
                .Select(row => row.Select(cell => cell + shift).ToArray())
                .ToArray();

            var rowLpConstraints = new List<LinearConstraint>();
            for (var j = 0; j < cols; j++)
            {
                var coefficients = new double[rows];
                for (var i = 0; i < rows; i++)
                    coefficients[i] = shiftedMatrix[i][j];

                rowLpConstraints.Add(new LinearConstraint
                {
                    Label = problem.ColumnStrategies[j],
                    Coefficients = coefficients,
                    Relation = RelationOperator.GreaterOrEqual,
                    RightHandSide = 1.0
                });
            }

            var rowLp = _vertexSolver.Solve(rows, rowLpConstraints, Enumerable.Repeat(1.0, rows).ToArray(), OptimizationSense.Minimize);
            if (rowLp.BestSolution == null)
                throw new InvalidOperationException("Не удалось найти смешанную стратегию первого игрока. Проверьте матрицу.");

            var u = rowLp.BestSolution.Select(CleanSmall).ToArray();
            var uSum = u.Sum();
            if (uSum <= 0.0)
                throw new InvalidOperationException("Не удалось нормализовать смешанную стратегию первого игрока.");
            rowStrategy = Normalize(u);
            var shiftedValue = 1.0 / uSum;
            value = shiftedValue - shift;

            var columnLpConstraints = new List<LinearConstraint>();
            for (var i = 0; i < rows; i++)
            {
                columnLpConstraints.Add(new LinearConstraint
                {
                    Label = problem.RowStrategies[i],
                    Coefficients = shiftedMatrix[i].ToArray(),
                    Relation = RelationOperator.LessOrEqual,
                    RightHandSide = 1.0
                });
            }

            var columnLp = _vertexSolver.Solve(cols, columnLpConstraints, Enumerable.Repeat(1.0, cols).ToArray(), OptimizationSense.Maximize);
            if (columnLp.BestSolution == null)
                throw new InvalidOperationException("Не удалось найти смешанную стратегию второго игрока. Проверьте матрицу.");

            var z = columnLp.BestSolution.Select(CleanSmall).ToArray();
            var zSum = z.Sum();
            if (zSum <= 0.0)
                throw new InvalidOperationException("Не удалось нормализовать смешанную стратегию второго игрока.");
            columnStrategy = Normalize(z);
        }

        var againstColumns = new double[cols];
        for (var j = 0; j < cols; j++)
        {
            var sum = 0.0;
            for (var i = 0; i < rows; i++)
                sum += rowStrategy[i] * matrix[i][j];
            againstColumns[j] = sum;
        }

        var forRows = new double[rows];
        for (var i = 0; i < rows; i++)
        {
            var sum = 0.0;
            for (var j = 0; j < cols; j++)
                sum += matrix[i][j] * columnStrategy[j];
            forRows[i] = sum;
        }

        string conclusion;
        string explanation;
        if (hasSaddle && saddleRow >= 0 && saddleColumn >= 0)
        {
            conclusion = "Игра имеет седловую точку: оптимальное решение найдено в чистых стратегиях.";
            explanation = "Это означает, что у обеих сторон есть устойчивый выбор без рандомизации. " +
                          problem.RowEntityName + " выбирает «" + problem.RowStrategies[saddleRow] + "», а " +
                          problem.ColumnEntityName + " отвечает стратегией «" + problem.ColumnStrategies[saddleColumn] + "». " +
                          "Цена игры для первого игрока равна " + Numeric.Format(value) + ".";
        }
        else
        {
            conclusion = "Седловой точки нет: задача решается в смешанных стратегиях.";
            explanation = "Это означает, что фиксированная чистая стратегия делает сторону предсказуемой. " +
                          "Поэтому участникам выгодно распределять частоты использования стратегий. Цена игры для первого игрока равна " +
                          Numeric.Format(value) + ", а найденные вероятности показывают, как часто стоит использовать каждую стратегию в долгосрочной серии однотипных ситуаций.";
        }

        return new GameTheoryResult
        {
            TaskKind = GameTheoryTaskKind.PairGame,
            Conclusion = conclusion,
            PairGame = new PairGameResult
            {
                RowMinima = rowMinima,
                ColumnMaxima = columnMaxima,
                Maximin = maximin,
                Minimax = minimax,
                HasSaddlePoint = hasSaddle && saddleRow >= 0 && saddleColumn >= 0,
                SaddleRowIndex = saddleRow,
                SaddleColumnIndex = saddleColumn,
                GameValue = value,
                ShiftAdded = shift,
                ShiftedMatrix = shiftedMatrix,
                RowMixedStrategy = rowStrategy,
                ColumnMixedStrategy = columnStrategy,
                ExpectedPayoffAgainstColumns = againstColumns,
                ExpectedPayoffForRows = forRows,
                Conclusion = conclusion,
                PlainLanguageExplanation = explanation
            }
        };
    }

    private GameTheoryResult SolveNature(GameTheoryProblem problem)
    {
        var matrix = problem.Matrix;
        var rows = matrix.Length;
        var cols = problem.ColumnStrategies.Length;
        var isPayoff = problem.MatrixMeaning == MatrixMeaning.Payoff;

        var probabilities = NormalizeProbabilities(problem.StateProbabilities, cols);

        var worstValues = new double[rows];
        var bestValues = new double[rows];
        for (var i = 0; i < rows; i++)
        {
            worstValues[i] = isPayoff ? matrix[i].Min() : matrix[i].Max();
            bestValues[i] = isPayoff ? matrix[i].Max() : matrix[i].Min();
        }

        var referenceByColumn = new double[cols];
        for (var j = 0; j < cols; j++)
            referenceByColumn[j] = isPayoff ? matrix.Max(row => row[j]) : matrix.Min(row => row[j]);

        var regrets = new double[rows][];
        var maxRegrets = new double[rows];
        for (var i = 0; i < rows; i++)
        {
            regrets[i] = new double[cols];
            for (var j = 0; j < cols; j++)
                regrets[i][j] = isPayoff ? referenceByColumn[j] - matrix[i][j] : matrix[i][j] - referenceByColumn[j];
            maxRegrets[i] = regrets[i].Max();
        }

        var hurwiczScores = new double[rows];
        var bayesScores = new double[rows];
        var laplaceScores = new double[rows];
        for (var i = 0; i < rows; i++)
        {
            hurwiczScores[i] = problem.HurwiczLambda * worstValues[i] + (1.0 - problem.HurwiczLambda) * bestValues[i];
            bayesScores[i] = WeightedAverage(matrix[i], probabilities);
            laplaceScores[i] = matrix[i].Average();
        }

        var waldIndex = SelectBestIndex(worstValues, isPayoff);
        var savageIndex = SelectBestIndex(maxRegrets, false);
        var hurwiczIndex = SelectBestIndex(hurwiczScores, isPayoff);
        var bayesIndex = SelectBestIndex(bayesScores, isPayoff);
        var laplaceIndex = SelectBestIndex(laplaceScores, isPayoff);

        var wald = new CriterionRecommendation
        {
            CriterionName = "Вальд",
            StrategyIndex = waldIndex,
            StrategyName = problem.RowStrategies[waldIndex],
            CriterionValue = worstValues[waldIndex],
            HigherIsBetter = isPayoff,
            Explanation = isPayoff
                ? "Выбирается стратегия с наибольшим гарантированным результатом в худшем состоянии природы."
                : "Выбирается стратегия с наименьшей максимальной потерей в худшем состоянии природы."
        };

        var savage = new CriterionRecommendation
        {
            CriterionName = "Сэвидж",
            StrategyIndex = savageIndex,
            StrategyName = problem.RowStrategies[savageIndex],
            CriterionValue = maxRegrets[savageIndex],
            HigherIsBetter = false,
            Explanation = "Строится матрица сожалений (рисков), затем выбирается стратегия с минимальным максимальным сожалением."
        };

        var hurwicz = new CriterionRecommendation
        {
            CriterionName = "Гурвиц",
            StrategyIndex = hurwiczIndex,
            StrategyName = problem.RowStrategies[hurwiczIndex],
            CriterionValue = hurwiczScores[hurwiczIndex],
            HigherIsBetter = isPayoff,
            Explanation = "Критерий Гурвица сочетает осторожность и оптимизм. Коэффициент λ = " + Numeric.Format(problem.HurwiczLambda) + "."
        };

        var bayes = new CriterionRecommendation
        {
            CriterionName = "Байес",
            StrategyIndex = bayesIndex,
            StrategyName = problem.RowStrategies[bayesIndex],
            CriterionValue = bayesScores[bayesIndex],
            HigherIsBetter = isPayoff,
            Explanation = "Критерий Байеса использует введённые вероятности состояний природы и выбирает стратегию с лучшим средним результатом."
        };

        var laplace = new CriterionRecommendation
        {
            CriterionName = "Лаплас",
            StrategyIndex = laplaceIndex,
            StrategyName = problem.RowStrategies[laplaceIndex],
            CriterionValue = laplaceScores[laplaceIndex],
            HigherIsBetter = isPayoff,
            Explanation = "Критерий Лапласа считает состояния природы равновероятными и сравнивает средние значения по строкам."
        };

        var recommendations = new[] { wald.StrategyName, savage.StrategyName, hurwicz.StrategyName, bayes.StrategyName, laplace.StrategyName };
        var leader = recommendations
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .First();

        var conclusion = leader.Count() >= 3
            ? "Большинство критериев поддерживают стратегию «" + leader.Key + "». Это самый устойчивый вариант при выбранных исходных данных."
            : "Критерии дают разные рекомендации, поэтому выбор зависит от отношения к риску: осторожный подход и вероятностный подход приводят к разным вариантам.";

        var explanation = isPayoff
            ? "Матрица понимается как прибыль или полезность, поэтому большее значение лучше. Осторожные критерии смотрят на худший сценарий, а Байес и Лаплас — на средний ожидаемый результат."
            : "Матрица понимается как потери или затраты, поэтому меньшее значение лучше. Осторожные критерии стараются ограничить максимальный ущерб, а Байес и Лаплас — средние потери.";

        return new GameTheoryResult
        {
            TaskKind = GameTheoryTaskKind.Nature,
            Conclusion = conclusion,
            Nature = new NatureDecisionResult
            {
                MatrixMeaning = problem.MatrixMeaning,
                WorstValues = worstValues,
                BestValues = bestValues,
                ColumnReferenceValues = referenceByColumn,
                RegretMatrix = regrets,
                MaxRegrets = maxRegrets,
                HurwiczScores = hurwiczScores,
                BayesScores = bayesScores,
                LaplaceScores = laplaceScores,
                Probabilities = probabilities,
                Wald = wald,
                Savage = savage,
                Hurwicz = hurwicz,
                Bayes = bayes,
                Laplace = laplace,
                Conclusion = conclusion,
                PlainLanguageExplanation = explanation
            }
        };
    }

    private static double WeightedAverage(IReadOnlyList<double> values, IReadOnlyList<double> weights)
    {
        var sum = 0.0;
        for (var i = 0; i < values.Count; i++)
            sum += values[i] * weights[i];
        return sum;
    }

    private static int SelectBestIndex(IReadOnlyList<double> values, bool chooseMaximum)
    {
        var bestIndex = 0;
        for (var i = 1; i < values.Count; i++)
        {
            var better = chooseMaximum ? values[i] > values[bestIndex] + 1e-9 : values[i] < values[bestIndex] - 1e-9;
            if (better)
                bestIndex = i;
        }
        return bestIndex;
    }

    private static double[] NormalizeProbabilities(IReadOnlyList<double> values, int count)
    {
        if (values == null || values.Count == 0)
            return Enumerable.Repeat(1.0 / count, count).ToArray();

        var cleaned = values.Select(v => Math.Max(0.0, v)).ToArray();
        var sum = cleaned.Sum();
        if (sum <= 0.0)
            throw new InvalidOperationException("Сумма вероятностей должна быть положительной.");
        return cleaned.Select(v => v / sum).ToArray();
    }

    private static double[] Normalize(IReadOnlyList<double> values)
    {
        var cleaned = values.Select(CleanSmall).ToArray();
        var sum = cleaned.Sum();
        if (sum <= 0.0)
            throw new InvalidOperationException("Сумма вероятностей должна быть положительной.");
        return cleaned.Select(v => v / sum).ToArray();
    }

    private static double CleanSmall(double value)
    {
        return Math.Abs(value) < 1e-9 ? 0.0 : value;
    }

    private static double[] UnitVector(int size, int index)
    {
        var result = new double[size];
        if (index >= 0 && index < size)
            result[index] = 1.0;
        return result;
    }

    private static double[][] CloneMatrix(double[][] matrix)
    {
        var result = new double[matrix.Length][];
        for (var i = 0; i < matrix.Length; i++)
            result[i] = matrix[i].ToArray();
        return result;
    }
}
