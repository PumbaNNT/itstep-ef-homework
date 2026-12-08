using System.ComponentModel;
using System.Diagnostics;

namespace ProcessManager;

// Аналог системного Task Manager:
//  - таблиця процесів (назва, PID, час запуску, стан, пріоритет, потоки, пам'ять);
//  - автоматичне оновлення з інтервалом 1 / 2 / 5 с або пауза;
//  - завершення (kill) процесу, детальна інформація, запуск нового процесу за шляхом до exe.
public class MainForm : Form
{
    private readonly DataGridView _grid = new();
    private readonly ComboBox _interval = new();
    private readonly CheckBox _pause = new();
    private readonly Label _status = new();
    private readonly System.Windows.Forms.Timer _timer = new();
    private readonly TextBox _filter = new();
    private readonly BindingList<ProcessInfo> _rows = new();
    private bool _loading;

    public MainForm()
    {
        Text = "Диспетчер процесів";
        Width = 1000;
        Height = 650;
        StartPosition = FormStartPosition.CenterScreen;

        BuildLayout();

        _timer.Tick += async (_, _) => await RefreshProcessesAsync();
        Load += async (_, _) =>
        {
            await RefreshProcessesAsync();
            ApplyInterval();
        };
    }

    private void BuildLayout()
    {
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(6), WrapContents = false };

        toolbar.Controls.Add(new Label { Text = "Оновлення:", AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        _interval.DropDownStyle = ComboBoxStyle.DropDownList;
        _interval.Items.AddRange(new object[] { "1 сек", "2 сек", "5 сек" });
        _interval.SelectedIndex = 1;
        _interval.Width = 70;
        _interval.SelectedIndexChanged += (_, _) => ApplyInterval();
        toolbar.Controls.Add(_interval);

        _pause.Text = "Пауза";
        _pause.AutoSize = true;
        _pause.Margin = new Padding(10, 6, 3, 3);
        _pause.CheckedChanged += (_, _) => ApplyInterval();
        toolbar.Controls.Add(_pause);

        toolbar.Controls.Add(MakeButton("Оновити", async (_, _) => await RefreshProcessesAsync()));
        toolbar.Controls.Add(MakeButton("Деталі", (_, _) => ShowDetails()));
        toolbar.Controls.Add(MakeButton("Завершити (Kill)", (_, _) => KillSelected()));
        toolbar.Controls.Add(MakeButton("Запустити процес...", (_, _) => StartProcess()));

        toolbar.Controls.Add(new Label { Text = "Пошук:", AutoSize = true, Margin = new Padding(14, 8, 3, 3) });
        _filter.Width = 140;
        _filter.TextChanged += async (_, _) => await RefreshProcessesAsync();
        toolbar.Controls.Add(_filter);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.RowHeadersVisible = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.AutoGenerateColumns = false;
        AddColumn(nameof(ProcessInfo.Name), "Назва процесу", 180);
        AddColumn(nameof(ProcessInfo.Id), "PID", 60);
        AddColumn(nameof(ProcessInfo.StartTime), "Час запуску", 140);
        AddColumn(nameof(ProcessInfo.Status), "Стан", 100);
        AddColumn(nameof(ProcessInfo.Priority), "Пріоритет", 100);
        AddColumn(nameof(ProcessInfo.Threads), "Потоки", 60);
        AddColumn(nameof(ProcessInfo.MemoryMb), "Пам'ять, МБ", 90);
        _grid.DataSource = _rows;
        _grid.CellDoubleClick += (_, _) => ShowDetails();

        _status.Dock = DockStyle.Bottom;
        _status.Height = 24;
        _status.Padding = new Padding(6, 4, 0, 0);

        Controls.Add(_grid);
        Controls.Add(toolbar);
        Controls.Add(_status);
    }

    private void AddColumn(string property, string header, int weight)
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = property,
            HeaderText = header,
            FillWeight = weight
        });
    }

    private static Button MakeButton(string text, EventHandler onClick)
    {
        var button = new Button { Text = text, AutoSize = true, Margin = new Padding(6, 3, 3, 3) };
        button.Click += onClick;
        return button;
    }

    private void ApplyInterval()
    {
        int[] seconds = { 1, 2, 5 };
        _timer.Interval = seconds[_interval.SelectedIndex] * 1000;
        _timer.Enabled = !_pause.Checked;
        _status.Text = _pause.Checked ? "Оновлення призупинено" : $"Оновлення кожні {seconds[_interval.SelectedIndex]} с";
    }

    // Збір даних виконується у фоновому потоці, щоб не блокувати інтерфейс
    private async Task RefreshProcessesAsync()
    {
        if (_loading) return;
        _loading = true;
        try
        {
            string filter = _filter.Text.Trim();
            List<ProcessInfo> list = await Task.Run(() =>
                Process.GetProcesses()
                    .Where(p => filter.Length == 0 || p.ProcessName.Contains(filter, StringComparison.OrdinalIgnoreCase))
                    .Select(p => { using (p) return ProcessInfo.From(p); })
                    .OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
                    .ToList());

            int? selectedId = SelectedProcessId();
            int firstRow = _grid.FirstDisplayedScrollingRowIndex;

            _rows.RaiseListChangedEvents = false;
            _rows.Clear();
            list.ForEach(_rows.Add);
            _rows.RaiseListChangedEvents = true;
            _rows.ResetBindings();

            RestoreSelection(selectedId, firstRow);
            _status.Text = $"Процесів: {list.Count} · оновлено {DateTime.Now:HH:mm:ss}" +
                           (_pause.Checked ? " · пауза" : "");
        }
        finally
        {
            _loading = false;
        }
    }

    private void RestoreSelection(int? selectedId, int firstRow)
    {
        if (_rows.Count == 0) return;
        if (firstRow >= 0 && firstRow < _rows.Count) _grid.FirstDisplayedScrollingRowIndex = firstRow;
        _grid.ClearSelection();
        if (selectedId == null) return;
        int index = _rows.ToList().FindIndex(r => r.Id == selectedId);
        if (index >= 0) _grid.Rows[index].Selected = true;
    }

    private int? SelectedProcessId() =>
        _grid.SelectedRows.Count > 0 && _grid.SelectedRows[0].DataBoundItem is ProcessInfo info ? info.Id : null;

    private Process? SelectedProcess()
    {
        int? id = SelectedProcessId();
        if (id == null)
        {
            MessageBox.Show("Оберіть процес у таблиці", Text);
            return null;
        }
        try
        {
            return Process.GetProcessById(id.Value);
        }
        catch (ArgumentException)
        {
            MessageBox.Show("Процес уже завершився", Text);
            return null;
        }
    }

    private void ShowDetails()
    {
        using Process? process = SelectedProcess();
        if (process == null) return;
        MessageBox.Show(ProcessInfo.Details(process), $"Деталі: {process.ProcessName}", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async void KillSelected()
    {
        using Process? process = SelectedProcess();
        if (process == null) return;

        var answer = MessageBox.Show($"Завершити процес {process.ProcessName} (PID {process.Id})?",
            Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes) return;

        try
        {
            process.Kill(entireProcessTree: true);
            process.WaitForExit(3000);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не вдалося завершити процес: {ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        await RefreshProcessesAsync();
    }

    private async void StartProcess()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Оберіть виконуваний файл",
            Filter = "Програми (*.exe)|*.exe|Усі файли (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            await Task.Delay(500);
            await RefreshProcessesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не вдалося запустити: {ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
