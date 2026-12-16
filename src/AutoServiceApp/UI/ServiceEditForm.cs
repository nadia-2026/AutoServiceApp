using System.ComponentModel;
using AutoServiceApp.Models;

namespace AutoServiceApp.UI;

public sealed class ServiceEditForm : Form
{
    private const decimal MaxMileage = 10_000_000m;
    private const decimal MaxCost = 100_000_000m;

    private static readonly Color TextColor = Color.FromArgb(27, 31, 39);
    private static readonly Color AccentColor = Color.FromArgb(54, 104, 224);
    private static readonly Color AccentHoverColor = Color.FromArgb(43, 89, 201);
    private static readonly Color AccentPressedColor = Color.FromArgb(35, 75, 174);
    private static readonly Color ErrorColor = Color.FromArgb(192, 48, 48);
    private static readonly Color SecondaryBackground = Color.FromArgb(238, 242, 248);
    private static readonly Color SecondaryHover = Color.FromArgb(226, 233, 243);
    private static readonly Color SecondaryPressed = Color.FromArgb(212, 222, 236);

    private static readonly Font HeadingFont = new("Segoe UI", 15f, FontStyle.Bold, GraphicsUnit.Point);
    private static readonly Font FieldFont = new("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
    private static readonly Font ButtonFont = new("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
    private static readonly Font ErrorFont = new("Segoe UI", 9.25f, FontStyle.Regular, GraphicsUnit.Point);

    private readonly bool _isEditMode;
    private readonly TextBox _workTitleInput = new();
    private readonly NumericUpDown _mileageInput = new();
    private readonly NumericUpDown _costInput = new();
    private readonly DateTimePicker _dateInput = new();
    private readonly Label _errorLabel = new();
    private readonly Button _saveButton;
    private readonly Button _cancelButton;

    public ServiceEditForm(ServiceEntry? entry = null)
    {
        _isEditMode = entry is not null && entry.Id > 0;
        Entry = new ServiceEntry
        {
            Id = entry?.Id ?? 0,
            WorkTitle = entry?.WorkTitle ?? string.Empty,
            Mileage = entry?.Mileage ?? 0,
            Cost = entry?.Cost ?? 0m,
            ServiceDate = entry?.ServiceDate ?? DateTime.Today
        };

        Text = _isEditMode ? "Редактирование записи" : "Новая запись";
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(520, 380);
        Font = FieldFont;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        _saveButton = CreateButton(_isEditMode ? "Сохранить" : "Добавить", primary: true);
        _saveButton.Click += OnSaveButtonClick;

        _cancelButton = CreateButton("Отмена", primary: false);
        _cancelButton.DialogResult = DialogResult.Cancel;

        AcceptButton = _saveButton;
        CancelButton = _cancelButton;

        BuildLayout();
        PopulateFields();
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ServiceEntry Entry { get; }

    private void BuildLayout()
    {
        _workTitleInput.Dock = DockStyle.Fill;
        _workTitleInput.MaxLength = 200;
        _workTitleInput.Margin = new Padding(0, 0, 0, 12);
        _workTitleInput.PlaceholderText = "Например, замена масла в двигателе";
        _workTitleInput.TextChanged += (_, _) => ClearError();

        _mileageInput.DecimalPlaces = 0;
        _mileageInput.Dock = DockStyle.Fill;
        _mileageInput.Margin = new Padding(0, 0, 0, 12);
        _mileageInput.Maximum = MaxMileage;
        _mileageInput.Minimum = 0;
        _mileageInput.ThousandsSeparator = true;
        _mileageInput.ValueChanged += (_, _) => ClearError();

        _costInput.DecimalPlaces = 2;
        _costInput.Dock = DockStyle.Fill;
        _costInput.Increment = 100m;
        _costInput.Margin = new Padding(0, 0, 0, 12);
        _costInput.Maximum = MaxCost;
        _costInput.Minimum = 0;
        _costInput.ThousandsSeparator = true;
        _costInput.ValueChanged += (_, _) => ClearError();

        _dateInput.CustomFormat = "dd.MM.yyyy";
        _dateInput.Dock = DockStyle.Fill;
        _dateInput.Format = DateTimePickerFormat.Custom;
        _dateInput.Margin = new Padding(0, 0, 0, 12);
        _dateInput.ValueChanged += (_, _) => ClearError();

        _errorLabel.AutoSize = false;
        _errorLabel.BackColor = Color.White;
        _errorLabel.Dock = DockStyle.Fill;
        _errorLabel.Font = ErrorFont;
        _errorLabel.ForeColor = ErrorColor;
        _errorLabel.Height = 28;
        _errorLabel.Margin = new Padding(0, 2, 0, 8);
        _errorLabel.TextAlign = ContentAlignment.MiddleLeft;

        var buttonsPanel = new FlowLayoutPanel
        {
            Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White,
            FlowDirection = FlowDirection.RightToLeft,
            Margin = new Padding(0, 8, 0, 0),
            WrapContents = false
        };
        buttonsPanel.Controls.Add(_cancelButton);
        buttonsPanel.Controls.Add(_saveButton);

        var layout = new TableLayoutPanel
        {
            BackColor = Color.White,
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(24, 20, 24, 20),
            RowCount = 7
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        for (int row = 0; row < 6; row++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var headingLabel = new Label
        {
            AutoSize = true,
            Font = HeadingFont,
            ForeColor = TextColor,
            Margin = new Padding(0, 0, 0, 18),
            Text = _isEditMode ? "Редактирование записи" : "Новая запись"
        };
        layout.Controls.Add(headingLabel, 0, 0);
        layout.SetColumnSpan(headingLabel, 2);

        AddField(layout, 1, "Вид работ", _workTitleInput);
        AddField(layout, 2, "Пробег, км", _mileageInput);
        AddField(layout, 3, "Стоимость, ₽", _costInput);
        AddField(layout, 4, "Дата обслуживания", _dateInput);

        layout.Controls.Add(_errorLabel, 0, 5);
        layout.SetColumnSpan(_errorLabel, 2);

        layout.Controls.Add(buttonsPanel, 0, 6);
        layout.SetColumnSpan(buttonsPanel, 2);

        Controls.Add(layout);
    }

    private void PopulateFields()
    {
        _workTitleInput.Text = Entry.WorkTitle;
        _mileageInput.Value = Math.Clamp((decimal)Entry.Mileage, _mileageInput.Minimum, _mileageInput.Maximum);
        _costInput.Value = Math.Clamp(Entry.Cost, _costInput.Minimum, _costInput.Maximum);

        var date = Entry.ServiceDate;
        if (date < _dateInput.MinDate)
        {
            date = _dateInput.MinDate;
        }
        else if (date > _dateInput.MaxDate)
        {
            date = _dateInput.MaxDate;
        }

        _dateInput.Value = date;
        _workTitleInput.Select();
    }

    private void OnSaveButtonClick(object? sender, EventArgs e)
    {
        ClearError();

        var workTitle = _workTitleInput.Text.Trim();
        if (workTitle.Length == 0)
        {
            ShowValidationError("Укажите вид работ.", _workTitleInput);
            return;
        }

        decimal mileage;
        decimal cost;
        try
        {
            mileage = _mileageInput.Value;
            cost = _costInput.Value;
        }
        catch (Exception)
        {
            ShowValidationError("Проверьте числовые значения пробега и стоимости.", _mileageInput);
            return;
        }

        if (mileage < 0m || mileage > MaxMileage)
        {
            ShowValidationError("Пробег должен быть от 0 до 10 000 000 км.", _mileageInput);
            return;
        }

        if (cost < 0m || cost > MaxCost)
        {
            ShowValidationError("Стоимость должна быть от 0 до 100 000 000 ₽.", _costInput);
            return;
        }

        Entry.WorkTitle = workTitle;
        Entry.Mileage = decimal.ToInt32(mileage);
        Entry.Cost = decimal.Round(cost, 2, MidpointRounding.AwayFromZero);
        Entry.ServiceDate = _dateInput.Value.Date;

        DialogResult = DialogResult.OK;
    }

    private void ShowValidationError(string message, Control focusControl)
    {
        _errorLabel.Text = message;
        focusControl.Focus();
    }

    private void ClearError()
    {
        if (_errorLabel.Text.Length > 0)
        {
            _errorLabel.Text = string.Empty;
        }
    }

    private static void AddField(TableLayoutPanel layout, int row, string labelText, Control input)
    {
        var label = new Label
        {
            AutoSize = true,
            Font = FieldFont,
            ForeColor = TextColor,
            Margin = new Padding(0, 4, 18, 12),
            Text = labelText,
            TextAlign = ContentAlignment.MiddleLeft
        };

        layout.Controls.Add(label, 0, row);
        layout.Controls.Add(input, 1, row);
    }

    private static Button CreateButton(string text, bool primary)
    {
        var button = new Button
        {
            AutoSize = false,
            BackColor = primary ? AccentColor : SecondaryBackground,
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.Flat,
            Font = ButtonFont,
            ForeColor = primary ? Color.White : TextColor,
            Margin = new Padding(8, 0, 0, 0),
            Size = new Size(132, 38),
            TabStop = true,
            Text = text,
            UseVisualStyleBackColor = false
        };

        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = primary ? AccentHoverColor : SecondaryHover;
        button.FlatAppearance.MouseDownBackColor = primary ? AccentPressedColor : SecondaryPressed;
        return button;
    }
}
