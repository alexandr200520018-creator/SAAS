using System.Text;
using System.Text.Json;

namespace DecisionMakingApp;

public sealed partial class MainForm
{
    private IReadOnlyList<GameTheoryTemplate> _gameTheoryTemplates = Array.Empty<GameTheoryTemplate>();
    private readonly List<Button> _gtTemplateButtons = new();
    private int _gtSelectedTemplateIndex;

    private TextBox _gtTitleBox;
    private TextBox _gtRowNamesBox;
    private TextBox _gtColumnNamesBox;
    private ComboBox _gtMatrixMeaningCombo;
    private TextBox _gtProbabilitiesBox;
    private NumericUpDown _gtHurwiczBox;
    private Label _gtSelectedExampleLabel;
    private Label _gtMethodBadgeLabel;
    private RichTextBox _gtNoteBox;
    private DataGridView _gtMatrixGrid;
    private RichTextBox _gtResultBox;
    private GameTheoryProblem _lastGtProblem;
    private GameTheoryResult _lastGtResult;
    private string _lastGtHtml = string.Empty;

    private TabPage BuildGameTheoryTab()
    {
        _gameTheoryTemplates = GameTheoryTemplateCatalog.Create();

        var page = new TabPage("Теория игр") { BackColor = ThemeBackColor };
        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 965 };
        page.Controls.Add(split);
        split.Panel1.BackColor = ThemeBackColor;
        split.Panel2.BackColor = ThemeBackColor;

