using System;
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Persistence;
using SajamKnjiga.Core.Services;
namespace SajamKnjiga.Wpf.Controllers;
/// <summary>Kontroler povezuje WPF prikaze sa postojecim Core servisima.</summary>
public sealed class SajamController
{
    public readonly XmlDao<Autor> AutoriDao=new("Autori.xml");
    public readonly XmlDao<Knjiga> KnjigeDao=new("Knjige.xml");
    public readonly XmlDao<Posetilac> PosetiociDao=new("Posetioci.xml");
    public readonly XmlDao<Izdavac> IzdavaciDao=new("Izdavaci.xml");
    public readonly XmlDao<Adresa> AdreseDao=new("Adrese.xml");
    public readonly XmlDao<Kupovina> KupovineDao=new("Kupovine.xml");
    public readonly XmlStorage<StavkaListeZelja> Zelje=new("StavkeListeZelja.xml");
    public readonly XmlStorage<AutorKnjiga> Veze=new("AutorKnjiga.xml");
    public readonly KatalogUnosService Unos=new();
    public readonly KatalogIzmenaService Izmena=new();
    public readonly KnjigaPravilaService PravilaKnjiga=new();
    public readonly KontrolisanoBrisanjeService Brisanje=new();
    public readonly PosetilacService PosetiociService=new();
    public readonly AutorKnjigaService AutorKnjiga=new();
    public readonly IzdavacService IzdavaciService=new();
    public readonly RazmenaPodatakaService Razmena=new();
    public List<Autor> Autori() => AutorKnjiga.UcitajPovezanePodatke().Autori;
    public List<Knjiga> Knjige() => AutorKnjiga.UcitajPovezanePodatke().Knjige;
    public List<Posetilac> Posetioci() => PosetiociService.UcitajPovezanePodatke().Posetioci;
    public List<Izdavac> Izdavaci() => IzdavaciService.UcitajPovezanePodatke();
    public List<Adresa> Adrese() => AdreseDao.UcitajSve();
    public List<Kupovina> Kupovine() => PosetiociService.UcitajPovezanePodatke().Kupovine;
    public List<Knjiga> ZeljePosetioca(int id)
    {
        var result = Posetioci().FirstOrDefault(p => p.Id == id)?.ListaZelja ?? new List<Knjiga>();
        var publishers = IzdavaciDao.UcitajSve().ToDictionary(i => i.Id);
        foreach (var k in result)
            if (k.IzdavacId is int publisherId && publishers.TryGetValue(publisherId, out var publisher)) k.Izdavac = publisher;
        return result;
    }
    public List<Kupovina> KupovinePosetioca(int id) => PosetiociService.UcitajPovezanePodatke().Kupovine.Where(x=>x.PosetilacId==id).ToList();
    public readonly KatalogUpitiService Upiti = new();

    public List<Knjiga> KnjigeAutora(int id) => Upiti.KnjigeAutora(id);
    public List<Autor> AutoriKnjige(int id) => Knjige().FirstOrDefault(k => k.Id == id)?.Autori ?? new();
    public List<Autor> AutoriZelja(int visitorId) => Upiti.AutoriKojePosetilacZeli(visitorId);

    // Rezultati Core upita sadrze ID adrese; prikaz dopunjujemo povezanim objektom.
    private List<Posetilac> SaAdresama(List<Posetilac> rezultat)
    {
        var adrese = Adrese().ToDictionary(a => a.Id);
        foreach (var p in rezultat)
            if (adrese.TryGetValue(p.AdresaId, out var a)) p.Adresa = a;
        return rezultat;
    }

    public List<Posetilac> PosetiociAutora(int authorId) => SaAdresama(Upiti.PosetiociKojiZeleAutora(authorId));
    public List<Posetilac> UporediZelje(int first, int second) => SaAdresama(Upiti.UporediDveKnjige(first, second).ObeNaListiZelja);
    public List<Posetilac> KupioPrvuNeDrugu(int first, int second) => SaAdresama(Upiti.UporediDveKnjige(first, second).KupiliPrvuNeDrugu);
    public List<Knjiga> KnjigeIzdavaca(int publisherId) => Upiti.KnjigeIzdavaca(publisherId);
    public List<Autor> AutoriIzdavaca(int publisherId) => Upiti.AutoriIzdavaca(publisherId);

    public bool Delete(string type,int id) => type switch
    {
        "Autor"=>Brisanje.ObrisiAutora(id),"Knjiga"=>Brisanje.ObrisiKnjigu(id),
        "Posetilac"=>Brisanje.ObrisiPosetioca(id),"Izdavac"=>Brisanje.ObrisiIzdavaca(id),
        "Adresa"=>Brisanje.ObrisiAdresu(id), _=>throw new ArgumentException("Unknown entity")
    };
    public void SaveAddress(Adresa a)
    {
        if(a.Id==0)Unos.DodajAdresu(a); else Izmena.IzmeniAdresu(a);
    }
}
