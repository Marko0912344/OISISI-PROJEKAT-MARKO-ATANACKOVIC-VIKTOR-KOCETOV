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

// Potvrda se prikazuje kao pravi modalan dijalog, centriran prema vlasniku.
public sealed class ConfirmationDialog : Window
{
    private ConfirmationDialog(Window owner, string question, string title)
    {
        Style = (Style)Application.Current.FindResource(typeof(Window));
        Owner = owner;
        Title = L.T(title);
        Width = 440;
        SizeToContent = SizeToContent.Height;
        ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var panel = new StackPanel { Margin = new Thickness(12) };
        Content = panel;
        panel.Children.Add(new TextBlock { Text = question, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(3, 3, 3, 18) });
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        panel.Children.Add(buttons);
        var cancel = new Button { Content = L.T("Odustani"), IsCancel = true, IsDefault = true };
        cancel.Click += (_, _) => DialogResult = false;
        buttons.Children.Add(cancel);
        var confirm = new Button { Content = L.T("Potvrdi"), Style = (Style)Application.Current.FindResource("PrimaryButton") };
        confirm.Click += (_, _) => DialogResult = true;
        buttons.Children.Add(confirm);
    }

    public static bool Ask(Window owner, string question, string title = "Potvrdi") =>
        new ConfirmationDialog(owner, question, title).ShowDialog() == true;
}
