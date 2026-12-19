using System;
using System.Collections.Generic;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.Wpf.Controllers;

// Adapter: WPF kolone koriste nazive svojstava, Core koristi kriterijume upita.
public static class QueryEngine
{
    public static bool MatchVisitor(Posetilac p, string query)
    {
        try { return KatalogUpitiService.FiltrirajPosetioce(new[] { p }, query).Count > 0; }
        catch (ArgumentException) { return false; }
    }

    public static bool MatchAuthor(Autor a, string query)
    {
        try { return KatalogUpitiService.FiltrirajAutore(new[] { a }, query).Count > 0; }
        catch (ArgumentException) { return false; }
    }

    public static bool MatchBook(Knjiga k, string query) =>
        KatalogUpitiService.FiltrirajKnjige(new[] { k }, query).Count > 0;

    public static List<Posetilac> Visitors(IEnumerable<Posetilac> data, string query, string key, bool desc)
    {
        string field = key switch
        {
            "BrojClanskeKarte" => "karta", "TrenutnaGodinaClanstva" => "godina",
            "ProsecnaOcenaRecenzija" => "ocena", _ => key
        };
        return KatalogUpitiService.SortirajPosetioce(KatalogUpitiService.FiltrirajPosetioce(data, query), field, desc);
    }

    public static List<Autor> Authors(IEnumerable<Autor> data, string query, string key, bool desc) =>
        KatalogUpitiService.SortirajAutore(KatalogUpitiService.FiltrirajAutore(data, query), key, desc);

    public static List<Knjiga> Books(IEnumerable<Knjiga> data, string query, string key, bool desc) =>
        KatalogUpitiService.SortirajKnjige(KatalogUpitiService.FiltrirajKnjige(data, query),
            key == "GodinaIzdanja" ? "godina" : key, desc);
}
