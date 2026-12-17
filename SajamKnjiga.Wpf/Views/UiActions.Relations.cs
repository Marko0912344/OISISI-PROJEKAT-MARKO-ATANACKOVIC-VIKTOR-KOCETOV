using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Persistence;
using SajamKnjiga.Core.Services;
using SajamKnjiga.Wpf.Controllers;
using SajamKnjiga.Wpf.Infrastructure;
namespace SajamKnjiga.Wpf.Views;
// Poslovne operacije nad vezama, kupovinama i listama zelja.
public static partial class UiActions
{
    public static bool ConfirmDelete(Window owner,SajamController c,string type,int id)
    {
        string question = L.T("Trajno obrisati izabrani entitet?") + $" (ID {id})";
        if(!ConfirmationDialog.Ask(owner, question, "Brisanje"))return false;
        return c.Delete(type,id);
    }
    public static bool AddAuthorToBook(Window owner,SajamController c,int bookId)
    {
        var used=c.AutoriKnjige(bookId).Select(x=>x.Id).ToHashSet();
        var list=c.AutoriDao.UcitajSve().Where(a=>!used.Contains(a.Id)).Select(a=>new SelectItem(a.Id,$"{a.Ime} {a.Prezime}"));
        var d=new ChoiceDialog(owner,"Dodaj autora",list);
        if(d.ShowDialog()!=true||d.Selected==null)return false;
        return c.AutorKnjiga.DodajAutoraNaKnjigu(d.Selected.Id,bookId);
    }
    public static bool RemoveAuthorFromBook(Window owner,SajamController c,int bookId)
    {
        var list=c.AutoriKnjige(bookId).Select(a=>new SelectItem(a.Id,$"{a.Ime} {a.Prezime}"));
        var d=new ChoiceDialog(owner,"Ukloni autora",list);
        if(d.ShowDialog()!=true||d.Selected==null)return false;
        if(!ConfirmationDialog.Ask(owner, L.T("Ukloni autora") + "?"))return false;
        return c.PravilaKnjiga.UkloniAutoraSaKnjige(d.Selected.Id,bookId);
    }
    public static bool AddToWishlist(Window owner,SajamController c,int visitorId)
    {
        var choices=c.PosetiociService.DostupneKnjigeZaListuZelja(visitorId).Select(k=>new SelectItem(k.Id,$"{k.ISBN} — {k.Naziv}"));
        var d=new ChoiceDialog(owner,"Dodaj knjigu",choices);
        return d.ShowDialog()==true && d.Selected!=null && c.PosetiociService.DodajNaListuZelja(visitorId,d.Selected.Id);
    }
    public static bool RemoveFromWishlist(Window owner,SajamController c,int visitorId,int bookId)
    {
        if(!ConfirmationDialog.Ask(owner, L.T("Ukloni knjigu") + "?"))return false;
        return c.PosetiociService.UkloniSaListeZelja(visitorId,bookId);
    }
    public static bool RecordPurchase(Window owner,SajamController c,int visitorId,int bookId)
    {
        var book=c.KnjigeDao.PronadjiPoId(bookId)??throw new InvalidOperationException("Knjiga ne postoji.");
        var d=new FormDialog(owner,"Kupi",F("isbn","ISBN","readonly",book.ISBN),F("naziv","Naziv","readonly",book.Naziv),
            D("datum","Datum kupovine"),F("ocena","Ocena","rating",5),
            F("komentar","Komentar",value:"",required:false));
        return ShowAndSave(d, form => c.PosetiociService.EvidentirajKupovinu(visitorId, bookId, form.Date("datum"), form.Int("ocena"), form.Get("komentar")));
    }
    public static bool CancelPurchase(Window owner,SajamController c,int visitorId,int bookId)
    {
        if(!ConfirmationDialog.Ask(owner, L.T("Da li ste sigurni da želite da poništite kupovinu?"), "Poništi kupovinu"))return false;
        return c.PosetiociService.PonistiKupovinu(visitorId,bookId);
    }
    public static bool SetChief(Window owner,SajamController c,int publisherId)
    {
        var eligible=c.AutoriIzdavaca(publisherId).Select(a=>new SelectItem(a.Id,$"{a.Ime} {a.Prezime} ({a.GodineIskustva})"));
        var d=new ChoiceDialog(owner,"Postavi šefa",eligible);
        return d.ShowDialog()==true && d.Selected!=null && c.IzdavaciService.PostaviSefaIzdavaca(publisherId,d.Selected.Id);
    }
}
