# K3-Projektinlamning

**Skapad:** `📆 2026-12-02`\
**Avslutad:** `📆 2027-02-02`\
**Utvecklad av:**
[`etc-ludwig`](https://github.com/etc-ludwig) 
[`Jaktlund96`](https://github.com/Jaktlund96) 
[`karja1337`](https://github.com/karja1337) 
[`oliboh`](https://github.com/oliboh)
[`Lianyoou`](https://github.com/Lianyoou)

> [!WARNING]
> README är under konstruktion. Ingen engelsk README finns ännu.

<!-- ## Innehållsförteckning -->

## Logg - 18/12-26
**Vad fungerar faktiskt idag, och vad visade kontrollerna?**
- Första versionen av sökfunktionen är färdig.
- Kontrollerna visar att söka på endast produktnamn, endast kategori, endast storlek, alla tre argument, tomt "sökfält" som visar alla resultat, och en sökning med inga träffar (utskriftstester finns i `Program.cs`, Rad 94-106).

**Vad är påbörjat men inte klart? Vilka hinder eller beslut återstår?**
- En record, `ProductSummary`, som kan presentera all information utan att skicka hela objektet eller orelevant data. Koden är skriven men ej ännu pushat/implementerat.

**Vilket är nästa lilla steg mot katalog → detaljvy → formulär → servervalidering → databas → bekräftelse?**
- Planera ut katalogens funktioner och fortsatt arbete enligt uppdragen.

**Hur ser teamet till att alla under kursen får spårbara bidrag till C#-kod, tester, en egen red–green–refactor-cykel och mänsklig kodgranskning?**
- Vi turas om med vem som skriver kod och vem som granskar så alla har spårbara bidrag genom commit-historiken.

---

## Projektets syfte och målgrupp
En förening behöver en katalog över utrustning och ett sätt att ta emot låneförfrågningar.

## Projektets beroenden
### Ramverk
- .NET 10.0 SDK (eller nyare)

## Tekniker
- **Git & Github** - Versionshantering.

## Git-arbetsflöde
Teamet har arbetat efter Github Flow.

- Skapa ny branch från `main`.
- Gör små och tydliga commits på nya branchen.
- Öppna Pull Request.
- Genomför minst en kodgranskning av annan teammedlem.
- Approve och merge till `main`.

## [Kanban-Tavla](https://github.com/users/Jaktlund96/projects/2)
Klicka på rubriken ovan för att se teamets Kanban-tavla.

## Mappstruktur
```
K3-Projektinlamning
    ├─── docs
    │    └───Database-models
    └─── Resurskollen
```
---
### [&#8593; Tillbaka till topp &#8593;](README.md#k3-projektinlamning)