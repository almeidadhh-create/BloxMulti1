using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace MultiBlox;

public sealed class MainForm : Form
{
    private const string RobloxProcessName = "RobloxPlayerBeta";

    private readonly DataGridView _processGrid = new();
    private readonly Label _statusLabel = new();
    private readonly Label _countLabel = new();
    private readonly System.Windows.Forms.Timer _refreshTimer = new();

    private readonly Color _background = Color.FromArgb(17, 20, 29);
    private readonly Color _panel = Color.FromArgb(27, 32, 45);
    private readonly Color _accent = Color.FromArgb(105, 92, 255);
    private readonly Color _text = Color.FromArgb(238, 240, 248);
    private readonly Color _muted = Color.FromArgb(158, 166, 186);

    public MainForm()
    {
        Text = "MultiBlox";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(780, 500);
        Size = new Size(940, 620);
        BackColor = _background;
        ForeColor = _text;
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.Sizable;

        BuildInterface();

        _refreshTimer.Interval = 2000;
        _refreshTimer.Tick += (_, _) => RefreshProcesses();
        _refreshTimer.Start();

        Shown += (_, _) => RefreshProcesses();
        FormClosed += (_, _) => _refreshTimer.Dispose();
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = _background,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(24)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        Controls.Add(root);

        var header = new Panel { Dock = DockStyle.Fill, BackColor = _background };
        var title = new Label
        {
            Text = "MULTIBLOX",
            Font = new Font("Segoe UI", 23F, FontStyle.Bold),
            ForeColor = _text,
            AutoSize = true,
            Location = new Point(0, 2)
        };
        var subtitle = new Label
        {
            Text = "Gerenciador de processos Roblox",
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = _muted,
            AutoSize = true,
            Location = new Point(3, 43)
        };
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        root.Controls.Add(header, 0, 0);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = _background,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 8)
        };

        var openButton = CreateButton("Abrir Roblox", _accent, 150);
        openButton.Click += (_, _) => OpenRobloxWebsite();

        var refreshButton = CreateButton("Atualizar lista", Color.FromArgb(54, 62, 82), 150);
        refreshButton.Click += (_, _) => RefreshProcesses();

        var closeButton = CreateButton("Solicitar fechamento", Color.FromArgb(145, 63, 77), 190);
        closeButton.Click += (_, _) => RequestCloseSelectedProcess();

        actions.Controls.Add(openButton);
        actions.Controls.Add(refreshButton);
        actions.Controls.Add(closeButton);
        root.Controls.Add(actions, 0, 1);

        var contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = _panel,
            Padding = new Padding(14)
        };

        var contentHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 38,
            BackColor = _panel
        };
        var listTitle = new Label
        {
            Text = "INSTÂNCIAS DETECTADAS",
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = _muted,
            Location = new Point(2, 8)
        };
        _countLabel.Text = "0 instâncias";
        _countLabel.AutoSize = true;
        _countLabel.ForeColor = _muted;
        _countLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _countLabel.Location = new Point(Width - 230, 8);
        contentHeader.Controls.Add(listTitle);
        contentHeader.Controls.Add(_countLabel);

        ConfigureGrid();
        contentPanel.Controls.Add(_processGrid);
        contentPanel.Controls.Add(contentHeader);
        root.Controls.Add(contentPanel, 0, 2);

        _statusLabel.Text = "Pronto. A lista é atualizada automaticamente.";
        _statusLabel.Dock = DockStyle.Fill;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        _statusLabel.ForeColor = _muted;
        _statusLabel.Font = new Font("Segoe UI", 9F);
        root.Controls.Add(_statusLabel, 0, 3);

        contentPanel.Resize += (_, _) =>
        {
            _countLabel.Left = Math.Max(150, contentHeader.ClientSize.Width - _countLabel.Width - 4);
        };
    }

    private void ConfigureGrid()
    {
        _processGrid.Dock = DockStyle.Fill;
        _processGrid.BackgroundColor = _panel;
        _processGrid.BorderStyle = BorderStyle.None;
        _processGrid.GridColor = Color.FromArgb(48, 55, 72);
        _processGrid.ForeColor = Color.FromArgb(30, 34, 45);
        _processGrid.RowHeadersVisible = false;
        _processGrid.AllowUserToAddRows = false;
        _processGrid.AllowUserToDeleteRows = false;
        _processGrid.AllowUserToResizeRows = false;
        _processGrid.ReadOnly = true;
        _processGrid.MultiSelect = false;
        _processGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _processGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _processGrid.EnableHeadersVisualStyles = false;
        _processGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 43, 59);
        _processGrid.ColumnHeadersDefaultCellStyle.ForeColor = _text;
        _processGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _processGrid.DefaultCellStyle.BackColor = _panel;
        _processGrid.DefaultCellStyle.ForeColor = _text;
        _processGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 68, 112);
        _processGrid.DefaultCellStyle.SelectionForeColor = Color.White;
        _processGrid.DefaultCellStyle.Padding = new Padding(7, 4, 7, 4);
        _processGrid.RowTemplate.Height = 38;

        _processGrid.Columns.Add("Process", "Processo");
        _processGrid.Columns.Add("Pid", "PID");
        _processGrid.Columns.Add("Started", "Iniciado em");
        _processGrid.Columns.Add("Memory", "Memória");
        _processGrid.Columns["Process"]!.FillWeight = 150;
        _processGrid.Columns["Pid"]!.FillWeight = 65;
        _processGrid.Columns["Started"]!.FillWeight = 125;
        _processGrid.Columns["Memory"]!.FillWeight = 90;
    }

    private Button CreateButton(string text, Color color, int width)
    {
        var button = new Button
        {
            Text = text,
            Width = width,
            Height = 42,
            Margin = new Padding(0, 0, 10, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = color,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    private void OpenRobloxWebsite()
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://www.roblox.com/home",
                UseShellExecute = true
            });

            SetStatus("Roblox aberto no navegador. Escolha uma experiência e pressione Jogar.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Não foi possível abrir o site do Roblox.\n\n{ex.Message}",
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void RefreshProcesses()
    {
        var selectedPid = GetSelectedPid();
        _processGrid.Rows.Clear();

        var processes = Process.GetProcessesByName(RobloxProcessName);
        foreach (var process in processes)
        {
            try
            {
                var started = "Indisponível";
                try
                {
                    started = process.StartTime.ToString("dd/MM/yyyy HH:mm:ss");
                }
                catch
                {
                    // O Windows pode negar acesso ao horário de início em alguns casos.
                }

                var memoryMb = process.WorkingSet64 / 1024d / 1024d;
                var rowIndex = _processGrid.Rows.Add(
                    "Roblox Player",
                    process.Id,
                    started,
                    $"{memoryMb:N0} MB");

                _processGrid.Rows[rowIndex].Tag = process.Id;
            }
            catch
            {
                // O processo pode encerrar enquanto a lista está sendo atualizada.
            }
            finally
            {
                process.Dispose();
            }
        }

        _countLabel.Text = $"{_processGrid.Rows.Count} instância(s)";
        if (selectedPid.HasValue)
        {
            foreach (DataGridViewRow row in _processGrid.Rows)
            {
                if (row.Tag is int pid && pid == selectedPid.Value)
                {
                    row.Selected = true;
                    break;
                }
            }
        }

        if (_processGrid.Rows.Count == 0)
            SetStatus("Nenhum processo RobloxPlayerBeta foi encontrado.");
        else
            SetStatus($"Encontrado(s): {_processGrid.Rows.Count} processo(s) Roblox.");
    }

    private int? GetSelectedPid()
    {
        if (_processGrid.SelectedRows.Count == 0)
            return null;

        return _processGrid.SelectedRows[0].Tag as int?;
    }

    private void RequestCloseSelectedProcess()
    {
        var pid = GetSelectedPid();
        if (!pid.HasValue)
        {
            MessageBox.Show(
                "Selecione uma instância na lista primeiro.",
                "Nenhuma instância selecionada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        var answer = MessageBox.Show(
            $"Deseja solicitar o fechamento do processo Roblox selecionado (PID {pid.Value})?\n\nO MultiBlox não força o encerramento.",
            "Confirmar fechamento",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (answer != DialogResult.Yes)
            return;

        try
        {
            using var process = Process.GetProcessById(pid.Value);
            if (!string.Equals(process.ProcessName, RobloxProcessName, StringComparison.OrdinalIgnoreCase))
            {
                SetStatus("O processo selecionado não é mais uma instância Roblox.");
                RefreshProcesses();
                return;
            }

            if (process.CloseMainWindow())
                SetStatus($"Solicitação de fechamento enviada para o PID {pid.Value}.");
            else
                SetStatus("O Windows não aceitou o fechamento normal. Feche a janela do Roblox manualmente.");

            _refreshTimer.Stop();
            _refreshTimer.Start();
        }
        catch (ArgumentException)
        {
            SetStatus("Essa instância já foi encerrada.");
            RefreshProcesses();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Não foi possível solicitar o fechamento.\n\n{ex.Message}",
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void SetStatus(string message) => _statusLabel.Text = message;
}
