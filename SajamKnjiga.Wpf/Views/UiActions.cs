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
public static partial class UiActions
{
    private static FieldSpec F(string key,string name,string kind="text",object? value=null,bool required=true,IReadOnlyList<SelectItem>? choices=null)
        =>new(key,name,kind,value?.ToString(),required,choices);
    private static FieldSpec D(string key,string name,DateTime? value=null) =>new(key,name,"date",(value??DateTime.Today).ToString("yyyy-MM-dd"));
    private static IReadOnlyList<SelectItem> Publishers(SajamController c,bool includeNone=false)
    {
        var items=c.IzdavaciDao.UcitajSve().Select(x=>new SelectItem(x.Id,$"{x.Sifra} — {x.Naziv}")).ToList();
        if(includeNone)items.Insert(0,new SelectItem(0,"—"));return items;
    }
    private static FieldSpec[] AddressFields(Adresa? a=null)=>new[]
    {
        F("ulica","Ulica",value:a?.Ulica),F("broj","Broj",value:a?.Broj),
        F("grad","Grad",value:a?.Grad),F("drzava","Država",value:a?.Drzava)
    };
    private static Adresa ReadAddress(FormPanel d,Adresa? existing=null) => new()
    {
        Id=existing?.Id??0,Ulica=d.Get("ulica"),Broj=d.Get("broj"),Grad=d.Get("grad"),Drzava=d.Get("drzava")
    };
    private static FieldSpec[] AuthorFields(Autor? a,Adresa? addr)
    {
        return new[]{
            F("ime","Ime",value:a?.Ime),F("prezime","Prezime",value:a?.Prezime),
            D("datum","Datum rođenja",a?.DatumRodjenja),F("telefon","Telefon",value:a?.Telefon),
            F("email","Email","email",a?.Email),F("lk","Lična karta",value:a?.BrojLicneKarte),
            F("iskustvo","Godine iskustva","int",a?.GodineIskustva??0)
        }.Concat(AddressFields(addr)).ToArray();
    }
    private static string? ValidateAuthor(SajamController c, FormPanel form, Autor? existing)
    {
        if (c.AutoriDao.UcitajSve().Any(a => a.Id != existing?.Id &&
            string.Equals(a.BrojLicneKarte.Trim(), form.Get("lk"), StringComparison.OrdinalIgnoreCase)))
            return L.T("Broj lične karte već postoji.");
        if (existing != null && form.Int("iskustvo") < 5 && c.IzdavaciDao.UcitajSve().Any(i => i.SefAutorId == existing.Id))
            return L.T("Šef izdavača mora imati najmanje pet godina iskustva.");
        return null;
    }

    private static void SaveAuthor(SajamController c, FormPanel form, Autor? existing, Adresa? addr)
    {
        var autor = new Autor
        {
            Id = existing?.Id ?? 0, Ime = form.Get("ime"), Prezime = form.Get("prezime"),
            DatumRodjenja = form.Date("datum"), Telefon = form.Get("telefon"), Email = form.Get("email"),
            BrojLicneKarte = form.Get("lk"), GodineIskustva = form.Int("iskustvo"), AdresaId = existing?.AdresaId ?? 0
        };
        var address = ReadAddress(form, addr);
        if (existing == null) c.Unos.DodajAutora(autor, address);
        else XmlTransakcija.Izvrsi(new[] { "Autori.xml", "Adrese.xml" }, () =>
        {
            if (!c.Izmena.IzmeniAutora(autor) || !c.Izmena.IzmeniAdresu(address))
                throw new InvalidOperationException("Izmena nije sačuvana.");
            return true;
        });
    }

    public static bool Author(Window owner, SajamController c, Autor? existing = null)
    {
        var addr = existing == null ? null : c.AdreseDao.PronadjiPoId(existing.AdresaId);
        var d = new FormDialog(owner, existing == null ? "Dodaj autora" : "Izmeni autora",
            AuthorFields(existing, addr), form => ValidateAuthor(c, form, existing));
        return ShowAndSave(d, form => SaveAuthor(c, form, existing, addr));
    }

    // Greska pri cuvanju ne zatvara formu i ne gubi korisnikov unos.
    private static bool ShowAndSave(FormDialog dialog, Action<FormPanel> save)
    {
        dialog.Save = save;
        return dialog.ShowDialog() == true;
    }

