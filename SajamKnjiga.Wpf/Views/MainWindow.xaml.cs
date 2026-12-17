using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Wpf.Controllers;
using SajamKnjiga.Wpf.Infrastructure;
namespace SajamKnjiga.Wpf.Views;
public partial class MainWindow:Window
{
    private readonly SajamController _c=new();
    // Svaki tab cuva svoj unos i poslednji ispravan kriterijum.
    private readonly string[] _searches={"","",""};
    private readonly string[] _drafts={"","",""};
    private readonly DispatcherTimer _searchTimer = new() { Interval = TimeSpan.FromMilliseconds(250) };
    private bool _restoringSearch;
    private readonly string[] _sortFields={"BrojClanskeKarte","Prezime","Naziv"};
    private readonly bool[] _descending=new bool[3];
    private readonly int[] _pages=new int[3];
    private readonly DispatcherTimer _timer=new(){Interval=TimeSpan.FromSeconds(1)};
    private const int PageSize=16;
    public MainWindow()
    {
        InitializeComponent();
        _timer.Tick+=(_,_)=>StatusDateTime.Text=DateTime.Now.ToString("HH:mm:ss  dd.MM.yyyy.");_timer.Start();
        _searchTimer.Tick += (_, _) => { _searchTimer.Stop(); RunSearch(); };
        L.Changed+=RefreshLanguage;
        SetupMenuIcons();
        StatusDateTime.Text = DateTime.Now.ToString("HH:mm:ss  dd.MM.yyyy.");
        Closed+=(_,_)=>{_timer.Stop();_searchTimer.Stop();L.Changed-=RefreshLanguage;};
        RefreshLanguage();
    }
    private void SetupMenuIcons()
    {
        var icons=new (MenuItem Item,string Glyph,string Gesture)[]
        {
            (NewMenu,"＋","Ctrl+N"),(SaveMenu,"▣","Ctrl+S"),(OpenMenu,"▸",""),
            (OpenVisitors,"♧","Ctrl+1"),(OpenAuthors,"♙","Ctrl+2"),
            (OpenBooks,"▤","Ctrl+3"),(OpenPublishers,"▥","Ctrl+P"),
            (OpenAddresses,"⌂","Ctrl+Shift+A"),(OpenPurchases,"▦","Ctrl+Shift+P"),
            (ImportMenu,"⇩","Ctrl+I"),(ExportMenu,"⇧","Ctrl+O"),
            (RefreshMenu,"↻","F5"),(ClearSearchMenu,"×","Ctrl+L"),(ExitMenu,"✕","Alt+F4"),(EditSelectedMenu,"✎","Ctrl+E"),
            (DeleteSelectedMenu,"✕","Del"),(VisitorsOfAuthorMenu,"◇","Ctrl+Alt+1"),
            (AuthorsOfWishlistMenu,"◇","Ctrl+Alt+2"),(CompareBooksMenu,"◈","Ctrl+Alt+3"),
            (SerbianMenu,"SR","Ctrl+Shift+1"),(EnglishMenu,"EN","Ctrl+Shift+2"),(AboutMenu,"?","F1")
        };
        foreach(var (item,glyph,gesture) in icons)
        {
            item.Icon=new TextBlock{Text=glyph,FontWeight=FontWeights.Bold};
            item.InputGestureText=gesture;
        }
    }

