using System.Text;
using System.Text.Json;

namespace DecisionMakingApp;

public sealed partial class MainForm
{
    private DataGridView _dtInputGrid;
    private DataGridView _dtClassificationGrid;
    private TreeView _dtTreeView;
    private RichTextBox _dtTaskBox;
    private RichTextBox _dtResultBox;
    private TextBox _dtLowThresholdBox;
    private TextBox _dtHighThresholdBox;
    private ThreatDecisionTreeProblem _lastDecisionTreeProblem;
    private ThreatDecisionTreeResult _lastDecisionTreeResult;
    private string _lastDecisionTreeHtml = string.Empty;

    private TabPage BuildDecisionTreeTab()
    {
        var page = new TabPage("Дерево решений") { BackColor = ThemeBackColor };
        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 875 };
        page.Controls.Add(split);
        split.Panel1.BackColor = ThemeBackColor;
        split.Panel2.BackColor = ThemeBackColor;

        var left = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            AutoScroll = true,
            BackColor = ThemeBackColor
        };
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 132f));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 48f));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 52f));
        split.Panel1.Controls.Add(left);

        var taskGroup = CreateGroupBox("Постановка задачи и входные параметры");
        _dtTaskBox = CreateReadOnlyBox();
        _dtTaskBox.Text =
            "Задача: элементарное дерево решений классифицирует кибератаки по матрице объектов и признаков.\n\n" +
            "Объекты: 5 видов атак. Признаки: 5 элементов инфраструктуры с оценками 0..1.\n" +
            "Пороги ветвления: низкая угроза < 0.4; средняя 0.4–0.7; высокая > 0.7. Значения можно менять в таблице.";
        taskGroup.Controls.Add(_dtTaskBox);
        left.Controls.Add(taskGroup);

        var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8), BackColor = ThemeBackColor };
        buttonPanel.Controls.Add(MakeButton("Загрузить пример дерева", (_, _) => LoadDecisionTreeDemo()));
        buttonPanel.Controls.Add(MakeButton("Взять из нечёткой логики", (_, _) => LoadDecisionTreeFromFuzzyTables(true)));
        buttonPanel.Controls.Add(MakeButton("Построить дерево", (_, _) => SolveDecisionTree(true)));
        buttonPanel.Controls.Add(MakeButton("Сохранить отчёт", (_, _) => SaveDecisionTreeReportAs()));
        left.Controls.Add(buttonPanel);

        var thresholdPanel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8, 0, 8, 8), BackColor = ThemeBackColor };
        thresholdPanel.Controls.Add(new Label { Text = "Нижний порог:", AutoSize = true, Padding = new Padding(0, 7, 0, 0), ForeColor = ThemeTextColor });
        _dtLowThresholdBox = new TextBox { Width = 70, Text = "0.4", BackColor = ThemeSurfaceColor, ForeColor = ThemeTextColor, BorderStyle = BorderStyle.FixedSingle };
        thresholdPanel.Controls.Add(_dtLowThresholdBox);
        thresholdPanel.Controls.Add(new Label { Text = "Верхний порог:", AutoSize = true, Padding = new Padding(12, 7, 0, 0), ForeColor = ThemeTextColor });
        _dtHighThresholdBox = new TextBox { Width = 70, Text = "0.7", BackColor = ThemeSurfaceColor, ForeColor = ThemeTextColor, BorderStyle = BorderStyle.FixedSingle };
        thresholdPanel.Controls.Add(_dtHighThresholdBox);
        thresholdPanel.Controls.Add(new Label { Text = "Структура дерева фиксированная: БД → АРМ → сетевое оборудование.", AutoSize = true, Padding = new Padding(12, 7, 0, 0), ForeColor = ThemeTextColor });
        left.Controls.Add(thresholdPanel);

        var inputGroup = CreateGroupBox("Матрица объектов и признаков: атака × элемент инфраструктуры");
        _dtInputGrid = CreateMatrixGrid();
        inputGroup.Controls.Add(_dtInputGrid);
        left.Controls.Add(inputGroup);

        var classGroup = CreateGroupBox("Таблица классификации");
        _dtClassificationGrid = CreateEntryGrid();
        _dtClassificationGrid.ReadOnly = true;
        classGroup.Controls.Add(_dtClassificationGrid);
        left.Controls.Add(classGroup);

        var right = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = ThemeBackColor
        };
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 58f));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 42f));
        split.Panel2.Controls.Add(right);

        var treeGroup = CreateGroupBox("Дерево решений");
        _dtTreeView = new TreeView
        {
            Dock = DockStyle.Fill,
            BackColor = ThemeSurfaceColor,
            ForeColor = ThemeTextColor,
            BorderStyle = BorderStyle.None,
            HideSelection = false,
            FullRowSelect = true
        };
        treeGroup.Controls.Add(_dtTreeView);
        right.Controls.Add(treeGroup, 0, 0);

        var resultGroup = CreateGroupBox("Вывод и рекомендации");
        _dtResultBox = CreateReadOnlyBox();
        resultGroup.Controls.Add(_dtResultBox);
        right.Controls.Add(resultGroup, 0, 1);

        LoadDecisionTreeDemo();
        return page;
    }

    private void LoadDecisionTreeDemo()
    {
        var problem = ThreatDecisionTreeDemoData.CreateDefault();
        _dtLowThresholdBox.Text = Numeric.Format(problem.LowThreshold);
        _dtHighThresholdBox.Text = Numeric.Format(problem.HighThreshold);
        WriteRectangularMatrixToGrid(_dtInputGrid, problem.AttackAssetMatrix, problem.Attacks, problem.Assets);
        _dtInputGrid.ReadOnly = false;
        SolveDecisionTree(false, problem.SourceDescription);
    }

    private void LoadDecisionTreeFromFuzzyTables(bool openTabAfterLoad)
    {
        try
        {
            var fuzzyProblem = BuildFuzzyProblemFromCurrentTables();
            var fuzzyResult = new FuzzyCompositionSolver().Solve(fuzzyProblem);
            var attackAssetMatrix = TransposeAssetAttackToAttackAsset(fuzzyResult.CombinedMatrix);

            WriteRectangularMatrixToGrid(_dtInputGrid, attackAssetMatrix, fuzzyProblem.Attacks, fuzzyProblem.Assets);
            _dtInputGrid.ReadOnly = false;

            WriteRectangularMatrixToGrid(_fuzzyMaxMinGrid, fuzzyResult.MaxMinMatrix, fuzzyProblem.Assets, fuzzyProblem.Attacks);
            WriteRectangularMatrixToGrid(_fuzzyMaxProdGrid, fuzzyResult.MaxProdMatrix, fuzzyProblem.Assets, fuzzyProblem.Attacks);
            WriteRectangularMatrixToGrid(_fuzzyCombinedGrid, fuzzyResult.CombinedMatrix, fuzzyProblem.Assets, fuzzyProblem.Attacks);
            _fuzzyResultBox.Text = BuildFuzzyCompositionSummary(fuzzyProblem, fuzzyResult);
            _lastFuzzyProblem = fuzzyProblem;
            _lastFuzzyResult = fuzzyResult;
            _lastFuzzyHtml = FuzzyCompositionHtmlReportBuilder.Build(fuzzyProblem, fuzzyResult);

            SolveDecisionTree(false, "Матрица дерева сформирована из текущих таблиц вкладки «Нечёткая логика»: использована общая оценка (max-min + max-prod) / 2.");

            if (openTabAfterLoad && _mainTabs != null && _decisionTreeTabPage != null)
                _mainTabs.SelectedTab = _decisionTreeTabPage;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка передачи данных в дерево решений", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void TransferFuzzyToDecisionTreeAndOpen()
    {
        LoadDecisionTreeFromFuzzyTables(true);
    }

    private FuzzyCompositionProblem BuildFuzzyProblemFromCurrentTables()
    {
        var template = FuzzyCompositionDemoData.CreateDefault();
        return new FuzzyCompositionProblem
        {
            Title = template.Title,
            TaskDescription = template.TaskDescription,
            ScaleDescription = template.ScaleDescription,
            Characteristics = template.Characteristics,
            Assets = template.Assets,
            Attacks = template.Attacks,
            AssetCharacteristicMatrix = ReadRectangularMatrixFromGrid(_fuzzyAssetGrid),
            CharacteristicAttackMatrix = ReadRectangularMatrixFromGrid(_fuzzyAttackGrid)
        };
    }

    private void SolveDecisionTree(bool saveToHistory, string sourceDescriptionOverride = null)
    {
        try
        {
            var problem = BuildDecisionTreeProblemFromGrid(sourceDescriptionOverride);
            var result = new ThreatDecisionTreeClassifier().Evaluate(problem);
            var report = ThreatDecisionTreeHtmlReportBuilder.Build(problem, result);
            var summary = BuildDecisionTreeSummary(problem, result);

            WriteDecisionTreeClassificationGrid(result);
            UpdateDecisionTreeView(problem, result);
            _dtResultBox.Text = summary;

            _lastDecisionTreeProblem = problem;
            _lastDecisionTreeResult = result;
            _lastDecisionTreeHtml = report;

            if (saveToHistory)
            {
                _historyStore.SaveRun(
                    MethodType.DecisionTree,
                    problem.Title,
                    summary,
                    report,
                    JsonSerializer.Serialize(new
                    {
                        problem.TaskDescription,
                        problem.SourceDescription,
                        problem.Attacks,
                        problem.Assets,
                        problem.LowThreshold,
                        problem.HighThreshold,
                        TreeStructure = "База данных → АРМ → Сетевое оборудование"
                    }, _jsonOptions),
                    JsonSerializer.Serialize(problem.AttackAssetMatrix, _jsonOptions),
                    JsonSerializer.Serialize(result, _jsonOptions));
                LoadHistory();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка построения дерева решений", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private ThreatDecisionTreeProblem BuildDecisionTreeProblemFromGrid(string sourceDescriptionOverride)
    {
        var template = ThreatDecisionTreeDemoData.CreateDefault();
        return new ThreatDecisionTreeProblem
        {
            Title = template.Title,
            TaskDescription = template.TaskDescription,
            SourceDescription = string.IsNullOrWhiteSpace(sourceDescriptionOverride) ? template.SourceDescription : sourceDescriptionOverride,
            Attacks = template.Attacks,
            Assets = template.Assets,
            AttackAssetMatrix = ReadRectangularMatrixFromGrid(_dtInputGrid),
            LowThreshold = ParseDouble(_dtLowThresholdBox.Text),
            HighThreshold = ParseDouble(_dtHighThresholdBox.Text)
        };
    }

    private string BuildDecisionTreeSummary(ThreatDecisionTreeProblem problem, ThreatDecisionTreeResult result)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Дерево решений для классификации кибератак.");
        sb.AppendLine();
        sb.AppendLine("Вход: матрица " + problem.Attacks.Length + " атак × " + problem.Assets.Length + " признаков-активов.");
        sb.AppendLine("Пороги: низкая < " + Numeric.Format(problem.LowThreshold) + "; средняя " + Numeric.Format(problem.LowThreshold) + "–" + Numeric.Format(problem.HighThreshold) + "; высокая > " + Numeric.Format(problem.HighThreshold) + ".");
        sb.AppendLine();
        sb.AppendLine("Классификация:");
        foreach (var row in result.Rows)
        {
            sb.AppendLine("- " + row.Attack + " → " + row.LeafLabel + " / " + row.RiskLevel.ToRussian() +
                          "; путь: " + row.PathText + "; рекомендация: " + row.Recommendation + ".");
        }
        sb.AppendLine();
        sb.AppendLine("Итоговый вывод:");
        sb.AppendLine(result.Conclusion);
        return sb.ToString();
    }

    private void WriteDecisionTreeClassificationGrid(ThreatDecisionTreeResult result)
    {
        _dtClassificationGrid.Columns.Clear();
        _dtClassificationGrid.Rows.Clear();
        _dtClassificationGrid.RowHeadersVisible = false;

        AddTextColumn(_dtClassificationGrid, "Attack", "Объект", 120);
        AddTextColumn(_dtClassificationGrid, "Leaf", "Лист дерева", 125);
        AddTextColumn(_dtClassificationGrid, "Risk", "Уровень", 100);
        AddTextColumn(_dtClassificationGrid, "Average", "Средняя", 90);
        AddTextColumn(_dtClassificationGrid, "Score", "Решающее", 95);
        AddTextColumn(_dtClassificationGrid, "Path", "Путь", 360);
        AddTextColumn(_dtClassificationGrid, "Recommendation", "Рекомендация", 300);

        _dtClassificationGrid.Rows.Add(result.Rows.Count);
        for (var i = 0; i < result.Rows.Count; i++)
        {
            var row = result.Rows[i];
            _dtClassificationGrid.Rows[i].Cells[0].Value = row.Attack;
            _dtClassificationGrid.Rows[i].Cells[1].Value = row.LeafLabel;
            _dtClassificationGrid.Rows[i].Cells[2].Value = row.RiskLevel.ToRussian();
            _dtClassificationGrid.Rows[i].Cells[3].Value = Numeric.Format(row.AverageScore);
            _dtClassificationGrid.Rows[i].Cells[4].Value = Numeric.Format(row.DecisionScore);
            _dtClassificationGrid.Rows[i].Cells[5].Value = row.PathText;
            _dtClassificationGrid.Rows[i].Cells[6].Value = row.Recommendation;
        }
        _dtClassificationGrid.ReadOnly = true;
    }

    private static void AddTextColumn(DataGridView grid, string name, string header, int width)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            Width = width
        });
    }

    private void UpdateDecisionTreeView(ThreatDecisionTreeProblem problem, ThreatDecisionTreeResult result)
    {
        _dtTreeView.Nodes.Clear();
        var rootView = BuildTreeViewNode(result.Root, result.Rows, 0, problem.LowThreshold, problem.HighThreshold);
        _dtTreeView.Nodes.Add(rootView);
        _dtTreeView.ExpandAll();
    }

    private TreeNode BuildTreeViewNode(
        ThreatDecisionTreeNode node,
        IReadOnlyList<ThreatDecisionTreeRowResult> rowsAtNode,
        int depth,
        double lowThreshold,
        double highThreshold)
    {
        if (node.IsLeaf)
        {
            return new TreeNode(node.LeafLabel + " (лист) — угроза: " + node.LeafRiskLevel.ToRussian() + "; рекомендация: " + node.Recommendation);
        }

        var viewNode = new TreeNode(node.FeatureAsset);
        AddBranchNode(viewNode, node.LowBranch, ThreatRiskLevel.Low, rowsAtNode, depth, lowThreshold, highThreshold);
        AddBranchNode(viewNode, node.MediumBranch, ThreatRiskLevel.Medium, rowsAtNode, depth, lowThreshold, highThreshold);
        AddBranchNode(viewNode, node.HighBranch, ThreatRiskLevel.High, rowsAtNode, depth, lowThreshold, highThreshold);
        return viewNode;
    }

    private void AddBranchNode(
        TreeNode parent,
        ThreatDecisionTreeNode child,
        ThreatRiskLevel branchLevel,
        IReadOnlyList<ThreatDecisionTreeRowResult> rowsAtNode,
        int depth,
        double lowThreshold,
        double highThreshold)
    {
        var matchingRows = rowsAtNode
            .Where(row => row.Path.Count > depth && row.Path[depth].BranchLevel == branchLevel)
            .ToList();

        var objectsText = matchingRows.Count == 0
            ? "нет объектов"
            : string.Join(", ", matchingRows.Select(row => row.Attack + " (" + Numeric.Format(row.Path[depth].Value) + ")"));

        var branch = new TreeNode(branchLevel.ToRangeLabel(lowThreshold, highThreshold) + ": " + objectsText);
        if (child != null)
            branch.Nodes.Add(BuildTreeViewNode(child, matchingRows, depth + 1, lowThreshold, highThreshold));
        parent.Nodes.Add(branch);
    }

    private static double[][] TransposeAssetAttackToAttackAsset(double[][] assetAttackMatrix)
    {
        if (assetAttackMatrix.Length == 0)
            return Array.Empty<double[]>();

        var assetCount = assetAttackMatrix.Length;
        var attackCount = assetAttackMatrix[0].Length;
        var result = new double[attackCount][];
        for (var attackIndex = 0; attackIndex < attackCount; attackIndex++)
        {
            result[attackIndex] = new double[assetCount];
            for (var assetIndex = 0; assetIndex < assetCount; assetIndex++)
                result[attackIndex][assetIndex] = assetAttackMatrix[assetIndex][attackIndex];
        }
        return result;
    }

    private void SaveDecisionTreeReportAs()
    {
        if (string.IsNullOrWhiteSpace(_lastDecisionTreeHtml))
        {
            MessageBox.Show("Сначала постройте дерево решений.", "Отчёт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        SaveHtmlToUserFile(_lastDecisionTreeHtml, "decision_tree_report.html");
    }
}
