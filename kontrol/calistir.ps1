<#
  Maliyet aylik sonuc kontrolu - calistirici (SALT-OKUNUR)

  Kullanim:
    powershell -ExecutionPolicy Bypass -File kontrol\calistir.ps1 -Ay 2026-09-01
    powershell -ExecutionPolicy Bypass -File kontrol\calistir.ps1 -Ay 2026-09-01 -Ver 03 -Dosyalar 02,04

  Sifre bu dosyada YOKTUR. MALIYET_SQL_SIFRE ortam degiskeninden okunur;
  tanimli degilse bos sifre denenir (uyari verilir).

  Cikis kodu: 0 = KALDI yok, 2 = en az bir KALDI, 3 = baglanti/calistirma hatasi.
  Ciktilar: kontrol\sonuc\<YYYY-MM>_v<VER>_<zaman>\  (her dosya icin .txt + ozet.txt)
#>
param(
    [Parameter(Mandatory = $true)][string]$Ay,
    [string]$Ver = '03',
    [string]$Sunucu = '[fd7a:115c:a1e0:b1a:0:5:c0a8:32],1433',
    [string]$Kullanici = 'sa',
    [string[]]$Dosyalar
)

$ErrorActionPreference = 'Stop'
# -File ile cagrilinca "01,04" tek metin gelir; virgulle ayir.
# 01,04 gibi degerler sayiya donusup "1","4" gelebilir; iki haneye tamamla.
if ($Dosyalar) { $Dosyalar = @($Dosyalar | ForEach-Object { $_ -split ',' } | ForEach-Object { $_.Trim() } | Where-Object { $_ } | ForEach-Object { if ($_ -match '^\d+$') { '{0:D2}' -f [int]$_ } else { $_ } }) }
if ($Ay -notmatch '^\d{4}-\d{2}-01$') { throw "Ay 'YYYY-MM-01' bicimde olmali (ornek 2026-09-01)." }
if ($Ver -notmatch '^0[1-3]$') { throw "Ver 01, 02 veya 03 olmali." }

$sqlcmd = 'C:\Program Files\Microsoft SQL Server\Client SDK\ODBC\170\Tools\Binn\sqlcmd.exe'
if (-not (Test-Path $sqlcmd)) { $sqlcmd = 'sqlcmd' }

# Sifre: doluysa SQLCMDPASSWORD ile verilir (komut satirinda gorunmez).
# Bossa -P ile bos arguman gerekir; PowerShell 5.1 bos argumani dusurdugu icin '""' verilir.
$sifre = $env:MALIYET_SQL_SIFRE
$sifreArg = @()
if ([string]::IsNullOrEmpty($sifre)) {
    if ($null -eq $sifre) { Write-Warning 'MALIYET_SQL_SIFRE tanimli degil; bos sifre ile denenecek.' }
    if ($PSVersionTable.PSVersion.Major -lt 7) { $sifreArg = @('-P', '""') } else { $sifreArg = @('-P', '') }
} else {
    $env:SQLCMDPASSWORD = $sifre
}

$kok = Split-Path -Parent $MyInvocation.MyCommand.Path
$cikti = Join-Path $kok ('sonuc\{0}_v{1}_{2}' -f $Ay.Substring(0, 7), $Ver, (Get-Date -Format 'yyyyMMdd-HHmm'))
New-Item -ItemType Directory -Force $cikti | Out-Null

$ortak = @('-S', $Sunucu, '-U', $Kullanici) + $sifreArg + @('-C', '-l', '30')

# Baglanti testi + isinma (ilk sqlcmd calismasi bazen ciktiyi CP857 ile yaziyor)
& $sqlcmd @ortak -h -1 -Q 'SET NOCOUNT ON; SELECT 1' | Out-Null
if ($LASTEXITCODE -ne 0) { Write-Error "SQL baglantisi kurulamadi ($Sunucu). Tailscale acik mi? (tailscale status)"; exit 3 }

$liste = Get-ChildItem $kok -Filter '0*.sql' | Sort-Object Name
if ($Dosyalar) { $liste = $liste | Where-Object { $Dosyalar -contains $_.Name.Substring(0, 2) } }

$ozet = New-Object System.Collections.Generic.List[string]
foreach ($f in $liste) {
    $out = Join-Path $cikti ($f.BaseName + '.txt')
    Write-Host ("-> {0}" -f $f.Name)
    & $sqlcmd @ortak -d MALIYET -t 900 -W -s '|' -f 65001 -v "AY=$Ay" "VER=$Ver" -i $f.FullName -o $out
    $rc = $LASTEXITCODE
    $satirlar = @()
    if (Test-Path $out) { $satirlar = @(Get-Content $out -Encoding UTF8 | Where-Object { $_ -like 'SONUC|*' }) }
    if ($rc -ne 0 -or $satirlar.Count -eq 0) {
        $satirlar = @("SONUC|$($f.BaseName)|ATLA|sqlcmd rc=$rc veya SONUC satiri yok - $out dosyasina bakin")
    }
    foreach ($s in $satirlar) { $ozet.Add(("{0}|{1}" -f $f.Name.Substring(0, 2), $s)) }
}

$ozetDosya = Join-Path $cikti 'ozet.txt'
$ozet | Set-Content $ozetDosya -Encoding UTF8

$say = @{ GECTI = 0; UYARI = 0; KALDI = 0; ATLA = 0 }
foreach ($s in $ozet) { $d = ($s -split '\|')[3]; if ($say.ContainsKey($d)) { $say[$d]++ } }
Write-Host ''
Write-Host ("Donem {0} v{1}: KALDI {2}  UYARI {3}  GECTI {4}  ATLA {5}" -f $Ay, $Ver, $say.KALDI, $say.UYARI, $say.GECTI, $say.ATLA)
$ozet | Where-Object { ($_ -split '\|')[3] -in @('KALDI', 'UYARI', 'ATLA') } | ForEach-Object { Write-Host "  $_" }
Write-Host "Ayrinti: $cikti"
if ($say.KALDI -gt 0) { exit 2 } else { exit 0 }
