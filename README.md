# Sajam knjiga — OISISI

C# / .NET 10 / WPF, MVC organizacija, XML perzistencija.

## Pokretanje na Windowsu

1. Klonirajte repozitorijum ili raspakujte arhivu u novi folder (ne preko prethodne KT1 kopije).
2. Otvorite `SajamKnjigaBeta.slnx` u Visual Studio verziji koja podržava .NET 10. Instalirajte workload **.NET desktop development** i .NET 10 SDK.
3. Rebuild Solution. Kao Startup Project izaberite `SajamKnjiga.Wpf` pa F5.
4. Za demonstraciju odaberite File → Uvoz XML i `DemoPodaci/DEMO_SajamKnjiga.xml` (mali paket) ili `DEMO_SajamKnjiga_VELIKI.xml` (paginacija i upiti). Uvoz zamenjuje radne podatke. Ne uvozite preko podataka koje želite sačuvati. Prvo izvezite rezervnu kopiju.
5. Testovi: iz root foldera pokrenite `dotnet run --project SajamKnjiga.SmokeTests` i `dotnet run --project SajamKnjiga.SpecTests`. Ili pokrenite `Proveri-Projekat.ps1` iz PowerShell-a. Testni projekti rade u svojim output folderima i brišu samo svoje testne podatke.

## Struktura

- `SajamKnjiga.Core` — modeli, generički DAO, XML skladište/transakcije, servisi.
- `SajamKnjiga.Wpf` — Views (glavni prozor i modalni dijalozi), Controllers (pristup Core-u), Infrastructure (lokalizacija).
- `SajamKnjiga.Console` — funkcionalni interfejs iz KT1.
- `SajamKnjiga.SmokeTests`, `SajamKnjiga.SpecTests` — izvršni testni projekti.
- `DemoPodaci` — dva primerka kompletnog XML paketa. Ne sadrže podatke koje je korisnik lokalno unosio.

Radni XML se nalazi u `Data` pored izvršne datoteke. WPF, Console i testni projekti imaju zasebne radne foldere. Razmena između njih je izvoz/uvoz XML paketa. Nema automatskog prepisivanja postojećih radnih podataka. Izmene se odmah serijalizuju; Save pravi i rezervni izvoz.

## Članovi tima i doprinosi

- Viktor Kočetov (Student 2, VikiK412): priprema i integracija Core dorada, WPF osnove, glavnog prozora, toolbar-a, tabela, pretrage, upita i operacija nad vezama; pokretanje i provera WPF verzije.
- Marko Atanacković (Student 1, Marko0912344): integracija pripremljenih formi, detalja entiteta i upravljanja izdavačima (PR #2), uključivanje WPF projekta u soluciju (PR #3).
- Zajednički: priprema za odbranu i integracija sistema. U pripremi koda, paketa i dokumentacije korišćena je asistencija ChatGPT-a. Navedene Git aktivnosti opisuju integraciju, a ne isključivo autorstvo svih pojedinačnih implementacija.

## Kontrola pre predaje

Proveriti svih 32 funkcionalnosti iz specifikacije, posebno 8.5–8.11 za KT2. Pokrenuti Build, oba testna projekta i ručne WPF scenarije na Windowsu. 
