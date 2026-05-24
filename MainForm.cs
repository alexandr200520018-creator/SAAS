using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace DecisionMakingApp;

public sealed partial class MainForm : Form
{
    private static readonly Color ThemeBackColor = Color.FromArgb(246, 248, 252);
    private static readonly Color ThemeSurfaceColor = Color.White;
    private static readonly Color ThemeAccentColor = Color.FromArgb(116, 98, 255);
    private static readonly Color ThemeAccentSoftColor = Color.FromArgb(235, 232, 255);
    private static readonly Color ThemeTextColor = Color.FromArgb(39, 46, 66);
    private static readonly Color ThemeGridColor = Color.FromArgb(223, 228, 240);
    private static readonly Color ThemeSelectionColor = Color.FromArgb(225, 236, 255);

    private readonly HistoryStore _historyStore = new();
    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions { WriteIndented = true };

    private TextBox _ahpTitleBox;
    private TextBox _ahpGoalBox;
    private TextBox _ahpCriteriaNamesBox;
    private TextBox _ahpAlternativeNamesBox;
    private DataGridView _ahpCriteriaGrid;
    private DataGridView _ahpAlternativeGrid;
    private ComboBox _ahpCriterionSelector;
    private RichTextBox _ahpResultBox;
    private List<double[,]> _ahpAlternativeMatrices = new();
    private int _ahpSelectedMatrixIndex;
    private AhpProblem _lastAhpProblem;
    private AhpResult _lastAhpResult;
    private string _lastAhpHtml = string.Empty;

    private TextBox _seqTitleBox;
    private TextBox _seqVariablesBox;
    private TextBox _seqCriteriaNamesBox;
    private TextBox _seqConstraintNamesBox;
    private DataGridView _seqCriteriaGrid;
    private DataGridView _seqConstraintsGrid;
    private RichTextBox _seqResultBox;
    private SequentialConcessionsProblem _lastSeqProblem;
    private SequentialConcessionsResult _lastSeqResult;
    private string _lastSeqHtml = string.Empty;

    private ListBox _historyListBox;
    private RichTextBox _historyDetailsBox;
    private List<RunHistoryItem> _historyItems = new();
    private TabControl _mainTabs;
    private TabPage _decisionTreeTabPage;

