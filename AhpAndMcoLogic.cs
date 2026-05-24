namespace DecisionMakingApp;

public static class MathHelpers
{
    public static double Dot(IReadOnlyList<double> a, IReadOnlyList<double> b)
    {
        if (a.Count != b.Count)
            throw new InvalidOperationException("Размеры векторов не совпадают.");

        var sum = 0.0;
        for (var i = 0; i < a.Count; i++)
            sum += a[i] * b[i];
        return sum;
    }

    public static void EnsureSquarePositiveMatrix(string context, IReadOnlyList<IReadOnlyList<double>> matrix)
    {
        if (matrix.Count == 0)
            throw new InvalidOperationException(context + ": матрица пуста.");

        var size = matrix.Count;
        for (var i = 0; i < size; i++)
        {
            if (matrix[i].Count != size)
                throw new InvalidOperationException(context + ": матрица должна быть квадратной.");

            for (var j = 0; j < size; j++)
            {
                if (matrix[i][j] <= 0)
                    throw new InvalidOperationException(context + ": все элементы матрицы должны быть положительными.");
            }
        }
    }

    public static double[][] CloneMatrix(IReadOnlyList<IReadOnlyList<double>> matrix)
    {
        var result = new double[matrix.Count][];
        for (var i = 0; i < matrix.Count; i++)
            result[i] = matrix[i].ToArray();
        return result;
    }

    public static IEnumerable<int[]> Combinations(int n, int k)
    {
        if (k < 0 || k > n)
            yield break;

        var result = new int[k];
        for (var i = 0; i < k; i++)
            result[i] = i;

        while (true)
        {
            yield return result.ToArray();

            var i = k - 1;
            while (i >= 0 && result[i] == n - k + i)
                i--;
            if (i < 0)
                break;

            result[i]++;
            for (var j = i + 1; j < k; j++)
                result[j] = result[j - 1] + 1;
        }
    }

    public static double[] SolveLinearSystem(IReadOnlyList<IReadOnlyList<double>> a, IReadOnlyList<double> b)
    {
        var n = a.Count;
        if (n == 0)
            return Array.Empty<double>();

        var m = new double[n, n + 1];
        for (var i = 0; i < n; i++)
        {
            if (a[i].Count != n)
                return null;
            for (var j = 0; j < n; j++)
                m[i, j] = a[i][j];
            m[i, n] = b[i];
        }

        for (var col = 0; col < n; col++)
        {
            var pivot = col;
            for (var row = col + 1; row < n; row++)
                if (Math.Abs(m[row, col]) > Math.Abs(m[pivot, col]))
                    pivot = row;

            if (Math.Abs(m[pivot, col]) < 1e-10)
                return null;

            if (pivot != col)
            {
                for (var j = col; j <= n; j++)
                {
                    var temp = m[col, j];
                    m[col, j] = m[pivot, j];
                    m[pivot, j] = temp;
                }
            }

            var divisor = m[col, col];
            for (var j = col; j <= n; j++)
                m[col, j] /= divisor;

            for (var row = 0; row < n; row++)
            {
                if (row == col) continue;
                var factor = m[row, col];
                for (var j = col; j <= n; j++)
                    m[row, j] -= factor * m[col, j];
            }
        }

        var x = new double[n];
        for (var i = 0; i < n; i++)
            x[i] = m[i, n];
        return x;
    }
}

public sealed class AhpSolver
{
    public MatrixAnalysis AnalyzePairwiseMatrix(IReadOnlyList<string> names, IReadOnlyList<IReadOnlyList<double>> matrix)
    {
        MathHelpers.EnsureSquarePositiveMatrix("МАИ", matrix);
        if (names.Count != matrix.Count)
            throw new InvalidOperationException("Число названий не совпадает с размером матрицы.");

        var n = matrix.Count;
        var source = MathHelpers.CloneMatrix(matrix);
        var columnSums = new double[n];
        for (var j = 0; j < n; j++)
            for (var i = 0; i < n; i++)
                columnSums[j] += source[i][j];

        var normalized = new double[n][];
        var rowAverages = new double[n];
        for (var i = 0; i < n; i++)
        {
            normalized[i] = new double[n];
            var rowSum = 0.0;
            for (var j = 0; j < n; j++)
            {
                normalized[i][j] = source[i][j] / columnSums[j];
                rowSum += normalized[i][j];
            }
            rowAverages[i] = rowSum / n;
        }

        return new MatrixAnalysis
        {
            Names = names.ToArray(),
            Matrix = source,
            ColumnSums = columnSums,
            Normalized = normalized,
            RowAverages = rowAverages
        };
    }

