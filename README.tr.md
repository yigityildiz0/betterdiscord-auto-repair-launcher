<!-- PROJECT-SCOPE -->
## Projenin kapsamı

Windows yardımcı uygulamasıdır. Aşağıdaki mevcut sürüm ve kurulum talimatlarını kullanın. AI skill paketleri [Universal koleksiyonunda](https://github.com/yigityildiz0/universal-ai-skill-library). Bu belge güncellemesi yeni uygulama sürümü veya uyumluluk testi değildir.
<!-- END-PROJECT-SCOPE -->

# BetterDiscord Otomatik Onarım Başlatıcısı

![BetterDiscord Auto Repair Launcher kapak görseli](assets/social-preview.svg)

[English](README.md) · [Son ZIP'i indir](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest/download/BetterDiscord-Auto-Repair-Launcher-v1.0.3.zip) · [Sorun giderme](TROUBLESHOOTING.md)

Discord güncellendikten sonra BetterDiscord enjeksiyonunu kontrol eden; bozulmuşsa resmî BetterDiscord CLI ile bir kez onaran küçük, açık kaynaklı Windows başlatıcısıdır.

Görev Zamanlayıcı yok. Başlangıç girdisi yok. Sürekli arka plan kontrolü yok. VBS/WScript hatası veya siyah pencere yok. Discord'un gerçek `Update.exe` dosyasına dokunmaz.

> Önemli: BetterDiscord üçüncü taraf istemci değişikliğidir. [BetterDiscord'un kendi SSS sayfası](https://docs.betterdiscord.app/users/getting-started/faq) bunun [Discord Hizmet Şartları'na](https://discord.com/terms) aykırı olduğunu söylüyor. Bu proje Discord veya BetterDiscord ile bağlantılı değildir. Kurmadan önce bu riski kabul edip etmediğine karar ver.

## Kurulum — üç adım

1. [Son sürüm ZIP dosyasını indir](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest/download/BetterDiscord-Auto-Repair-Launcher-v1.0.3.zip).
2. ZIP'e sağ tıkla, **Tümünü Ayıkla** de ve çıkan klasörü aç.
3. Normal Discord için **`Install.cmd`** dosyasına çift tıkla. Kurulum sonunda oluşturulan **`Discord (BetterDiscord Auto Repair)`** kısayolunu görev çubuğuna sabitle ve bundan sonra onu kullan.

Discord PTB kullanıyorsan `Install-PTB.cmd`, Canary kullanıyorsan `Install-Canary.cmd` dosyasını çalıştır.

Yönetici yetkisi istemez; yalnız açık olan Windows hesabına kurulur. Resmî BetterDiscord CLI yoksa Windows Paket Yöneticisi üzerinden resmî `betterdiscord.cli` paketini kurar.

### Windows “Bilinmeyen yayıncı” uyarısı gösterirse

EXE bu açık kaynak koddan üretilmiştir fakat ücretli kod imzası yoktur. Bu yüzden SmartScreen uyarı gösterebilir. Çalıştırmadan önce sürüm sayfasındaki `SHA256SUMS.txt` ile ZIP özetini karşılaştır. Başka sitelerden indirme.

## Sistem nasıl çalışıyor?

```text
Discord kısayoluna tıklarsın
          │
          ▼
Discord'un orijinal Update.exe dosyası çalışır
          │
          ▼
Aktif yeni sürüm en fazla 60 saniye gözlenir
          │
          ├─ BetterDiscord sağlıklı ──► hiçbir şey yapmaz
          │
          └─ enjeksiyon eksik ───────► resmî bdcli ile tek onarım
                                           │
                                           ▼
                                  yeni çekirdeği tekrar doğrular
```

- Stable, PTB ve Canary ayrı ayrı desteklenir.
- Çalışan Discord EXE yolu önceliklidir; gerekirse `app-*` sürümleri sayı olarak karşılaştırılır.
- `discord_desktop_core-1`, `-2` ve ilerideki numaralar dinamik bulunur.
- `index.js`, `core.asar` ve BetterDiscord ASAR birlikte doğrulanır.
- Onarım öncesi çalışan ASAR yedeklenir; indirme bozulursa geri konur.
- Bir açılışta en fazla bir onarım yapar; aynı sürümde üç hatadan sonra altı saat bekler.
- Önceden açık Discord oturumunu izinsiz kapatmaz.
- Discord güncellemesi standart `Discord.lnk` adını geri alsa bile launcher-owned görev çubuğu kısayolu korunur.
- Log boyutu sınırlıdır; Windows kullanıcı yolu hata metninde maskelenir.

### Görev çubuğu simgesi neden kayboluyordu?

Discord, Squirrel güncelleyicisiyle her sürümde yeni bir `app-*` klasörü oluşturur ve kendi `Discord.lnk` kısayolunu yeniden yazabilir. Windows bu yolu yeni uygulama gibi gördüğü için eski sabitleme kaybolabiliyor. Kurulum artık Discord'un sahip olduğu `Discord.lnk` yerine **`Discord (BetterDiscord Auto Repair).lnk`** adında ayrı bir kısayol oluşturur. Bunu bir kez görev çubuğuna sabitle; güncellemeler bu dosya adına dokunmaz. Eski Discord simgesini yeni simge çalıştıktan sonra kaldırabilirsin.

## Neleri yapmaz?

- Eklenti veya tema indirmez, silmez, açmaz, kapatmaz ya da güvenli ilan etmez.
- Discord güncellemesini engellemez ve `Update.exe` adını değiştirmez.
- Arka planda sürekli çalışmaz. Onarım, ayarlanan Discord kısayolu kullanıldığında yapılır.
- BetterDiscord kullanımını Discord tarafından desteklenen veya risksiz hâle getirmez.

## Bilgisayarda değişen yerler

| Yer | Amaç |
|---|---|
| `%LOCALAPPDATA%\Programs\BetterDiscordAutoRepairLauncher` | Başlatıcı EXE |
| `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher` | Kanal durumu, dönen loglar ve eski kısayol yedekleri |
| Başlat menüsü/masaüstü Discord kısayolları | Önce yedeklenir, sonra başlatıcıya yönlendirilir |
| `Discord (BetterDiscord Auto Repair).lnk` | Discord güncellemelerinden bağımsız, sabit görev çubuğu kısayolu |

`%APPDATA%\BetterDiscord\plugins` ve `themes` klasörlerine dokunulmaz.

## Kaldırma

İndirdiğin ve ayıkladığın klasörde **`Uninstall.cmd`** dosyasına çift tıkla. Eski kısayollar aynen geri gelir. BetterDiscord, eklentiler ve temalar silinmez.

## Hata kodları

- `BDCLI_NOT_FOUND`: `winget install betterdiscord.cli` çalıştır, sonra Discord'u tekrar aç.
- `REPAIR_DEFERRED`: Discord'u sistem tepsisinden tamamen kapat, sonra kısayolu bir kez kullan.
- `RETRY_GUARD`: hata döngüsü durduruldu; altı saat bekle veya logu incele.
- Log: `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher\stable\launcher.log`

Ayrıntılı çözümler: [TROUBLESHOOTING.md](TROUBLESHOOTING.md).

## Neden bu yaklaşım?

Discord güncellemesi aktif `discord_desktop_core/index.js` dosyasını yenileyebilir. İncelenen topluluk araçlarının bir kısmı güncellemeden önce yama yapıyor, `Update.exe`yi değiştiriyor, sonsuza kadar bekliyor, eski klasör numaralarını sabit kabul ediyor veya doğrulanmamış biçimde kendini güncelliyor. Bu proje güncellemeden sonra, süre sınırına bağlı kontrol yapar ve gerçek enjeksiyonu resmî CLI'ye bırakır.

Araştırma: [docs/RESEARCH.md](docs/RESEARCH.md) · Mimari: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) · Güvenlik: [SECURITY.md](SECURITY.md) · Gizlilik: [PRIVACY.md](PRIVACY.md)

Lisans: [MIT](LICENSE).
