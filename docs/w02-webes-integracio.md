# W02 – Egyéni címkék: backend–webes integrációs leírás

Ez a dokumentum a `web/` HTML5 kliens (Nagy Gábor) és a `api/MeetingNotesAPI` backend (Szondi
Ákos) közötti W02-es (egyéni címkék) integrációt írja le: hogyan hitelesítsen a kliens, milyen
kérés/válasz formátumra számítson, és mit kell a felületen megvalósítani a kiírás szerint.

## 0. Indítás (ha a `web-ui` ágról dolgozol)

Hogy a `backend` ág API-kódja (W02 végpontok) nálad is meglegyen:
```
git pull
git checkout web-ui
git merge backend
```

## 1. Hitelesítés (cookie + CSRF)

A backend HttpOnly süti alapú munkamenetet ad, és minden módosító (`POST`/`PUT`/`DELETE`)
kéréshez CSRF-tokent igényel (`X-CSRF-TOKEN` fejléc). Ezt a `web/js/app.js`-ben **már meglévő**
`api()` függvény automatikusan kezeli, külön teendő nincs:

```js
// web/js/app.js – meglévő, változatlan kód
async function ensureCsrf() {
  if (csrfToken) return csrfToken;
  const response = await fetch(apiUrl('/auth/csrf'), {credentials:'include', cache:'no-store'});
  csrfToken = (await response.json()).csrfToken;
  return csrfToken;
}
async function api(path, options = {}) {
  const method = (options.method || 'GET').toUpperCase();
  const headers = {...(options.headers || {})};
  if (!['GET','HEAD','OPTIONS'].includes(method)) headers['X-CSRF-TOKEN'] = await ensureCsrf();
  const response = await fetch(apiUrl(path), {credentials:'include', cache:'no-store', ...options, headers});
  // ...
}
const json = (path, body, method='POST') =>
  api(path, {method, headers:{'Content-Type':'application/json'}, body:JSON.stringify(body)});
```

A címke-végpontokhoz tehát elég ugyanezt az `api()`/`json()` párost hívni, pl.:

```js
await json('/tags', {name: 'oktatás'});           // POST /api/tags
await api('/tags/' + id, {method:'DELETE'});       // DELETE /api/tags/{id}
```

Bejelentkezés után a `csrfToken` változót a kliens már most is nullázza (`csrfToken=null`), mert
az Identity-süti váltásakor új, a bejelentkezett felhasználóhoz kötött tokent kell kérni.

## 2. Végpontok (kérés/válasz JSON példákkal)

### `GET /api/tags` – saját címkék listája
```json
200 OK
[
  { "id": "1c4ab4d98e7d4245b1c8d623bde7ed95", "name": "oktatás", "time": "2026-11-24T08:15:15.2356664Z" }
]
```

### `POST /api/tags` – új címke
Kérés: `{ "name": "oktatás" }`
```json
201 Created
{ "id": "1c4ab4d98e7d4245b1c8d623bde7ed95", "name": "oktatás", "time": "2026-11-24T08:15:15.2356664Z" }
```
Hibák:
- `400` — üres név vagy 30 karakternél hosszabb: `{ "error": "A címke neve nem lehet üres." }` / `{ "error": "A címke neve legfeljebb 30 karakter lehet." }`
- `409` — már létezik saját azonos nevű címke (kis/nagybetű-független): `{ "error": "Ez a címke már létezik.", "id": "...", "name": "..." }`

### `PUT /api/tags/{id}` – átnevezés
Kérés: `{ "name": "új név" }`
```json
200 OK
{ "id": "1c4ab4d98e7d4245b1c8d623bde7ed95", "name": "új név", "time": "2026-11-24T08:15:15.2356664Z" }
```
Hibák: `400` (mint fent), `403` — `{ "error": "Ez nem a saját címkéd." }`, `404` — `{ "error": "Nincs ilyen címke." }`, `409` — névütközés egy másik saját címkével.

### `DELETE /api/tags/{id}` – törlés
```json
200 OK
{ "message": "Címke törölve." }
```
Hibák: `403` / `404` (mint fent). A törlés a megbeszélés-hozzárendeléseket is törli.

