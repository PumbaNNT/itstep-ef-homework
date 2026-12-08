namespace FileCopier;

// Копіювання файлу у вказане місце.
// Шляхи можна ввести з клавіатури або обрати кнопками «From» / «To».
// Копіювання — кнопкою «Copy» або клавішею Enter. Виконується асинхронно (async/await).
public class MainForm : Form
{
    private readonly TextBox _from = new() { Width = 420 };
    private readonly TextBox _to = new() { Width = 420 };
    private readonly Button _copy = new() { Text = "Copy", Width = 100, Height = 32 };
    private readonly Button _cancel = new() { Text = "Скасувати", Width = 100, Height = 32, Enabled = false };
    private readonly ProgressBar _progress = new() { Width = 520, Height = 22 };
    private readonly Label _status = new() { AutoSize = true, Text = "Оберіть файл і директорію" };
    private CancellationTokenSource? _cts;

    public MainForm()
    {
        Text = "Копіювання файлу";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(560, 200);

        var fromButton = new Button { Text = "From", Width = 80 };
        var toButton = new Button { Text = "To", Width = 80 };
        fromButton.Click += (_, _) => ChooseFile();
        toButton.Click += (_, _) => ChooseDirectory();
        _copy.Click += async (_, _) => await CopyAsync();
        _cancel.Click += (_, _) => _cts?.Cancel();

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 5 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.Controls.Add(fromButton, 0, 0);
        layout.Controls.Add(_from, 1, 0);
        layout.Controls.Add(toButton, 0, 1);
        layout.Controls.Add(_to, 1, 1);
        layout.Controls.Add(_progress, 0, 2);
        layout.SetColumnSpan(_progress, 2);

        var buttons = new FlowLayoutPanel { AutoSize = true };
        buttons.Controls.Add(_copy);
        buttons.Controls.Add(_cancel);
        layout.Controls.Add(buttons, 0, 3);
        layout.SetColumnSpan(buttons, 2);
        layout.Controls.Add(_status, 0, 4);
        layout.SetColumnSpan(_status, 2);
        Controls.Add(layout);

        AcceptButton = _copy; // Enter запускає копіювання
    }

    private void ChooseFile()
    {
        using var dialog = new OpenFileDialog { Title = "Файл, який потрібно скопіювати" };
        if (dialog.ShowDialog(this) == DialogResult.OK) _from.Text = dialog.FileName;
    }

    private void ChooseDirectory()
    {
        using var dialog = new FolderBrowserDialog { Description = "Куди копіювати" };
        if (dialog.ShowDialog(this) == DialogResult.OK) _to.Text = dialog.SelectedPath;
    }

    private async Task CopyAsync()
    {
        string source = _from.Text.Trim().Trim('"');
        string target = _to.Text.Trim().Trim('"');
        if (source.Length == 0 || target.Length == 0)
        {
            MessageBox.Show("Вкажіть файл і директорію", Text);
            return;
        }

        _cts = new CancellationTokenSource();
        SetBusy(true);
        var progress = new Progress<int>(percent =>
        {
            _progress.Value = percent;
            _status.Text = $"Копіювання... {percent}%";
        });

        try
        {
            string result = await FileCopyService.CopyAsync(source, target, progress, _cts.Token);
            _status.Text = $"Готово: {result}";
        }
        catch (OperationCanceledException)
        {
            _progress.Value = 0;
            _status.Text = "Копіювання скасовано";
        }
        catch (Exception ex)
        {
            _status.Text = "Помилка";
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
            _cts.Dispose();
            _cts = null;
        }
    }

    private void SetBusy(bool busy)
    {
        _copy.Enabled = !busy;
        _cancel.Enabled = busy;
        _from.Enabled = !busy;
        _to.Enabled = !busy;
    }
}
