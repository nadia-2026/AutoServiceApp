using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;
using AutoServiceApp.Models;

namespace AutoServiceApp.UI;

public sealed class ServiceCard : UserControl
{
    private const float CornerRadius = 14f;

    private static readonly Color SurfaceColor = Color.White;
    private static readonly Color BorderColor = Color.FromArgb(219, 225, 234);
    private static readonly Color TitleColor = Color.FromArgb(27, 31, 39);
    private static readonly Color DetailsColor = Color.FromArgb(72, 82, 98);
    private static readonly Color MutedColor = Color.FromArgb(108, 118, 134);
    private static readonly Color PendingAccent = Color.FromArgb(54, 104, 224);
    private static readonly Color PendingBackground = Color.FromArgb(234, 240, 254);
    private static readonly Color DoneAccent = Color.FromArgb(30, 132, 88);
    private static readonly Color DoneBackground = Color.FromArgb(227, 246, 236);
    private static readonly Color ButtonBackground = Color.FromArgb(238, 242, 248);
    private static readonly Color ButtonHover = Color.FromArgb(226, 233, 243);
    private static readonly Color ButtonPressed = Color.FromArgb(212, 222, 236);
    private static readonly Color DeleteBackground = Color.FromArgb(253, 238, 238);
    private static readonly Color DeleteHover = Color.FromArgb(250, 224, 224);
    private static readonly Color DeletePressed = Color.FromArgb(244, 207, 207);
    private static readonly Color DeleteForeground = Color.FromArgb(178, 48, 48);

