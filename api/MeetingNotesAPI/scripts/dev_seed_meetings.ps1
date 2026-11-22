<#
    dev_seed_meetings.ps1

    FIGYELEM: ez a szkript KIZÁRÓLAG fejlesztői gépen futtatható (helyi SQLite adatbázis
    feltöltése kitalált/teszt adatokkal). Éles (production) környezetben TILOS futtatni!

    Mit csinál:
      - Biztonsági mentést készít a private\meetingnotes-auth.sqlite fájlról minden futtatáskor.
      - Beszúr (vagy frissít, ha már léteznek) rögzített azonosítójú, "TESZT – " előtagú
        kitalált megbeszéléseket a MeetingJobs táblába, hogy a W02 címke-funkció OmegaAI
        nélkül, helyben tesztelhető legyen.
      - A sorok egy része a -OwnerEmail paraméterben megadott (saját) felhasználóhoz, egy
        része a -OtherOwnerEmail paraméterben megadott MÁSIK felhasználóhoz tartozik, hogy
        a "más felhasználó adatát nem érheted el" eset is tesztelhető legyen.
      - A végén megmutatja, mit adna vissza a GET /api/meetings a két felhasználóra
        (ugyanazzal a szűréssel/rendezéssel, mint a MeetingsController.ListMine metódusa).
      - Újrafuttatható: a rögzített Id-k miatt nem duplikálja a sorokat, csak felülírja őket.

    A tényleges adatbázis-logika a mellékelt dev_seed_meetings.py-ban van (sima Python
    sqlite3 stdlib-bel, nincs külön csomag-függőség) — ezt a Windows PowerShell 5.1 nem
    tudná megbízhatóan betölteni a .NET 10-es Microsoft.Data.Sqlite DLL-ekből, Python 3.12
    viszont amúgy is kötelező előfeltétel ehhez a projekthez (lásd omegaai/TELEPITES.bat).

    Használat:
      powershell -NoProfile -ExecutionPolicy Bypass -File scripts\dev_seed_meetings.ps1 `
          -OwnerEmail "sajat.email@example.com" [-OtherOwnerEmail "user@local.hu"]
#>
param(
    [Parameter(Mandatory = $true)][string]$OwnerEmail,
    [string]$OtherOwnerEmail = "user@local.hu"
)
$ErrorActionPreference = 'Stop'

if ($env:ASPNETCORE_ENVIRONMENT -eq 'Production') {
    throw 'FIGYELEM: ez a szkript csak fejlesztői gépen futtatható. Production környezetben tilos.'
}

function Find-Python312 {
    $prevEap = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $launcher = Get-Command py.exe -ErrorAction SilentlyContinue
        if ($launcher) {
            & $launcher.Source -3.12 -c "import sqlite3" *> $null
            if ($LASTEXITCODE -eq 0) { return @($launcher.Source, '-3.12') }
        }
        $cmd = Get-Command python.exe -ErrorAction SilentlyContinue
        if ($cmd) {
            & $cmd.Source -c "import sqlite3" *> $null
            if ($LASTEXITCODE -eq 0) { return @($cmd.Source) }
        }
    } finally {
        $ErrorActionPreference = $prevEap
    }
    throw 'Nem található működő Python (py -3.12 vagy python.exe). Python szükséges ehhez a szkripthez (ugyanaz, mint az omegaai telepítéshez).'
}

$pythonArgs = Find-Python312
$pythonExe = $pythonArgs[0]
$pythonPrefix = @($pythonArgs | Select-Object -Skip 1)

$pyScript = Join-Path $PSScriptRoot 'dev_seed_meetings.py'
if (-not (Test-Path -LiteralPath $pyScript -PathType Leaf)) {
    throw "Hiányzik a dev_seed_meetings.py a scripts mappából: $pyScript"
}

& $pythonExe @pythonPrefix $pyScript --owner-email $OwnerEmail --other-owner-email $OtherOwnerEmail
exit $LASTEXITCODE
