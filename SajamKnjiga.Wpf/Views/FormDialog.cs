using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using SajamKnjiga.Wpf.Infrastructure;
using SajamKnjiga.Core.Models;
namespace SajamKnjiga.Wpf.Views;

public sealed record SelectItem(int Id,string Name)
{
    public override string ToString()=>Name;
}
public sealed class FieldSpec
{
    public string Key {get;}
    public string Label {get;}
    public string Kind {get;}
    public string Value {get;}
    public bool Required {get;}
    public IReadOnlyList<SelectItem>? Choices {get;}
    public FieldSpec(string key,string label,string kind="text",string? value="",bool required=true,IReadOnlyList<SelectItem>? choices=null)
    {Key=key;Label=label;Kind=kind;Value=value??"";Required=required;Choices=choices;}
}
// Ista forma koristi se u modalnom dodavanju i u tabu Informacije.
public sealed class FormPanel : DockPanel
{
    private readonly Dictionary<string, Control> _controls = new();
    private readonly FieldSpec[] _fields;
    private readonly Grid _fieldGrid;
    private readonly Button _confirm;
    private readonly TextBlock _error;
    private readonly Func<FormPanel, string?>? _extraValidation;
    public event Action? Confirmed;
    public event Action? Cancelled;

    public FormPanel(IEnumerable<FieldSpec> fields, Func<FormPanel, string?>? extraValidation = null)
    {
        _fields = fields.ToArray();
        _extraValidation = extraValidation;
        Margin = new Thickness(12);
        var footer = new StackPanel();
        SetDock(footer, Dock.Bottom);
        Children.Add(footer);
        _error = new TextBlock { Foreground = Brushes.Firebrick, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(3) };
        footer.Children.Add(_error);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        footer.Children.Add(buttons);
        _confirm = new Button { Content = L.T("Potvrdi"), MinWidth = 110, Style = (Style)Application.Current.FindResource("PrimaryButton") };
        _confirm.Click += (_, _) => Confirmed?.Invoke();
        var cancel = new Button { Content = L.T("Odustani"), MinWidth = 110 };
        cancel.Click += (_, _) => Cancelled?.Invoke();
        buttons.Children.Add(cancel);
        buttons.Children.Add(_confirm);
        // Forma iz PDF-a: naziv polja levo, kontrola desno. Skrol za manji ekran.
        var panel = _fieldGrid = new Grid();
        panel.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(166) });
        panel.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Children.Add(new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });

        foreach (FieldSpec field in _fields)
        {
            int row = panel.RowDefinitions.Count;
            panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var label = new TextBlock
            {
                Text = L.T(field.Label) + (field.Required ? " *" : ""),
                Margin = new Thickness(3), VerticalAlignment = VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetRow(label, row);
            panel.Children.Add(label);
            Control control;
            if (field.Kind == "date")
            {
                var picker = new DatePicker { SelectedDate = DateTime.TryParse(field.Value, out var dt) ? dt : null,
                    DisplayDateEnd = DateTime.Today, Margin = new Thickness(3, 0, 3, 4) };
                picker.SelectedDateChanged += (_, _) => Validate();
                picker.LostKeyboardFocus += (_, _) => Validate();
                control = picker;
            }
            else if (field.Kind == "choice")
            {
                var combo = new ComboBox { ItemsSource = field.Choices ?? Array.Empty<SelectItem>(), DisplayMemberPath = "Name", SelectedValuePath = "Id" };
                if (int.TryParse(field.Value, out var id)) combo.SelectedValue = id;
                combo.SelectionChanged += (_, _) => Validate();
                control = combo;
            }
            else if (field.Kind == "multi")
            {
                var list = new ListBox { ItemsSource = field.Choices ?? Array.Empty<SelectItem>(), DisplayMemberPath = "Name",
                    SelectionMode = SelectionMode.Multiple, MinHeight = 90, MaxHeight = 160 };
                list.SelectionChanged += (_, _) => Validate();
                control = list;
            }
            else
            {
                var text = new TextBox { Text = field.Value, IsReadOnly = field.Kind == "readonly" };
                text.TextChanged += (_, _) => Validate();
                if (field.Kind == "isbn") text.ToolTip = L.T("ISBN-10 ili ISBN-13 sa kontrolnom cifrom.");
                control = text;
            }
            _controls[field.Key] = control;
            Grid.SetRow(control, row);
            Grid.SetColumn(control, 1);
            panel.Children.Add(control);
        }
        Validate();
    }

    // Dodatna prikazna kontrola (npr. autori knjige) ne ulazi u validaciju polja.
    public void AddDisplayRow(string label, UIElement control)
    {
        int row = _fieldGrid.RowDefinitions.Count;
        _fieldGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var text = new TextBlock { Text = L.T(label), Margin = new Thickness(3), VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
        Grid.SetRow(text, row);
        Grid.SetRow(control, row);
        Grid.SetColumn(control, 1);
        _fieldGrid.Children.Add(text);
        _fieldGrid.Children.Add(control);
    }

    private void Validate()
    {
        if (_controls.Count != _fields.Length) return;
        foreach (FieldSpec field in _fields)
        {
            string value = Get(field.Key);
            bool valid = string.IsNullOrWhiteSpace(value) ? !field.Required : ValidValue(field.Kind, value);
            if (!valid)
            {
                _confirm.IsEnabled = false;
                _error.Text = L.T("Neispravno ili prazno polje") + ": " + L.T(field.Label);
                return;
            }
        }
        string? error;
        try { error = _extraValidation?.Invoke(this); }
        catch (Exception ex) { error = L.Error(ex); }
        _confirm.IsEnabled = error == null;
        _error.Text = error ?? "";
    }

    private static bool ValidValue(string kind, string value)
    {
        switch (kind)
        {
            case "int": return int.TryParse(value, out int i) && i >= 0;
            case "positive": return int.TryParse(value, out int p) && p > 0;
            case "year": return int.TryParse(value, out int y) && y >= 1 && y <= 9999;
            case "membershipYear": return int.TryParse(value, out int m) && m >= 1900 && m <= DateTime.Today.Year;
            case "rating": return int.TryParse(value, out int rating) && rating >= 1 && rating <= 5;
            case "decimal": return decimal.TryParse(value.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var price) && price >= 0;
            case "date": return DateTime.TryParse(value, out var date) && date != default && date.Date <= DateTime.Today;
            case "email": return System.Text.RegularExpressions.Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            case "isbn":
                try { SajamKnjiga.Core.Services.IsbnPravila.Normalizuj(value); return true; }
                catch (InvalidOperationException) { return false; }
            default: return true;
        }
    }

    public string Get(string key) => _controls.TryGetValue(key, out var control) ? control switch
    {
        TextBox t => t.Text.Trim(),
        DatePicker d => d.SelectedDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "",
        ComboBox c => c.SelectedValue?.ToString() ?? "",
        ListBox l => string.Join(",", l.SelectedItems.Cast<SelectItem>().Select(item => item.Id)),
        _ => ""
    } : "";
    public int Int(string key) => int.Parse(Get(key), CultureInfo.InvariantCulture);
    public int[] Ids(string key) => Get(key).Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
    public decimal Decimal(string key) => decimal.Parse(Get(key).Replace(',', '.'), CultureInfo.InvariantCulture);
    public DateTime Date(string key) => DateTime.Parse(Get(key), CultureInfo.InvariantCulture);
}