        var left = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            AutoScroll = true,
            BackColor = ThemeBackColor
        };
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 220f));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 220f));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        split.Panel1.Controls.Add(left);

        var templateGroup = CreateGroupBox("Готовые примеры");
        templateGroup.Height = 118;
        var templatePanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            Padding = new Padding(8),
            BackColor = ThemeSurfaceColor
        };
        templateGroup.Controls.Add(templatePanel);
        _gtTemplateButtons.Clear();
        for (var i = 0; i < _gameTheoryTemplates.Count; i++)
        {
            var index = i;
            var template = _gameTheoryTemplates[i];
            var button = CreateGameTheoryTemplateButton(template.ButtonCaption, (_, _) => LoadGameTheoryTemplate(index));
            _gtTemplateButtons.Add(button);
            templatePanel.Controls.Add(button);
        }
        left.Controls.Add(templateGroup);

        var noteGroup = CreateGroupBox("Заметка по выбранной задаче");
        var noteLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = ThemeSurfaceColor
        };
        noteLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        noteLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        noteLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        _gtSelectedExampleLabel = new Label
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ThemeTextColor,
            Padding = new Padding(6, 4, 6, 4)
        };
        _gtMethodBadgeLabel = new Label
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(6),
            ForeColor = ThemeTextColor,
            BackColor = ThemeAccentSoftColor
        };
        _gtNoteBox = CreateReadOnlyBox();
        _gtNoteBox.BorderStyle = BorderStyle.None;
        _gtNoteBox.Margin = new Padding(6);
        noteLayout.Controls.Add(_gtSelectedExampleLabel, 0, 0);
        noteLayout.Controls.Add(_gtMethodBadgeLabel, 0, 1);
        noteLayout.Controls.Add(_gtNoteBox, 0, 2);
        noteGroup.Controls.Add(noteLayout);
        left.Controls.Add(noteGroup);

        var editGroup = CreateGroupBox("Редактирование постановки и данных");
        var editPanel = new Panel { Dock = DockStyle.Fill, BackColor = ThemeSurfaceColor };
        _gtTitleBox = AddLabeledTextBox(editPanel, "Название задачи", 10, 10, 430, "Задача по теории игр", 32);
        _gtRowNamesBox = AddLabeledTextBox(editPanel, "Строки матрицы (через запятую)", 10, 68, 430, string.Empty, 32);
        _gtColumnNamesBox = AddLabeledTextBox(editPanel, "Столбцы матрицы (через запятую)", 460, 68, 430, string.Empty, 32);
        _gtProbabilitiesBox = AddLabeledTextBox(editPanel, "Вероятности состояний (через ;)", 10, 126, 430, string.Empty, 32);

        var meaningLabel = new Label { Left = 460, Top = 10, Width = 280, Text = "Характер матрицы", ForeColor = ThemeTextColor };
        _gtMatrixMeaningCombo = new ComboBox
        {
            Left = 460,
            Top = 32,
            Width = 280,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = ThemeSurfaceColor,
            ForeColor = ThemeTextColor
        };
        _gtMatrixMeaningCombo.Items.AddRange(new object[]
        {
            "Выигрыши / полезность (больше лучше)",
            "Потери / затраты (меньше лучше)"
        });

        var hurwiczLabel = new Label { Left = 760, Top = 10, Width = 130, Text = "λ Гурвица", ForeColor = ThemeTextColor };
        _gtHurwiczBox = new NumericUpDown
        {
            Left = 760,
            Top = 32,
            Width = 130,
            DecimalPlaces = 2,
            Increment = 0.05M,
            Minimum = 0,
            Maximum = 1,
            Value = 0.60M,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = ThemeSurfaceColor,
            ForeColor = ThemeTextColor
        };
        editPanel.Controls.Add(meaningLabel);
        editPanel.Controls.Add(_gtMatrixMeaningCombo);
        editPanel.Controls.Add(hurwiczLabel);
        editPanel.Controls.Add(_gtHurwiczBox);
        editGroup.Controls.Add(editPanel);
        left.Controls.Add(editGroup);

        var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8), BackColor = ThemeBackColor };
        buttonPanel.Controls.Add(MakeButton("Создать матрицу", (_, _) =>
        {
            try
            {
                ApplyGameTheoryStructure(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Матрица", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }));
        buttonPanel.Controls.Add(MakeButton("Сбросить к примеру", (_, _) =>
        {
            try
            {
                LoadGameTheoryTemplate(_gtSelectedTemplateIndex);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Шаблон", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }));
        buttonPanel.Controls.Add(MakeButton("Рассчитать задачу", (_, _) => SolveGameTheory()));
        buttonPanel.Controls.Add(MakeButton("Сохранить отчёт", (_, _) => SaveGameTheoryReportAs()));
        left.Controls.Add(buttonPanel);

        var matrixGroup = CreateGroupBox("Готовая матрица с возможностью ввода данных");
        _gtMatrixGrid = CreateMatrixGrid();
        matrixGroup.Controls.Add(_gtMatrixGrid);
        left.Controls.Add(matrixGroup);

        var hint = new Label
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(10),
            ForeColor = ThemeTextColor,
            Text = "Подсказка: в примерах 1–2 используется парная игра, а в примерах 3–4 — игра с природой. После выбора шаблона можно менять названия строк и столбцов, затем перестроить матрицу и пересчитать задачу."
        };
        left.Controls.Add(hint);

        var resultGroup = CreateGroupBox("Результат и объяснение");
        _gtResultBox = CreateReadOnlyBox();
        resultGroup.Controls.Add(_gtResultBox);
        split.Panel2.Controls.Add(resultGroup);

        LoadGameTheoryTemplate(0);
        return page;
    }

    private void LoadGameTheoryTemplate(int index)
    {
        if (_gameTheoryTemplates.Count == 0)
            return;

        _gtSelectedTemplateIndex = Math.Clamp(index, 0, _gameTheoryTemplates.Count - 1);
        var template = _gameTheoryTemplates[_gtSelectedTemplateIndex];

        _gtTitleBox.Text = template.Title;
        _gtRowNamesBox.Text = string.Join(", ", template.RowStrategies);
        _gtColumnNamesBox.Text = string.Join(", ", template.ColumnStrategies);
        _gtProbabilitiesBox.Text = template.TaskKind == GameTheoryTaskKind.Nature && template.DefaultProbabilities.Length > 0
            ? string.Join("; ", template.DefaultProbabilities.Select(Numeric.Format))
            : string.Empty;
        _gtHurwiczBox.Value = Math.Min(1M, Math.Max(0M, (decimal)template.DefaultHurwiczLambda));
        _gtMatrixMeaningCombo.SelectedIndex = template.MatrixMeaning == MatrixMeaning.Payoff ? 0 : 1;
        _gtMatrixMeaningCombo.Enabled = template.TaskKind == GameTheoryTaskKind.Nature;
        _gtProbabilitiesBox.Enabled = template.TaskKind == GameTheoryTaskKind.Nature;
        _gtHurwiczBox.Enabled = template.TaskKind == GameTheoryTaskKind.Nature;

        WriteRectangularMatrixToGrid(_gtMatrixGrid, template.Matrix, template.RowStrategies, template.ColumnStrategies);
        UpdateGameTheoryNote(template);
        UpdateTemplateButtons();

        _gtResultBox.Text = template.TaskKind == GameTheoryTaskKind.PairGame
            ? "Шаблон загружен. Нажмите «Рассчитать задачу», чтобы проверить наличие седловой точки и при необходимости получить смешанные стратегии сторон."
            : "Шаблон загружен. Нажмите «Рассчитать задачу», чтобы увидеть рекомендации по критериям Вальда, Сэвиджа, Гурвица, Байеса и Лапласа.";
    }

    private void UpdateGameTheoryNote(GameTheoryTemplate template)
    {
        _gtSelectedExampleLabel.Text = template.ExampleLabel + ". " + template.Title;
        _gtMethodBadgeLabel.Text = template.TaskKind == GameTheoryTaskKind.PairGame
            ? "Тип задачи: парная игра. Здесь есть два активных участника с противоположными интересами."
            : "Тип задачи: игра с природой. Здесь нет разумного противника, а неопределённость создают внешние состояния среды.";
        _gtMethodBadgeLabel.BackColor = template.TaskKind == GameTheoryTaskKind.PairGame
            ? ThemeAccentSoftColor
            : Color.FromArgb(233, 244, 255);

        var sb = new StringBuilder();
        sb.AppendLine(template.MethodNote);
        sb.AppendLine();
        sb.AppendLine("Краткое описание задачи: " + template.Description);
        sb.AppendLine();
        sb.AppendLine("Строки матрицы: " + template.RowEntityName + ".");
        sb.AppendLine("Столбцы матрицы: " + template.ColumnEntityName + ".");
        if (template.TaskKind == GameTheoryTaskKind.Nature)
        {
            sb.AppendLine();
            sb.AppendLine("Примечание: вероятности и коэффициент Гурвица можно менять вручную. Это позволит показать, как изменяется решение при другом отношении к риску.");
        }
        _gtNoteBox.Text = sb.ToString();
    }

    private void UpdateTemplateButtons()
    {
        for (var i = 0; i < _gtTemplateButtons.Count; i++)
        {
            var isActive = i == _gtSelectedTemplateIndex;
            _gtTemplateButtons[i].BackColor = isActive ? ThemeAccentColor : ThemeAccentSoftColor;
            _gtTemplateButtons[i].ForeColor = isActive ? Color.White : ThemeTextColor;
        }
    }

    private void ApplyGameTheoryStructure(bool preserveValues)
    {
        var rowNames = ParseNames(_gtRowNamesBox.Text);
        var columnNames = ParseNames(_gtColumnNamesBox.Text);
        if (rowNames.Length == 0 || columnNames.Length == 0)
            throw new InvalidOperationException("Нужно задать названия строк и столбцов матрицы.");

        double[][] previous = null;
        if (preserveValues && _gtMatrixGrid.ColumnCount > 0 && _gtMatrixGrid.RowCount > 0)
            previous = ReadRectangularMatrixFromGridSafe(_gtMatrixGrid);

        CreateRectangularMatrixGridStructure(_gtMatrixGrid, rowNames, columnNames);

        var matrix = new double[rowNames.Length][];
        for (var i = 0; i < rowNames.Length; i++)
        {
            matrix[i] = new double[columnNames.Length];
            for (var j = 0; j < columnNames.Length; j++)
            {
                if (previous != null && i < previous.Length && j < previous[i].Length)
                    matrix[i][j] = previous[i][j];
                else
                    matrix[i][j] = 0.0;
            }
        }

        WriteRectangularMatrixToGrid(_gtMatrixGrid, matrix, rowNames, columnNames);
    }

    private void SolveGameTheory()
    {
        try
        {
            if (_gtMatrixGrid.ColumnCount == 0)
                ApplyGameTheoryStructure(true);

            var template = _gameTheoryTemplates[_gtSelectedTemplateIndex];
            var rowNames = ParseNames(_gtRowNamesBox.Text);
            var columnNames = ParseNames(_gtColumnNamesBox.Text);
            var matrix = ReadRectangularMatrixFromGrid(_gtMatrixGrid);

            var problem = new GameTheoryProblem
            {
                ExampleLabel = template.ExampleLabel,
                Title = _gtTitleBox.Text.Trim(),
                TaskKind = template.TaskKind,
                MatrixMeaning = template.TaskKind == GameTheoryTaskKind.PairGame ? MatrixMeaning.Payoff : GetSelectedMatrixMeaning(),
                MethodLabel = template.MethodLabel,
                MethodNote = template.MethodNote,
                Description = template.Description,
                RowEntityName = template.RowEntityName,
                ColumnEntityName = template.ColumnEntityName,
                RowStrategies = rowNames,
                ColumnStrategies = columnNames,
                Matrix = matrix,
                StateProbabilities = template.TaskKind == GameTheoryTaskKind.Nature ? ParseProbabilityList(_gtProbabilitiesBox.Text) : Array.Empty<double>(),
                HurwiczLambda = (double)_gtHurwiczBox.Value
            };

            var result = new GameTheorySolver().Solve(problem);
            var report = GameTheoryHtmlReportBuilder.Build(problem, result);
            var summary = BuildGameTheorySummary(problem, result);

            _gtResultBox.Text = summary;
            _lastGtProblem = problem;
            _lastGtResult = result;
            _lastGtHtml = report;

            _historyStore.SaveRun(
                MethodType.GameTheory,
                problem.Title,
                summary,
                report,
                JsonSerializer.Serialize(new
                {
                    problem.ExampleLabel,
                    problem.MethodLabel,
                    problem.TaskKind,
                    problem.RowEntityName,
                    problem.ColumnEntityName,
                    problem.RowStrategies,
                    problem.ColumnStrategies
                }, _jsonOptions),
                JsonSerializer.Serialize(new
                {
                    problem.MatrixMeaning,
                    problem.Matrix,
                    problem.StateProbabilities,
                    problem.HurwiczLambda
                }, _jsonOptions),
                JsonSerializer.Serialize(result, _jsonOptions));
            LoadHistory();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка расчёта по теории игр", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveGameTheoryReportAs()
    {
        if (string.IsNullOrWhiteSpace(_lastGtHtml))
        {
            MessageBox.Show("Сначала выполните расчёт задачи по теории игр.", "Отчёт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        SaveHtmlToUserFile(_lastGtHtml, "game_theory_report.html");
    }

    private string BuildGameTheorySummary(GameTheoryProblem problem, GameTheoryResult result)
    {
        var sb = new StringBuilder();
        sb.AppendLine(problem.ExampleLabel + ". " + problem.Title);
        sb.AppendLine();
        sb.AppendLine("Метод: " + problem.MethodLabel);
        sb.AppendLine(problem.MethodNote);
        sb.AppendLine();

        if (result.TaskKind == GameTheoryTaskKind.PairGame && result.PairGame != null)
        {
            var pair = result.PairGame;
            sb.AppendLine("Шаг 1. Проверка решения в чистых стратегиях:");
            for (var i = 0; i < problem.RowStrategies.Length; i++)
                sb.AppendLine("- минимум для " + problem.RowStrategies[i] + " = " + Numeric.Format(pair.RowMinima[i]));
            for (var j = 0; j < problem.ColumnStrategies.Length; j++)
                sb.AppendLine("- максимум для " + problem.ColumnStrategies[j] + " = " + Numeric.Format(pair.ColumnMaxima[j]));
            sb.AppendLine("Максимин = " + Numeric.Format(pair.Maximin));
            sb.AppendLine("Минимакс = " + Numeric.Format(pair.Minimax));
            sb.AppendLine();

            if (pair.HasSaddlePoint)
            {
                sb.AppendLine("Игра решается в чистых стратегиях.");
                sb.AppendLine("Первому игроку выгодно выбрать: " + problem.RowStrategies[pair.SaddleRowIndex]);
                sb.AppendLine("Второй игрок отвечает: " + problem.ColumnStrategies[pair.SaddleColumnIndex]);
                sb.AppendLine("Цена игры = " + Numeric.Format(pair.GameValue));
            }
            else
            {
                sb.AppendLine("Седловой точки нет, поэтому используем смешанные стратегии.");
                sb.AppendLine();
                sb.AppendLine("Смешанная стратегия первого игрока:");
                for (var i = 0; i < problem.RowStrategies.Length; i++)
                    sb.AppendLine("- " + problem.RowStrategies[i] + " -> " + Numeric.Format(pair.RowMixedStrategy[i]));
                sb.AppendLine();
                sb.AppendLine("Смешанная стратегия второго игрока:");
                for (var j = 0; j < problem.ColumnStrategies.Length; j++)
                    sb.AppendLine("- " + problem.ColumnStrategies[j] + " -> " + Numeric.Format(pair.ColumnMixedStrategy[j]));
                sb.AppendLine();
                sb.AppendLine("Цена игры = " + Numeric.Format(pair.GameValue));
            }

            sb.AppendLine();
            sb.AppendLine("Понятное объяснение:");
            sb.AppendLine(pair.PlainLanguageExplanation);
        }
        else if (result.TaskKind == GameTheoryTaskKind.Nature && result.Nature != null)
        {
            var nature = result.Nature;
            sb.AppendLine("Матрица трактуется как " + (nature.MatrixMeaning == MatrixMeaning.Payoff ? "выигрыши (больше — лучше)." : "потери (меньше — лучше)."));
            sb.AppendLine();
            sb.AppendLine("Рекомендации по критериям:");
            AppendCriterionLine(sb, nature.Wald);
            AppendCriterionLine(sb, nature.Savage);
            AppendCriterionLine(sb, nature.Hurwicz);
            AppendCriterionLine(sb, nature.Bayes);
            AppendCriterionLine(sb, nature.Laplace);
            sb.AppendLine();
            sb.AppendLine("Понятное объяснение:");
            sb.AppendLine(nature.PlainLanguageExplanation);
            sb.AppendLine();
            sb.AppendLine("Итог:");
            sb.AppendLine(nature.Conclusion);
        }

        return sb.ToString();
    }

    private static void AppendCriterionLine(StringBuilder sb, CriterionRecommendation recommendation)
    {
        sb.AppendLine("- " + recommendation.CriterionName + ": " + recommendation.StrategyName + " (значение = " + Numeric.Format(recommendation.CriterionValue) + ")");
    }

    private Button CreateGameTheoryTemplateButton(string text, EventHandler handler)
    {
        var button = new Button
        {
            Text = text,
            Width = 220,
            Height = 68,
            Margin = new Padding(6),
            FlatStyle = FlatStyle.Flat,
            BackColor = ThemeAccentSoftColor,
            ForeColor = ThemeTextColor,
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += handler;
        return button;
    }

    private MatrixMeaning GetSelectedMatrixMeaning()
    {
        return _gtMatrixMeaningCombo.SelectedIndex == 1 ? MatrixMeaning.Loss : MatrixMeaning.Payoff;
    }

    private static double[] ParseProbabilityList(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Array.Empty<double>();

        return text.Split(new[] { ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(item => ParseDouble(item.Trim()))
            .ToArray();
    }

    private static void CreateRectangularMatrixGridStructure(DataGridView grid, string[] rowNames, string[] columnNames)
    {
        grid.Columns.Clear();
        grid.Rows.Clear();

        foreach (var columnName in columnNames)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "col_" + Guid.NewGuid().ToString("N"),
                HeaderText = columnName,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Width = MeasureHeaderWidth(columnName, 120)
            });
        }

        grid.Rows.Add(rowNames.Length);
        grid.RowHeadersWidth = MeasureHeaderWidth(rowNames.Length == 0 ? string.Empty : rowNames.MaxBy(x => x.Length), 150);
        for (var i = 0; i < rowNames.Length; i++)
        {
            grid.Rows[i].HeaderCell.Value = rowNames[i];
            for (var j = 0; j < columnNames.Length; j++)
                grid.Rows[i].Cells[j].Value = "0";
        }
    }

    private static void WriteRectangularMatrixToGrid(DataGridView grid, double[][] matrix, string[] rowNames, string[] columnNames)
    {
        if (grid.RowCount != rowNames.Length || grid.ColumnCount != columnNames.Length)
            CreateRectangularMatrixGridStructure(grid, rowNames, columnNames);

        grid.RowHeadersWidth = MeasureHeaderWidth(rowNames.Length == 0 ? string.Empty : rowNames.MaxBy(x => x.Length), 150);
        for (var i = 0; i < rowNames.Length; i++)
        {
            grid.Rows[i].HeaderCell.Value = rowNames[i];
            for (var j = 0; j < columnNames.Length; j++)
                grid.Rows[i].Cells[j].Value = Numeric.Format(matrix[i][j]);
        }
    }

    private static double[][] ReadRectangularMatrixFromGrid(DataGridView grid)
    {
        var matrix = new double[grid.RowCount][];
        for (var i = 0; i < grid.RowCount; i++)
        {
            matrix[i] = new double[grid.ColumnCount];
            for (var j = 0; j < grid.ColumnCount; j++)
                matrix[i][j] = ParseDouble(Convert.ToString(grid.Rows[i].Cells[j].Value));
        }
        return matrix;
    }

    private static double[][] ReadRectangularMatrixFromGridSafe(DataGridView grid)
    {
        var matrix = new double[grid.RowCount][];
        for (var i = 0; i < grid.RowCount; i++)
        {
            matrix[i] = new double[grid.ColumnCount];
            for (var j = 0; j < grid.ColumnCount; j++)
            {
                var text = Convert.ToString(grid.Rows[i].Cells[j].Value)?.Trim();
                if (string.IsNullOrWhiteSpace(text))
                {
                    matrix[i][j] = 0.0;
                    continue;
                }

                text = text.Replace(" ", string.Empty).Replace(",", ".");
                matrix[i][j] = double.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var value)
                    ? value
                    : 0.0;
            }
        }
        return matrix;
    }
}