### `POST /api/meetings/{id}/tags` – címke hozzárendelése egy saját megbeszéléshez
Kérés: `{ "tagId": "1c4ab4d98e7d4245b1c8d623bde7ed95" }`
```json
200 OK
{ "message": "Címke hozzárendelve." }
```
Hibák: `400` — hiányzó `tagId`: `{ "error": "Hiányzó címke-azonosító." }`; `404` — ha a megbeszélés
vagy a címke nem a sajátod: `{ "error": "Nincs ilyen saját címke." }` (a megbeszélés tulajdonjogát
már egy korábbi middleware ellenőrzi, és ugyanígy `404`-et ad, mielőtt ez a végpont lefutna).

### `DELETE /api/meetings/{id}/tags/{tagId}` – hozzárendelés levétele
```json
200 OK
{ "message": "Címke levéve." }
```

### `GET /api/meetings` és `GET /api/meetings?tagId={id}` – saját megbeszélések, címkékkel
```json
200 OK
[
  {
    "id": "devseed0001000000000000000000000",
    "title": "TESZT – Heti státusz megbeszélés",
    "time": "2026-11-24T10:28:57.5821222Z",
    "tags": [ { "id": "1c4ab4d98e7d4245b1c8d623bde7ed95", "name": "oktatás" } ]
  }
]
```
A `tags` mező minden elemnél jelen van (üres tömb, ha nincs hozzárendelt címke). A `tagId`
lekérdezési paraméterrel a lista egy adott címkére szűkíthető.

## 3. Hibaformátum

Minden W02-es hiba egységesen `{ "error": "magyar szöveg" }` alakban jön, a HTTP státuszkód
hordozza a jelentést (`400`/`403`/`404`/`409`). A kliens `detailMessage()` segédfüggvénye
(`web/js/app.js`) **már most is** a `data.error` mezőt olvassa ki elsőként, tehát a W02
végpontok hibaüzenete további módosítás nélkül megjelenik a felhasználónak.

## 4. A felület kötelező elemei (a projektterv szerint, Nagy Gábor feladatai)

A projektterv ("Összesített feladatlista", W02 sorok 06–10) a webes felülettől az alábbiakat
várja el:
- Címkekezelő oldal + menüpont
- Címke létrehozása, átnevezése, törlése a felületen (→ `POST`/`PUT`/`DELETE /api/tags`)
- Címke-hozzárendelő a megbeszélésnél (→ `POST`/`DELETE /api/meetings/{id}/tags`)
- Szűrés címkére + kereshető szűrő (→ `GET /api/meetings?tagId=`, kliensoldali szöveges szűrés a
  saját címkelistán belül)
- Hibaüzenetek (`400`/`403`/hálózati hiba) — lásd a 3. pontot, ehhez nincs szükség új
  hibakezelési logikára a meglévő `api()`/`detailMessage()` mellett.

## 5. A 3 kötelező teszt

Részletes lépések, elvárt/kapott eredmény és képernyőképek: [`docs/tesztek.md`](tesztek.md).
Röviden:
1. Új címke újraindítás után is megmarad (SQLite-ban tárolva).
2. Azonos címke kétszer mentve nem duplikálódik (`409 Conflict`).
3. Más felhasználó címkéjét nem lehet módosítani (`403 Forbidden` `PUT`-nál és `DELETE`-nél is).

## 6. Teszt-adat előkészítése

OmegaAI nélkül, helyi fejlesztéshez a `api/MeetingNotesAPI/scripts/dev_seed_meetings.ps1`
szkript tölt be kitalált "TESZT – " megbeszéléseket a saját fiókodhoz. Windows alatt:
```
cd api/MeetingNotesAPI
powershell -File scripts\dev_seed_meetings.ps1 -OwnerEmail "sajat@email.cim"
```
Ha nem Windows a géped (pl. Linux/macOS), a `.ps1` csak egy vékony indító, ami Pythont keres meg —
ezen a lépésen kívül nincs Windows-specifikus rész, úgyhogy a mögötte lévő, platformfüggetlen
Python-szkriptet is hívhatod közvetlenül, PowerShell nélkül:
```
cd api/MeetingNotesAPI
python3 scripts/dev_seed_meetings.py --owner-email "sajat@email.cim"
```
A jelszót a csapat belső csatornáján kérd el — ebben a dokumentumban nincs feltüntetve.