public sealed class FormDialog : Window
{
    public FormPanel Form { get; }
    public Action<FormPanel>? Save { get; set; }
    public FormDialog(Window owner, string title, params FieldSpec[] fields) : this(owner, title, fields, null) { }
    public FormDialog(Window owner, string title, FieldSpec[] fields, Func<FormPanel, string?>? validate)
    {
        Owner = owner;
        Title = L.T(title);
        Style = (Style)Application.Current.FindResource(typeof(Window));
        Width = 520;
        Height = Math.Min(150 + fields.Sum(f => f.Kind == "multi" ? 120 : 35), SystemParameters.WorkArea.Height * 0.9);
        MinHeight = Math.Min(260, Height);
        MinWidth = 420;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Form = new FormPanel(fields, validate);
        Content = Form;
        Form.Confirmed += () =>
        {
            try { Save?.Invoke(Form); DialogResult = true; }
            catch (Exception ex) { MessageBox.Show(this, L.Error(ex), L.T("Sajam knjiga"), MessageBoxButton.OK, MessageBoxImage.Error); }
        };
        Form.Cancelled += () => DialogResult = false;
    }
    public string Get(string key) => Form.Get(key);
    public int Int(string key) => Form.Int(key);
    public int[] Ids(string key) => Form.Ids(key);
    public decimal Decimal(string key) => Form.Decimal(key);
    public DateTime Date(string key) => Form.Date(key);
}

