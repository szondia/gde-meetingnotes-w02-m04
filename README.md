# GDE beadandó – Omega Meeting Notes bővítése

> **Webalkalmazás-fejlesztés (WEBALK-T-LA60)** + **Mobilalkalmazás-fejlesztés (MOBILA-T-LA60)**
> A kiadott Omega Meeting Notes rendszert bővítjük egy-egy **új** funkcióval.

## 🎯 A feladat

| Tárgy | Kód | Új funkció | Röviden |
|---|---|---|---|
| 🌐 Web | **W02** | Egyéni címkék és kategóriák | Címkék (pl. *oktatás, projekt*) létrehozása, megbeszélésekhez rendelése, szűrés rájuk. |
| 📱 Mobil | **M04** | Megbeszélés felvétele a telefon naptárába | Egy gomb → megnyílik az Android naptár, kitöltött eseménnyel. A felhasználó menti. |

### ✅ Kötelező tesztek

**W02 – web**
- [ ] Új címke újraindítás után is megmarad
- [ ] Azonos címke kétszer mentve nem duplikálódik
- [ ] Más felhasználó címkéje nem módosítható (403)

**M04 – mobil**
- [ ] A megbeszélés jó időponttal jelenik meg a naptár űrlapján
- [ ] Időzóna és éjfél közeli időpont helyes
- [ ] Naptárapp hiányakor érthető üzenet

## 👥 Csapat és kiosztás

| # | Név | GitHub | Szerep | Web (W02) | Mobil (M04) |
|---|---|---|---|---|---|
| 1 | Szondi Ákos | @szondia | ⚙️ Backend | DB-táblák, `/api/tags` CRUD, jogosultság, validáció | UTC → helyi idő átváltás |
| 2 | Nagy Gábor | @NagyGabor87 | 🎨 Web felület | Címkekezelő oldal, hozzárendelés, szűrés, hibaüzenetek | Üzenetszövegek, dátumformátum |
| 3 | Maurer Patrik | @nukucsiki | 📱 Android | – | Naptár gomb, Calendar Intent, hibaesetek |
| 4 | Debreceni Péter | @thesputy | 🧪 Teszt & Doksi | Tesztek, README | Tesztek emulátoron, leadás |

> Mindenki készít egy **saját Elevator Speech videót** (1–2 perc): cél → működő eredmény → **saját részem**.

## 📅 Határidők

| Dátum | Mérföldkő |
|---|---|
| 11.28 (szo) | 1. közös integráció |
| 12.03 (cs) | Belső demo |
| **12.07 (h)** | **🚩 Minden kész – kódbefagyasztás** |
| 12.11 (p) | Utolsó javítás |
| **12.12 (szo)** | **📨 Leadás** (hivatalos határidő: 12.13) |

Feladatok követése: **[Project tábla](https://github.com/users/szondia/projects/4)**

## 📁 Mappák

| Mappa | Tartalom | Felelős |
|---|---|---|
| `api/` | MeetingNotesAPI (.NET 10) | Ákos |
| `web/` | HTML5 webkliens | Gábor |
| `android/` | Kotlin Android app | Patrik |
| `omegaai/` | AI-szolgáltatás (nem módosítjuk) | – |
| `docs/` | Terv, tesztek, képek, [hozzájárulás](docs/hozzajarulas.md) | Péter |

> 🔐 A titkos beállítások (`api/MeetingNotesAPI/private/`) **nincsenek** a repóban. Mindenki a `private.example/` mintából hozza létre a sajátját.

## 🔀 Munkaszabályok

- Saját ágon dolgozz: `backend`, `web-ui`, `android`, `docs`
- `main`-be csak **működő** kód kerül (Pull Request)
- ❌ **Tilos** a repóba: jelszó, API-kulcs, valódi hangfelvétel, személyes adat
- 1 óránál tovább ne ragadj le – írj a Discordra

## 📦 Leadandók

- [ ] Teljes, fordítható forráskód
- [ ] README: telepítés, indítás, API-konfiguráció, tesztelés, programverziók
- [ ] Tárgyanként min. 3 dokumentált teszt
- [ ] 2–4 képernyőkép tárgyanként
- [ ] Saját módosítások összefoglalója
- [ ] 4 × Elevator Speech videó

## 🛠️ Telepítés és indítás

> Ez a szakasz a backend (API) és a HTML5 webkliens helyi indítását írja le. Az Android rész
> telepítését lásd az `android/README_HU.md`-ben.

### Szükséges programverziók
- **.NET 10 SDK** — a `api/MeetingNotesAPI/MeetingNotesAPI.csproj` `net10.0`-t céloz. Ellenőrzés: `dotnet --list-sdks`.
- **Python 3** — a fejlesztői teszt-adat szkripthez (`scripts/dev_seed_meetings.ps1`) és a webkliens helyi kiszolgálásához (`python -m http.server`). Ezen a gépen Python 3.12-vel tesztelve.

### 1. Titkos beállítások (`private/`)
Az `api/MeetingNotesAPI/private/` mappa nincs a repóban, és az API maga létrehozza induláskor
(SQLite adatbázis, Data Protection kulcsok). Az `appsettings.json` alapértelmezésével (OmegaAI
nélkül, regisztráció kikapcsolva) az API saját `private/` beállítás nélkül is elindul. Ha saját
OmegaAI API-kulcsot szeretnél megadni:
```
copy api\MeetingNotesAPI\private.example\meetingnotes.secrets.example.json api\MeetingNotesAPI\private\meetingnotes.secrets.json
```
és töltsd ki benne a `MeetingNotes:OmegaAi:ApiKey` mezőt.

### 2. API indítása
```
cd api/MeetingNotesAPI
dotnet run --urls http://localhost:5200
```
(A `Properties/launchSettings.json` már ezt a portot állítja be, tehát önmagában a `dotnet run`
is ezen a címen indul.) Életjel: `http://localhost:5200/api/health/live`. API-dokumentáció
(Swagger): `http://localhost:5200/swagger`.

### 3. Webkliens indítása
```
cd web
python -m http.server 5500 --bind 127.0.0.1
```
majd nyisd meg: `http://localhost:5500`. (Vagy futtasd a `web/START_HTML5.bat`-ot.)

### 4. Felhasználó létrehozása
A regisztráció alapból ki van kapcsolva (`RegistrationEnabled: false`). Új SQLite-felhasználót
az `api/MeetingNotesAPI` mappából futtatott `09_UJ_FELHASZNALO.bat` hoz létre (interaktívan kéri
az e-mail-címet és a jelszót).

### 5. Teszt-adat (fejlesztői gépen, OmegaAI nélkül)
A W02 (egyéni címkék) funkció kipróbálásához nem kell az OmegaAI-t telepíteni. Helyette:
```
cd api/MeetingNotesAPI
powershell -File scripts\dev_seed_meetings.ps1 -OwnerEmail "sajat@email.cim"
```
Ez beszúr 6+2 kitalált "TESZT – " megbeszélést a saját és egy másik teszt-felhasználóhoz,
automatikus adatbázis-mentéssel. **Csak fejlesztői gépen futtatható.**
