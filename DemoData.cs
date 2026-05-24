namespace DecisionMakingApp;

public static class DemoData
{
    public static AhpProblem CreateAhpDemo()
    {
        return new AhpProblem
        {
            Title = "Выбор рабочей квартиры",
            Goal = "Выбрать лучшую квартиру для работы и проживания",
            Criteria = new[] { "Цена", "Размер", "Комнаты", "Близость", "Категория" },
            Alternatives = new[] { "Квартира 1", "Квартира 2", "Квартира 3" },
            CriteriaMatrix = Rows(
                new[] { 1.0, 3.0, 1.0, 0.5, 5.0 },
                new[] { 1.0 / 3.0, 1.0, 0.25, 1.0 / 7.0, 2.0 },
                new[] { 1.0, 4.0, 1.0, 1.0, 6.0 },
                new[] { 2.0, 7.0, 1.0, 1.0, 8.0 },
                new[] { 0.2, 0.5, 1.0 / 6.0, 0.125, 1.0 }),
            AlternativeMatrices = new[]
            {
                Rows(new[] {1.0, 4.0, 0.5}, new[] {0.25, 1.0, 0.2}, new[] {2.0, 5.0, 1.0}),
                Rows(new[] {1.0, 0.5, 3.0}, new[] {2.0, 1.0, 4.0}, new[] {1.0/3.0, 0.25, 1.0}),
                Rows(new[] {1.0, 1.0, 2.0}, new[] {1.0, 1.0, 3.0}, new[] {0.5, 1.0/3.0, 1.0}),
                Rows(new[] {1.0, 1.0/3.0, 4.0}, new[] {3.0, 1.0, 5.0}, new[] {0.25, 0.2, 1.0}),
                Rows(new[] {1.0, 2.0, 0.2}, new[] {0.5, 1.0, 1.0/6.0}, new[] {5.0, 6.0, 1.0})
            }
        };
    }

    public static AhpProblem CreateAhpComparisonDemo()
    {
        var p = CreateAhpDemo();
        p.Title = "Выбор рабочей квартиры — вариант для сравнения";
        p.CriteriaMatrix = PairwiseFromWeights(new[] { 0.20, 0.10, 0.10, 0.10, 0.50 });
        return p;
    }

    public static AhpProblem CreateAhpBadDemo()
    {
        var equal = Rows(new[] {1.0,1.0,1.0}, new[] {1.0,1.0,1.0}, new[] {1.0,1.0,1.0});
        return new AhpProblem
        {
            Title = "Несогласованные данные",
            Goal = "Показать поведение системы на плохих данных",
            Criteria = new[] { "Срок", "Стоимость", "Качество" },
            Alternatives = new[] { "Вариант 1", "Вариант 2", "Вариант 3" },
            CriteriaMatrix = Rows(new[] {1.0,9.0,1.0/9.0}, new[] {1.0/9.0,1.0,9.0}, new[] {9.0,1.0/9.0,1.0}),
            AlternativeMatrices = new[] { equal, equal, equal }
        };
    }

    public static SequentialConcessionsProblem CreateSequentialDemo()
    {
        return new SequentialConcessionsProblem
        {
            Title = "Распределение ресурсов между тремя направлениями проекта",
            VariableNames = new[] { "x1", "x2", "x3" },
            Criteria = new[]
            {
                new LinearCriterion { Name = "Z1", Sense = OptimizationSense.Maximize, Coefficients = new[] { 2.0, 1.0, -3.0 } },
                new LinearCriterion { Name = "Z2", Sense = OptimizationSense.Minimize, Coefficients = new[] { 1.0, 3.0, -2.0 } },
                new LinearCriterion { Name = "Z3", Sense = OptimizationSense.Maximize, Coefficients = new[] { -1.0, 2.0, 4.0 } }
            },
            Deltas = new[] { 4.0, 5.0 },
            BaseConstraints = new[]
            {
                new LinearConstraint { Label = "g1", Coefficients = new[] {1.0, 3.0, 2.0}, Relation = RelationOperator.GreaterOrEqual, RightHandSide = 1.0 },
                new LinearConstraint { Label = "g2", Coefficients = new[] {2.0, -1.0, 1.0}, Relation = RelationOperator.LessOrEqual, RightHandSide = 16.0 },
                new LinearConstraint { Label = "g3", Coefficients = new[] {1.0, 2.0, 0.0}, Relation = RelationOperator.LessOrEqual, RightHandSide = 24.0 }
            },
            IntegerizationSettings = new IntegerizationSettings { Mode = IntegerizationMode.None }
        };
    }

    private static double[][] Rows(params double[][] rows) => rows;

    private static double[][] PairwiseFromWeights(double[] weights)
    {
        var n = weights.Length;
        var matrix = new double[n][];
        for (var i = 0; i < n; i++)
        {
            matrix[i] = new double[n];
            for (var j = 0; j < n; j++)
                matrix[i][j] = weights[i] / weights[j];
        }
        return matrix;
    }
}
