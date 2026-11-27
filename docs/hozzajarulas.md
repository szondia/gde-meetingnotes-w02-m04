# Saját módosítások és hozzájárulás

A kiinduló állapot: a tanári kiadás (2026.11.16) – lásd az első commitot a `main` ágon.

| # | Név | Neptun | GitHub | Elkészített rész | Módosított / új fájlok |
|---|---|---|---|---|---|
| 1 | Szondi Ákos | VD85Z8 | @szondia | W02 backend: `Tags`/`MeetingTags` tábla és `/api/tags` CRUD (GET/POST/PUT/DELETE), tulajdonos-ellenőrzés, duplikáció tiltása (409), névvalidáció, címke hozzárendelése/levétele megbeszéléshez, szűrés címkére. Emellett: hangfeltöltés Content-Type hibajavítás, `CreatedAtUtc` UTC-jelölés javítása, fejlesztői teszt-adat szkript, README telepítési/API-doksi, W02 tesztdokumentáció és képernyőképek. | `api/MeetingNotesAPI/Controllers/TagsController.cs` (új)<br>`api/MeetingNotesAPI/Controllers/MeetingsController.cs`<br>`api/MeetingNotesAPI/Identity/Tag.cs` (új)<br>`api/MeetingNotesAPI/Identity/MeetingTag.cs` (új)<br>`api/MeetingNotesAPI/Identity/MeetingNotesAuthDbContext.cs`<br>`api/MeetingNotesAPI/Program.cs`<br>`api/MeetingNotesAPI/MeetingNotesAPI.csproj`<br>`api/MeetingNotesAPI/scripts/dev_seed_meetings.ps1` (új)<br>`api/MeetingNotesAPI/scripts/dev_seed_meetings.py` (új)<br>`api/MeetingNotesAPI/README_HU.md`<br>`README.md`<br>`docs/tesztek.md` (új)<br>`docs/kepek/*.jpg` (10 kép) |
| 2 | Nagy Gábor | D15MSW | @NagyGabor87 | | |
| 3 | Maurer Patrik | MMZX7Z | @nukucsiki | Android (Kotlin) – naptárintegráció: megbeszélések hozzáadása a telefon naptárához Calendar Intent használatával. Kézi megbeszéléslétrehozó felület kialakítása (cím, kezdési és befejezési időpont, opcionális megjegyzés). Beépített dátum- és időválasztó (DatePickerDialog, TimePickerDialog), automatikus időpontkitöltés, ISO 8601 dátumkonverzió, Europe/Budapest időzóna és téli-nyári időszámítás kezelése. Kötelező mezők validálása, időpontok ellenőrzése, hiányzó naptáralkalmazás hibakezelése. Naptárintegrációs tesztgomb létrehozása az oktatói ellenőrzéshez. Android-emulátoron végzett tesztelés, Google Naptárba történő sikeres eseményátadás és mentés. | app/src/main/java/hu/omegacode/meetingnotes/MainActivity.kt |
| 4 | Debreceni Péter | D67OJV | @thesputy | | |

> Mindenki a saját sorát tölti ki a fejlesztés végén (12.07-ig).