    public AhpResult Solve(AhpProblem problem)
    {
        if (problem.Criteria.Length == 0)
            throw new InvalidOperationException("Нужно задать хотя бы один критерий.");
        if (problem.Alternatives.Length == 0)
            throw new InvalidOperationException("Нужно задать хотя бы одну альтернативу.");
        if (problem.AlternativeMatrices.Length != problem.Criteria.Length)
            throw new InvalidOperationException("Число матриц альтернатив должно совпадать с числом критериев.");

        var criteriaAnalysis = AnalyzePairwiseMatrix(problem.Criteria, problem.CriteriaMatrix);
        var altAnalyses = new List<MatrixAnalysis>();
        foreach (var matrix in problem.AlternativeMatrices)
            altAnalyses.Add(AnalyzePairwiseMatrix(problem.Alternatives, matrix));

        var globalScores = new double[problem.Alternatives.Length];
        for (var c = 0; c < problem.Criteria.Length; c++)
        {
            var criterionWeight = criteriaAnalysis.RowAverages[c];
            var local = altAnalyses[c].RowAverages;
            for (var a = 0; a < problem.Alternatives.Length; a++)
                globalScores[a] += criterionWeight * local[a];
        }

        var bestIndex = 0;
        for (var i = 1; i < globalScores.Length; i++)
            if (globalScores[i] > globalScores[bestIndex])
                bestIndex = i;

        var dict = new Dictionary<string, double>();
        for (var i = 0; i < problem.Alternatives.Length; i++)
            dict[problem.Alternatives[i]] = globalScores[i];

        var ordered = globalScores.OrderByDescending(x => x).ToArray();
        var margin = ordered.Length > 1 ? ordered[0] - ordered[1] : ordered[0];
        var conclusion = "Вывод: лучшей альтернативой является " + problem.Alternatives[bestIndex] +
                         " с итоговым приоритетом " + Numeric.Format(globalScores[bestIndex]) + ".";
        if (margin < 0.03)
            conclusion += " Разрыв с ближайшей альтернативой небольшой, поэтому при изменении числовых оценок лидер может измениться.";

        return new AhpResult
        {
            CriteriaAnalysis = criteriaAnalysis,
            AlternativeAnalyses = altAnalyses,
            GlobalScores = dict,
            BestAlternative = problem.Alternatives[bestIndex],
            BestScore = globalScores[bestIndex],
            Conclusion = conclusion
        };
    }
}

public sealed class VertexEnumerationSolver
{
    public VertexEnumerationResult Solve(int numberOfVariables, IReadOnlyList<LinearConstraint> constraints, IReadOnlyList<double> objective, OptimizationSense sense)
    {
        if (numberOfVariables <= 0)
            throw new InvalidOperationException("Число переменных должно быть положительным.");

        var candidateEquations = new List<(double[] A, double B)>();
        foreach (var c in constraints)
            candidateEquations.Add((c.Coefficients.ToArray(), c.RightHandSide));

        for (var i = 0; i < numberOfVariables; i++)
        {
            var coeff = new double[numberOfVariables];
            coeff[i] = 1.0;
            candidateEquations.Add((coeff, 0.0));
        }

        var feasible = new List<double[]>();
        double[] bestSolution = null;
        double? bestValue = null;
        var seen = new HashSet<string>();

        foreach (var combo in MathHelpers.Combinations(candidateEquations.Count, numberOfVariables))
        {
            var a = new List<IReadOnlyList<double>>();
            var b = new List<double>();
            foreach (var index in combo)
            {
                a.Add(candidateEquations[index].A);
                b.Add(candidateEquations[index].B);
            }

            var solution = MathHelpers.SolveLinearSystem(a, b);
            if (solution == null)
                continue;

            var key = string.Join(";", solution.Select(v => Math.Round(v, 8)));
            if (!seen.Add(key))
                continue;

            if (solution.Any(v => v < -1e-7))
                continue;

            var ok = true;
            foreach (var c in constraints)
            {
                if (!c.IsSatisfied(solution))
                {
                    ok = false;
                    break;
                }
            }
            if (!ok)
                continue;

            feasible.Add(solution);
            var value = MathHelpers.Dot(objective, solution);
            if (bestSolution == null)
            {
                bestSolution = solution;
                bestValue = value;
            }
            else if (sense == OptimizationSense.Maximize && value > bestValue + 1e-7)
            {
                bestSolution = solution;
                bestValue = value;
            }
            else if (sense == OptimizationSense.Minimize && value < bestValue - 1e-7)
            {
                bestSolution = solution;
                bestValue = value;
            }
        }

        return new VertexEnumerationResult
        {
            BestSolution = bestSolution,
            BestValue = bestValue,
            FeasibleVertices = feasible
        };
    }
}

