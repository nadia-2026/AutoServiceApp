using AutoServiceApp.Data;
using AutoServiceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceApp.UI;

public sealed class MainForm : Form
{
    private static readonly Color WindowBackground = Color.FromArgb(244, 246, 250);
    private static readonly Color TitleColor = Color.FromArgb(27, 31, 39);
    private static readonly Color MutedColor = Color.FromArgb(108, 118, 134);
    private static readonly Color AccentColor = Color.FromArgb(54, 104, 224);
    private static readonly Color AccentHoverColor = Color.FromArgb(43, 89, 201);
    private static readonly Color AccentPressedColor = Color.FromArgb(35, 75, 174);

    private static readonly Font BodyFont = new("Segoe UI", 9.75f, FontStyle.Regular, GraphicsUnit.Point);
    private static readonly Font HeaderFont = new("Segoe UI", 18f, FontStyle.Bold, GraphicsUnit.Point);
    private static readonly Font SubtitleFont = new("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
    private static readonly Font AddButtonFont = new("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
    private static readonly Font EmptyFont = new("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);

    private readonly FlowLayoutPanel _cardsPanel = new();
    private readonly HashSet<int> _completedIds = new();

    public MainForm()
    {
        Text = "Журнал обслуживания авто";
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = WindowBackground;
        ClientSize = new Size(980, 700);
        Font = BodyFont;
        MinimumSize = new Size(820, 540);
        StartPosition = FormStartPosition.CenterScreen;

        BuildLayout();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadEntries();
    }

    private void BuildLayout()
    {
        var header = BuildHeader();

        _cardsPanel.AutoScroll = true;
        _cardsPanel.BackColor = WindowBackground;
        _cardsPanel.Dock = DockStyle.Fill;
        _cardsPanel.FlowDirection = FlowDirection.TopDown;
        _cardsPanel.Margin = new Padding(0);
        _cardsPanel.Padding = new Padding(16, 8, 16, 16);
        _cardsPanel.WrapContents = false;
        _cardsPanel.ClientSizeChanged += (_, _) => ResizeCards();

        var root = new TableLayoutPanel
        {
            BackColor = WindowBackground,
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(0),
            RowCount = 2
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        root.Controls.Add(header, 0, 0);
        root.Controls.Add(_cardsPanel, 0, 1);

        Controls.Add(root);
    }

    private TableLayoutPanel BuildHeader()
    {
        var titleLabel = new Label
        {
            AutoSize = true,
            Font = HeaderFont,
            ForeColor = TitleColor,
            Margin = new Padding(0, 0, 16, 4),
            Text = "Журнал обслуживания авто"
        };

        var subtitleLabel = new Label
        {
            AutoSize = true,
            Font = SubtitleFont,
            ForeColor = MutedColor,
            Margin = new Padding(0),
            Text = "История замен расходников и ремонта автомобиля по пробегу"
        };

        var addButton = new Button
        {
            Anchor = AnchorStyles.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = AccentColor,
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.Flat,
            Font = AddButtonFont,
            ForeColor = Color.White,
            Margin = new Padding(12, 8, 0, 0),
            MinimumSize = new Size(0, 42),
            Padding = new Padding(16, 0, 16, 0),
            TabStop = true,
            Text = "+  Добавить запись",
            UseVisualStyleBackColor = false
        };
        addButton.FlatAppearance.BorderSize = 0;
        addButton.FlatAppearance.MouseOverBackColor = AccentHoverColor;
        addButton.FlatAppearance.MouseDownBackColor = AccentPressedColor;
        addButton.AccessibleName = "Добавить запись";
        addButton.Click += OnAddButtonClick;

        var header = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = WindowBackground,
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(24, 20, 24, 12),
            RowCount = 2
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        header.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        header.Controls.Add(titleLabel, 0, 0);
        header.Controls.Add(subtitleLabel, 0, 1);
        header.Controls.Add(addButton, 1, 0);
        header.SetRowSpan(addButton, 2);

        return header;
    }

    private void LoadEntries()
    {
        List<ServiceEntry> entries;
        try
        {
            using var context = new AppDbContext();
            entries = context.ServiceEntries
                .AsNoTracking()
                .OrderByDescending(entry => entry.Mileage)
                .ThenByDescending(entry => entry.ServiceDate)
                .ThenByDescending(entry => entry.Id)
                .ToList();
        }
        catch (Exception ex)
        {
            ShowError("Не удалось загрузить записи из базы данных.", ex);
            return;
        }

        var existingIds = entries.Select(entry => entry.Id).ToHashSet();
        _completedIds.IntersectWith(existingIds);

        RenderCards(entries);
    }

    private void RenderCards(IReadOnlyList<ServiceEntry> entries)
    {
        _cardsPanel.SuspendLayout();

        var oldControls = _cardsPanel.Controls.Cast<Control>().ToList();
        _cardsPanel.Controls.Clear();
        foreach (var control in oldControls)
        {
            control.Dispose();
        }

        if (entries.Count == 0)
        {
            var emptyLabel = new Label
            {
                AutoSize = false,
                BackColor = WindowBackground,
                Font = EmptyFont,
                ForeColor = MutedColor,
                Height = 120,
                Margin = new Padding(8),
                Text = "Пока нет записей.\r\nНажмите «Добавить запись», чтобы начать журнал обслуживания.",
                TextAlign = ContentAlignment.MiddleCenter
            };
            _cardsPanel.Controls.Add(emptyLabel);
        }
        else
        {
            foreach (var entry in entries)
            {
                var card = new ServiceCard();
                card.Bind(entry, _completedIds.Contains(entry.Id));
                card.EditRequested += OnCardEditRequested;
                card.DeleteRequested += OnCardDeleteRequested;
                card.StatusChanged += OnCardStatusChanged;
                _cardsPanel.Controls.Add(card);
            }
        }

        _cardsPanel.ResumeLayout(true);
        ResizeCards();
    }

    private void ResizeCards()
    {
        int availableWidth = _cardsPanel.ClientSize.Width - _cardsPanel.Padding.Horizontal;
        if (availableWidth <= 0)
        {
            return;
        }

        foreach (Control control in _cardsPanel.Controls)
        {
            int minimumWidth = control is ServiceCard card ? card.MinimumSize.Width : 200;
            int targetWidth = Math.Max(minimumWidth, availableWidth - control.Margin.Horizontal);
            if (control.Width != targetWidth)
            {
                control.Width = targetWidth;
            }
        }
    }

    private void OnAddButtonClick(object? sender, EventArgs e)
    {
        using var dialog = new ServiceEditForm();
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();
            context.ServiceEntries.Add(dialog.Entry);
            context.SaveChanges();
        }
        catch (Exception ex)
        {
            ShowError("Не удалось сохранить новую запись.", ex);
            return;
        }

        LoadEntries();
    }

    private void OnCardEditRequested(object? sender, ServiceEntryEventArgs e)
    {
        ServiceEntry entry;
        try
        {
            using var context = new AppDbContext();
            var stored = context.ServiceEntries
                .AsNoTracking()
                .SingleOrDefault(item => item.Id == e.EntryId);
            if (stored is null)
            {
                ShowMissingEntry();
                LoadEntries();
                return;
            }

            entry = stored;
        }
        catch (Exception ex)
        {
            ShowError("Не удалось загрузить запись для редактирования.", ex);
            return;
        }

        using var dialog = new ServiceEditForm(entry);
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();
            var stored = context.ServiceEntries.SingleOrDefault(item => item.Id == entry.Id);
            if (stored is null)
            {
                ShowMissingEntry();
                LoadEntries();
                return;
            }

            stored.WorkTitle = dialog.Entry.WorkTitle;
            stored.Mileage = dialog.Entry.Mileage;
            stored.Cost = dialog.Entry.Cost;
            stored.ServiceDate = dialog.Entry.ServiceDate;
            context.SaveChanges();
        }
        catch (Exception ex)
        {
            ShowError("Не удалось сохранить изменения записи.", ex);
            return;
        }

        LoadEntries();
    }

    private void OnCardDeleteRequested(object? sender, ServiceEntryEventArgs e)
    {
        var confirmation = MessageBox.Show(
            this,
            $"Удалить запись «{e.Entry.WorkTitle}»?\r\nЭто действие нельзя отменить.",
            "Удаление записи",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();
            var stored = context.ServiceEntries.SingleOrDefault(item => item.Id == e.EntryId);
            if (stored is not null)
            {
                context.ServiceEntries.Remove(stored);
                context.SaveChanges();
            }
        }
        catch (Exception ex)
        {
            ShowError("Не удалось удалить запись.", ex);
            return;
        }

        _completedIds.Remove(e.EntryId);
        LoadEntries();
    }

    private void OnCardStatusChanged(object? sender, ServiceStatusChangedEventArgs e)
    {
        if (e.IsCompleted)
        {
            _completedIds.Add(e.EntryId);
        }
        else
        {
            _completedIds.Remove(e.EntryId);
        }
    }

    private void ShowMissingEntry()
    {
        MessageBox.Show(
            this,
            "Запись не найдена. Возможно, она уже была удалена.",
            "Запись не найдена",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    private void ShowError(string message, Exception exception)
    {
        MessageBox.Show(
            this,
            $"{message}\r\n\r\n{exception.Message}",
            "Ошибка",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
