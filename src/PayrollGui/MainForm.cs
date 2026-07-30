using System.Xml.Linq;
using PayrollCore;
using PayrollCore.Models;

namespace PayrollGui;

/// <summary>
/// GUI из пункта II.4 задания: кнопка запуска, список Employee с итогами
/// и суммы выплат (amount) по месяцам (mount). Дополнительно реализует
/// необязательный пункт II.5* - добавление новой записи в Data1.xml
/// с последующим пересчётом.
/// </summary>
public sealed class MainForm : Form
{
    private readonly string _xsltPath;
    private readonly string _data1Path;
    private readonly string _data2Path;

    private TextBox _sourcePathBox = null!;
    private Button _runButton = null!;
    private DataGridView _employeesGrid = null!;
    private DataGridView _monthsGrid = null!;

    private TextBox _addNameBox = null!;
    private TextBox _addSurnameBox = null!;
    private TextBox _addAmountBox = null!;
    private ComboBox _addMonthCombo = null!;

    private Label _statusLabel = null!;

    public MainForm()
    {
        string baseDir = AppContext.BaseDirectory;
        _xsltPath = Path.Combine(baseDir, "Xslt", "PayToEmployees.xslt");
        _data1Path = Path.Combine(baseDir, "Data", "Data1.xml");
        _data2Path = Path.Combine(baseDir, "Data", "Data2.xml");

        BuildUi();

        _sourcePathBox.Text = _data1Path;
        Load += (_, _) => RunPipeline();
    }

    private void BuildUi()
    {
        Text = "Тестовое задание - расчёт зарплат (Data1/Data2 -> Employees.xml)";
        Width = 980;
        Height = 720;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(820, 560);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(10)
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(root);

        root.Controls.Add(BuildSourcePanel(), 0, 0);
        root.Controls.Add(BuildGridsPanel(), 0, 1);
        root.Controls.Add(BuildAddItemPanel(), 0, 2);

        _statusLabel = new Label
        {
            Dock = DockStyle.Fill,
            AutoSize = false,
            Height = 24,
            TextAlign = ContentAlignment.MiddleLeft,
            Text = "Готово к запуску."
        };
        root.Controls.Add(_statusLabel, 0, 3);
    }

    private Control BuildSourcePanel()
    {
        var group = new GroupBox
        {
            Text = "Источник для XSLT-преобразования (Задание I): Data1.xml или Data2.xml",
            Dock = DockStyle.Top,
            Height = 90,
            Padding = new Padding(8)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _sourcePathBox = new TextBox { Dock = DockStyle.Fill, ReadOnly = true };

        var data1Button = new Button { Text = "Data1.xml", AutoSize = true, Margin = new Padding(6, 3, 3, 3) };
        data1Button.Click += (_, _) => _sourcePathBox.Text = _data1Path;

        var data2Button = new Button { Text = "Data2.xml", AutoSize = true, Margin = new Padding(6, 3, 3, 3) };
        data2Button.Click += (_, _) => _sourcePathBox.Text = _data2Path;

        var browseButton = new Button { Text = "Обзор...", AutoSize = true, Margin = new Padding(6, 3, 3, 3) };
        browseButton.Click += (_, _) =>
        {
            using var dialog = new OpenFileDialog { Filter = "XML файлы (*.xml)|*.xml|Все файлы (*.*)|*.*" };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                _sourcePathBox.Text = dialog.FileName;
            }
        };

        layout.Controls.Add(_sourcePathBox, 0, 0);
        layout.Controls.Add(data1Button, 1, 0);
        layout.Controls.Add(data2Button, 2, 0);
        layout.Controls.Add(browseButton, 3, 0);

        _runButton = new Button
        {
            Text = "Запустить",
            AutoSize = true,
            Margin = new Padding(12, 3, 3, 3),
            Font = new Font(Font, FontStyle.Bold)
        };
        _runButton.Click += (_, _) => RunPipeline();
        layout.Controls.Add(_runButton, 4, 0);

        group.Controls.Add(layout);
        return group;
    }

    private Control BuildGridsPanel()
    {
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 560
        };

        var employeesGroup = new GroupBox { Text = "Сотрудники (Employee) и итоговая сумма", Dock = DockStyle.Fill, Padding = new Padding(6) };
        _employeesGrid = CreateGrid();
        employeesGroup.Controls.Add(_employeesGrid);
        split.Panel1.Controls.Add(employeesGroup);

        var monthsGroup = new GroupBox { Text = "Суммы выплат (amount) по месяцам (mount)", Dock = DockStyle.Fill, Padding = new Padding(6) };
        _monthsGrid = CreateGrid();
        monthsGroup.Controls.Add(_monthsGrid);
        split.Panel2.Controls.Add(monthsGroup);

