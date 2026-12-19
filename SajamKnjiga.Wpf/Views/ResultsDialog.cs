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

public sealed class ResultsDialog:Window
{
    private readonly List<object> _all;
    private readonly Func<object,string,bool> _matcher;
    private readonly DataGrid _grid;
    private readonly TextBox _search;
    private readonly TextBlock _page;
    private int _index;
    private const int Size=16;
    public ResultsDialog(Window owner,string title,System.Collections.IEnumerable data,Func<object,string,bool>? matcher=null)
    {
        Owner=owner;Style=(Style)Application.Current.FindResource(typeof(Window));Title=L.T(title);Width=960;Height=660;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        _all=data.Cast<object>().ToList();_matcher=matcher??((o,s)=>o.ToString()?.Contains(s,StringComparison.OrdinalIgnoreCase)??false);
        var root=new DockPanel{Margin=new Thickness(16)};Content=root;
        var actions=new StackPanel{Orientation=Orientation.Horizontal};DockPanel.SetDock(actions,Dock.Top);root.Children.Add(actions);
        actions.Children.Add(new TextBlock{Text=L.T("Pretraga"),VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(5)});
        _search=new TextBox{Width=265};_search.TextChanged+=(_,_)=>{_index=0;Render();};actions.Children.Add(_search);
        var pager=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};DockPanel.SetDock(pager,Dock.Bottom);root.Children.Add(pager);
        var prev=new Button{Content="← "+L.T("Prethodna")};prev.Click+=(_,_)=>{_index=Math.Max(0,_index-1);Render();};pager.Children.Add(prev);
        _page=new TextBlock{VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(10)};pager.Children.Add(_page);
        var next=new Button{Content=L.T("Sledeća")+" →"};next.Click+=(_,_)=>{_index++;Render();};pager.Children.Add(next);
        var close=new Button{Content=L.T("Zatvori"),Margin=new Thickness(15,3,3,3)};close.Click+=(_,_)=>Close();pager.Children.Add(close);
        _grid = new DataGrid { AutoGenerateColumns = false, Margin = new Thickness(0, 12, 0, 12) };
        void Column(string label, string path, string? format = null)
        {
            _grid.Columns.Add(new DataGridTextColumn { Header = L.T(label), Binding = new Binding(path) { StringFormat = format }, Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
        }
        // Tip se moze odrediti i kada je rezultat prazan (genericki List<T>).
        if (data is IEnumerable<Posetilac>)
        {
            Column("Članska karta", "BrojClanskeKarte"); Column("Ime", "Ime"); Column("Prezime", "Prezime");
            Column("Status", "Status"); Column("Adresa", "Adresa");
        }
        else if (data is IEnumerable<Autor>)
        {
            Column("Ime", "Ime"); Column("Prezime", "Prezime"); Column("Datum rođenja", "DatumRodjenja", "dd.MM.yyyy");
            Column("Adresa", "Adresa"); Column("Telefon", "Telefon"); Column("Email", "Email");
        }
        else if (data is IEnumerable<Knjiga>)
        {
            Column("ISBN", "ISBN"); Column("Naziv", "Naziv"); Column("Godina izdanja", "GodinaIzdanja");
            Column("Žanr", "Zanr"); Column("Cena", "Cena", "N2");
        }
        root.Children.Add(_grid);
        Render();
    }
    private void Render()
    {
        var filtered=_all.Where(o=>string.IsNullOrWhiteSpace(_search.Text)||_matcher(o,_search.Text.Trim())).ToList();
        int pages=Math.Max(1,(filtered.Count+Size-1)/Size);_index=Math.Clamp(_index,0,pages-1);
        _grid.ItemsSource=filtered.Skip(_index*Size).Take(Size).ToList();_page.Text=$"{L.T("Strana")} {_index+1}/{pages}  ({filtered.Count})";
    }
}

