<#
.SYNOPSIS
    Crée la clé de signature des versions Android publiées de MilfTV (téléphone et TV).

.DESCRIPTION
    À lancer une seule fois. Le mot de passe est saisi ici, masqué, puis enregistré dans password.txt et keypass.txt à côté de la clé,
    dans un dossier réservé à votre compte Windows (par défaut %USERPROFILE%\.milftv-signing, hors du dépôt Git).
    Les constructions Release (dotnet publish -c Release) l'utilisent ensuite d'elles-mêmes (voir src\AndroidRelease.props).

    GARDEZ UNE COPIE DE CE DOSSIER EN LIEU SÛR (clé USB, coffre de mots de passe…) : Android n'installe une mise à jour
    que si elle est signée avec la même clé. Clé perdue = chaque utilisateur devra désinstaller l'appli (et perdre ses
    données locales) pour installer la version suivante. Ne la mettez jamais dans Git ni dans une publication.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File build\new-android-key.ps1
#>
param(
    [string]$Dir = (Join-Path $env:USERPROFILE ".milftv-signing"),
    # Nom inscrit dans le certificat (visible par qui inspecte l'APK) : pas de nom ni d'adresse personnels par défaut.
    [string]$DName = "CN=MilfTV",
    # Chemin de keytool.exe s'il n'est pas trouvé tout seul (JDK installé ailleurs).
    [string]$Keytool
)
$ErrorActionPreference = "Stop"

$keystore = Join-Path $Dir "milftv.keystore"
$passFile = Join-Path $Dir "password.txt"
# Même mot de passe pour la clé, dans un second fichier : apksigner lit la 2e ligne d'un fichier qui sert deux fois.
$keyPassFile = Join-Path $Dir "keypass.txt"
if (Test-Path $keystore) {
    Write-Host "Une clé existe déjà : $keystore. Rien n'a été modifié." -ForegroundColor Yellow
    exit 1
}

$tool = @(
    $Keytool,
    (Join-Path $env:LOCALAPPDATA "Android\jdk-17\bin\keytool.exe"),
    $(if ($env:JAVA_HOME) { Join-Path $env:JAVA_HOME "bin\keytool.exe" }),
    # JDK fourni avec Android Studio.
    (Join-Path $env:ProgramFiles "Android\Android Studio\jbr\bin\keytool.exe")
) | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1
if (-not $tool) { $tool = (Get-Command keytool.exe -ErrorAction SilentlyContinue).Source }
if (-not $tool) { throw "keytool introuvable : installez le JDK 17, définissez JAVA_HOME ou indiquez son chemin avec -Keytool." }

Write-Host "Mot de passe de la clé : 12 caractères ou plus, lettres sans accent, chiffres et ponctuation." -ForegroundColor Cyan
$first = Read-Host "Mot de passe" -AsSecureString
$second = Read-Host "Confirmation" -AsSecureString
$plain = [Net.NetworkCredential]::new("", $first).Password
if ($plain -cne [Net.NetworkCredential]::new("", $second).Password) { throw "Les deux saisies diffèrent. Rien n'a été créé." }
if ($plain.Length -lt 12) { throw "Mot de passe trop court (12 caractères minimum). Rien n'a été créé." }
# Caractères ASCII visibles seulement : keytool et apksigner lisent le fichier sans préciser l'encodage.
if ($plain -cnotmatch '^[\x20-\x7E]+$') { throw "Caractère non pris en charge (accent, emoji…). Rien n'a été créé." }

New-Item -ItemType Directory -Force -Path $Dir | Out-Null
# Dossier réservé au compte courant : héritage des droits coupé, accès complet pour vous seul.
icacls $Dir /inheritance:r /grant:r "$($env:USERNAME):(OI)(CI)F" | Out-Null
[IO.File]::WriteAllText($passFile, $plain, [Text.UTF8Encoding]::new($false))
[IO.File]::WriteAllText($keyPassFile, $plain, [Text.UTF8Encoding]::new($false))
$plain = $null

& $tool -genkeypair -keystore $keystore -storetype PKCS12 -alias milftv -keyalg RSA -keysize 4096 -validity 36500 `
    -dname $DName -storepass:file $passFile -keypass:file $passFile
if ($LASTEXITCODE -ne 0) {
    Remove-Item -LiteralPath $passFile, $keyPassFile -Force
    throw "keytool a échoué (code $LASTEXITCODE). Rien n'a été conservé."
}

Write-Host ""
Write-Host "Clé créée : $keystore" -ForegroundColor Green
Write-Host "Empreinte du certificat (pour vérifier un APK : apksigner verify --print-certs) :"
& $tool -list -v -keystore $keystore -storepass:file $passFile -alias milftv | Select-String -Pattern 'SHA-?256\s*:' | ForEach-Object { "  " + $_.Line.Trim() }
Write-Host ""
Write-Host "IMPORTANT : copiez maintenant le dossier $Dir en lieu sûr (les trois fichiers)." -ForegroundColor Yellow
