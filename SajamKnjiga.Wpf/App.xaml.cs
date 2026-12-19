using System;
using System.Windows;
using SajamKnjiga.Core.Persistence;
namespace SajamKnjiga.Wpf;
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try { XmlTransakcija.OporaviPrekinute(); }
        catch (Exception ex)
        {
            MessageBox.Show("Recovery failed: " + ex.Message + "\nDo not edit data before fixing this error.",
                "Sajam knjiga",MessageBoxButton.OK,MessageBoxImage.Error);
            Shutdown(1);
        }
    }
}