    private static FieldSpec[] VisitorFields(Posetilac? p,Adresa? addr)
    {
        var opts=new List<SelectItem>{new(0,L.T("R — redovan")),new(1,"V — VIP")};
        return new[]{
            F("ime","Ime",value:p?.Ime),F("prezime","Prezime",value:p?.Prezime),
            D("datum","Datum rođenja",p?.DatumRodjenja),F("telefon","Telefon",value:p?.Telefon),
            F("email","Email","email",p?.Email),F("karta","Članska karta",value:p?.BrojClanskeKarte),
            F("godina","Godina članstva","membershipYear",p?.TrenutnaGodinaClanstva??DateTime.Now.Year),
            F("status","Status","choice",(int)(p?.Status??StatusPosetioca.R),true,opts)
        }.Concat(AddressFields(addr)).ToArray();
    }
    private static string? ValidateVisitor(SajamController c, FormPanel form, Posetilac? existing) =>
        c.PosetiociDao.UcitajSve().Any(p => p.Id != existing?.Id &&
            string.Equals(p.BrojClanskeKarte.Trim(), form.Get("karta"), StringComparison.OrdinalIgnoreCase))
            ? L.T("Broj članske karte već postoji.") : null;

    private static void SaveVisitor(SajamController c, FormPanel form, Posetilac? existing, Adresa? addr)
    {
        var visitor = new Posetilac
        {
            Id = existing?.Id ?? 0, Ime = form.Get("ime"), Prezime = form.Get("prezime"),
            DatumRodjenja = form.Date("datum"), Telefon = form.Get("telefon"), Email = form.Get("email"),
            BrojClanskeKarte = form.Get("karta"), TrenutnaGodinaClanstva = form.Int("godina"),
            Status = (StatusPosetioca)form.Int("status"), AdresaId = existing?.AdresaId ?? 0,
            ProsecnaOcenaRecenzija = existing?.ProsecnaOcenaRecenzija ?? 0
        };
        var address = ReadAddress(form, addr);
        if (existing == null) c.Unos.DodajPosetioca(visitor, address);
        else XmlTransakcija.Izvrsi(new[] { "Posetioci.xml", "Adrese.xml" }, () =>
        {
            if (!c.Izmena.IzmeniPosetioca(visitor) || !c.Izmena.IzmeniAdresu(address))
                throw new InvalidOperationException("Izmena nije sačuvana.");
            return true;
        });
    }

    public static bool Visitor(Window owner, SajamController c, Posetilac? existing = null)
    {
        var addr = existing == null ? null : c.AdreseDao.PronadjiPoId(existing.AdresaId);
        var d = new FormDialog(owner, existing == null ? "Dodaj posetioca" : "Izmeni posetioca",
            VisitorFields(existing, addr), form => ValidateVisitor(c, form, existing));
        return ShowAndSave(d, form => SaveVisitor(c, form, existing, addr));
    }

    private static FieldSpec[] BookFields(SajamController c, Knjiga? existing)
    {
        var fields = new List<FieldSpec>
        {
            F("isbn", "ISBN", "isbn", existing?.ISBN), F("naziv", "Naziv", value: existing?.Naziv),
            F("zanr", "Žanr", value: existing?.Zanr),
            F("godina", "Godina izdanja", "year", existing?.GodinaIzdanja ?? DateTime.Today.Year),
            F("cena", "Cena", "decimal", existing?.Cena ?? 0), F("strane", "Broj strana", "positive", existing?.BrojStrana ?? 100),
            F("izdavac", "Izdavač", "choice", existing?.IzdavacId, true, Publishers(c))
        };
        if (existing == null)
            fields.Add(F("autor", "Autori", "multi", null, true,
                c.AutoriDao.UcitajSve().Select(a => new SelectItem(a.Id, $"{a.Ime} {a.Prezime}")).ToList()));
        return fields.ToArray();
    }

    private static string? ValidateBook(SajamController c, FormPanel form, Knjiga? existing)
    {
        string isbn = IsbnPravila.Normalizuj(form.Get("isbn"));
        if (c.KnjigeDao.UcitajSve().Any(k => k.Id != existing?.Id && IsbnPravila.Normalizuj(k.ISBN) == isbn))
            return L.T("ISBN već postoji.");
        if (existing != null && existing.IzdavacId != form.Int("izdavac") && existing.IzdavacId is int oldId)
        {
            var chief = c.IzdavaciDao.PronadjiPoId(oldId)?.SefAutorId;
            if (chief.HasValue && c.AutoriKnjige(existing.Id).Any(a => a.Id == chief.Value) &&
                !c.KnjigeAutora(chief.Value).Any(k => k.Id != existing.Id && k.IzdavacId == oldId))
                return L.T("Promena izdavača bi ostavila šefa bez objavljene knjige.");
        }
        return null;
    }