public sealed class SequentialConcessionsSolver
{
    private readonly VertexEnumerationSolver _vertexSolver = new();

    public SequentialConcessionsResult Solve(SequentialConcessionsProblem problem)
    {
        if (problem.Criteria.Length == 0)
            throw new InvalidOperationException("Нужно задать хотя бы один критерий.");
        if (problem.Deltas.Length != Math.Max(0, problem.Criteria.Length - 1))
            throw new InvalidOperationException("Число уступок должно быть равно числу критериев минус один.");
        if (problem.VariableNames.Length == 0)
            throw new InvalidOperationException("Нужно задать имена переменных.");

        var currentConstraints = problem.BaseConstraints.Select(CloneConstraint).ToList();
        var steps = new List<SequentialConcessionsStep>();

        for (var i = 0; i < problem.Criteria.Length; i++)
        {
            var criterion = problem.Criteria[i];
            var constraintsUsed = currentConstraints.Select(CloneConstraint).ToList();
            var vertex = _vertexSolver.Solve(problem.VariableNames.Length, currentConstraints, criterion.Coefficients, criterion.Sense);

            if (vertex.BestSolution == null || vertex.BestValue == null)
                throw new InvalidOperationException("На шаге " + (i + 1) + " не найдено допустимое решение. Проверьте ограничения и уступки.");

            var solutionDict = new Dictionary<string, double>();
            for (var v = 0; v < problem.VariableNames.Length; v++)
                solutionDict[problem.VariableNames[v]] = vertex.BestSolution[v];

            var criterionValues = new Dictionary<string, double>();
            foreach (var c in problem.Criteria)
                criterionValues[c.Name] = c.Evaluate(vertex.BestSolution);

            LinearConstraint added = null;
            string addedExplanation = null;

            if (i < problem.Criteria.Length - 1)
            {
                var delta = problem.Deltas[i];
                if (criterion.Sense == OptimizationSense.Maximize)
                {
                    var rhs = vertex.BestValue.Value - delta;
                    added = new LinearConstraint
                    {
                        Label = "Уступка по " + criterion.Name,
                        Coefficients = criterion.Coefficients.ToArray(),
                        Relation = RelationOperator.GreaterOrEqual,
                        RightHandSide = rhs
                    };
                    addedExplanation = criterion.Name + "(x) >= " + Numeric.Format(rhs);
                }
                else
                {
                    var rhs = vertex.BestValue.Value + delta;
                    added = new LinearConstraint
                    {
                        Label = "Уступка по " + criterion.Name,
                        Coefficients = criterion.Coefficients.ToArray(),
                        Relation = RelationOperator.LessOrEqual,
                        RightHandSide = rhs
                    };
                    addedExplanation = criterion.Name + "(x) <= " + Numeric.Format(rhs);
                }
                currentConstraints.Add(added);
            }

            steps.Add(new SequentialConcessionsStep
            {
                StepIndex = i + 1,
                Criterion = criterion.Name,
                Sense = criterion.Sense,
                ObjectiveCoefficients = criterion.Coefficients.ToArray(),
                Solution = solutionDict,
                Optimum = vertex.BestValue.Value,
                CriterionValues = criterionValues,
                FeasibleVerticesCount = vertex.FeasibleVertices.Count,
                ConstraintsUsed = constraintsUsed,
                AddedConcession = added,
                AddedConcessionExplanation = addedExplanation
            });
        }

        var finalStep = steps.Last();
        IntegerizationResult integerization = null;
        if (problem.IntegerizationSettings != null && problem.IntegerizationSettings.Mode != IntegerizationMode.None)
            integerization = ApplyIntegerization(problem, currentConstraints, finalStep);

        return new SequentialConcessionsResult
        {
            Steps = steps,
            FinalSolution = finalStep.Solution,
            FinalCriterionValues = finalStep.CriterionValues,
            Integerization = integerization,
            Conclusion = "Вывод: найдено итоговое допустимое решение после последовательной оптимизации критериев с учётом уступок по более важным критериям."
        };
    }

