"""
dev_seed_meetings.py

FIGYELEM: ez a szkript KIZÁRÓLAG fejlesztői gépen futtatható (helyi SQLite adatbázis
feltöltése kitalált/teszt adatokkal). Éles (production) környezetben TILOS futtatni!

Beszúr (vagy frissít, ha már léteznek) rögzített azonosítójú, "TESZT – " előtagú
kitalált megbeszéléseket a MeetingJobs táblába, hogy a W02 címke-funkció OmegaAI
nélkül, helyben tesztelhető legyen. Újrafuttatható: a rögzített Id-k miatt nem
duplikálja a sorokat, csak felülírja őket.

Nem önállóan hívandó: a dev_seed_meetings.ps1 wrapper indítja a megfelelő Python
értelmezővel. Közvetlen hívás: python dev_seed_meetings.py --owner-email ... [--other-owner-email ...]
"""
import argparse
import shutil
import sqlite3
import sys
from datetime import datetime, timedelta
from pathlib import Path

API_DIR = Path(__file__).resolve().parent.parent
DB_PATH = API_DIR / "private" / "meetingnotes-auth.sqlite"

SEED_ROWS = [
    # (id_prefix, owner="self"/"other", title, days_offset_from_now)
    ("devseed0001", "self", "TESZT – Heti státusz megbeszélés", -12),
    ("devseed0002", "self", "TESZT – Sprint review", -7),
    ("devseed0003", "self", "TESZT – Ügyféltárgyalás", -4),
    ("devseed0004", "self", "TESZT – Oktatási workshop", -2),
    ("devseed0005", "self", "TESZT – Projektindító", -1),
    ("devseed0006", "self", "TESZT – Retrospektív", 0),
    ("devseed0101", "other", "TESZT – Másik felhasználó megbeszélése", -3),
    ("devseed0102", "other", "TESZT – Másik felhasználó – 2.", -1),
]


def get_user_id(con: sqlite3.Connection, email: str) -> str:
    row = con.execute(
        "SELECT Id FROM AspNetUsers WHERE Email = ? COLLATE NOCASE", (email,)
    ).fetchone()
    if not row:
        raise SystemExit(
            f"Nincs ilyen felhasználó: {email} "
            "(hozd létre a 09_UJ_FELHASZNALO.bat-tal, vagy adj meg másik e-mailt)."
        )
    return row[0]


def backup_db() -> None:
    backup_dir = API_DIR / "private" / "backups"
    backup_dir.mkdir(parents=True, exist_ok=True)
    stamp = datetime.now().strftime("%Y%m%d_%H%M%S")
    for suffix in ("", "-wal", "-shm"):
        src = DB_PATH.with_name(DB_PATH.name + suffix)
        if src.exists():
            dst = backup_dir / f"{src.name}.{stamp}.bak"
            shutil.copy2(src, dst)
    print(f"[OK] Biztonsági mentés kész: private/backups/*.{stamp}.bak")


def show_list_mine(con: sqlite3.Connection, label: str, owner_id: str) -> None:
    # Ugyanaz a lekérdezés, mint a GET /api/meetings (MeetingsController.ListMine).
    print(f"\nGET /api/meetings szimuláció — {label} (OwnerId={owner_id}):")
    rows = con.execute(
        "SELECT Id, Title, CreatedAtUtc FROM MeetingJobs "
        "WHERE OwnerId = ? ORDER BY CreatedAtUtc DESC LIMIT 200",
        (owner_id,),
    ).fetchall()
    for mid, title, created in rows:
        print(f"  {mid}  {created}  {title}")
    if not rows:
        print("  (nincs találat)")


def main() -> None:
    parser = argparse.ArgumentParser(description="Teszt-megbeszélések beszúrása a MeetingJobs táblába.")
    parser.add_argument("--owner-email", required=True, help="A saját (fejlesztő) felhasználó e-mail címe.")
    parser.add_argument("--other-owner-email", default="user@local.hu", help="Egy másik felhasználó e-mail címe a 403/404 teszthez.")
    args = parser.parse_args()

    if not DB_PATH.exists():
        raise SystemExit(f"Nem található az adatbázis: {DB_PATH}")

    backup_db()

    con = sqlite3.connect(DB_PATH)
    try:
        owner_id = get_user_id(con, args.owner_email)
        other_owner_id = get_user_id(con, args.other_owner_email)
        print(f"[OK] Saját OwnerId  ({args.owner_email}): {owner_id}")
        print(f"[OK] Másik OwnerId ({args.other_owner_email}): {other_owner_id}")

        now = datetime.now()
        for id_prefix, who, title, days in SEED_ROWS:
            job_id = id_prefix.ljust(32, "0")
            owner = owner_id if who == "self" else other_owner_id
            created = (now + timedelta(days=days)).strftime("%Y-%m-%d %H:%M:%S.%f")
            con.execute(
                """
                INSERT INTO MeetingJobs (Id, OwnerId, Title, CreatedAtUtc)
                VALUES (?, ?, ?, ?)
                ON CONFLICT(Id) DO UPDATE SET
                    OwnerId = excluded.OwnerId,
                    Title = excluded.Title,
                    CreatedAtUtc = excluded.CreatedAtUtc
                """,
                (job_id, owner, title, created),
            )
            print(f"[OK] {title}  ({job_id})")
        con.commit()

        show_list_mine(con, args.owner_email, owner_id)
        show_list_mine(con, args.other_owner_email, other_owner_id)
    finally:
        con.close()

    print(f"\n[KESZ] {len(SEED_ROWS)} teszt-megbeszélés beszúrva/frissítve.")


if __name__ == "__main__":
    main()
