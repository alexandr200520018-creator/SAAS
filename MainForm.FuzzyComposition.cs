using System.Text;
using System.Text.Json;

namespace DecisionMakingApp;

public sealed partial class MainForm
{
    private DataGridView _fuzzyAssetGrid;
    private DataGridView _fuzzyAttackGrid;
    private DataGridView _fuzzyMaxMinGrid;
    private DataGridView _fuzzyMaxProdGrid;
    private DataGridView _fuzzyCombinedGrid;
    private RichTextBox _fuzzyTaskBox;
    private RichTextBox _fuzzyResultBox;
    private FuzzyCompositionProblem _lastFuzzyProblem;
    private FuzzyCompositionResult _lastFuzzyResult;
    private string _lastFuzzyHtml = string.Empty;

    private TabPage BuildFuzzyCompositionTab()
    {
        var page = new TabPage("Нечёткая логика") { BackColor = ThemeBackColor };
        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 930 };
        page.Controls.Add(split);
        split.Panel1.BackColor = ThemeBackColor;
        split.Panel2.BackColor = ThemeBackColor;

        var left = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            AutoScroll = true,
            BackColor = ThemeBackColor
        };
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 152f));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        split.Panel1.Controls.Add(left);

        var taskGroup = CreateGroupBox("Постановка задачи и входные параметры");
        _fuzzyTaskBox = CreateReadOnlyBox();
        _fuzzyTaskBox.Text =
            "Задача: по двум нечётким отношениям оценить, какие атаки сильнее всего соответствуют элементам инфраструктуры.\n\n" +
            "Вход 1: таблица 15 характеристик × 5 активов — насколько признак выражен у актива.\n" +
            "Вход 2: таблица 15 характеристик × 5 атак — насколько признак характерен для атаки.\n" +
            "Данные вводятся прямо в ячейки; допустимы значения от 0 до 1.";
        taskGroup.Controls.Add(_fuzzyTaskBox);
        left.Controls.Add(taskGroup);

        var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8), BackColor = ThemeBackColor };
        buttonPanel.Controls.Add(MakeButton("Сбросить пример", (_, _) => LoadFuzzyCompositionDemo()));
        buttonPanel.Controls.Add(MakeButton("Рассчитать композиции", (_, _) => SolveFuzzyComposition()));
        buttonPanel.Controls.Add(MakeButton("Передать в дерево", (_, _) => TransferFuzzyToDecisionTreeAndOpen()));
        buttonPanel.Controls.Add(MakeButton("Сохранить отчёт", (_, _) => SaveFuzzyCompositionReportAs()));
        left.Controls.Add(buttonPanel);

        var inputTabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };
        var assetPage = new TabPage("Таблица 1: 15 признаков × активы") { BackColor = ThemeSurfaceColor };
        var attackPage = new TabPage("Таблица 2: 15 признаков × атаки") { BackColor = ThemeSurfaceColor };
        _fuzzyAssetGrid = CreateMatrixGrid();
        _fuzzyAttackGrid = CreateMatrixGrid();
        assetPage.Controls.Add(_fuzzyAssetGrid);
        attackPage.Controls.Add(_fuzzyAttackGrid);
        inputTabs.TabPages.Add(assetPage);
        inputTabs.TabPages.Add(attackPage);
        left.Controls.Add(inputTabs);

        var hint = new Label
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(10),
            ForeColor = ThemeTextColor,
            Text = "Подсказка: первая таблица задаёт R1(актив, характеристика), вторая — R2(характеристика, атака). Программа транспонирует первую таблицу внутри расчёта и строит R = R1 ∘ R2."
        };
        left.Controls.Add(hint);

        var right = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = ThemeBackColor
        };
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 38f));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 62f));
        split.Panel2.Controls.Add(right);

        var resultGroup = CreateGroupBox("Вывод и общая оценка");
        _fuzzyResultBox = CreateReadOnlyBox();
        resultGroup.Controls.Add(_fuzzyResultBox);
        right.Controls.Add(resultGroup, 0, 0);

        var outputGroup = CreateGroupBox("Выходные таблицы композиций");
        var outputTabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };
        var maxMinPage = new TabPage("max-min") { BackColor = ThemeSurfaceColor };
        var maxProdPage = new TabPage("max-prod") { BackColor = ThemeSurfaceColor };
        var combinedPage = new TabPage("общая оценка") { BackColor = ThemeSurfaceColor };
        _fuzzyMaxMinGrid = CreateMatrixGrid();
        _fuzzyMaxProdGrid = CreateMatrixGrid();
        _fuzzyCombinedGrid = CreateMatrixGrid();
        _fuzzyMaxMinGrid.ReadOnly = true;
        _fuzzyMaxProdGrid.ReadOnly = true;
        _fuzzyCombinedGrid.ReadOnly = true;
        maxMinPage.Controls.Add(_fuzzyMaxMinGrid);
        maxProdPage.Controls.Add(_fuzzyMaxProdGrid);
        combinedPage.Controls.Add(_fuzzyCombinedGrid);
        outputTabs.TabPages.Add(maxMinPage);
        outputTabs.TabPages.Add(maxProdPage);
        outputTabs.TabPages.Add(combinedPage);
        outputGroup.Controls.Add(outputTabs);
        right.Controls.Add(outputGroup, 0, 1);

        LoadFuzzyCompositionDemo();
        return page;
    }

    private void LoadFuzzyCompositionDemo()
    {
        var problem = FuzzyCompositionDemoData.CreateDefault();
        var characteristicCodes = problem.Characteristics.Select(x => x.Code).ToArray();

        WriteRectangularMatrixToGrid(_fuzzyAssetGrid, problem.AssetCharacteristicMatrix, characteristicCodes, problem.Assets);
        WriteRectangularMatrixToGrid(_fuzzyAttackGrid, problem.CharacteristicAttackMatrix, characteristicCodes, problem.Attacks);

        CreateRectangularMatrixGridStructure(_fuzzyMaxMinGrid, problem.Assets, problem.Attacks);
        CreateRectangularMatrixGridStructure(_fuzzyMaxProdGrid, problem.Assets, problem.Attacks);
        CreateRectangularMatrixGridStructure(_fuzzyCombinedGrid, problem.Assets, problem.Attacks);
        _fuzzyMaxMinGrid.ReadOnly = true;
        _fuzzyMaxProdGrid.ReadOnly = true;
        _fuzzyCombinedGrid.ReadOnly = true;

        _lastFuzzyProblem = null;
        _lastFuzzyResult = null;
        _lastFuzzyHtml = string.Empty;
        _fuzzyResultBox.Text =
            "Загружен пример для 15 характеристик.\n\n" +
            "Можно изменить любые числовые значения в двух входных таблицах и нажать «Рассчитать композиции».\n" +
            "Итог будет построен двумя способами: max-min и max-prod; общая оценка считается как их среднее.";
    }

    private void SolveFuzzyComposition()
    {
        try
        {
            var template = FuzzyCompositionDemoData.CreateDefault();
            var problem = new FuzzyCompositionProblem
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

            var result = new FuzzyCompositionSolver().Solve(problem);
            var report = FuzzyCompositionHtmlReportBuilder.Build(problem, result);
            var summary = BuildFuzzyCompositionSummary(problem, result);

            WriteRectangularMatrixToGrid(_fuzzyMaxMinGrid, result.MaxMinMatrix, problem.Assets, problem.Attacks);
            WriteRectangularMatrixToGrid(_fuzzyMaxProdGrid, result.MaxProdMatrix, problem.Assets, problem.Attacks);
            WriteRectangularMatrixToGrid(_fuzzyCombinedGrid, result.CombinedMatrix, problem.Assets, problem.Attacks);
            _fuzzyMaxMinGrid.ReadOnly = true;
            _fuzzyMaxProdGrid.ReadOnly = true;
            _fuzzyCombinedGrid.ReadOnly = true;

            _fuzzyResultBox.Text = summary;
            _lastFuzzyProblem = problem;
            _lastFuzzyResult = result;
            _lastFuzzyHtml = report;

            _historyStore.SaveRun(
                MethodType.FuzzyComposition,
                problem.Title,
                summary,
                report,
                JsonSerializer.Serialize(new
                {
                    problem.Characteristics,
                    problem.Assets,
                    problem.Attacks,
                    problem.TaskDescription,
                    problem.ScaleDescription
                }, _jsonOptions),
                JsonSerializer.Serialize(new
                {
                    problem.AssetCharacteristicMatrix,
                    problem.CharacteristicAttackMatrix
                }, _jsonOptions),
                JsonSerializer.Serialize(result, _jsonOptions));
            LoadHistory();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка расчёта нечётких композиций", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string BuildFuzzyCompositionSummary(FuzzyCompositionProblem problem, FuzzyCompositionResult result)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Нечёткая композиция отношений для оценки угроз ИБ.");
        sb.AppendLine();
        sb.AppendLine("Использовано входных характеристик: " + problem.Characteristics.Length + ".");
        sb.AppendLine("Активов: " + problem.Assets.Length + "; атак: " + problem.Attacks.Length + ".");
        sb.AppendLine();
        sb.AppendLine("Формулы:");
        sb.AppendLine("max-min: μ(x,z) = max_y min(R1(x,y), R2(y,z))");
        sb.AppendLine("max-prod: μ(x,z) = max_y (R1(x,y) · R2(y,z))");
        sb.AppendLine();
        sb.AppendLine("Средняя общая оценка по атакам:");
        foreach (var pair in result.AttackScores.OrderByDescending(x => x.Value))
            sb.AppendLine("- " + pair.Key + " = " + Numeric.Format(pair.Value));
        sb.AppendLine();
        sb.AppendLine("Итоговый вывод:");
        sb.AppendLine(result.Conclusion);
        sb.AppendLine();
        sb.AppendLine("Интерпретация: чем ближе значение к 1, тем сильнее соответствие актива выбранному типу атаки.");
        return sb.ToString();
    }

    private void SaveFuzzyCompositionReportAs()
    {
        if (string.IsNullOrWhiteSpace(_lastFuzzyHtml))
        {
            MessageBox.Show("Сначала выполните расчёт нечётких композиций.", "Отчёт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        SaveHtmlToUserFile(_lastFuzzyHtml, "fuzzy_composition_report.html");
    }
}
