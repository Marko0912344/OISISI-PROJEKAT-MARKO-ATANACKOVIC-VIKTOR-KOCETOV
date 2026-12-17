using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Wpf.Infrastructure;

// Enum R/V ostaje u modelu; korisnik vidi puni naziv statusa.
public sealed class VisitorStatusConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is StatusPosetioca.R ? L.T("Redovan") : value is StatusPosetioca.V ? "VIP" : "";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        DependencyProperty.UnsetValue;
}