    private static LinearConstraint CloneConstraint(LinearConstraint source)
    {
        return new LinearConstraint
        {
            Label = source.Label,
            Coefficients = source.Coefficients.ToArray(),
            Relation = source.Relation,
            RightHandSide = source.RightHandSide
        };
    }

    private static IntegerizationResult ApplyIntegerization(SequentialConcessionsProblem problem, List<LinearConstraint> constraints, SequentialConcessionsStep finalStep)
    {
        var continuous = problem.VariableNames.Select(name => finalStep.Solution[name]).ToArray();
        var rounded = continuous.Select(v => Math.Round(v)).ToArray();

        if (problem.IntegerizationSettings.Mode == IntegerizationMode.RoundToNearest)
        {
            var success = constraints.All(c => c.IsSatisfied(rounded));
            return new IntegerizationResult
            {
                Mode = IntegerizationMode.RoundToNearest,
                Success = success,
                Message = success
                    ? "Решение успешно округлено до ближайших целых значений."
                    : "После округления решение перестало удовлетворять ограничениям.",
                Solution = ToSolutionDictionary(problem.VariableNames, rounded)
            };
        }

        var bestCandidate = FindFeasibleNearRounded(problem.VariableNames.Length, rounded, constraints, problem.Criteria.Last());
        if (bestCandidate != null)
        {
            return new IntegerizationResult
            {
                Mode = IntegerizationMode.FeasibleRepair,
                Success = true,
                Message = "Найдено ближайшее допустимое целочисленное решение рядом с округлённой точкой.",
                Solution = ToSolutionDictionary(problem.VariableNames, bestCandidate)
            };
        }

        return new IntegerizationResult
        {
            Mode = IntegerizationMode.FeasibleRepair,
            Success = false,
            Message = "Не удалось найти допустимое целочисленное решение рядом с округлённой точкой.",
            Solution = ToSolutionDictionary(problem.VariableNames, rounded)
        };
    }

    private static double[] FindFeasibleNearRounded(int dimension, double[] rounded, List<LinearConstraint> constraints, LinearCriterion lastCriterion)
    {
        var ranges = new List<int[]>();
        for (var i = 0; i < dimension; i++)
        {
            var center = (int)Math.Round(rounded[i]);
            ranges.Add(Enumerable.Range(Math.Max(0, center - 3), 7).ToArray());
        }

        var best = default(double[]);
        double? bestValue = null;
        foreach (var point in Cartesian(ranges))
        {
            var candidate = point.Select(v => (double)v).ToArray();
            if (!constraints.All(c => c.IsSatisfied(candidate)))
                continue;

            var value = lastCriterion.Evaluate(candidate);
            if (best == null)
            {
                best = candidate;
                bestValue = value;
                continue;
            }

            if (lastCriterion.Sense == OptimizationSense.Maximize)
            {
                if (value > bestValue + 1e-7)
                {
                    best = candidate;
                    bestValue = value;
                }
            }
            else
            {
                if (value < bestValue - 1e-7)
                {
                    best = candidate;
                    bestValue = value;
                }
            }
        }
        return best;
    }

    private static IEnumerable<int[]> Cartesian(IReadOnlyList<int[]> ranges)
    {
        var result = new int[ranges.Count];
        return CartesianCore(ranges, result, 0);
    }

    private static IEnumerable<int[]> CartesianCore(IReadOnlyList<int[]> ranges, int[] current, int index)
    {
        if (index == ranges.Count)
        {
            yield return current.ToArray();
            yield break;
        }

        foreach (var value in ranges[index])
        {
            current[index] = value;
            foreach (var item in CartesianCore(ranges, current, index + 1))
                yield return item;
        }
    }

    private static Dictionary<string, double> ToSolutionDictionary(string[] names, double[] values)
    {
        var dict = new Dictionary<string, double>();
        for (var i = 0; i < names.Length; i++)
            dict[names[i]] = values[i];
        return dict;
    }
}
