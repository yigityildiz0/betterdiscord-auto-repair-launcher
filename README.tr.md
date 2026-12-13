<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/hero-dark.svg">
  <img src="assets/hero-light.svg" width="1280" alt="BetterDiscord Auto Repair Launcher: etkin Discord istemcisini incele, gerekirse onar, başlat ve doğrula">
</picture>

# BetterDiscord Auto Repair Launcher

[English](README.md) | **Türkçe**

Discord'u her açışında etkin kurulumu kontrol eden ve bir Discord güncellemesi BetterDiscord'u sildiyse onu resmî BetterDiscord CLI ile bir kez onaran Windows başlatıcısı.

[![Son sürüm](https://img.shields.io/github/v/release/yigityildiz0/betterdiscord-auto-repair-launcher?label=s%C3%BCr%C3%BCm)](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest)
[![Lisans: MIT](https://img.shields.io/github/license/yigityildiz0/betterdiscord-auto-repair-launcher?label=lisans)](LICENSE)
[![Platform: Windows 10 | 11](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white)](#gereksinimler)
[![Belgeler: EN | TR](https://img.shields.io/badge/belgeler-EN%20%7C%20TR-informational)](README.md)
[![Windows derleme ve testleri](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/actions/workflows/ci.yml/badge.svg)](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/actions/workflows/ci.yml)

> [!WARNING]
> **Resmî olmayan araç.** Discord'un ya da BetterDiscord'un ürünü değildir. Discord istemcisini değiştirmek Discord'un koşullarıyla çatışabilir (BetterDiscord'un kendi SSS'si de bunu söyler) ve gelecekteki bir Discord güncellemesinde bozulabilir. Kurmadan önce bu sınırı değerlendir.

<p>
  <a href="https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest"><img src="https://img.shields.io/badge/%C4%B0ndir-son%20s%C3%BCr%C3%BCm-5865F2?style=for-the-badge&logo=windows&logoColor=white" alt="Son sürümü indir"></a>
  <a href="https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases"><img src="https://img.shields.io/badge/S%C3%BCr%C3%BCmler-t%C3%BCm%C3%BC-24292F?style=for-the-badge&logo=github&logoColor=white" alt="Tüm sürümler"></a>
  <a href="CHANGELOG.md"><img src="https://img.shields.io/badge/De%C4%9Fi%C5%9Fiklik%20g%C3%BCnl%C3%BC%C4%9F%C3%BC-oku-2EA44F?style=for-the-badge" alt="Değişiklik günlüğü"></a>
</p>

İndirme düğmesi son sürüm sayfasını açar. Her sürümde sürüm numaralı bir ZIP (`BetterDiscord-Auto-Repair-Launcher-vX.Y.Z.zip`) ve ona ait `SHA256SUMS.txt` bulunur.

## İçindekiler

- [Hızlı başlangıç](#hızlı-başlangıç)
- [Gereksinimler](#gereksinimler)
- [Kurulum](#kurulum)
- [Nasıl çalışır](#nasıl-çalışır)
- [Sorun giderme](#sorun-giderme)
- [Sık sorulan sorular](#sık-sorulan-sorular)
- [Kaldırma](#kaldırma)
- [Gizlilik ve güvenlik](#gizlilik-ve-güvenlik)
- [Gelişmiş](#gelişmiş)
- [Diğer belgeler](#diğer-belgeler)

## Hızlı başlangıç

1. [Son sürümden](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) ZIP dosyasını indir ve tamamen çıkar.
2. `Install.cmd` dosyasına çift tıkla (PTB için `Install-PTB.cmd`, Canary için `Install-Canary.cmd`).
3. Oluşan **Discord (BetterDiscord Auto Repair)** kısayolunu görev çubuğuna bir kez sabitle ve Discord'u bundan sonra hep oradan aç.

Hepsi bu kadar. Başlatıcı yalnız sen Discord'u açtığında çalışır. Arka plan hizmeti, zamanlanmış görev ya da başlangıç kaydı kurmaz; eklenti ve temalara dokunmaz.

## Gereksinimler

| Gereken | Ayrıntı |
|---|---|
| İşletim sistemi | Windows 10 ya da 11 |
| Discord | Windows kullanıcı hesabına kurulu Stable, PTB veya Canary |
| BetterDiscord CLI | Resmî `betterdiscord.cli`. Yoksa kurulum betiği onu `winget` ile ekler. |
| Yetki | Yönetici hakkı gerekmez |

## Kurulum

1. [Son sürümü](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) aç; ZIP dosyasını ve `SHA256SUMS.txt` dosyasını **aynı sürümden** indir.
2. ZIP'in SHA-256 değerini `SHA256SUMS.txt` içindeki değerle karşılaştır. İndirme klasöründe PowerShell'i açıp şunu çalıştır:

   ```powershell
   Get-FileHash .\BetterDiscord-Auto-Repair-Launcher-v*.zip -Algorithm SHA256
   Get-Content .\SHA256SUMS.txt
   ```

3. ZIP'i tamamen çıkar ve kanalına uygun dosyayı çalıştır:

   | Kanal | Çalıştır | Sabitlenecek kısayol |
   |---|---|---|
   | Stable | `Install.cmd` | `Discord (BetterDiscord Auto Repair)` |
   | PTB | `Install-PTB.cmd` | `Discord PTB (BetterDiscord Auto Repair)` |
   | Canary | `Install-Canary.cmd` | `Discord Canary (BetterDiscord Auto Repair)` |

4. Yeni kısayolu görev çubuğuna bir kez sabitle. Discord'un kendi `Discord.lnk` dosyasını sabitleme: Discord'un güncelleyicisi onu her güncellemede yeniden oluşturabilir, sabitleme de kopar.

> [!NOTE]
> Çalıştırılabilir dosya açık kaynaklıdır ama kod imzalı değildir; Windows SmartScreen uyarı verebilir. Çalıştırmadan önce [SECURITY.md](SECURITY.md) dosyasını oku ya da dosyayı kendin derle ([Gelişmiş](#gelişmiş) bölümüne bak).

<details>
<summary><strong>Kurulum betiği neleri değiştirir</strong></summary>

- `BetterDiscordAutoRepairLauncher.exe` dosyasını `%LOCALAPPDATA%\Programs\BetterDiscordAutoRepairLauncher` klasörüne kopyalar.
- Resmî BetterDiscord CLI'yi yalnız kurulu değilse `winget install --id betterdiscord.cli --exact` ile kurar.
- O kanalın mevcut Discord kısayollarını (Başlat menüsü, `Discord Inc` klasörü, masaüstü, görev çubuğu ve `Discord (2).lnk` gibi numaralı kopyalar) bayt bayt yedekler, sonra başlatıcıya yönlendirir.
- Adını Discord güncelleyicisinin kullanmadığı, başlatıcıya ait görev çubuğu kısayolunu oluşturur.
- Bir adım başarısız olursa kısayol yedeklerini ve önceki başlatıcı dosyasını geri yükler.

</details>

## Nasıl çalışır

Her açılış aynı korumalı yolu izler. Onarım bir açılışta en fazla bir kez çalışır, o da yalnız Discord önceden açık değilse.

~~~mermaid
flowchart TD
  A["Kısayol başlatıcıyı açar"] --> B["Discord zaten açık mı, not edilir"]
  B --> C["Discord kendi Update.exe dosyasıyla başlatılır"]
  C --> D["Etkin çekirdek en çok 60 sn izlenir"]
  D --> E{"BetterDiscord enjeksiyonu sağlam mı?"}
  E -->|"Evet"| F["Bitti: hata sayacı sıfırlanır"]
  E -->|"Hayır"| G{"Etkin kurulum bulundu mu?"}
  G -->|"Hayır"| H["DISCORD_NOT_READY"]
  G -->|"Evet"| I{"Discord önceden açık mıydı?"}
  I -->|"Evet"| J["REPAIR_DEFERRED: oturum kesilmez"]
  I -->|"Hayır"| K{"3 hata ve bekleme süresi var mı?"}
  K -->|"Evet"| L["RETRY_GUARD"]
  K -->|"Hayır"| M["ASAR yedeklenir, bdcli --silent install çalışır"]
  M --> N{"Enjeksiyon diskte doğrulandı mı?"}
  N -->|"Evet"| O["Yeni ASAR korunur"]
  N -->|"Hayır"| P["ASAR geri yüklenir, hata sayılır"]
~~~

Başlatıcı her açılışın sonunda kanalın Başlat menüsü ve masaüstü kısayollarını yeniden kendine yönlendirir, kendi görev çubuğu kısayolunu da yerinde tutar.

| Davranış | Amacı |
|---|---|
| Etkin işlem ve sayısal sürüm keşfi | Güncellemeden sonra eski `app-*` klasörünü seçmemek. |
| Enjeksiyon sağlığı kontrolü | Tek bir sözcük eşleşmesini çalışan enjeksiyon sanmamak; yükleyici işaretleri, `core.asar` ve boş olmayan `betterdiscord.asar` birlikte aranır. |
| Deneme/bekleme durumu | Aynı Discord sürümünde üç hatadan sonra onarım altı saat durur, döngüye girmez. |
| Açık oturum sınırı | Yeni başlatma isteği çalışan istemciyi asla kesmez. |
| ASAR yedek/geri alma yolu | Onarım doğrulanamazsa önceki BetterDiscord ASAR dosyası geri gelir. |
| Tanı yollarının temizlenmesi | Özel kullanıcı yollarını yayımlamadan gerekli kanıtı paylaşmak. |

## Sorun giderme

Önce [sorun giderme kılavuzuna](TROUBLESHOOTING.md), sonra [SUPPORT.md](SUPPORT.md) dosyasına bak. Bir şey ters giderse başlatıcı hata kodunu bir ileti kutusunda gösterir.

<details>
<summary><strong>Hata kodları</strong></summary>

| Kod | Anlamı | Ne yapmalı |
|---|---|---|
| `BDCLI_NOT_FOUND` | Resmî BetterDiscord CLI yok. | `winget install betterdiscord.cli` komutunu çalıştır, Discord'u tepsiden kapat, kısayoldan yeniden aç. |
| `REPAIR_DEFERRED` | BetterDiscord eksik ama Discord zaten açıktı. | Tepsi simgesinden **Quit Discord** seç, sonra Discord'u kısayoldan bir kez aç. |
| `RETRY_GUARD` | Bu Discord sürümünde üç onarım denemesi başarısız oldu. | Altı saatlik bekleme süresinin dolmasını bekle ve logu incele (aşağıda). |
| `DISCORD_NOT_READY` | Discord açıldı ama etkin kurulumu doğrulanamadı. | Discord'un güncellemesini bitirmesini bekle, kısayolu yeniden kullan. |
| `BDCLI_TIMEOUT`, `BDCLI_EXIT_<n>` | CLI çalıştı ama onarım doğrulanamadı; eski ASAR geri yüklendi. | Discord normal kullanılabilir. Logu oku, sonra [TROUBLESHOOTING.md](TROUBLESHOOTING.md) dosyasına bak. |
| `BAD_CHANNEL` | Kısayoldaki `--channel` değeri tanınmıyor. | Doğru `Install*.cmd` dosyasıyla yeniden kur. |
| `FATAL` | Discord başlatıcı üzerinden açılamadı. | Logu oku; Discord'u her zaman doğrudan açabilir ya da `Uninstall.cmd` çalıştırabilirsin. |

Her kanalın logu `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher\<kanal>\launcher.log` yolundadır; `<kanal>` yerine `stable`, `ptb` ya da `canary` gelir.

</details>

<details>
<summary><strong>Tanı raporu alma</strong></summary>

PowerShell'de şunu çalıştır; gerekirse `stable` yerine `ptb` ya da `canary` yaz. Sondaki `| Out-Null`, PowerShell'in dosyayı okumadan önce başlatıcının bitmesini beklemesini sağlar.

```powershell
& "$env:LOCALAPPDATA\Programs\BetterDiscordAutoRepairLauncher\BetterDiscordAutoRepairLauncher.exe" --channel stable --diagnose "$env:TEMP\bdarl-diagnostics.txt" | Out-Null
Get-Content "$env:TEMP\bdarl-diagnostics.txt"
```

Rapor yalnız doğru/yanlış değerleri ve sürümleri içerir: başlatıcı ve Discord sürümü, CLI'nin ve BetterDiscord ASAR dosyasının bulunup bulunmadığı, enjeksiyonun sağlam olup olmadığı. Eklenti listesi ya da kişisel yol yoktur. Issue'ya token, tam özel log veya temizlenmemiş kullanıcı yolu koyma.

</details>

<details>
<summary><strong>Discord açılıyor ama BetterDiscord yok</strong></summary>

1. Discord'u tepsiden tamamen kapat.
2. Terminal'de `bdcli --silent install --channel stable` komutunu bir kez çalıştır (PTB ve Canary için `ptb` ya da `canary` yaz).
3. Discord'u başlatıcı kısayolundan aç.
4. Yine olmazsa temizlenmiş başlatıcı logunu, Discord ve CLI sürümünü ekleyerek GitHub'da issue aç. Eklenti ya da özel hesap verisi ekleme.

</details>

<details>
<summary><strong>Güncellemeden sonra görev çubuğundaki Discord simgesi kayboluyor</strong></summary>

Bunu yapan, Discord güncelleyicisinin sürüme bağlı `Discord.lnk` dosyasını değiştirmesidir; başlatıcı kendini güncellemiyor. Son sürümü kur ve **Discord (BetterDiscord Auto Repair)** kısayolunu bir kez sabitle. Windows, programların görev çubuğuna sessizce öğe sabitlemesine izin vermez; bu tek adım elle yapılır. İki simge birden görünüyorsa eskisini, yenisinin Discord'u düzgün açtığını gördükten sonra kaldır.

</details>

## Sık sorulan sorular

<details>
<summary><strong>Arka planda çalışıyor mu?</strong></summary>

Hayır. Yalnız Discord'u kısayoldan açtığında çalışır, işi bitince kapanır. Zamanlanmış görev, başlangıç kaydı, hizmet ya da dosya izleyici oluşturmaz.

</details>

<details>
<summary><strong>Discord zaten açıksa oturumu keser mi?</strong></summary>

Hayır. Discord açıkken BetterDiscord eksikse başlatıcı `REPAIR_DEFERRED` gösterir ve oturuma dokunmaz. Onarımın çalışması için Discord'u tepsiden kapatıp kısayoldan aç.

</details>

<details>
<summary><strong>Eklentilerimi ya da temalarımı değiştirir mi?</strong></summary>

Hayır. Başlatıcı eklenti ya da tema yüklemez, indirmez, düzenlemez. Asıl BetterDiscord kurulumunu resmî CLI yapar.

</details>

<details>
<summary><strong>Başlatıcı internete bağlanıyor mu?</strong></summary>

Başlatıcının kendisi ağ isteği yapmaz. Onarım gerektiğinde ayrıca kurulu BetterDiscord CLI, BetterDiscord'un resmî dağıtım adreslerine bağlanır. Ayrıntı için [PRIVACY.md](PRIVACY.md).

</details>

<details>
<summary><strong>Birden çok Discord kanalıyla kullanabilir miyim?</strong></summary>

Evet. Kullandığın her kanal için ilgili kurulum dosyasını çalıştır. Durum, log ve kısayol yedekleri kanal başına ayrı tutulur. `Uninstall.cmd` başlatıcıyı bütün kanallardan tek seferde kaldırır.

</details>

<details>
<summary><strong>Windows SmartScreen neden uyarıyor?</strong></summary>

Sürümdeki çalıştırılabilir dosya Authenticode ile imzalı değildir. ZIP'i `SHA256SUMS.txt` ile doğrula, kaynağı oku ya da kendin derle. Özet değeri dosyanın sürüm sayfasındakiyle aynı olduğunu kanıtlar; kod imzalama sertifikasının yerini tutmaz.

</details>

## Kaldırma

Çıkardığın klasördeki `Uninstall.cmd` dosyasına çift tıkla. Özgün kısayolların geri gelir, başlatıcının yerel durumu silinir. BetterDiscord, eklentiler ve temalar olduğu gibi kalır.

<details>
<summary><strong>Kaldırma adım adım ne yapar</strong></summary>

1. Kurulu her kanal için yedeklenen bütün kısayolları geri yükler.
2. Başlatıcının oluşturduğu kısayolları siler, ama yalnız hâlâ başlatıcı klasörünü gösteriyorlarsa.
3. Çalışan bir başlatıcı işlemi varsa durdurur.
4. Yol güvenlik kontrolünden sonra `%LOCALAPPDATA%\Programs\BetterDiscordAutoRepairLauncher` ve `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher` klasörlerini siler.

Discord'u başlatıcı olmadan doğrudan açmak istersen: `%LOCALAPPDATA%\Discord\Update.exe --processStart Discord.exe`.

</details>

## Gizlilik ve güvenlik

Telemetri, uzaktan komut, başlatıcının kendi kendini güncellemesi ve yönetici hakkı yok. Ayrıntılar: [PRIVACY.md](PRIVACY.md) ve [SECURITY.md](SECURITY.md).

<details>
<summary><strong>Yerelde ne saklanır</strong></summary>

Hepsi `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher` altındadır:

| Veri | Yeri |
|---|---|
| Kanal başına onarım durumu | `<kanal>\state.json` |
| Kanal başına log; 1 MB'ta döndürülür, iki eski kopya tutulur | `<kanal>\launcher.log` |
| Kısayolların bayt bayt yedeği | `shortcut-backup-<kanal>\` ve `shortcuts-<kanal>.json` |

Log iletilerinde Windows profil yolu ve kullanıcı adı gizlenir.

</details>

<details>
<summary><strong>Güven sınırları</strong></summary>

- Discord'un kendi güncelleyicisi çalıştırılır; değiştirilmez, yeniden adlandırılmaz, yamalanmaz, engellenmez.
- CLI yalnız WinGet paketinin tam konumunda aranır ve sürüm çıktısıyla doğrulanır. Genel `PATH` güvenilir sayılmaz.
- Sürüm ZIP'i BetterDiscord'u, Discord'u, CLI'yi, eklenti ya da temaları içermez. Bkz. [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
- Güvenlik açığını [SECURITY.md](SECURITY.md) dosyasında anlatıldığı gibi özel güvenlik bildirimiyle (security advisory) ilet.

</details>

## Gelişmiş

<details>
<summary><strong>Komut satırı seçenekleri</strong></summary>

| Seçenek | İşlevi |
|---|---|
| `--channel stable\|ptb\|canary` | Hangi Discord kanalıyla çalışılacağı. Kısayollar bunu verir; varsayılan `stable`. |
| `--diagnose <dosya>` | Tanı raporunu `<dosya>` yoluna yazar ve Discord'u açmadan çıkar. `--self-test <dosya>` aynı işi yapar. |
| `--configure-shortcuts` | Kanalın kısayollarını yeniden başlatıcıya yönlendirir. Kurulum betiği bunu kullanır. |

</details>

<details>
<summary><strong>Elle doğrulanmış bir CLI dosyası kullanma</strong></summary>

İleri düzey kullanıcılar `BDARL_BDCLI` ortam değişkenine elle doğrulanmış resmî `bdcli.exe` dosyasının tam yolunu verebilir. Başlatıcı kullanmadan önce yine de sürüm çıktısını kontrol eder.

</details>

<details>
<summary><strong>Kaynaktan derleme ve test</strong></summary>

Windows'la gelen .NET Framework 4 C# derleyicisi gerekir.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/build.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File tests/Package.Tests.ps1
```

[Derleme betiği](scripts/build.ps1) başlatıcıyı derler ve izole çekirdek testlerini çalıştırır. [Paket testleri](tests/Package.Tests.ps1) kurulum ve paket kurallarını inceler; gerçek Discord uyumluluğunu tek başına kanıtlamaz. Gerçek istemciyi onarmak zararsız bir birim testi değildir. [`scripts/package.ps1`](scripts/package.ps1) sürüm ZIP'ini ve `SHA256SUMS.txt` dosyasını üretir.

C# testleri geçici örnekler kullanır. Bu örnekler oluşturulurken çıkan izin hatası test/ortam sınırıdır; Discord kurulumunun bozuk olduğunu göstermez. Tekrarlanabilir Windows kontrolleri [CI iş akışında](.github/workflows/ci.yml) bulunur.

</details>

## Diğer belgeler

| Konu | Belge |
|---|---|
| Düz metin hızlı başlangıç (ZIP'te de var, İngilizce) | [QUICKSTART.txt](QUICKSTART.txt) |
| Sorun giderme | [TROUBLESHOOTING.md](TROUBLESHOOTING.md) |
| Destek | [SUPPORT.md](SUPPORT.md) |
| Gizlilik | [PRIVACY.md](PRIVACY.md) |
| Güvenlik | [SECURITY.md](SECURITY.md) |
| Tasarım | [Mimari](docs/ARCHITECTURE.md) ve [araştırma notları](docs/RESEARCH.md) |
| Sürüm geçmişi | [CHANGELOG.md](CHANGELOG.md) ve [RELEASE_NOTES.md](RELEASE_NOTES.md) |
| Katkı | [CONTRIBUTING.md](CONTRIBUTING.md) |
| Kaynak | [Başlatıcı](src) ve [testler](tests) |

Paketleme kontrollerinin ve birim testlerin geçmesi, her Discord sürümüyle uyumun kanıtı değildir; ayrıntı için her sürümün notlarına bak.

Lisans: [MIT](LICENSE). [Yiğit Yıldız](https://github.com/yigityildiz0) tarafından yapıldı.
