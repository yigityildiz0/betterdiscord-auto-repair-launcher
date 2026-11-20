<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/hero-dark.svg">
  <img src="assets/hero-light.svg" width="1280" alt="BetterDiscord Auto Repair Launcher: etkin Discord istemcisini incele, gerekirse onar, başlat ve doğrula">
</picture>

# BetterDiscord Auto Repair Launcher

[English](README.md) · [Türkçe](README.tr.md) · [Son sürüm](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) · [Değişiklik günlüğü](CHANGELOG.md)

**Discord güncellemesinden sonra etkin kurulumu kontrol eden ve BetterDiscord kaybolmuşsa resmî BetterDiscord CLI ile bir kez onaran Windows başlatıcısı.** Yalnız sen Discord’u açtığında çalışır; arka plan hizmeti ya da zamanlanmış görev kurmaz, eklenti ve temalara dokunmaz. Discord veya BetterDiscord’un resmî ürünü değildir.

**Hızlı başlangıç:** [Son sürümden](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) ZIP dosyasını indir, çıkar, `Install.cmd` dosyasına çift tıkla ve oluşan **Discord (BetterDiscord Auto Repair)** kısayolunu bir kez görev çubuğuna sabitle.

## Gereksinimler

- Kullanıcı hesabına Discord’un (Stable, PTB veya Canary) kurulu olduğu Windows 10 ya da 11.
- Resmî BetterDiscord CLI. Yoksa kurulum betiği onu `winget` ile ekler.
- Yönetici hakkı gerekmez.

## Kurulum

1. [Son sürümü](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) aç; ZIP dosyasını ve `SHA256SUMS.txt` dosyasını **aynı sürümden** indir. ZIP’in SHA-256 değerini sağlama dosyasıyla karşılaştır.
2. ZIP’i tamamen çıkar ve kanalına uygun dosyayı çalıştır:
   - Stable: `Install.cmd`
   - PTB: `Install-PTB.cmd`
   - Canary: `Install-Canary.cmd`
3. Oluşan `Discord (BetterDiscord Auto Repair)` kısayolunu görev çubuğuna bir kez sabitle ve bundan sonra onu kullan. Discord’un kendi `Discord.lnk` dosyası her güncellemede yeniden oluşabilir; onu sabitleme.

Çalıştırılabilir dosya açık kaynaklıdır ama kod imzalı değildir; Windows SmartScreen uyarı verebilir. Çalıştırmadan önce [SECURITY.md](SECURITY.md) dosyasını oku. Discord istemcisini değiştirmek Discord’un koşullarıyla çatışabilir ve gelecekteki bir güncellemede bozulabilir; kurmadan önce bu sınırı değerlendir.

## Kaldırma

Çıkardığın klasördeki `Uninstall.cmd` dosyasına çift tıkla. Özgün kısayolların geri gelir, başlatıcının yerel durumu silinir. BetterDiscord, eklentiler ve temalar olduğu gibi kalır.

## Çalışma mantığı

~~~mermaid
flowchart LR
 A[Kanalı incele] --> B{Oturum açık mı?}
 B -->|Evet| C[Kesinti yapma]
 B -->|Hayır| D[Etkin çekirdeği incele]
 D --> E{Onarım gerekiyor mu?}
 E -->|Hayır| F[Başlat]
 E -->|Evet| G[Korumalı onarım]
 G --> H[Yeniden kontrol et ve başlat]
~~~

| Davranış | Amacı |
|---|---|
| Etkin işlem ve sayısal sürüm keşfi | Güncelleme sonrasında eski klasörü seçmemek. |
| Enjeksiyon sağlığı kontrolü | Bir sözcük eşleşmesini çalışan enjeksiyon sanmamak. |
| Deneme/bekleme durumu | Otomatik onarım döngüsünü önlemek. |
| Açık oturum sınırı | Yeni başlatma isteğiyle çalışan istemciyi kesmemek. |
| ASAR yedek/geri alma yolu | Dosya değiştirme başarısızsa geri dönüşü korumak. |
| Tanı yollarının temizlenmesi | Özel kullanıcı yollarını yayımlamadan gerekli kanıtı paylaşmak. |

## Sorun giderme

Önce [sorun giderme kılavuzuna](TROUBLESHOOTING.md) (`BDCLI_NOT_FOUND`, `REPAIR_DEFERRED`, `RETRY_GUARD` gibi hata kodları), sonra [SUPPORT.md](SUPPORT.md) dosyasına bak. Bir kanal (`stable`, `ptb` veya `canary`) için tanı raporu almak istersen PowerShell’de şunu çalıştır:

~~~powershell
& "$env:LOCALAPPDATA\Programs\BetterDiscordAutoRepairLauncher\BetterDiscordAutoRepairLauncher.exe" --channel stable --diagnose "$env:TEMP\bdarl-diagnostics.txt"
Get-Content "$env:TEMP\bdarl-diagnostics.txt"
~~~

Rapor yalnız doğru/yanlış değerleri ve sürümleri içerir; eklenti listesi ya da kişisel yol yoktur. Issue’ya token, tam özel log veya temizlenmemiş kullanıcı yolu koyma.

<details>
<summary><strong>Kaynaktan derleme ve test</strong></summary>

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/build.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File tests/Package.Tests.ps1
~~~

[Derleyici](scripts/build.ps1) başlatıcıyı ve izole çekirdek testlerini derler. [Paket testleri](tests/Package.Tests.ps1) kurulum/paket kurallarını inceler; gerçek Discord uyumluluğunu tek başına kanıtlamaz. Gerçek istemciyi onarmak zararsız birim testi değildir.

C# testleri geçici örnekler kullanır. Geçici klasör izin hatası test/ortam sınırıdır; Discord kurulumunun bozuk olduğunu göstermez. Tekrarlanabilir Windows kontrolleri [CI iş akışında](.github/workflows/ci.yml) bulunur.

</details>

## Diğer

- Tasarım: [mimari](docs/ARCHITECTURE.md) ve [araştırma notları](docs/RESEARCH.md). Gizlilik: [PRIVACY.md](PRIVACY.md). Katkı: [CONTRIBUTING.md](CONTRIBUTING.md).
- Kaynak: [başlatıcı](src) ve [testler](tests).
- Paketleme kontrollerinin ve birim testlerin geçmesi, her Discord sürümüyle uyumun kanıtı değildir; ayrıntı için sürüm notlarına bak.
- Lisans: [MIT](LICENSE).

[Yiğit Yıldız](https://github.com/yigityildiz0) tarafından yapıldı.
