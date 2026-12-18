using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Wpf.Controllers;
using SajamKnjiga.Wpf.Infrastructure;
namespace SajamKnjiga.Wpf.Views;
public sealed class DetailsWindow:Window
{
    private readonly SajamController _c;
    private readonly string _type;
    private readonly int _id;
    private readonly TabControl _tabs=new();
    private readonly TabItem _infoTab = new() { Header = L.T("Informacije") };
    private readonly TextBlock _totals = new() { TextAlignment = TextAlignment.Right, Margin = new Thickness(12) };
    private readonly DataGrid _secondary=new(){Margin=new Thickness(12),AutoGenerateColumns=false};
    private readonly DataGrid _tertiary=new(){Margin=new Thickness(12),AutoGenerateColumns=false};
    public DetailsWindow(Window owner,SajamController c,string type,int id)
    {
        _c=c;_type=type;_id=id;Owner=owner;Title=L.T(type == "Autor" ? "Izmeni autora" : type == "Posetilac" ? "Izmeni posetioca" : "Izmeni knjigu");
        Style=(Style)Application.Current.FindResource(typeof(Window));
        Width=Math.Min(type=="Posetilac"?820:type=="Autor"?700:540,SystemParameters.WorkArea.Width*0.95);
        Height=Math.Min(type=="Knjiga"?490:630,SystemParameters.WorkArea.Height*0.90);MinWidth=420;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var shell=new DockPanel{Margin=new Thickness(10)};Content=shell;
        // Slika 19: izmena knjige je direktna forma, bez dodatnog taba.
        if (type == "Knjiga")
        {
            BuildEditor();
            var editor = (UIElement)_infoTab.Content;
            _infoTab.Content = null;
            shell.Children.Add(editor);
            return;
        }
        var bottom=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
        DockPanel.SetDock(bottom,Dock.Bottom);shell.Children.Add(bottom);
        bottom.Children.Add(Button(L.T("Zatvori"),(_,_)=>Close()));
        shell.Children.Add(_tabs);
        _tabs.Items.Add(_infoTab);
        BuildEditor();
        var sPanel=new DockPanel();var sActions=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(8)};
        DockPanel.SetDock(sActions,Dock.Top);sPanel.Children.Add(sActions);sPanel.Children.Add(_secondary);
        var tPanel=new DockPanel();var tActions=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(8)};
        DockPanel.SetDock(tActions,Dock.Top);tPanel.Children.Add(tActions);tPanel.Children.Add(_tertiary);
        if(type=="Posetilac")
        {
            _tabs.Items.Add(new TabItem{Header=L.T("Kupljene"),Content=sPanel});
            _tabs.Items.Add(new TabItem{Header=L.T("Želje"),Content=tPanel});
            SetupColumns(_secondary,"Purchase");SetupColumns(_tertiary,"Wishlist");
            DockPanel.SetDock(_totals, Dock.Bottom);
            sPanel.Children.Insert(1, _totals);
            sActions.Children.Add(Button(L.T("Poništi kupovinu"),(_,_)=>Try(()=>{if(_secondary.SelectedItem is Kupovina x&&UiActions.CancelPurchase(this,_c,_id,x.KnjigaId))Reload();})));
            tActions.Children.Add(Button(L.T("Dodaj"),(_,_)=>Try(()=>{if(UiActions.AddToWishlist(this,_c,_id))Reload();})));
            tActions.Children.Add(Button(L.T("Obriši"),(_,_)=>Try(()=>{if(_tertiary.SelectedItem is Knjiga x&&UiActions.RemoveFromWishlist(this,_c,_id,x.Id))Reload();})));
            tActions.Children.Add(Button(L.T("Kupovina"),(_,_)=>Try(()=>{if(_tertiary.SelectedItem is Knjiga x&&UiActions.RecordPurchase(this,_c,_id,x.Id))Reload();})));
            tActions.Children.Add(Button(L.T("Autori sa liste želja"),(_,_)=>Try(()=>
                new ResultsDialog(this,"Autori sa liste želja",_c.AutoriZelja(_id),(o,s)=>o is Autor a&&QueryEngine.MatchAuthor(a,s)).ShowDialog())));
        }
        else if(type=="Autor")
        {
            _tabs.Items.Add(new TabItem{Header=L.T("Knjige"),Content=sPanel});SetupColumns(_secondary,"Book");
            sActions.Children.Add(Button(L.T("Dodaj knjigu"),(_,_)=>Try(()=>{var used=_c.KnjigeAutora(_id).Select(k=>k.Id).ToHashSet();
                var list=_c.KnjigeDao.UcitajSve().Where(k=>!used.Contains(k.Id)).Select(k=>new SelectItem(k.Id,k.Naziv));
                var choose=new ChoiceDialog(this,"Dodaj knjigu",list);
                if(choose.ShowDialog()==true&&choose.Selected!=null){_c.AutorKnjiga.DodajAutoraNaKnjigu(_id,choose.Selected.Id);Reload();}
            })));
            sActions.Children.Add(Button(L.T("Ukloni knjigu"),(_,_)=>Try(()=>{if(_secondary.SelectedItem is Knjiga k&&
                ConfirmationDialog.Ask(this, L.T("Ukloni knjigu") + "?"))
                {_c.PravilaKnjiga.UkloniAutoraSaKnjige(_id,k.Id);Reload();}})));
            sActions.Children.Add(Button(L.T("Posetioci autora"),(_,_)=>Try(()=>new ResultsDialog(this,"Posetioci autora",_c.PosetiociAutora(_id),
                (o,s)=>o is Posetilac p&&QueryEngine.MatchVisitor(p,s)).ShowDialog())));
        }
        Reload();
    }
    private static Button Button(string text,RoutedEventHandler callback)
    {var b=new Button{Content=text};b.Click+=callback;return b;}
    private static void SetupColumns(DataGrid g,string type)
    {
        void Add(string title,string path,string? format=null)
        {g.Columns.Add(new DataGridTextColumn{Header=L.T(title),Binding=new Binding(path){StringFormat=format},Width=new DataGridLength(1,DataGridLengthUnitType.Star)});}
        if(type=="Book"){Add("ISBN","ISBN");Add("Naziv","Naziv");Add("Godina izdanja","GodinaIzdanja");Add("Žanr","Zanr");}
        if(type=="Wishlist"){Add("ISBN","ISBN");Add("Naziv","Naziv");Add("Izdavač","Izdavac.Naziv");Add("Cena","Cena","N2");}
        if(type=="Author"){Add("Ime","Ime");Add("Prezime","Prezime");Add("Email","Email");Add("Godine iskustva","GodineIskustva");}
        if(type=="Purchase"){Add("ISBN","Knjiga.ISBN");Add("Naziv","Knjiga.Naziv");Add("Cena pri kupovini","CenaPriKupovini","N2");Add("Datum kupovine","DatumKupovine","dd.MM.yyyy");Add("Ocena","Ocena");Add("Komentar","Komentar");}
    }
    private void BuildEditor()
    {
        IEntitet? entity = _type switch
        {
            "Autor" => _c.AutoriDao.PronadjiPoId(_id),
            "Posetilac" => _c.PosetiociDao.PronadjiPoId(_id),
            _ => _c.KnjigeDao.PronadjiPoId(_id)
        };
        if (entity == null) throw new InvalidOperationException("Entitet ne postoji.");
        var form = UiActions.EditForm(this, _c, entity, () => { Reload(); Close(); });
        _infoTab.Content = form;
        if (_type != "Knjiga") return;

        // PDF 8.24/25: autor u read-only polju, +/- u istom redu forme.
        var authors = new DockPanel { LastChildFill = true };
        var plus = Button("+", (_, _) => Try(() => { if (UiActions.AddAuthorToBook(this, _c, _id)) Reload(); }));
        var minus = Button("−", (_, _) => Try(() => { if (UiActions.RemoveAuthorFromBook(this, _c, _id)) Reload(); }));
        plus.ToolTip = L.T("Dodaj autora"); minus.ToolTip = L.T("Ukloni autora");
        DockPanel.SetDock(minus, Dock.Right); authors.Children.Add(minus);
        DockPanel.SetDock(plus, Dock.Right); authors.Children.Add(plus);
        var names = new TextBox { IsReadOnly = true, TextWrapping = TextWrapping.Wrap };
        authors.Children.Add(names);
        form.AddDisplayRow("Autori", authors);
        _refreshAuthorDisplay = () =>
        {
            var list = _c.AutoriKnjige(_id);
            names.Text = string.Join(", ", list.Select(a => a.Ime + " " + a.Prezime));
            plus.IsEnabled = list.Count == 0 && _c.AutoriDao.UcitajSve().Count > 0;
            minus.IsEnabled = list.Count > 0;
        };
        _refreshAuthorDisplay();
    }

    private Action? _refreshAuthorDisplay;
    private void Reload()
    {
        if (_type == "Posetilac")
        {
            var p = _c.Posetioci().FirstOrDefault(x => x.Id == _id);
            if (p == null) return;
            var totals = _c.Upiti.KupljeneKnjige(_id);
            string spending = totals.UkupnaPotrosnja?.ToString("N2") ?? L.T("Nepoznata istorijska cena");
            _totals.Text = $"{L.T("Prosečna ocena")}: {totals.ProsecnaOcena:F2}   |   {L.T("Potrošnja")}: {spending}";
            _secondary.ItemsSource = _c.KupovinePosetioca(_id);
            _tertiary.ItemsSource = _c.ZeljePosetioca(_id);
        }
        else if (_type == "Autor") _secondary.ItemsSource = _c.KnjigeAutora(_id);
        else _refreshAuthorDisplay?.Invoke();
    }
    private void Try(Action action)
    {try{action();}catch(Exception ex){MessageBox.Show(this,L.Error(ex),L.T("Sajam knjiga"),MessageBoxButton.OK,MessageBoxImage.Error);}}
}
