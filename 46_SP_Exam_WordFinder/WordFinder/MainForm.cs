namespace WordFinder;

// Практичний екзамен (Системне програмування):
// 1. Пошук слова у файлах директорії (включно з піддиректоріями), віконний інтерфейс, async.
//    Звіт: назва файлу, шлях, кількість входжень.
// 2. Загальний прогрес аналізу всіх файлів.
// 3*. Збереження результату у файл після завершення.
public class MainForm : Form
{
    private readonly TextBox _word = new() { Width = 200 };
    private readonly TextBox _directory = new() { Width = 420 };
    private readonly Button _browse = new() { Text = "Огляд...", AutoSize = true };
    private readonly Button _search = new() { Text = "Пошук", Width = 100 };
    private readonly Button _cancel = new() { Text = "Скасувати", Width = 100, Enabled = false };
    private readonly Button _save = new() { Text = "Зберегти звіт", Width = 120, Enabled = false };
    private readonly ProgressBar _progress = new() { Dock = DockStyle.Fill };
    private readonly Label _status = new() { Dock = DockStyle.Fill, Text = "Вкажіть слово та директорію" };
    private readonly ListView _results = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true };

    private List<SearchResult> _lastResults = new();
    private string _lastWord = "", _lastDirectory = "";
    private CancellationTokenSource? _cts;

    public MainForm()
    {
        Text = "Пошук слова у файлах";
        Width = 900;
        Height = 600;
        StartPosition = FormStartPosition.CenterScreen;

        _results.Columns.Add("Назва файлу", 200);
        _results.Columns.Add("Шлях до файлу", 520);
        _results.Columns.Add("Кількість входжень", 130);

        _browse.Click += (_, _) =>
        {
            using var dialog = new FolderBrowserDialog();
            if (dialog.ShowDialog(this) == DialogResult.OK) _directory.Text = dialog.SelectedPath;
        };
        _search.Click += async (_, _) => await SearchAsync();
        _cancel.Click += (_, _) => _cts?.Cancel();
        _save.Click += (_, _) => SaveReport();
        AcceptButton = _search;

        var top = new TableLayoutPanel { Dock = DockStyle.Top, Height = 110, ColumnCount = 3, Padding = new Padding(8) };
        top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        top.Controls.Add(new Label { Text = "Слово:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        top.Controls.Add(_word, 1, 0);
        top.Controls.Add(new Label { Text = "Директорія:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        _directory.Dock = DockStyle.Fill;
        top.Controls.Add(_directory, 1, 1);
        top.Controls.Add(_browse, 2, 1);
        var buttons = new FlowLayoutPanel { AutoSize = true };
        buttons.Controls.AddRange(new Control[] { _search, _cancel, _save });
        top.Controls.Add(buttons, 1, 2);

        var bottom = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 56, ColumnCount = 1, RowCount = 2, Padding = new Padding(8, 0, 8, 6) };
        bottom.Controls.Add(_progress, 0, 0);
        bottom.Controls.Add(_status, 0, 1);

        Controls.Add(_results);
        Controls.Add(top);
        Controls.Add(bottom);
    }

    private async Task SearchAsync()
    {
        string word = _word.Text.Trim();
        string directory = _directory.Text.Trim().Trim('"');
        if (word.Length == 0 || !Directory.Exists(directory))
        {
            MessageBox.Show("Вкажіть слово та існуючу директорію", Text);
            return;
        }

        _cts = new CancellationTokenSource();
        SetBusy(true);
        _results.Items.Clear();
        _progress.Value = 0;
        _status.Text = "Збір списку файлів...";

        var progress = new Progress<SearchProgress>(p =>
        {
            _progress.Maximum = Math.Max(1, p.Total);
            _progress.Value = Math.Min(p.Processed, _progress.Maximum);
            int percent = p.Total == 0 ? 100 : p.Processed * 100 / p.Total;
            _status.Text = $"Оброблено {p.Processed} з {p.Total} ({percent}%): {Path.GetFileName(p.CurrentFile)}";
        });

        try
        {
            _lastResults = await WordSearchService.SearchAsync(directory, word, progress, _cts.Token);
            _lastWord = word;
            _lastDirectory = directory;

            foreach (var r in _lastResults)
            {
                _results.Items.Add(new ListViewItem(new[] { r.FileName, r.FilePath, r.Count.ToString() }));
            }
            int total = _lastResults.Sum(r => r.Count);
            _status.Text = $"Готово. Файлів зі словом: {_lastResults.Count}, усього входжень: {total}";
            _save.Enabled = true;
        }
        catch (OperationCanceledException)
        {
            _status.Text = "Пошук скасовано";
        }
        finally
        {
            SetBusy(false);
            _cts.Dispose();
            _cts = null;
        }
    }

    private void SaveReport()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Текстовий файл (*.txt)|*.txt",
            FileName = $"report_{_lastWord}_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        File.WriteAllText(dialog.FileName, WordSearchService.BuildReport(_lastWord, _lastDirectory, _lastResults));
        _status.Text = $"Звіт збережено: {dialog.FileName}";
    }

    private void SetBusy(bool busy)
    {
        _search.Enabled = !busy;
        _cancel.Enabled = busy;
        _browse.Enabled = !busy;
        _save.Enabled = !busy && _lastResults.Count > 0;
    }
}