    private void OnLoaded(object sender,RoutedEventArgs e)
    {
        Width=Math.Max(MinWidth,SystemParameters.WorkArea.Width*.75);
        Height=Math.Max(MinHeight,SystemParameters.WorkArea.Height*.75);
        Left=SystemParameters.WorkArea.Left+(SystemParameters.WorkArea.Width-Width)/2;
        Top=SystemParameters.WorkArea.Top+(SystemParameters.WorkArea.Height-Height)/2;
        UpdateSearchHint();
        Safe(RefreshPage);
    }
    private int TabIndex=>Math.Clamp(MainTabs.SelectedIndex,0,2);
    private DataGrid ActiveGrid=>TabIndex switch{0=>VisitorsGrid,1=>AuthorsGrid,_=>BooksGrid};
    private string ActiveType=>TabIndex switch{0=>"Posetilac",1=>"Autor",_=>"Knjiga"};
    private IEntitet? Selected=>ActiveGrid.SelectedItem as IEntitet;
    private void RefreshPage()
    {
        int index=TabIndex;
        IList result=index switch
        {
            0=>QueryEngine.Visitors(_c.Posetioci(), _searches[0], _sortFields[0], _descending[0]),
            1=>QueryEngine.Authors(_c.Autori(), _searches[1], _sortFields[1], _descending[1]),
            _=>QueryEngine.Books(_c.Knjige(), _searches[2], _sortFields[2], _descending[2])
        };
        int count=result.Count;
        int pages=Math.Max(1,(count+PageSize-1)/PageSize);
        _pages[index]=Math.Clamp(_pages[index],0,pages-1);
        // Filtriramo ceo katalog, a tek zatim izdvajamo do 16 redova.
        var previousId = Selected?.Id;
        ActiveGrid.ItemsSource=result.Cast<object>().Skip(_pages[index]*PageSize).Take(PageSize).ToList();
        if (previousId.HasValue)
            ActiveGrid.SelectedItem = ActiveGrid.Items.Cast<object>().OfType<IEntitet>().FirstOrDefault(x => x.Id == previousId.Value);
        PageText.Text=$"{L.T("Strana")} {_pages[index]+1} / {pages}";
        TotalText.Text=$"{L.T("Ukupno")}: {count}";
        PreviousButton.IsEnabled=_pages[index]>0;
        NextButton.IsEnabled=_pages[index]<pages-1;
        StatusTab.Text=TabIndex switch{0=>L.T("Posetioci"),1=>L.T("Autori"),_=>L.T("Knjige")};
    }
    private void RefreshLanguage()
    {
        Title=L.T("Sajam knjiga");
        StatusApp.Text=L.T("Sajam knjiga");
        FileMenu.Header=L.T("File");NewMenu.Header=L.T("Novo");SaveMenu.Header=L.T("Sačuvaj");OpenMenu.Header=L.T("Otvori");
        OpenVisitors.Header=L.T("Posetioci");OpenAuthors.Header=L.T("Autori");OpenBooks.Header=L.T("Knjige");
        OpenPublishers.Header=L.T("Izdavači");OpenAddresses.Header=L.T("Adrese");OpenPurchases.Header=L.T("Kupovine");
        ImportMenu.Header=L.T("Uvoz XML");ExportMenu.Header=L.T("Izvoz XML");ExitMenu.Header=L.T("Zatvori");
        EditMenu.Header="Edit";EditSelectedMenu.Header=L.T("Izmeni");DeleteSelectedMenu.Header=L.T("Obriši");
        QueriesMenu.Header=L.T("Upiti");VisitorsOfAuthorMenu.Header=L.T("Posetioci autora");
        AuthorsOfWishlistMenu.Header=L.T("Autori sa liste želja");CompareBooksMenu.Header=L.T("Poređenje dve knjige");
        LanguageMenu.Header=L.T("Jezik");SerbianMenu.Header=L.T("Srpski");EnglishMenu.Header=L.T("Engleski");
        HelpMenu.Header="Help";AboutMenu.Header=L.T("O programu");
        VisitorsTab.Header=L.T("Posetioci");AuthorsTab.Header=L.T("Autori");BooksTab.Header=L.T("Knjige");
        RefreshMenu.Header=L.T("Osveži"); ClearSearchMenu.Header=L.T("Očisti pretragu");
        NewButton.ToolTip=L.T("Novo")+" (Ctrl+N)";
        EditButton.ToolTip=L.T("Izmeni")+" (Ctrl+E)";
        DeleteButton.ToolTip=L.T("Obriši")+" (Del)";
        SearchButton.ToolTip=L.T("Pretraži")+" (Ctrl+F / Enter)";
        AutomationProperties.SetName(NewButton,L.T("Novo"));
        AutomationProperties.SetName(EditButton,L.T("Izmeni"));
        AutomationProperties.SetName(DeleteButton,L.T("Obriši"));
        AutomationProperties.SetName(SearchButton,L.T("Pretraži"));
        AutomationProperties.SetName(SearchBox,L.T("Pretraga"));
        UpdateSearchHint(); PreviousButton.Content="← "+L.T("Prethodna");NextButton.Content=L.T("Sledeća")+" →";
        string[][] labels={new[]{"Članska karta","Ime","Prezime","Adresa","Status","Godina članstva","Ocena"},
            new[]{"Ime","Prezime","Lična karta","Datum rođenja","Email"},
            new[]{"ISBN","Naziv","Cena","Godina izdanja","Žanr"}};
        var grids=new[]{VisitorsGrid,AuthorsGrid,BooksGrid};
        for(int j=0;j<grids.Length;j++)for(int i=0;i<labels[j].Length;i++)grids[j].Columns[i].Header=L.T(labels[j][i]);
        if(IsLoaded)Safe(RefreshPage);
    }
    private void Safe(Action action)
    {try{action();}catch(Exception ex){MessageBox.Show(this,L.Error(ex),L.T("Sajam knjiga"),MessageBoxButton.OK,MessageBoxImage.Error);}}
    private void SafeRefresh(Action action)=>Safe(()=>{action();RefreshPage();});
    private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.Source, MainTabs) || !IsLoaded || SearchBox == null) return;
        _searchTimer.Stop();
        // Promena taba ne sme da pokrene pretragu za pogresan tab.
        _restoringSearch = true;
        SearchBox.Text = _drafts[TabIndex];
        _restoringSearch = false;
        if (!RunSearch()) Safe(RefreshPage);
    }

    private string SearchInstructions() => TabIndex switch
    {
        0 => L.T("Pretraga posetilaca: prezime; prezime, ime; ili karta, ime, prezime."),
        1 => L.T("Pretraga autora: prezime ili prezime, ime."),
        _ => L.T("Pretraga knjiga: deo naziva ili ISBN-a.")
    };

    private void UpdateSearchHint(string? error = null)
    {
        string hint = SearchInstructions();
        SearchHint.Text = error == null ? hint + "  " + L.T("Ctrl+L — očisti") : error + " " + hint;
        SearchHint.Foreground = error == null ? Brushes.DimGray : Brushes.Firebrick;
        SearchBox.ToolTip = hint;
    }

    private void Search_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!IsLoaded || _restoringSearch) return;
        _drafts[TabIndex] = SearchBox.Text;
        // Kratka pauza sprecava ponovno citanje XML-a za svaki brz pritisak tastera.
        _searchTimer.Stop();
        _searchTimer.Start();
    }

    private void Search_Click(object sender, RoutedEventArgs e) => RunSearch();
    private void Search_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { RunSearch(); e.Handled = true; }
        else if (e.Key == Key.Escape) { SearchBox.Clear(); RunSearch(); e.Handled = true; }
    }

    private bool RunSearch()
    {
        _searchTimer.Stop();
        int tab = TabIndex;
        string previous = _searches[tab];
        int previousPage = _pages[tab];
        _drafts[tab] = SearchBox.Text;
        string query = SearchBox.Text.Trim();
        _searches[tab] = query;
        if (query != previous) _pages[tab] = 0;
        try
        {
            RefreshPage();
            UpdateSearchHint();
            return true;
        }
        catch (Exception ex)
        {
            // Nedovrsen upit, npr. "Markovic,", ne otvara dijalog tokom kucanja.
            // Zadrzavamo poslednju ispravnu tabelu i prikazujemo razlog ispod nje.
            _searches[tab] = previous;
            _pages[tab] = previousPage;
            UpdateSearchHint(L.Error(ex));
            return false;
        }
    }

    private void Clear_Click(object sender, RoutedEventArgs e) { SearchBox.Clear(); RunSearch(); }
    private void Refresh_Click(object sender,RoutedEventArgs e)=>Safe(RefreshPage);
    private void Previous_Click(object sender,RoutedEventArgs e){_pages[TabIndex]--;Safe(RefreshPage);}
    private void Next_Click(object sender,RoutedEventArgs e){_pages[TabIndex]++;Safe(RefreshPage);}
    private void Grid_Sorting(object sender,DataGridSortingEventArgs e)
    {
        e.Handled=true;
        var key=e.Column.SortMemberPath;
        if(string.IsNullOrWhiteSpace(key))return;
        int tab=TabIndex;
        _descending[tab]=_sortFields[tab]==key?!_descending[tab]:false;
        _sortFields[tab]=key;_pages[tab]=0;
        foreach(var column in ActiveGrid.Columns)column.SortDirection=null;
        e.Column.SortDirection=_descending[tab]?System.ComponentModel.ListSortDirection.Descending:System.ComponentModel.ListSortDirection.Ascending;
        Safe(RefreshPage);
    }
    private void NewAction()
    {
        bool changed=TabIndex switch {0=>UiActions.Visitor(this,_c),1=>UiActions.Author(this,_c),_=>UiActions.Book(this,_c)};
        if(changed)RefreshPage();
    }
    private void EditAction()
    {
        if(Selected==null){MessageBox.Show(this,L.T("Najpre označite red."));return;}
        // Required edit windows have related tabs, not just primitive fields.
        new DetailsWindow(this,_c,ActiveType,Selected.Id).ShowDialog();RefreshPage();
    }
    private void DeleteAction()
    {
        if(Selected==null){MessageBox.Show(this,L.T("Najpre označite red."));return;}
        if(UiActions.ConfirmDelete(this,_c,ActiveType,Selected.Id))RefreshPage();
    }
    private void Add_Click(object sender,RoutedEventArgs e)=>Safe(NewAction);
    private void Edit_Click(object sender,RoutedEventArgs e)=>Safe(EditAction);
    private void Delete_Click(object sender,RoutedEventArgs e)=>Safe(DeleteAction);
    private void Grid_DoubleClick(object sender,MouseButtonEventArgs e)=>Safe(EditAction);
    private void Save_Click(object sender,RoutedEventArgs e)=>Safe(()=>MessageBox.Show(this,
        L.English?"Changes are saved immediately in XML. Backup exported to:\n"+_c.Razmena.Izvezi():
        "Promene se odmah čuvaju u XML. Rezervni izvoz je napravljen:\n"+_c.Razmena.Izvezi()));
    private void Export_Click(object sender,RoutedEventArgs e)=>Safe(()=>
    {var dlg=new SaveFileDialog{Filter="XML (*.xml)|*.xml",FileName="SajamKnjiga.xml"};
     if(dlg.ShowDialog(this)==true)MessageBox.Show(this,_c.Razmena.Izvezi(dlg.FileName),L.T("Izvoz XML"));});
    private void Import_Click(object sender,RoutedEventArgs e)=>Safe(()=>
    {var dlg=new OpenFileDialog{Filter="XML (*.xml)|*.xml", InitialDirectory=System.IO.Path.Combine(AppContext.BaseDirectory,"DemoPodaci")};if(dlg.ShowDialog(this)!=true)return;
     if(!ConfirmationDialog.Ask(this,L.T("Uvoz će zameniti postojeće podatke. Nastaviti?"),"Uvoz XML"))return;
     var packet=_c.Razmena.ProcitajPaket(dlg.FileName);_c.Razmena.Uvezi(packet);RefreshPage();});
    private void TabVisitors_Click(object sender,RoutedEventArgs e)=>MainTabs.SelectedIndex=0;
    private void TabAuthors_Click(object sender,RoutedEventArgs e)=>MainTabs.SelectedIndex=1;
    private void TabBooks_Click(object sender,RoutedEventArgs e)=>MainTabs.SelectedIndex=2;
    private void Publishers_Click(object sender,RoutedEventArgs e)=>SafeRefresh(()=>new ManagementWindow(this,_c,"Izdavac").ShowDialog());
    private void Addresses_Click(object sender,RoutedEventArgs e)=>SafeRefresh(()=>new ManagementWindow(this,_c,"Adresa").ShowDialog());
    private void Purchases_Click(object sender,RoutedEventArgs e)=>SafeRefresh(()=>new ManagementWindow(this,_c,"Kupovina").ShowDialog());
    private void Serbian_Click(object sender,RoutedEventArgs e){L.SetEnglish(false);SerbianMenu.IsChecked=true;EnglishMenu.IsChecked=false;}
    private void English_Click(object sender,RoutedEventArgs e){L.SetEnglish(true);SerbianMenu.IsChecked=false;EnglishMenu.IsChecked=true;}
    private void Exit_Click(object sender,RoutedEventArgs e)=>Close();
    private void About_Click(object sender,RoutedEventArgs e)=>MessageBox.Show(this,
        L.English?"Book Fair 1.0\nDesktop information system for managing visitors, authors, books and publishers.\n\nAuthors: Marko Atanacković and Viktor Kočetov.\nStudents of the Faculty of Technical Sciences, OISISI project.":
        "Sajam knjiga 1.0\nInformacioni sistem za upravljanje posetiocima, autorima, knjigama i izdavačima.\n\nAutori: Marko Atanacković i Viktor Kočetov.\nStudenti Fakulteta tehničkih nauka, projekat OISISI.",L.T("O programu"));
    private int? PickAuthor()
    {
        if(AuthorsGrid.SelectedItem is Autor a)return a.Id;
        var choose=new ChoiceDialog(this,"Autori",_c.Autori().Select(x=>new SelectItem(x.Id,$"{x.Ime} {x.Prezime}")));
        return choose.ShowDialog()==true?choose.Selected?.Id:null;
    }
    private int? PickVisitor()
    {
        if(VisitorsGrid.SelectedItem is Posetilac p)return p.Id;
        var choose=new ChoiceDialog(this,"Posetioci",_c.Posetioci().Select(x=>new SelectItem(x.Id,$"{x.Ime} {x.Prezime}")));
        return choose.ShowDialog()==true?choose.Selected?.Id:null;
    }
    private int? PickBook(string title)
    {
        var choose=new ChoiceDialog(this,title,_c.Knjige().Select(x=>new SelectItem(x.Id,$"{x.ISBN} — {x.Naziv}")));
        return choose.ShowDialog()==true?choose.Selected?.Id:null;
    }
    private void VisitorsOfAuthor_Click(object sender,RoutedEventArgs e)=>Safe(()=>
    {var id=PickAuthor();if(id.HasValue)new ResultsDialog(this,"Posetioci autora",_c.PosetiociAutora(id.Value),
        (o,s)=>o is Posetilac p&&QueryEngine.MatchVisitor(p,s)).ShowDialog();});
    private void AuthorsOfWishlist_Click(object sender,RoutedEventArgs e)=>Safe(()=>
    {var id=PickVisitor();if(id.HasValue)new ResultsDialog(this,"Autori sa liste želja",_c.AutoriZelja(id.Value),
        (o,s)=>o is Autor a&&QueryEngine.MatchAuthor(a,s)).ShowDialog();});
    private void CompareBooks_Click(object sender,RoutedEventArgs e)=>Safe(()=>
    {var first=PickBook(L.English?"First book":"Prva knjiga");if(first==null)return;
     var second=PickBook(L.English?"Second book":"Druga knjiga");if(second==null)return;
     if(first==second){MessageBox.Show(this,L.T("Izaberite dve različite knjige."));return;}
     new ResultsDialog(this,L.English?"Both books on wishlist":"Obe knjige na listi želja",_c.UporediZelje(first.Value,second.Value),
        (o,s)=>o is Posetilac p&&QueryEngine.MatchVisitor(p,s)).ShowDialog();
     new ResultsDialog(this,L.English?"Bought first but not second":"Kupili prvu, ali ne i drugu",_c.KupioPrvuNeDrugu(first.Value,second.Value),
        (o,s)=>o is Posetilac p&&QueryEngine.MatchVisitor(p,s)).ShowDialog();});
    private void Window_KeyDown(object sender,KeyEventArgs e)
    {
        bool ctrl=(Keyboard.Modifiers&ModifierKeys.Control)!=0;
        if(ctrl&&e.Key==Key.N){Safe(NewAction);e.Handled=true;}
        else if(ctrl&&e.Key==Key.E){Safe(EditAction);e.Handled=true;}
        else if(ctrl&&e.Key==Key.S){Save_Click(sender,new RoutedEventArgs());e.Handled=true;}
        else if(ctrl&&e.Key==Key.F){SearchBox.Focus();SearchBox.SelectAll();e.Handled=true;}
        else if(ctrl&&Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)&&e.Key==Key.D1){Serbian_Click(sender,new RoutedEventArgs());e.Handled=true;}
        else if(ctrl&&Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)&&e.Key==Key.D2){English_Click(sender,new RoutedEventArgs());e.Handled=true;}
        else if(ctrl&&!Keyboard.Modifiers.HasFlag(ModifierKeys.Alt)&&e.Key==Key.D1){MainTabs.SelectedIndex=0;e.Handled=true;}
        else if(ctrl&&!Keyboard.Modifiers.HasFlag(ModifierKeys.Alt)&&e.Key==Key.D2){MainTabs.SelectedIndex=1;e.Handled=true;}
        else if(ctrl&&!Keyboard.Modifiers.HasFlag(ModifierKeys.Alt)&&e.Key==Key.D3){MainTabs.SelectedIndex=2;e.Handled=true;}
        else if(ctrl&&e.Key==Key.P&&Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
            {Purchases_Click(sender,new RoutedEventArgs());e.Handled=true;}
        else if(ctrl&&e.Key==Key.P){Publishers_Click(sender,new RoutedEventArgs());e.Handled=true;}
        else if(ctrl&&e.Key==Key.A&&Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
            {Addresses_Click(sender,new RoutedEventArgs());e.Handled=true;}
        else if(ctrl&&Keyboard.Modifiers.HasFlag(ModifierKeys.Alt)&&e.Key==Key.D1)
            {VisitorsOfAuthor_Click(sender,new RoutedEventArgs());e.Handled=true;}
        else if(ctrl&&Keyboard.Modifiers.HasFlag(ModifierKeys.Alt)&&e.Key==Key.D2)
            {AuthorsOfWishlist_Click(sender,new RoutedEventArgs());e.Handled=true;}
        else if(ctrl&&Keyboard.Modifiers.HasFlag(ModifierKeys.Alt)&&e.Key==Key.D3)
            {CompareBooks_Click(sender,new RoutedEventArgs());e.Handled=true;}
        else if(ctrl&&e.Key==Key.I){Import_Click(sender,new RoutedEventArgs());e.Handled=true;}
        else if(ctrl&&e.Key==Key.O){Export_Click(sender,new RoutedEventArgs());e.Handled=true;}
        else if(ctrl&&e.Key==Key.L){SearchBox.Clear();RunSearch();e.Handled=true;}
        else if(e.Key==Key.F5){Safe(RefreshPage);e.Handled=true;}
        else if(e.Key==Key.F1){About_Click(sender,new RoutedEventArgs());e.Handled=true;}
        else if(e.Key==Key.Delete && Keyboard.FocusedElement is not TextBox)
        {Safe(DeleteAction);e.Handled=true;}
    }
}