    private static readonly Font TitleFont = new("Segoe UI", 13f, FontStyle.Bold, GraphicsUnit.Point);
    private static readonly Font DateFont = new("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
    private static readonly Font DetailsFont = new("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
    private static readonly Font BadgeFont = new("Segoe UI", 9f, FontStyle.Bold, GraphicsUnit.Point);
    private static readonly Font ActionFont = new("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);

    private readonly TableLayoutPanel _layout;
    private readonly Label _titleLabel;
    private readonly Label _dateLabel;
    private readonly Label _mileageLabel;
    private readonly Label _costLabel;
    private readonly Label _statusLabel;
    private readonly Button _statusButton;
    private readonly Button _editButton;
    private readonly Button _deleteButton;

    private ServiceEntry? _entry;
    private bool _isCompleted;

    public ServiceCard()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = SurfaceColor;
        Font = ActionFont;
        Margin = new Padding(8);
        MinimumSize = new Size(380, 138);
        Size = new Size(480, 138);

        _titleLabel = new Label
        {
            AutoEllipsis = true,
            AutoSize = false,
            BackColor = SurfaceColor,
            Dock = DockStyle.Fill,
            Font = TitleFont,
            ForeColor = TitleColor,
            Height = 30,
            Margin = new Padding(0, 0, 10, 0),
            TextAlign = ContentAlignment.MiddleLeft
        };

        _dateLabel = new Label
        {
            AutoSize = true,
            BackColor = SurfaceColor,
            Font = DateFont,
            ForeColor = MutedColor,
            Margin = new Padding(0, 5, 0, 0),
            TextAlign = ContentAlignment.MiddleRight
        };

        _mileageLabel = new Label
        {
            AutoSize = true,
            BackColor = SurfaceColor,
            Font = DetailsFont,
            ForeColor = DetailsColor,
            Margin = new Padding(0, 0, 20, 0)
        };

        _costLabel = new Label
        {
            AutoSize = true,
            BackColor = SurfaceColor,
            Font = DetailsFont,
            ForeColor = DetailsColor,
            Margin = new Padding(0)
        };

        var detailsPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = SurfaceColor,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0, 5, 0, 0),
            WrapContents = false
        };
        detailsPanel.Controls.Add(_mileageLabel);
        detailsPanel.Controls.Add(_costLabel);

        _statusLabel = new Label
        {
            AutoSize = true,
            BackColor = PendingBackground,
            Font = BadgeFont,
            ForeColor = PendingAccent,
            Margin = new Padding(0, 5, 10, 0),
            Padding = new Padding(8, 3, 8, 3),
            Text = "Ожидает",
            TextAlign = ContentAlignment.MiddleCenter
        };

        _statusButton = CreateButton("Отметить выполненным");
        _statusButton.ForeColor = PendingAccent;
        _statusButton.AccessibleName = "Изменить статус записи";
        _statusButton.Click += OnStatusButtonClick;

        _editButton = CreateButton("Изменить");
        _editButton.AccessibleName = "Редактировать запись";
        _editButton.Click += OnEditButtonClick;

        _deleteButton = CreateButton("Удалить");
        _deleteButton.BackColor = DeleteBackground;
        _deleteButton.FlatAppearance.MouseOverBackColor = DeleteHover;
        _deleteButton.FlatAppearance.MouseDownBackColor = DeletePressed;
        _deleteButton.ForeColor = DeleteForeground;
        _deleteButton.AccessibleName = "Удалить запись";
        _deleteButton.Click += OnDeleteButtonClick;

        var statusPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = SurfaceColor,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0),
            WrapContents = false
        };
        statusPanel.Controls.Add(_statusLabel);
        statusPanel.Controls.Add(_statusButton);

        var actionsPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = SurfaceColor,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Margin = new Padding(10, 0, 0, 0),
            WrapContents = false
        };
        actionsPanel.Controls.Add(_deleteButton);
        actionsPanel.Controls.Add(_editButton);

        _layout = new TableLayoutPanel
        {
            BackColor = SurfaceColor,
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(20, 14, 14, 12),
            RowCount = 3
        };
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        _layout.Controls.Add(_titleLabel, 0, 0);
        _layout.Controls.Add(_dateLabel, 1, 0);
        _layout.Controls.Add(detailsPanel, 0, 1);
        _layout.SetColumnSpan(detailsPanel, 2);
        _layout.Controls.Add(statusPanel, 0, 2);
        _layout.Controls.Add(actionsPanel, 1, 2);

        Controls.Add(_layout);
        SetActionsEnabled(false);
        UpdateRegion();
    }

    public event EventHandler<ServiceEntryEventArgs>? EditRequested;

    public event EventHandler<ServiceEntryEventArgs>? DeleteRequested;

    public event EventHandler<ServiceStatusChangedEventArgs>? StatusChanged;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int? EntryId => _entry?.Id;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsCompleted => _isCompleted;

    public void Bind(ServiceEntry entry, bool isCompleted = false)
    {
        ArgumentNullException.ThrowIfNull(entry);

        _entry = entry;
        _isCompleted = isCompleted;

        _titleLabel.Text = string.IsNullOrWhiteSpace(entry.WorkTitle)
            ? "Без названия"
            : entry.WorkTitle;
        _dateLabel.Text = entry.ServiceDate.ToString("dd.MM.yyyy", CultureInfo.CurrentCulture);
        _mileageLabel.Text = $"Пробег: {entry.Mileage.ToString("N0", CultureInfo.CurrentCulture)} км";
        _costLabel.Text = $"Стоимость: {entry.Cost.ToString("N2", CultureInfo.CurrentCulture)} ₽";

        AccessibleName = $"Запись обслуживания: {_titleLabel.Text}, пробег {_mileageLabel.Text}, {_costLabel.Text}";

        UpdateStatusView();
        SetActionsEnabled(true);
    }

    public void SetStatus(bool isCompleted)
    {
        if (_isCompleted == isCompleted)
        {
            return;
        }

        _isCompleted = isCompleted;
        UpdateStatusView();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var bounds = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
        using var outlinePath = CreateRoundedPath(bounds, CornerRadius);
        using var outlinePen = new Pen(BorderColor, 1f);
        e.Graphics.DrawPath(outlinePen, outlinePath);

        var accentBounds = new RectangleF(8f, 16f, 4f, Math.Max(0f, Height - 32f));
        using var accentPath = CreateRoundedPath(accentBounds, 2f);
        using var accentBrush = new SolidBrush(_isCompleted ? DoneAccent : PendingAccent);
        e.Graphics.FillPath(accentBrush, accentPath);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateRegion();
    }

    private void OnEditButtonClick(object? sender, EventArgs e)
    {
        if (_entry is not null)
        {
            EditRequested?.Invoke(this, new ServiceEntryEventArgs(_entry));
        }
    }

    private void OnDeleteButtonClick(object? sender, EventArgs e)
    {
        if (_entry is not null)
        {
            DeleteRequested?.Invoke(this, new ServiceEntryEventArgs(_entry));
        }
    }

    private void OnStatusButtonClick(object? sender, EventArgs e)
    {
        if (_entry is null)
        {
            return;
        }

        _isCompleted = !_isCompleted;
        UpdateStatusView();
        StatusChanged?.Invoke(this, new ServiceStatusChangedEventArgs(_entry, _isCompleted));
    }

    private void UpdateStatusView()
    {
        _statusLabel.Text = _isCompleted ? "Выполнено" : "Ожидает";
        _statusLabel.BackColor = _isCompleted ? DoneBackground : PendingBackground;
        _statusLabel.ForeColor = _isCompleted ? DoneAccent : PendingAccent;
        _statusButton.Text = _isCompleted ? "Снять отметку" : "Отметить выполненным";
        _statusButton.ForeColor = _isCompleted ? DoneAccent : PendingAccent;
        Invalidate();
    }

    private void SetActionsEnabled(bool enabled)
    {
        _statusButton.Enabled = enabled;
        _editButton.Enabled = enabled;
        _deleteButton.Enabled = enabled;
    }

    private void UpdateRegion()
    {
        if (Width <= 0 || Height <= 0)
        {
            return;
        }

        using var path = CreateRoundedPath(new RectangleF(0, 0, Width, Height), CornerRadius);
        var oldRegion = Region;
        Region = new Region(path);
        oldRegion?.Dispose();
    }

    private static Button CreateButton(string text)
    {
        var button = new Button
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = ButtonBackground,
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.Flat,
            Font = ActionFont,
            ForeColor = TitleColor,
            Margin = new Padding(6, 0, 0, 0),
            MinimumSize = new Size(0, 30),
            Padding = new Padding(8, 0, 8, 0),
            TabStop = false,
            Text = text,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = ButtonHover;
        button.FlatAppearance.MouseDownBackColor = ButtonPressed;
        return button;
    }

    private static GraphicsPath CreateRoundedPath(RectangleF bounds, float radius)
    {
        var path = new GraphicsPath();
        float diameter = radius * 2f;

        if (diameter <= 0.1f || diameter > bounds.Width || diameter > bounds.Height)
        {
            path.AddRectangle(bounds);
            return path;
        }

        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