    public MainForm()
    {
        Text = "DecisionMakingApp — МАИ, МПУ, Теория игр, Нечёткая логика и Дерево решений";
        Width = 1420;
        Height = 920;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1240, 780);
        Font = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
        BackColor = ThemeBackColor;
        BuildUi();
        LoadHistory();
    }

    private void BuildUi()
    {
        var tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Padding = new Point(18, 8)
        };
        _mainTabs = tabs;

        tabs.TabPages.Add(BuildAhpTab());
        tabs.TabPages.Add(BuildSequentialTab());
        tabs.TabPages.Add(BuildGameTheoryTab());
        tabs.TabPages.Add(BuildFuzzyCompositionTab());
        _decisionTreeTabPage = BuildDecisionTreeTab();
        tabs.TabPages.Add(_decisionTreeTabPage);
        tabs.TabPages.Add(BuildHistoryTab());
        Controls.Add(tabs);
    }

    private TabPage BuildAhpTab()
    {
        var page = new TabPage("МАИ") { BackColor = ThemeBackColor };
        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 940 };
        page.Controls.Add(split);

        var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7, AutoScroll = true, BackColor = ThemeBackColor };
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 45f));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 45f));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        split.Panel1.BackColor = ThemeBackColor;
        split.Panel2.BackColor = ThemeBackColor;
        split.Panel1.Controls.Add(left);

        var header = new Panel { Height = 128, Dock = DockStyle.Top, BackColor = ThemeBackColor };
        _ahpTitleBox = AddLabeledTextBox(header, "Название задачи", 10, 10, 440, "Выбор лучшей альтернативы", 32);
        _ahpGoalBox = AddLabeledTextBox(header, "Цель", 468, 10, 440, "Выбрать лучший вариант", 32);
        _ahpCriteriaNamesBox = AddLabeledTextBox(header, "Критерии (через запятую)", 10, 68, 440, "Цена, Размер, Комнаты", 30);
        _ahpAlternativeNamesBox = AddLabeledTextBox(header, "Альтернативы (через запятую)", 468, 68, 440, "Вариант 1, Вариант 2, Вариант 3", 30);
        left.Controls.Add(header);

        var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8), BackColor = ThemeBackColor };
        buttonPanel.Controls.Add(MakeButton("Создать таблицы", (_, _) => ApplyAhpStructure()));
        buttonPanel.Controls.Add(MakeButton("Demo", (_, _) => LoadAhpDemo(DemoData.CreateAhpDemo())));
        buttonPanel.Controls.Add(MakeButton("Рассчитать МАИ", (_, _) => SolveAhp()));
        buttonPanel.Controls.Add(MakeButton("Сохранить отчёт", (_, _) => SaveAhpReportAs()));
        left.Controls.Add(buttonPanel);

        var criteriaGroup = CreateGroupBox("Матрица критериев");
        _ahpCriteriaGrid = CreateMatrixGrid();
        criteriaGroup.Controls.Add(_ahpCriteriaGrid);
        left.Controls.Add(criteriaGroup);

        var altTop = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8), BackColor = ThemeBackColor };
        altTop.Controls.Add(new Label { Text = "Матрица альтернатив для критерия:", AutoSize = true, Padding = new Padding(0, 7, 0, 0), ForeColor = ThemeTextColor });
        _ahpCriterionSelector = new ComboBox { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = ThemeSurfaceColor, ForeColor = ThemeTextColor };
        _ahpCriterionSelector.SelectedIndexChanged += (_, _) => SwitchAhpAlternativeMatrix();
        altTop.Controls.Add(_ahpCriterionSelector);
        left.Controls.Add(altTop);

        var altGroup = CreateGroupBox("Матрица альтернатив");
        _ahpAlternativeGrid = CreateMatrixGrid();
        altGroup.Controls.Add(_ahpAlternativeGrid);
        left.Controls.Add(altGroup);

        var hint = new Label
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(10),
            ForeColor = ThemeTextColor,
            Text = "Подсказка: для МАИ матрицы должны быть квадратными и содержать только положительные числа. Если заголовки не помещаются, внизу таблицы появится горизонтальная прокрутка."
        };
        left.Controls.Add(hint);

        var resultGroup = CreateGroupBox("Результат");
        _ahpResultBox = CreateReadOnlyBox();
        resultGroup.Controls.Add(_ahpResultBox);
        split.Panel2.Controls.Add(resultGroup);

        LoadAhpDemo(DemoData.CreateAhpDemo());
        return page;
    }

    private TabPage BuildSequentialTab()
    {
        var page = new TabPage("МПУ") { BackColor = ThemeBackColor };
        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 955 };
        page.Controls.Add(split);

        var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, AutoScroll = true, BackColor = ThemeBackColor };
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 42f));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 42f));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        split.Panel1.BackColor = ThemeBackColor;
        split.Panel2.BackColor = ThemeBackColor;
        split.Panel1.Controls.Add(left);

        var header = new Panel { Height = 132, Dock = DockStyle.Top, BackColor = ThemeBackColor };
        _seqTitleBox = AddLabeledTextBox(header, "Название задачи", 10, 10, 440, "Распределение ресурсов", 32);
        _seqVariablesBox = AddLabeledTextBox(header, "Переменные (через запятую)", 468, 10, 440, "x1, x2, x3", 30);
        _seqCriteriaNamesBox = AddLabeledTextBox(header, "Критерии (через запятую)", 10, 68, 440, "Z1, Z2, Z3", 30);
        _seqConstraintNamesBox = AddLabeledTextBox(header, "Ограничения (через запятую)", 468, 68, 440, "g1, g2, g3", 30);
        left.Controls.Add(header);

        var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8), BackColor = ThemeBackColor };
        buttonPanel.Controls.Add(MakeButton("Demo", (_, _) => LoadSequentialDemo(DemoData.CreateSequentialDemo())));
        buttonPanel.Controls.Add(MakeButton("Создать таблицы", (_, _) => ApplySequentialStructure()));
        buttonPanel.Controls.Add(MakeButton("Рассчитать МПУ", (_, _) => SolveSequential()));
        buttonPanel.Controls.Add(MakeButton("Сохранить отчёт", (_, _) => SaveSequentialReportAs()));
        left.Controls.Add(buttonPanel);

        var criteriaGroup = CreateGroupBox("Критерии");
        _seqCriteriaGrid = CreateEntryGrid();
        criteriaGroup.Controls.Add(_seqCriteriaGrid);
        left.Controls.Add(criteriaGroup);

        var constraintsGroup = CreateGroupBox("Ограничения");
        _seqConstraintsGrid = CreateEntryGrid();
        constraintsGroup.Controls.Add(_seqConstraintsGrid);
        left.Controls.Add(constraintsGroup);

        var help = new Label
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(10),
            ForeColor = ThemeTextColor,
            Text = "Подсказка: сначала заполни переменные, критерии и ограничения, затем нажми «Создать таблицы». Названия критериев и ограничений становятся строками, а переменные — столбцами."
        };
        left.Controls.Add(help);

        var resultGroup = CreateGroupBox("Результат");
        _seqResultBox = CreateReadOnlyBox();
        resultGroup.Controls.Add(_seqResultBox);
        split.Panel2.Controls.Add(resultGroup);

        LoadSequentialDemo(DemoData.CreateSequentialDemo());
        return page;
    }

    private TabPage BuildHistoryTab()
    {
        var page = new TabPage("История / отчёты") { BackColor = ThemeBackColor };
        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 420 };
        page.Controls.Add(split);
        split.Panel1.BackColor = ThemeBackColor;
        split.Panel2.BackColor = ThemeBackColor;

        var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = ThemeBackColor };
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        split.Panel1.Controls.Add(left);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8), BackColor = ThemeBackColor };
        buttons.Controls.Add(MakeButton("Обновить", (_, _) => LoadHistory()));
        buttons.Controls.Add(MakeButton("Открыть отчёт", (_, _) => OpenSelectedReport()));
        buttons.Controls.Add(MakeButton("Сравнить 2 запуска", (_, _) => CompareSelectedRuns()));
        left.Controls.Add(buttons);

        _historyListBox = new ListBox { Dock = DockStyle.Fill, SelectionMode = SelectionMode.MultiExtended, BackColor = ThemeSurfaceColor, ForeColor = ThemeTextColor, BorderStyle = BorderStyle.FixedSingle };
        _historyListBox.SelectedIndexChanged += (_, _) => ShowSelectedHistoryDetails();
        left.Controls.Add(_historyListBox);

        var detailsGroup = CreateGroupBox("Детали");
        _historyDetailsBox = CreateReadOnlyBox();
        detailsGroup.Controls.Add(_historyDetailsBox);
        split.Panel2.Controls.Add(detailsGroup);

        return page;
    }

    private void ApplyAhpStructure()
    {
        var criteria = ParseNames(_ahpCriteriaNamesBox.Text);
        var alternatives = ParseNames(_ahpAlternativeNamesBox.Text);
        if (criteria.Length == 0 || alternatives.Length == 0)
            throw new InvalidOperationException("Нужно задать хотя бы один критерий и одну альтернативу.");

        CreateMatrixGridStructure(_ahpCriteriaGrid, criteria);
        _ahpAlternativeMatrices = new List<double[,]>();
        foreach (var _ in criteria)
            _ahpAlternativeMatrices.Add(CreateIdentityMatrix(alternatives.Length));

        _ahpCriterionSelector.Items.Clear();
        foreach (var criterion in criteria)
            _ahpCriterionSelector.Items.Add(criterion);
        if (_ahpCriterionSelector.Items.Count > 0)
            _ahpCriterionSelector.SelectedIndex = 0;

        CreateMatrixGridStructure(_ahpAlternativeGrid, alternatives);
        WriteMatrixToGrid(_ahpAlternativeGrid, _ahpAlternativeMatrices[0], alternatives);
    }

    private void LoadAhpDemo(AhpProblem demo)
    {
        _ahpTitleBox.Text = demo.Title;
        _ahpGoalBox.Text = demo.Goal;
        _ahpCriteriaNamesBox.Text = string.Join(", ", demo.Criteria);
        _ahpAlternativeNamesBox.Text = string.Join(", ", demo.Alternatives);
        ApplyAhpStructure();
        WriteMatrixToGrid(_ahpCriteriaGrid, ToSquareArray(demo.CriteriaMatrix), demo.Criteria);
        _ahpAlternativeMatrices = demo.AlternativeMatrices.Select(ToSquareArray).ToList();
        _ahpCriterionSelector.SelectedIndex = 0;
        WriteMatrixToGrid(_ahpAlternativeGrid, _ahpAlternativeMatrices[0], demo.Alternatives);
        _ahpResultBox.Text = "Загружен demo. Нажми «Рассчитать МАИ», чтобы увидеть итоговый рейтинг альтернатив.";
    }

    private void SwitchAhpAlternativeMatrix()
    {
        if (_ahpCriterionSelector.SelectedIndex < 0 || _ahpAlternativeMatrices.Count == 0)
            return;

        if (_ahpSelectedMatrixIndex >= 0 && _ahpSelectedMatrixIndex < _ahpAlternativeMatrices.Count)
            _ahpAlternativeMatrices[_ahpSelectedMatrixIndex] = ReadMatrixFromGrid(_ahpAlternativeGrid);

        _ahpSelectedMatrixIndex = _ahpCriterionSelector.SelectedIndex;
        var alternatives = ParseNames(_ahpAlternativeNamesBox.Text);
        WriteMatrixToGrid(_ahpAlternativeGrid, _ahpAlternativeMatrices[_ahpSelectedMatrixIndex], alternatives);
    }

    private void SolveAhp()
    {
        try
        {
            if (_ahpCriterionSelector.Items.Count == 0)
                ApplyAhpStructure();

            if (_ahpSelectedMatrixIndex >= 0 && _ahpSelectedMatrixIndex < _ahpAlternativeMatrices.Count)
                _ahpAlternativeMatrices[_ahpSelectedMatrixIndex] = ReadMatrixFromGrid(_ahpAlternativeGrid);

            var criteria = ParseNames(_ahpCriteriaNamesBox.Text);
            var alternatives = ParseNames(_ahpAlternativeNamesBox.Text);
            var problem = new AhpProblem
            {
                Title = _ahpTitleBox.Text.Trim(),
                Goal = _ahpGoalBox.Text.Trim(),
                Criteria = criteria,
                Alternatives = alternatives,
                CriteriaMatrix = ToJagged(ReadMatrixFromGrid(_ahpCriteriaGrid)),
                AlternativeMatrices = _ahpAlternativeMatrices.Select(ToJagged).ToArray()
            };

            var result = new AhpSolver().Solve(problem);
            var report = HtmlReportBuilder.BuildAhp(problem, result);

            var summary = BuildAhpSummary(problem, result);
            _ahpResultBox.Text = summary;
            _lastAhpProblem = problem;
            _lastAhpResult = result;
            _lastAhpHtml = report;

            _historyStore.SaveRun(
                MethodType.Ahp,
                problem.Title,
                summary,
                report,
                JsonSerializer.Serialize(new { problem.Criteria, problem.Alternatives, problem.Goal }, _jsonOptions),
                JsonSerializer.Serialize(new { problem.CriteriaMatrix, problem.AlternativeMatrices }, _jsonOptions),
                JsonSerializer.Serialize(result, _jsonOptions));
            LoadHistory();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка расчёта МАИ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveAhpReportAs()
    {
        if (string.IsNullOrWhiteSpace(_lastAhpHtml))
        {
            MessageBox.Show("Сначала выполните расчёт МАИ.", "Отчёт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        SaveHtmlToUserFile(_lastAhpHtml, "ahp_report.html");
    }

    private void ApplySequentialStructure()
    {
        var variableNames = ParseNames(_seqVariablesBox.Text);
        var criterionNames = ParseNames(_seqCriteriaNamesBox.Text);
        var constraintNames = ParseNames(_seqConstraintNamesBox.Text);

        if (variableNames.Length == 0)
            throw new InvalidOperationException("Нужно указать хотя бы одну переменную.");
        if (criterionNames.Length == 0)
            throw new InvalidOperationException("Нужно указать хотя бы один критерий.");

        CreateSequentialCriteriaGridStructure(_seqCriteriaGrid, variableNames, criterionNames);
        CreateSequentialConstraintsGridStructure(_seqConstraintsGrid, variableNames, constraintNames);
    }

    private void LoadSequentialDemo(SequentialConcessionsProblem demo)
    {
        _seqTitleBox.Text = demo.Title;
        _seqVariablesBox.Text = string.Join(", ", demo.VariableNames);
        _seqCriteriaNamesBox.Text = string.Join(", ", demo.Criteria.Select(x => x.Name));
        _seqConstraintNamesBox.Text = string.Join(", ", demo.BaseConstraints.Select(x => x.Label));
        ApplySequentialStructure();

        var variableCount = demo.VariableNames.Length;
        for (var i = 0; i < demo.Criteria.Length; i++)
        {
            var criterion = demo.Criteria[i];
            _seqCriteriaGrid.Rows[i].Cells[0].Value = criterion.Name;
            _seqCriteriaGrid.Rows[i].Cells[1].Value = criterion.Sense == OptimizationSense.Maximize ? "max" : "min";
            for (var v = 0; v < variableCount; v++)
                _seqCriteriaGrid.Rows[i].Cells[2 + v].Value = Numeric.Format(criterion.Coefficients[v]);
            _seqCriteriaGrid.Rows[i].Cells[2 + variableCount].Value = i < demo.Deltas.Length ? Numeric.Format(demo.Deltas[i]) : string.Empty;
        }

        for (var i = 0; i < demo.BaseConstraints.Length; i++)
        {
            var constraint = demo.BaseConstraints[i];
            _seqConstraintsGrid.Rows[i].Cells[0].Value = constraint.Label;
            for (var v = 0; v < variableCount; v++)
                _seqConstraintsGrid.Rows[i].Cells[1 + v].Value = Numeric.Format(constraint.Coefficients[v]);
            _seqConstraintsGrid.Rows[i].Cells[1 + variableCount].Value = constraint.Relation.ToSymbol();
            _seqConstraintsGrid.Rows[i].Cells[2 + variableCount].Value = Numeric.Format(constraint.RightHandSide);
        }

        _seqResultBox.Text = "Загружен demo. Нажми «Рассчитать МПУ», чтобы увидеть итоговое решение.";
    }

    private void SolveSequential()
    {
        try
        {
            var variableNames = ParseNames(_seqVariablesBox.Text);
            if (variableNames.Length == 0)
                throw new InvalidOperationException("Нужно указать переменные через запятую.");

            if (_seqCriteriaGrid.ColumnCount == 0)
                ApplySequentialStructure();

            var criteria = new List<LinearCriterion>();
            var deltas = new List<double>();
            foreach (DataGridViewRow row in _seqCriteriaGrid.Rows)
            {
                if (row.IsNewRow) continue;

                var name = Convert.ToString(row.Cells[0].Value)?.Trim();
                var senseText = Convert.ToString(row.Cells[1].Value)?.Trim();
                if (string.IsNullOrWhiteSpace(name))
                    name = "Z" + (row.Index + 1);
                if (string.IsNullOrWhiteSpace(senseText))
                    senseText = "max";

                var coefficients = new double[variableNames.Length];
                for (var v = 0; v < variableNames.Length; v++)
                    coefficients[v] = ParseDouble(Convert.ToString(row.Cells[2 + v].Value));

                var deltaText = Convert.ToString(row.Cells[2 + variableNames.Length].Value)?.Trim();

                criteria.Add(new LinearCriterion
                {
                    Name = name,
                    Sense = string.Equals(senseText, "min", StringComparison.OrdinalIgnoreCase) ? OptimizationSense.Minimize : OptimizationSense.Maximize,
                    Coefficients = coefficients
                });

                deltas.Add(string.IsNullOrWhiteSpace(deltaText) ? 0.0 : ParseDouble(deltaText));
            }

            if (criteria.Count == 0)
                throw new InvalidOperationException("Нужно задать хотя бы один критерий.");

            var constraints = new List<LinearConstraint>();
            foreach (DataGridViewRow row in _seqConstraintsGrid.Rows)
            {
                if (row.IsNewRow) continue;

                var label = Convert.ToString(row.Cells[0].Value)?.Trim();
                if (string.IsNullOrWhiteSpace(label))
                    label = "g" + (row.Index + 1);

                var coefficients = new double[variableNames.Length];
                for (var v = 0; v < variableNames.Length; v++)
                    coefficients[v] = ParseDouble(Convert.ToString(row.Cells[1 + v].Value));

                var relationText = Convert.ToString(row.Cells[1 + variableNames.Length].Value)?.Trim();
                var rhsText = Convert.ToString(row.Cells[2 + variableNames.Length].Value)?.Trim();
                if (string.IsNullOrWhiteSpace(rhsText))
                    throw new InvalidOperationException("Для каждого ограничения нужна правая часть.");

                constraints.Add(new LinearConstraint
                {
                    Label = label,
                    Coefficients = coefficients,
                    Relation = relationText switch
                    {
                        ">=" => RelationOperator.GreaterOrEqual,
                        "=" => RelationOperator.Equal,
                        _ => RelationOperator.LessOrEqual
                    },
                    RightHandSide = ParseDouble(rhsText)
                });
            }

            var trimmedDeltas = deltas.Take(Math.Max(0, criteria.Count - 1)).ToArray();
            var problem = new SequentialConcessionsProblem
            {
                Title = _seqTitleBox.Text.Trim(),
                VariableNames = variableNames,
                Criteria = criteria.ToArray(),
                Deltas = trimmedDeltas,
                BaseConstraints = constraints.ToArray(),
                IntegerizationSettings = new IntegerizationSettings { Mode = IntegerizationMode.None }
            };

            var result = new SequentialConcessionsSolver().Solve(problem);
            var report = HtmlReportBuilder.BuildSequential(problem, result);
            var summary = BuildSequentialSummary(problem, result);

            _seqResultBox.Text = summary;
            _lastSeqProblem = problem;
            _lastSeqResult = result;
            _lastSeqHtml = report;

            _historyStore.SaveRun(
                MethodType.SequentialConcessions,
                problem.Title,
                summary,
                report,
                JsonSerializer.Serialize(new { problem.VariableNames }, _jsonOptions),
                JsonSerializer.Serialize(new { problem.Criteria, problem.Deltas, problem.BaseConstraints }, _jsonOptions),
                JsonSerializer.Serialize(result, _jsonOptions));
            LoadHistory();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка расчёта МПУ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveSequentialReportAs()
    {
        if (string.IsNullOrWhiteSpace(_lastSeqHtml))
        {
            MessageBox.Show("Сначала выполните расчёт МПУ.", "Отчёт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        SaveHtmlToUserFile(_lastSeqHtml, "mpu_report.html");
    }

    private void LoadHistory()
    {
        _historyItems = _historyStore.GetRuns().ToList();
        _historyListBox.Items.Clear();
        foreach (var item in _historyItems)
            _historyListBox.Items.Add(item.DisplayText);
        _historyDetailsBox.Text = _historyItems.Count == 0
            ? "История пока пуста. Выполните расчёт на вкладке МАИ, МПУ, Теория игр или Нечёткая логика."
            : "Выберите один или два запуска слева, чтобы посмотреть детали или сравнение.";
    }

    private void ShowSelectedHistoryDetails()
    {
        if (_historyListBox.SelectedIndices.Count == 1)
        {
            var item = _historyItems[_historyListBox.SelectedIndices[0]];
            _historyDetailsBox.Text = BuildHistoryDetails(item);
        }
        else if (_historyListBox.SelectedIndices.Count == 2)
        {
            var first = _historyItems[_historyListBox.SelectedIndices[0]];
            var second = _historyItems[_historyListBox.SelectedIndices[1]];
            _historyDetailsBox.Text = BuildComparisonText(first, second);
        }
    }

    private void OpenSelectedReport()
    {
        if (_historyListBox.SelectedIndices.Count != 1)
        {
            MessageBox.Show("Выберите один запуск в истории.", "История", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        HistoryStore.OpenReport(_historyItems[_historyListBox.SelectedIndices[0]]);
    }

    private void CompareSelectedRuns()
    {
        if (_historyListBox.SelectedIndices.Count != 2)
        {
            MessageBox.Show("Для сравнения выделите ровно два запуска в истории.", "Сравнение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var first = _historyItems[_historyListBox.SelectedIndices[0]];
        var second = _historyItems[_historyListBox.SelectedIndices[1]];
        var html = HtmlReportBuilder.BuildCompare(first, second);
        var tempPath = Path.Combine(Path.GetTempPath(), $"compare_{DateTime.Now:yyyyMMdd_HHmmss}.html");
        File.WriteAllText(tempPath, html, Encoding.UTF8);
        Process.Start(new ProcessStartInfo { FileName = tempPath, UseShellExecute = true });
        _historyDetailsBox.Text = BuildComparisonText(first, second);
    }

    private string BuildAhpSummary(AhpProblem problem, AhpResult result)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Рассчитан метод анализа иерархий.");
        sb.AppendLine();
        sb.AppendLine("Задача: " + problem.Title);
        sb.AppendLine("Цель: " + problem.Goal);
        sb.AppendLine();
        sb.AppendLine("Веса критериев:");
        for (var i = 0; i < problem.Criteria.Length; i++)
            sb.AppendLine("- " + problem.Criteria[i] + " = " + Numeric.Format(result.CriteriaAnalysis.RowAverages[i]));
        sb.AppendLine();
        sb.AppendLine("Итоговый рейтинг:");
        foreach (var pair in result.GlobalScores.OrderByDescending(x => x.Value))
            sb.AppendLine("- " + pair.Key + " = " + Numeric.Format(pair.Value));
        sb.AppendLine();
        sb.AppendLine(result.Conclusion);
        return sb.ToString();
    }

    private string BuildSequentialSummary(SequentialConcessionsProblem problem, SequentialConcessionsResult result)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Задача: " + problem.Title);
        sb.AppendLine();
        sb.AppendLine("Итоговое решение:");
        foreach (var pair in result.FinalSolution)
            sb.AppendLine("- " + pair.Key + " = " + Numeric.Format(pair.Value));
        return sb.ToString();
    }

    private string BuildHistoryDetails(RunHistoryItem item)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ID: " + item.Id);
        sb.AppendLine("Метод: " + item.Method.ToRussian());
        sb.AppendLine("Название: " + item.Title);
        sb.AppendLine("Дата: " + item.CreatedAt.ToString("dd.MM.yyyy HH:mm:ss"));
        sb.AppendLine("Отчёт: " + item.ReportPath);
        sb.AppendLine();
        sb.AppendLine("Краткий итог:");
        sb.AppendLine(item.SummaryText);
        sb.AppendLine();
        sb.AppendLine("Что хранится про решённую задачу:");
        sb.AppendLine("- структура постановки;");
        sb.AppendLine("- численные данные конкретного запуска;");
        sb.AppendLine("- результат и краткий текстовый вывод;");
        sb.AppendLine("- HTML-отчёт для просмотра и печати.");
        return sb.ToString();
    }

    private string BuildComparisonText(RunHistoryItem first, RunHistoryItem second)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Сравнение двух запусков");
        sb.AppendLine();
        sb.AppendLine("1) " + first.DisplayText);
        sb.AppendLine(first.SummaryText);
        sb.AppendLine();
        sb.AppendLine("2) " + second.DisplayText);
        sb.AppendLine(second.SummaryText);
        return sb.ToString();
    }

    private void SaveHtmlToUserFile(string html, string defaultFileName)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "HTML файл (*.html)|*.html",
            FileName = defaultFileName,
            AddExtension = true,
            DefaultExt = "html"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            File.WriteAllText(dialog.FileName, html, Encoding.UTF8);
            MessageBox.Show("Отчёт сохранён:\n" + dialog.FileName, "Отчёт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private Button MakeButton(string text, EventHandler handler)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            Padding = new Padding(12, 7, 12, 7),
            Margin = new Padding(6),
            FlatStyle = FlatStyle.Flat,
            BackColor = ThemeAccentColor,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += handler;
        return button;
    }

    private static GroupBox CreateGroupBox(string text)
    {
        return new GroupBox
        {
            Text = text,
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            BackColor = ThemeSurfaceColor,
            ForeColor = ThemeTextColor
        };
    }

    private static RichTextBox CreateReadOnlyBox()
    {
        return new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BackColor = ThemeSurfaceColor,
            BorderStyle = BorderStyle.None,
            ForeColor = ThemeTextColor
        };
    }

    private static TextBox AddLabeledTextBox(Control parent, string labelText, int left, int top, int width, string defaultValue, int boxHeight)
    {
        var label = new Label { Left = left, Top = top, Width = width, Text = labelText, ForeColor = ThemeTextColor };
        var box = new TextBox
        {
            Left = left,
            Top = top + 22,
            Width = width,
            Height = boxHeight,
            Text = defaultValue,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = ThemeSurfaceColor,
            ForeColor = ThemeTextColor
        };
        parent.Controls.Add(label);
        parent.Controls.Add(box);
        return box;
    }

    private static DataGridView CreateMatrixGrid()
    {
        var grid = CreateBaseGrid(false);
        grid.RowHeadersVisible = true;
        grid.RowHeadersWidth = 150;
        return grid;
    }

    private static DataGridView CreateEntryGrid()
    {
        var grid = CreateBaseGrid(false);
        grid.RowHeadersVisible = false;
        return grid;
    }

    private static DataGridView CreateBaseGrid(bool allowAddRows)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = allowAddRows,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
            ScrollBars = ScrollBars.Both,
            BackgroundColor = ThemeSurfaceColor,
            BorderStyle = BorderStyle.FixedSingle,
            ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText,
            EnableHeadersVisualStyles = false,
            GridColor = ThemeGridColor,
            EditMode = DataGridViewEditMode.EditOnEnter,
            SelectionMode = DataGridViewSelectionMode.CellSelect
        };

        grid.ColumnHeadersDefaultCellStyle.BackColor = ThemeAccentSoftColor;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = ThemeTextColor;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = ThemeAccentSoftColor;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = ThemeTextColor;

        grid.RowHeadersDefaultCellStyle.BackColor = ThemeAccentSoftColor;
        grid.RowHeadersDefaultCellStyle.ForeColor = ThemeTextColor;
        grid.RowHeadersDefaultCellStyle.SelectionBackColor = ThemeAccentSoftColor;
        grid.RowHeadersDefaultCellStyle.SelectionForeColor = ThemeTextColor;

        grid.DefaultCellStyle.BackColor = ThemeSurfaceColor;
        grid.DefaultCellStyle.ForeColor = ThemeTextColor;
        grid.DefaultCellStyle.SelectionBackColor = ThemeSelectionColor;
        grid.DefaultCellStyle.SelectionForeColor = ThemeTextColor;

        return grid;
    }

    private static void CreateMatrixGridStructure(DataGridView grid, string[] names)
    {
        grid.Columns.Clear();
        grid.Rows.Clear();

        foreach (var name in names)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = "col_" + Guid.NewGuid().ToString("N"),
                HeaderText = name,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Width = MeasureHeaderWidth(name, 96)
            };
            grid.Columns.Add(column);
        }

        grid.Rows.Add(names.Length);
        grid.RowHeadersWidth = MeasureHeaderWidth(names.Length == 0 ? string.Empty : names.MaxBy(x => x.Length), 120);
        for (var i = 0; i < names.Length; i++)
        {
            grid.Rows[i].HeaderCell.Value = names[i];
            for (var j = 0; j < names.Length; j++)
                grid.Rows[i].Cells[j].Value = "1";
        }
    }

    private static void CreateSequentialCriteriaGridStructure(DataGridView grid, string[] variableNames, string[] criterionNames)
    {
        grid.Columns.Clear();
        grid.Rows.Clear();

        var nameColumn = new DataGridViewTextBoxColumn
        {
            Name = "Name",
            HeaderText = "Название",
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            Width = MeasureHeaderWidth(MaxText("Название", criterionNames), 130)
        };
        grid.Columns.Add(nameColumn);

        var senseColumn = new DataGridViewComboBoxColumn
        {
            Name = "Sense",
            HeaderText = "Тип",
            Width = MeasureHeaderWidth("Тип", 80),
            FlatStyle = FlatStyle.Flat
        };
        senseColumn.Items.AddRange("max", "min");
        grid.Columns.Add(senseColumn);

        foreach (var variable in variableNames)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = variable,
                HeaderText = variable,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Width = MeasureHeaderWidth(variable, 88)
            });
        }

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Delta",
            HeaderText = "Уступка δ",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            Width = MeasureHeaderWidth("Уступка δ", 110)
        });

        grid.Rows.Add(criterionNames.Length);
        for (var i = 0; i < criterionNames.Length; i++)
        {
            grid.Rows[i].Cells[0].Value = criterionNames[i];
            grid.Rows[i].Cells[1].Value = "max";
            for (var v = 0; v < variableNames.Length; v++)
                grid.Rows[i].Cells[2 + v].Value = "0";
            grid.Rows[i].Cells[2 + variableNames.Length].Value = i < criterionNames.Length - 1 ? "0" : string.Empty;
        }
    }

    private static void CreateSequentialConstraintsGridStructure(DataGridView grid, string[] variableNames, string[] constraintNames)
    {
        grid.Columns.Clear();
        grid.Rows.Clear();

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Name",
            HeaderText = "Название",
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            Width = MeasureHeaderWidth(MaxText("Название", constraintNames), 130)
        });

        foreach (var variable in variableNames)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = variable,
                HeaderText = variable,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Width = MeasureHeaderWidth(variable, 88)
            });
        }

        var relationColumn = new DataGridViewComboBoxColumn
        {
            Name = "Relation",
            HeaderText = "Знак",
            Width = MeasureHeaderWidth("Знак", 80),
            FlatStyle = FlatStyle.Flat
        };
        relationColumn.Items.AddRange("<=", ">=", "=");
        grid.Columns.Add(relationColumn);

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Rhs",
            HeaderText = "Правая часть",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            Width = MeasureHeaderWidth("Правая часть", 120)
        });

        grid.Rows.Add(constraintNames.Length);
        for (var i = 0; i < constraintNames.Length; i++)
        {
            grid.Rows[i].Cells[0].Value = constraintNames[i];
            for (var v = 0; v < variableNames.Length; v++)
                grid.Rows[i].Cells[1 + v].Value = "0";
            grid.Rows[i].Cells[1 + variableNames.Length].Value = "<=";
            grid.Rows[i].Cells[2 + variableNames.Length].Value = "0";
        }
    }

    private static string MaxText(string header, IEnumerable<string> values)
    {
        var best = header;
        foreach (var value in values)
        {
            if (!string.IsNullOrWhiteSpace(value) && value.Length > best.Length)
                best = value;
        }
        return best;
    }

    private static int MeasureHeaderWidth(string text, int minWidth)
    {
        return Math.Max(minWidth, TextRenderer.MeasureText(text ?? string.Empty, SystemFonts.MessageBoxFont).Width + 28);
    }

    private static double[,] CreateIdentityMatrix(int size)
    {
        var matrix = new double[size, size];
        for (var i = 0; i < size; i++)
            for (var j = 0; j < size; j++)
                matrix[i, j] = 1.0;
        return matrix;
    }

    private static void WriteMatrixToGrid(DataGridView grid, double[,] matrix, string[] names)
    {
        if (grid.ColumnCount != matrix.GetLength(1) || grid.RowCount != matrix.GetLength(0))
            CreateMatrixGridStructure(grid, names);

        grid.RowHeadersWidth = MeasureHeaderWidth(names.Length == 0 ? string.Empty : names.MaxBy(x => x.Length), 120);
        for (var i = 0; i < matrix.GetLength(0); i++)
        {
            grid.Rows[i].HeaderCell.Value = names[i];
            for (var j = 0; j < matrix.GetLength(1); j++)
                grid.Rows[i].Cells[j].Value = Numeric.Format(matrix[i, j]);
        }
    }

    private static double[,] ReadMatrixFromGrid(DataGridView grid)
    {
        var n = grid.RowCount;
        var m = grid.ColumnCount;
        var matrix = new double[n, m];
        for (var i = 0; i < n; i++)
            for (var j = 0; j < m; j++)
                matrix[i, j] = ParseDouble(Convert.ToString(grid.Rows[i].Cells[j].Value));
        return matrix;
    }

    private static string[] ParseNames(string text)
    {
        return text.Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToArray();
    }

    private static double ParseDouble(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new InvalidOperationException("Пустое числовое значение.");

        text = text.Trim().Replace(" ", string.Empty).Replace(",", ".");
        if (double.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var value))
            return value;
        throw new InvalidOperationException("Не удалось распознать число: " + text);
    }

    private static double[][] ToJagged(double[,] matrix)
    {
        var n = matrix.GetLength(0);
        var m = matrix.GetLength(1);
        var result = new double[n][];
        for (var i = 0; i < n; i++)
        {
            result[i] = new double[m];
            for (var j = 0; j < m; j++)
                result[i][j] = matrix[i, j];
        }
        return result;
    }

    private static double[,] ToSquareArray(double[][] matrix)
    {
        var n = matrix.Length;
        var result = new double[n, n];
        for (var i = 0; i < n; i++)
            for (var j = 0; j < n; j++)
                result[i, j] = matrix[i][j];
        return result;
    }
}
