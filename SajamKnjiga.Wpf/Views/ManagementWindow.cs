using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Wpf.Controllers;
using SajamKnjiga.Wpf.Infrastructure;
namespace SajamKnjiga.Wpf.Views;
public sealed class ManagementWindow:Window
{
    private readonly string _kind;
    private readonly SajamController _c;
    private readonly DataGrid _grid=new(){AutoGenerateColumns=false,Margin=new Thickness(0,12,0,12)};
    private int _pageIndex;
    private readonly TextBlock _pageText = new() { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10) };
    private List<object> _items = new();
    public ManagementWindow(Window owner,SajamController c,string kind)
    {
        _c=c;_kind=kind;Owner=owner;Style=(Style)Application.Current.FindResource(typeof(Window));Title=kind switch{"Izdavac"=>L.T("Izdavači"),"Adresa"=>L.T("Adrese"),_=>L.T("Kupovine")};
        Width=980;Height=640;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var root=new DockPanel{Margin=new Thickness(17)};Content=root;
        var bar=new WrapPanel{Orientation=Orientation.Horizontal};DockPanel.SetDock(bar,Dock.Top);root.Children.Add(bar);
        void B(string label,Action action) {var b=new Button{Content=L.T(label)};b.Click+=(_,_)=>Try(action);bar.Children.Add(b);}
        if(kind!="Kupovina")B("Dodaj",()=>Add());
        B("Izmeni",()=>Edit());B("Obriši",()=>Delete());B("Osveži",()=>Load());
        if(kind=="Kupovina") B("Istorijska cena",()=>HistoricalPrice());
        if(kind=="Izdavac")
        {
            B("Postavi šefa",()=>Chief());B("Knjige izdavača",()=>Books());B("Autori izdavača",()=>Authors());
        }
        var pager = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        DockPanel.SetDock(pager, Dock.Bottom); root.Children.Add(pager);
        var prev = new Button { Content = L.T("Prethodna") }; prev.Click += (_, _) => { _pageIndex--; RenderPage(); }; pager.Children.Add(prev);
        pager.Children.Add(_pageText);
        var next = new Button { Content = L.T("Sledeća") }; next.Click += (_, _) => { _pageIndex++; RenderPage(); }; pager.Children.Add(next);
        _grid.MouseDoubleClick+=(_,_)=>Try(()=>Edit());root.Children.Add(_grid);
        if(kind=="Izdavac")
        {
            Col("Šifra","Sifra");Col("Naziv","Naziv");Col("Šef izdavača","SefAutor");
        }
        else if(kind=="Adresa")
        {
            Col("Ulica","Ulica");Col("Broj","Broj");Col("Grad","Grad");Col("Država","Drzava");
        }
        else {Col("Članska karta","Posetilac.BrojClanskeKarte");Col("ISBN","Knjiga.ISBN");Col("Naziv","Knjiga.Naziv");Col("Datum kupovine","DatumKupovine","dd.MM.yyyy");Col("Ocena","Ocena");Col("Cena pri kupovini","CenaPriKupovini","N2");Col("Komentar","Komentar");}
        Load();
    }
    private void Col(string label,string path,string? format=null)
    {_grid.Columns.Add(new DataGridTextColumn{Header=L.T(label),Binding=new Binding(path){StringFormat=format},Width=new DataGridLength(1,DataGridLengthUnitType.Star)});}
    private void Load()
    {
        _items = _kind switch
    {
        "Izdavac"=>_c.Izdavaci().Cast<object>().ToList(),
        "Adresa"=>_c.Adrese().Cast<object>().ToList(),
        _=>_c.Kupovine().Cast<object>().ToList()
        };
        RenderPage();
    }
    private void RenderPage()
    {
        int pages = Math.Max(1, (_items.Count + 15) / 16);
        _pageIndex = Math.Clamp(_pageIndex, 0, pages - 1);
        _grid.ItemsSource = _items.Skip(_pageIndex * 16).Take(16).ToList();
        _pageText.Text = $"{L.T("Strana")} {_pageIndex + 1}/{pages}";
    }
    private void HistoricalPrice()
    {
        if (_grid.SelectedItem is not Kupovina purchase) return;
        if (purchase.CenaPriKupovini.HasValue) { MessageBox.Show(this, L.T("Istorijska cena je već evidentirana.")); return; }
        var dialog = new FormDialog(this, "Istorijska cena", new FieldSpec("price", "Cena pri kupovini", "decimal", ""));
        dialog.Save = form => _c.Izmena.EvidentirajIstorijskuCenu(purchase.Id, form.Decimal("price"));
        if (dialog.ShowDialog() == true) Load();
    }
    private void Add()
    {
        bool done=_kind switch
        {"Izdavac"=>UiActions.Publisher(this,_c),"Adresa"=>UiActions.Address(this,_c),_=>false};
        if(done)Load();
    }
    private void Edit()
    {
        bool done=_grid.SelectedItem switch
        {
            Izdavac i=>UiActions.Publisher(this,_c,i),Adresa a=>UiActions.Address(this,_c,a),
            Kupovina k=>UiActions.PurchaseEdit(this,_c,k),_=>false
        };
        if(done)Load();
    }
    private void Delete()
    {
        if(_grid.SelectedItem is Izdavac i && UiActions.ConfirmDelete(this,_c,"Izdavac",i.Id))Load();
        else if(_grid.SelectedItem is Adresa a && UiActions.ConfirmDelete(this,_c,"Adresa",a.Id))Load();
        else if(_grid.SelectedItem is Kupovina k)
        {
            if(UiActions.CancelPurchase(this,_c,k.PosetilacId,k.KnjigaId))Load();
        }
    }
    private void Chief()
    {if(_grid.SelectedItem is Izdavac i){UiActions.SetChief(this,_c,i.Id);Load();}}
    private void Books()
    {if(_grid.SelectedItem is Izdavac i)new ResultsDialog(this,"Knjige izdavača",_c.KnjigeIzdavaca(i.Id),
        (o,s)=>o is Knjiga k&&QueryEngine.MatchBook(k,s)).ShowDialog();}
    private void Authors()
    {if(_grid.SelectedItem is Izdavac i)new ResultsDialog(this,"Autori izdavača",_c.AutoriIzdavaca(i.Id),
        (o,s)=>o is Autor a&&QueryEngine.MatchAuthor(a,s)).ShowDialog();}
    private void Try(Action action)
    {try{action();}catch(Exception ex){MessageBox.Show(this,L.Error(ex),L.T("Sajam knjiga"),MessageBoxButton.OK,MessageBoxImage.Error);}}
}
