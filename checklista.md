# Komplettering kundmöte 1
## Bokning
- [ ] Detta är den mest **kritisk funktionen**, prioriterad över t ex lojalitetspoäng
- [X] Öppettider för alla restauranger: 10:30–23:00, bordsbokningar möjliga från kl. 16:00.
- [X] Tvåtimmarsslottar för sittningar
- [ ] Av- och ombokningar sker via telefon eller på plats i restauranger
- [X] Möjlighet att som service kunna boka på annan restaurang om det t ex är fullbokat
eller fel restaurang kontaktats
- [X] Status på bord: Ledigt, bokat, aktivt, betalt. Betalt och ledigt kan upplevas som samma
status men är viktiga att ha koll på så att man aktivt säkerställt att bordet är betalt.
- [ ] Hemmarestaurang kopplat till kund önskvärt.
- [X] Hemmarestaurang samt region kopplat till anställda

## Kund- & lojalitetshantering
- [ ] Kunduppgifter: namn, telefon, e-post, region, lojalitetsnivå samt ett unikt kundnummer. *Personnummer ej nödvändigt*.
- **Lojalitetsprogram**:
  - [ ] Brons (start), Silver (40 p), Guld (75 p).
  - [ ] Poäng: lunch = 10, middag = 15, avhämtning = 10.
  - [ ] Poängen kan sparas >100. När poängh används minskas potten med det antal beställningar som görs (har tex en kund 300 poäng och har två middagar att betala räknas 200 p av och 100 kvarstår.
  - [ ] Förmåner: högre nivå prioriteras i kö vid fullbokning.
- [ ] Poäng kan användas endast på grundmenyn, ej på alkohol.
- [ ] Automatiskt medlemskap vid registrerad e-postadress. Anges ingen epostadress skall poäng inte räknas för kunden

## Beställning & försäljning
- [ ] Idag noteras beställningar vid bordet på block och ett papper ges till köket, i framtiden görs det troligen på samma sätt vid bordet men skall registreras i systemet när hela bordet är beställt.
- [ ] Servitörer/säljare ska kunna registrera sin försäljning (bl a för att koppla till dricks och försäljningsstatistik).
- [ ] När beställning matas in i systemet skapas bong till köket som PDF och skrivs ut i köket. Köket hantera sedan detta manuellt som tidigare.
- [ ] Kassahantering sker separat i befintlig kassa. Ny kassamodul kan införas i version 2.
- [ ] Betalning markeras som ”betald” i systemet, men själva betalningen sker i kassan.

## Användare & roller
- **Roller**:
  - [X] Servitör/säljare (samma roll)
  - [ ] Admin (hanterar menyer, grunduppgifter, kan ta bort kunder)
  - [ ] Restaurangchef (tillgång till statistik, ej bokningar)
  - [ ] VD (samlad statistik över hela organisationer (*totaler på minst/mest sålda rätter*) PDF mailas)
- [X] Alla användare ska ha egen inloggning.
- [X] Effektivt skifte mellan olika servitörer krävs så att det inte blir fördröjning när de skall mata in sina beställningar.
- [X] Admin ska logga in separat för att ta bort kunder

## Inloggning & säkerhet
- [X] Krav: snabbt och säkert, ej långsamma inloggningstider
- [ ] Tvåfaktorsautentisering önskvärd men inte i första versionen.
- [X] Grundläggande säkerhet räcker i början, utbyggbart snarare.
- [X] Säkerhet enligt best practice, rimlig nivå utifrån informationsvärdet.

## Statistik & rapportering
- **Statistikfunktioner**:
  - [ ] Antal bokningar/bord/gäster per personal och restaurang.
  - [ ] Menyförsäljning hela menyer per restaurang (mest/minst, mat vs alkohol separat)
  - [ ] Försäljning av grundmenyer (gemensamt)
  - [ ] Periodval (vecka/månad)
  - [ ] Visualisering: diagram och trender, inte bara siffror
- [ ] Logging: alla ändringar i systemet ska loggas till en textfil (t.ex med datum, personalID, modul, händelse) så att spårbarhet finns över ändringar som skett i systemet.
- [ ] Restaurangchef kan få statistiken som PDF eller direkt i systemet via egen vy i systemet. Vid fallet att PDF-filer skapas skall det kunna schemaläggas så att statistik är tillgänglig 15:00, 20:00 och 23:00. Filen skall mailas till restaurangchef@restonation.se
- [ ] Bokföringsfil: En CSV eller JSON-fil skall skapas med dagssummor som stäms av mot kassa. Filen skall skickas till ekonomi@restonation.se

## Marknad & kommunikation
- [ ] Marknadsavdelningen behöver regelbundet få e-postlistor (CSV/kommaseparerad fil)
- [ ] Önskar information även om lojalitetsnivåer, region och hemmarestaurang för riktade kampanjer.
- [ ] Inget behov av egen inloggning för marknad.
- [ ] Utskick av erbjudanden görs utanför systemet av marknad.

## Utkörning & avhämtning
- [ ] Utkörning sker via manuell kontakt med utkörare (ingen större förändring just nu)
- [ ] Avhämtning ska också kunna registreras och ge poäng.

## Systemkrav & framtida utveckling
- Systemet ska vara förberett för: 
  - [ ] Onlinebokning (version 2).
  - [ ] Kassamodul (version 2, planerat 2027).
  - [ ] Lager-, inköp- och svinnhantering (version 2).
- [ ] Systemet ska inte störa personalens arbete eller sänka servicekvalitet.
- [ ] Enkel grafisk profil finns och ska användas. (bifogas)
- [ ] GDPR: skall följas (kunddatahantering).
- [ ] Inga backuper nödvändiga, detta sköts av molnleverantör

# Komplettering kundmöte 2
- [ ] Det är möjligt att beställa take away hela dagen.
- [ ] RestoNation har öppet alla dagar i veckan, 365 dagar om året
- [ ] Det skall vara möjligt att boka bord max 3 månader framåt i tiden
- [ ] Även namn behöver vara med i informationen om kunder som skickas till marknad.
- [ ] Restaurangchefer skall bara se sin egen statistik
- [ ] Ett textfält behöver finnas på bokningen för att notera ev. specialkost eller annan information om bokningen.
- [ ] Catering är samma som avhämtning eller utkörning. Vi har ingen personal som kan följa med ut och t ex sköta servering. Det är avhämtning i restaurangen eller utkörning med någon kurir som kallas catering
- [ ] Ur ett säkerhetsperspektiv är det bra om man som användare bli utloggad efter en tidsperiod av inaktivitet. 
- [ ] RestoNations grafiska profil skall används så länge den inte motverkar användbarhet/kontrast/tydlighet i systemet. Dokumentera avvikelser och motivera avvikelsen.
- [ ] Om en kund har ett gammalt stämpelkort med stämplar på skall dessa gå att mata in i systemet manuellt. Man får 10 poäng för varje stämpel på de gamla korten.
- [ ] Det är bra om alla personal har en ”hemmarestaurang” som de tillhör så de automatiskt loggas in med den som ”förval”.
- [ ] Hela menyn skall ingå i statistik för mest/minst sålda, även lokalt tillagda rätter skall vara med i statistiken