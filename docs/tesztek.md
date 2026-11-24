# W02 – Egyéni címkék: kötelező tesztek

A tesztek a `backend` ágon futó `MeetingNotesAPI`-val (`http://localhost:5200`) készültek,
a Swagger UI-n (`/swagger`) keresztül, bejelentkezett SQLite-felhasználóval.

## 1. teszt – Új címke újraindítás után is megmarad

**Lépések:**
1. Bejelentkezés, majd `POST /api/tags` egy új címkével (pl. `"Projekt"`).
2. `GET /api/tags` — a címke szerepel a listában.
3. Az API-folyamat leállítása és újraindítása (`dotnet run`).
4. `GET /api/tags` újra, ugyanazzal a felhasználóval bejelentkezve.

**Elvárt eredmény:** a címke az újraindítás után is megjelenik a listában, változatlan adatokkal.

**Kapott eredmény:** ✅ megfelelt. A címke megmaradt, a `time` mező helyesen `Z` (UTC) jelöléssel
tér vissza (lásd a kapcsolódó javítást: a `CreatedAtUtc` `DateTimeKind`-ja SQLite-ból visszaolvasva
korábban elveszett, ez javítva lett).

**Képek:** [újraindítás előtt](kepek/06_cimkelista_ujrainditas_elott.jpg) ·
[újraindítás után](kepek/07_ujrainditas_utan_megmaradt.jpg)

## 2. teszt – Azonos címke kétszer mentve nem duplikálódik

**Lépések:**
1. `POST /api/tags` `{"name": "oktatás"}` — sikeres létrehozás.
2. Ugyanaz a név, más kis/nagybetűvel (`"Oktatás"`) még egyszer elküldve.

**Elvárt eredmény:** a második kérés nem hoz létre új sort, hibát jelez vissza.

**Kapott eredmény:** ✅ megfelelt — *ez a dokumentált hibás működési eset*: a második kérés
`409 Conflict`-ot ad, a válasz tartalmazza a már létező címke `id`-ját és nevét. A `GET /api/tags`
egyetlen sort mutat, nincs duplikáció.

**Képek:** [létrehozás, 201](kepek/03_cimke_letrehozas_201.jpg) ·
[duplikáció tiltva, 409](kepek/04_duplikacio_tiltva_409.jpg)

## 3. teszt – Más felhasználó címkéjét nem lehet módosítani

**Lépések:**
1. „A” felhasználó létrehoz egy címkét.
2. „B” felhasználó (másik fiók) bejelentkezik, és megpróbálja átnevezni (`PUT`), illetve törölni
   (`DELETE`) „A” felhasználó címkéjét, annak ismert `id`-jával.

**Elvárt eredmény:** „B” felhasználó egyik művelete sem sikerülhet, a címke nem változhat.

**Kapott eredmény:** ✅ megfelelt. Mindkét kérés `403 Forbidden`-t ad
(`{"error": "Ez nem a saját címkéd."}`), a címke „A” felhasználónál változatlan marad.

**Képek:** [„B” bejelentkezve](kepek/08_masik_felhasznalo_bejelentkezve.jpg) ·
[átnevezés elutasítva, 403](kepek/09_masik_cimkeje_modositas_403.jpg) ·
[törlés elutasítva, 403](kepek/10_masik_cimkeje_torles_403.jpg)

## Egyéb képek

- [`GET`/`POST`/`PUT`/`DELETE` `/api/tags` végpontok áttekintése](kepek/01_swagger_tags_vegpontok.jpg)
- [Megbeszéléshez rendelő végpontok áttekintése](kepek/02_swagger_hozzarendeles_vegpontok.jpg)
- [Címke hozzárendelése megbeszéléshez, 200](kepek/05_hozzarendeles_200.jpg)