        return split;
    }

    private static DataGridView CreateGrid() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        RowHeadersVisible = false
    };

    private Control BuildAddItemPanel()
    {
        var group = new GroupBox
        {
            Text = "Добавить запись в Data1.xml и пересчитать (необязательный пункт II.5*)",
            Dock = DockStyle.Top,
            Height = 90,
            Padding = new Padding(8)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 9,
            RowCount = 2
        };
        for (int i = 0; i < 8; i++)
        {
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        }
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        layout.Controls.Add(new Label { Text = "Имя:", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 3, 3) }, 0, 0);
        _addNameBox = new TextBox { Width = 90, Margin = new Padding(3, 4, 12, 3) };
        layout.Controls.Add(_addNameBox, 1, 0);

        layout.Controls.Add(new Label { Text = "Фамилия:", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 3, 3) }, 2, 0);
        _addSurnameBox = new TextBox { Width = 90, Margin = new Padding(3, 4, 12, 3) };
        layout.Controls.Add(_addSurnameBox, 3, 0);

        layout.Controls.Add(new Label { Text = "Сумма:", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 3, 3) }, 4, 0);
        _addAmountBox = new TextBox { Width = 90, Margin = new Padding(3, 4, 12, 3) };
        layout.Controls.Add(_addAmountBox, 5, 0);

        layout.Controls.Add(new Label { Text = "Месяц:", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 3, 3) }, 6, 0);
        _addMonthCombo = new ComboBox { Width = 110, DropDownStyle = ComboBoxStyle.DropDown, Margin = new Padding(3, 4, 12, 3) };
        _addMonthCombo.Items.AddRange(new object[]
        {
            "january", "february", "march", "april", "may", "june",
            "july", "august", "september", "october", "november", "december"
        });
        layout.Controls.Add(_addMonthCombo, 7, 0);

        var addButton = new Button
        {
            Text = "Добавить и пересчитать",
            AutoSize = true,
            Margin = new Padding(3, 3, 3, 3)
        };
        addButton.Click += AddItemButton_Click;
        layout.Controls.Add(addButton, 0, 1);
        layout.SetColumnSpan(addButton, 8);

        group.Controls.Add(layout);
        return group;
    }

    private void RunPipeline()
    {
        try
        {
            string sourceForXslt = _sourcePathBox.Text;

            // Пункты 1-2: XSLT (Data1.xml/Data2.xml -> Employees.xml) + Employee/@totalAmount
            XDocument employeesDoc = XsltRunner.TransformToDocument(_xsltPath, sourceForXslt);
            List<EmployeeSummary> employeeSummaries = EmployeeAggregator.AddTotals(employeesDoc);

            string employeesOutputPath = Path.Combine(AppContext.BaseDirectory, "Employees.xml");
            employeesDoc.Save(employeesOutputPath);

            // Пункт 3: Data1.xml -> Pay/@totalAmount (+ суммы по месяцам для пункта 4)
            XDocument data1Doc = XDocument.Load(_data1Path);
            List<MonthSummary> monthSummaries = PaySummaryUpdater.UpdatePayTotal(data1Doc);
            data1Doc.Save(_data1Path);

            BindEmployees(employeeSummaries);
            BindMonths(monthSummaries);

            decimal grandTotal = employeeSummaries.Sum(e => e.Total);
            _statusLabel.Text = $"Готово ({DateTime.Now:T}). Источник: {Path.GetFileName(sourceForXslt)}. " +
                                 $"Employees.xml сохранён: {employeesOutputPath}. Итого по всем: {AmountParser.Format(grandTotal)}.";
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "Ошибка при выполнении.";
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddItemButton_Click(object? sender, EventArgs e)
    {
        string name = _addNameBox.Text.Trim();
        string surname = _addSurnameBox.Text.Trim();
        string amount = _addAmountBox.Text.Trim();
        string month = _addMonthCombo.Text.Trim();

        if (name.Length == 0 || surname.Length == 0 || amount.Length == 0 || month.Length == 0)
        {
            MessageBox.Show(this, "Заполните все поля: Имя, Фамилия, Сумма, Месяц.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            ItemAppender.AddItem(_data1Path, name, surname, amount, month);

            _addNameBox.Clear();
            _addSurnameBox.Clear();
            _addAmountBox.Clear();
            _addMonthCombo.SelectedIndex = -1;
            _addMonthCombo.Text = string.Empty;

            _statusLabel.Text = "Запись добавлена в Data1.xml. Выполняется пересчёт...";

            // Пункт II.5*: "с возможностью пересчёта всех данных (с 1 по 4 пункты)"
            RunPipeline();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка добавления записи", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BindEmployees(List<EmployeeSummary> summaries)
    {
        _employeesGrid.DataSource = null;
        _employeesGrid.DataSource = summaries;

        if (_employeesGrid.Columns["Name"] is { } nameCol) nameCol.HeaderText = "Имя";
        if (_employeesGrid.Columns["Surname"] is { } surnameCol) surnameCol.HeaderText = "Фамилия";
        if (_employeesGrid.Columns["Total"] is { } totalCol)
        {
            totalCol.HeaderText = "Итого (totalAmount)";
            totalCol.DefaultCellStyle.Format = "N2";
            totalCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    private void BindMonths(List<MonthSummary> summaries)
    {
        _monthsGrid.DataSource = null;
        _monthsGrid.DataSource = summaries;

        if (_monthsGrid.Columns["Month"] is { } monthCol) monthCol.HeaderText = "Месяц (mount)";
        if (_monthsGrid.Columns["Total"] is { } totalCol)
        {
            totalCol.HeaderText = "Сумма (amount)";
            totalCol.DefaultCellStyle.Format = "N2";
            totalCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }
}
