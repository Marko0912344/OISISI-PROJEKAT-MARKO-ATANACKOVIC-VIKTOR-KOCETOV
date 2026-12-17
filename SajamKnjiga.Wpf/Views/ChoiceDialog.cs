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

public sealed class ChoiceDialog:Window
{
    private readonly ListBox _list;
    public SelectItem? Selected=>_list.SelectedItem as SelectItem;
    public ChoiceDialog(Window owner,string title,IEnumerable<SelectItem> options)
    {
        Owner=owner;Title=L.T(title);Style=(Style)Application.Current.FindResource(typeof(Window));Width=450;Height=Math.Min(450,SystemParameters.WorkArea.Height*0.85);WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var root=new DockPanel{Margin=new Thickness(10)};Content=root;
        var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};DockPanel.SetDock(buttons,Dock.Bottom);root.Children.Add(buttons);
        var ok=new Button{Content=L.T("Potvrdi"),Style=(Style)FindResource("PrimaryButton"),IsDefault=true};
        ok.IsEnabled = false;
        ok.Click+=(_,_)=>{if(_list.SelectedItem!=null)DialogResult=true;};
        var cancel=new Button{Content=L.T("Odustani"),IsCancel=true};buttons.Children.Add(cancel);buttons.Children.Add(ok);
        _list=new ListBox{ItemsSource=options.ToList(),DisplayMemberPath="Name",FontSize=13,Margin=new Thickness(0,5,0,10)};
        _list.SelectionChanged += (_, _) => ok.IsEnabled = _list.SelectedItem != null;
        _list.MouseDoubleClick+=(_,_)=>{if(_list.SelectedItem!=null)DialogResult=true;};root.Children.Add(_list);
    }
}

