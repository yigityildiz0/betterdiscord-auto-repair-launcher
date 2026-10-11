<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/hero-dark.svg">
  <img src="assets/hero-light.svg" width="1280" alt="BetterDiscord Auto Repair — clear questions, repeatable workflows, reviewable results">
</picture>

# BetterDiscord Auto Repair Launcher

[English](README.md) · [Türkçe](README.tr.md) · [Son sürüm](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) · [Değişiklikler](CHANGELOG.md)

**Etkin Discord kurulumunu kontrol edip gerektiğinde sınırlandırılmış BetterDiscord onarımı yapan Windows başlatıcısı.** AI skill değildir; Discord veya BetterDiscord’un resmî ürünü değildir.

## İndir ve başla

1. [Son sürümü](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) aç. Windows ZIPini ve checksum dosyasını **aynı sürümden** indir.
2. ZIPi aç; **Install or Update** dosyasını çalıştır. Kullandığın Stable, PTB veya Canary kanalını seç.
3. Kısayol ve başlangıç seçeneklerini gözden geçir. Bu işlem Windows hesabına kurulumdur; tarayıcı eklentisi değildir.
4. Yönetilen kısayolu kullan. Sorun varsa art arda onarım denemeden önce tanı çıktısını incele.

Son sürüm bağlantısı sürüm değişince bozulmaz. Eski dosya adını yeni sürüm etiketiyle birleştirme. Üçüncü taraf istemci değişikliği Discord koşulları veya gelecekteki güncellemelerle çatışabilir; kurmadan önce bu sınırı değerlendir.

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

## Tanı ve geri dönüş

[Destek](SUPPORT.md), [güvenlik](SECURITY.md) ve [değişiklik](CHANGELOG.md) belgelerini kullan. Tanı komutu seçilen kanalın inceleme durumunu verir:

~~~powershell
BetterDiscordAutoRepairLauncher.exe --channel stable --diagnose
~~~

Desteklenen kaldırma yolunu kullan; ilgisiz Discord dosyalarını veya başka uygulamaları elle silme. Issue’ya token, tam özel log veya temizlenmemiş kullanıcı yolu koyma.

<details>
<summary><strong>Kaynaktan derleme ve test</strong></summary>

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/build.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File tests/Package.Tests.ps1
~~~

[Derleyici](scripts/build.ps1) başlatıcıyı ve izole çekirdek testlerini derler. [Paket testleri](tests/Package.Tests.ps1) kurulum/paket kurallarını inceler; gerçek Discord uyumluluğunu tek başına kanıtlamaz. Gerçek istemciyi onarmak zararsız birim testi değildir.

C# testleri geçici örnekler kullanır. Geçici klasör izin hatası test/ortam sınırıdır; Discord kurulumunun bozuk olduğunu göstermez. Tekrarlanabilir Windows kontrolleri [CI iş akışında](.github/workflows/ci.yml) bulunur.

</details>

## Kapsam ve bakım

- Kaynak: [başlatıcı](src) ve [testler](tests).
- Lisans: [MIT](LICENSE).
- AI hesabı, model veya ücretli API içermez.
- Paketleme başarısı, birim testleri ve gerçek istemci uyumluluğu farklı iddialardır; ilgili sürüm notunu kontrol et.

[Yigit Yildiz proje dizininin](https://github.com/yigityildiz0) parçası. AI iş akışları için [ayrı skill kütüphanesini](https://github.com/yigityildiz0/universal-ai-skill-library) kullan.