    private static void SaveBook(SajamController c, FormPanel form, Knjiga? existing)
    {
        var book = new Knjiga
        {
            Id = existing?.Id ?? 0, ISBN = form.Get("isbn"), Naziv = form.Get("naziv"), Zanr = form.Get("zanr"),
            GodinaIzdanja = form.Int("godina"), Cena = form.Decimal("cena"), BrojStrana = form.Int("strane"),
            IzdavacId = form.Int("izdavac")
        };
        if (existing == null) c.Unos.DodajKnjigu(book, form.Int("izdavac"), form.Ids("autor"));
        else if (!c.PravilaKnjiga.IzmeniKnjigu(book)) throw new InvalidOperationException("Izmena nije sačuvana.");
    }

    public static bool Book(Window owner, SajamController c, Knjiga? existing = null)
    {
        if (existing == null && (c.AutoriDao.UcitajSve().Count == 0 || c.IzdavaciDao.UcitajSve().Count == 0))
            throw new InvalidOperationException("Najpre unesite bar jednog autora i izdavača.");
        var d = new FormDialog(owner, existing == null ? "Dodaj knjigu" : "Izmeni knjigu",
            BookFields(c, existing), form => ValidateBook(c, form, existing));
        return ShowAndSave(d, form => SaveBook(c, form, existing));
    }

    // Obavezna forma u prvom tabu dijaloga za izmenu (PDF 8.11).
    public static FormPanel EditForm(Window owner, SajamController c, IEntitet entity, Action saved)
    {
        FormPanel form;
        Action persist;
        if (entity is Autor a)
        {
            var address = c.AdreseDao.PronadjiPoId(a.AdresaId);
            form = new FormPanel(AuthorFields(a, address), f => ValidateAuthor(c, f, a));
            persist = () => SaveAuthor(c, form, a, address);
        }
        else if (entity is Posetilac p)
        {
            var address = c.AdreseDao.PronadjiPoId(p.AdresaId);
            form = new FormPanel(VisitorFields(p, address), f => ValidateVisitor(c, f, p));
            persist = () => SaveVisitor(c, form, p, address);
        }
        else if (entity is Knjiga k)
        {
            form = new FormPanel(BookFields(c, k), f => ValidateBook(c, f, k));
            persist = () => SaveBook(c, form, k);
        }
        else throw new ArgumentException("Nepoznat entitet.");
        form.Confirmed += () =>
        {
            try { persist(); saved(); }
            catch (Exception ex) { MessageBox.Show(owner, L.Error(ex), L.T("Sajam knjiga"), MessageBoxButton.OK, MessageBoxImage.Error); }
        };
        form.Cancelled += owner.Close;
        return form;
    }

    public static bool Publisher(Window owner,SajamController c,Izdavac? existing=null)
    {
        var d=new FormDialog(owner,existing==null?"Dodaj izdavača":"Izmeni izdavača",
            F("sifra","Šifra",value:existing?.Sifra),F("naziv","Naziv",value:existing?.Naziv));
        if(d.ShowDialog()!=true)return false;
        var i=new Izdavac{Id=existing?.Id??0,Sifra=d.Get("sifra"),Naziv=d.Get("naziv"),SefAutorId=existing?.SefAutorId};
        if(existing==null)c.Unos.DodajIzdavaca(i);else c.Izmena.IzmeniIzdavaca(i);
        return true;
    }
    public static bool Address(Window owner,SajamController c,Adresa? existing=null)
    {
        var d=new FormDialog(owner,existing==null?"Dodaj adresu":"Izmeni adresu",AddressFields(existing));
        if(d.ShowDialog()!=true)return false;
        c.SaveAddress(ReadAddress(d.Form,existing));return true;
    }
    public static bool PurchaseEdit(Window owner,SajamController c,Kupovina k)
    {
        var d=new FormDialog(owner,"Izmeni kupovinu",D("datum","Datum kupovine",k.DatumKupovine),
            F("ocena","Ocena","rating",k.Ocena),F("komentar","Komentar",value:k.Komentar,required:false));
        if(d.ShowDialog()!=true)return false;
        var copy=new Kupovina(k.PosetilacId,k.KnjigaId,d.Date("datum"),d.Int("ocena"),d.Get("komentar")){Id=k.Id};
        return c.Izmena.IzmeniKupovinu(copy);
    }
}
