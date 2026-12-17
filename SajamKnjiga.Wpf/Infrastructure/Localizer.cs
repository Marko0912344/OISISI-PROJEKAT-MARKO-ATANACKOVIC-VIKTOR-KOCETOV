using System;
using System.Collections.Generic;
namespace SajamKnjiga.Wpf.Infrastructure;
public static class L
{
    public static bool English { get; private set; }
    public static event Action? Changed;
    public static void SetEnglish(bool english) { English=english; Changed?.Invoke(); }
    private static readonly Dictionary<string,string> En = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Redovan"]="Regular",
        ["Očisti pretragu"]="Clear search",
        ["Ctrl+L — očisti"]="Ctrl+L — clear",
        ["Pretraga posetilaca: prezime; prezime, ime; ili karta, ime, prezime."]="Search visitors: last name; last name, first name; or card, first name, last name.",
        ["Pretraga autora: prezime ili prezime, ime."]="Search authors: last name or last name, first name.",
        ["Pretraga knjiga: deo naziva ili ISBN-a."]="Search books: part of title or ISBN.",
        ["Istorijska cena"]="Historical price",
        ["Istorijska cena je već evidentirana."]="Historical price has already been recorded.",
        ["Kupljene"]="Purchased",
        ["Želje"]="Wishlist",
        ["Trajno obrisati izabrani entitet?"]="Permanently delete the selected record?",
        ["Da li ste sigurni da želite da poništite kupovinu?"]="Are you sure you want to cancel the purchase?",
        ["Uvoz će zameniti postojeće podatke. Nastaviti?"]="Import will replace existing records. Continue?",
        ["Izaberite dve različite knjige."]="Choose two different books.",
        ["Najpre unesite bar jednog autora i izdavača."]="Add at least one author and publisher first.",
        ["Izmena nije sačuvana."]="The changes were not saved.",
        ["ISBN"]="ISBN",
        ["Informacije"]="Information",
        ["Najpre označite red."]="Select a row first.",
        ["R — redovan"]="R — regular",
        ["ISBN-10 ili ISBN-13 sa kontrolnom cifrom."]="ISBN-10 or ISBN-13 with a valid check digit.",
        ["Neispravno ili prazno polje"]="Invalid or missing field",
        ["Broj lične karte već postoji."]="ID card number already exists.",
        ["Broj članske karte već postoji."]="Membership card number already exists.",
        ["ISBN već postoji."]="ISBN already exists.",
        ["Šef izdavača mora imati najmanje pet godina iskustva."]="The publisher's chief must have at least five years of experience.",
        ["Promena izdavača bi ostavila šefa bez objavljene knjige."]="Changing the publisher would leave its chief without a published book.",
        ["Cena pri kupovini"]="Price at purchase",
        ["Nepoznata istorijska cena"]="Historical price unknown",
        ["Sajam knjiga"]="Book fair",
        ["Posetioci"]="Visitors",
        ["Autori"]="Authors",
        ["Knjige"]="Books",
        ["Izdavači"]="Publishers",
        ["Adrese"]="Addresses",
        ["Kupovine"]="Purchases",
        ["File"]="File",
        ["Novo"]="New",
        ["Sačuvaj"]="Save",
        ["Otvori"]="Open",
        ["Zatvori"]="Exit",
        ["Izmeni"]="Edit",
        ["Obriši"]="Delete",
        ["Pomoć"]="Help",
        ["O programu"]="About",
        ["Pretraga"]="Search",
        ["Pretraži"]="Search",
        ["Očisti"]="Clear",
        ["Osveži"]="Refresh",
        ["Prethodna"]="Previous",
        ["Sledeća"]="Next",
        ["Strana"]="Page",
        ["Jezik"]="Language",
        ["Srpski"]="Serbian",
        ["Engleski"]="English",
        ["Upiti"]="Queries",
        ["Rezultati"]="Results",
        ["Detalji"]="Details",
        ["Potvrdi"]="Confirm",
        ["Odustani"]="Cancel",
        ["Dodaj"]="Add",
        ["Ukloni"]="Remove",
        ["Ocena"]="Rating",
        ["Komentar"]="Comment",
        ["Datum kupovine"]="Purchase date",
        ["Ime"]="First name",
        ["Prezime"]="Last name",
        ["Telefon"]="Phone",
        ["Email"]="Email",
        ["Datum rođenja"]="Date of birth",
        ["Godine iskustva"]="Years of experience",
        ["Lična karta"]="ID card",
        ["Članska karta"]="Membership card",
        ["Godina članstva"]="Membership year",
        ["Status"]="Status",
        ["Prosečna ocena"]="Average rating",
        ["Adresa"]="Address",
        ["Ulica"]="Street",
        ["Broj"]="Number",
        ["Grad"]="City",
        ["Država"]="Country",
        ["Naziv"]="Title",
        ["Žanr"]="Genre",
        ["Cena"]="Price",
        ["Godina izdanja"]="Publication year",
        ["Broj strana"]="Number of pages",
        ["Izdavač"]="Publisher",
        ["Šifra"]="Code",
        ["Šef izdavača"]="Publisher's chief",
        ["Lista želja"]="Wishlist",
        ["Kupljene knjige"]="Purchased books",
        ["Kupi"]="Buy",
        ["Poništi kupovinu"]="Cancel purchase",
        ["Postavi šefa"]="Set chief",
        ["Dodaj autora"]="Add author",
        ["Ukloni autora"]="Remove author",
        ["Dodaj knjigu"]="Add book",
        ["Ukloni knjigu"]="Remove book",
        ["Knjige autora"]="Author's books",
        ["Autori knjige"]="Book's authors",
        ["Autori sa liste želja"]="Wishlist authors",
        ["Posetioci autora"]="Author's interested visitors",
        ["Poređenje dve knjige"]="Compare two books",
        ["Knjige izdavača"]="Publisher's books",
        ["Autori izdavača"]="Publisher's authors",
        ["Primeni"]="Apply",
        ["Odaberite"]="Select",
        ["Uvoz XML"]="Import XML",
        ["Izvoz XML"]="Export XML",
        ["Potrošnja"]="Total spending",
        ["Ukupno"]="Total",
        ["Nema podataka"]="No records",
        ["Obavezno polje"]="Required field",
        ["Brisanje"]="Delete",
        ["Da"]="Yes",
        ["Ne"]="No",
        ["Izmeni autora"]="Edit author",
        ["Dodaj posetioca"]="Add visitor",
        ["Izmeni posetioca"]="Edit visitor",
        ["Izmeni knjigu"]="Edit book",
        ["Dodaj izdavača"]="Add publisher",
        ["Izmeni izdavača"]="Edit publisher",
        ["Dodaj adresu"]="Add address",
        ["Izmeni adresu"]="Edit address",
        ["Izmeni kupovinu"]="Edit purchase",
        ["Kupovina"]="Purchase",
        ["Obe knjige na listi želja"]="Both books on wishlist",
        ["Kupili prvu, ali ne i drugu"]="Bought first, but not second"
    };
    // Poslovne greske iz Core-a ostaju srpske u Core-u, a prevode se na UI granici.
    public static string Error(Exception ex)
    {
        if (!English) return ex.Message;
        string message = ex.Message;
        if (En.TryGetValue(message, out var translated)) return translated;
        if (message.Contains("ISBN", StringComparison.OrdinalIgnoreCase)) return "Invalid or duplicate ISBN.";
        if (message.Contains("sef", StringComparison.OrdinalIgnoreCase)) return "Operation violates the publisher chief's eligibility or book assignment.";
        if (message.Contains("pretraga", StringComparison.OrdinalIgnoreCase)) return "Invalid search. Check the comma-separated search criteria.";
        if (message.Contains("adresa", StringComparison.OrdinalIgnoreCase)) return "Invalid or referenced address.";
        if (message.Contains("ocena", StringComparison.OrdinalIgnoreCase)) return "Rating must be between 1 and 5.";
        if (message.Contains("datum", StringComparison.OrdinalIgnoreCase)) return "Invalid date.";
        if (message.Contains("vec postoji", StringComparison.OrdinalIgnoreCase) || message.Contains("vec pripada", StringComparison.OrdinalIgnoreCase)) return "A record with this unique value already exists.";
        if (message.Contains("ne postoji", StringComparison.OrdinalIgnoreCase)) return "The selected or referenced record does not exist.";
        System.Diagnostics.Debug.WriteLine(ex);
        return "The operation could not be completed. Check the data and try again.";
    }
    public static string T(string sr) => English && En.TryGetValue(sr,out var e) ? e : sr;
}
