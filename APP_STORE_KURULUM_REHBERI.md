# 🍎 Okey 101 Hesapla — App Store Kurulum & Yayın Rehberi

Bu belge, **Okey 101 Hesapla** uygulamasının iOS / App Store Connect yayınlama adımlarını, canlı reklam ID'lerini ve mağaza yapılandırma bilgilerini içerir.

---

## 📌 1. Uygulama & Kimlik Bilgileri

| Parametre | Değer |
| :--- | :--- |
| **Uygulama Adı** | Okey 101 Hesapla |
| **Bundle ID** | `com.okey101.hesapla` |
| **Birincil Dil** | Türkçe (Turkish) |
| **SKU** | `okey101hesapla-ios` |
| **Uygulama Versiyonu** | 2.0 (Build 3) |

---

## 📢 2. AdMob Canlı Reklam Kimlikleri (Live Ad Unit IDs)

### 🤖 Android (Google Play)
- **App ID:** `ca-app-pub-2797060940023450~4198535072`
- **Banner Ad Unit ID:** `ca-app-pub-2797060940023450/5459645853`
- **Interstitial Ad Unit ID:** `ca-app-pub-2797060940023450/1572371733`

### 🍏 iOS (App Store)
- **App ID:** `ca-app-pub-2797060940023450~5834807801`
- **Banner Ad Unit ID:** `ca-app-pub-2797060940023450/3803646034`
- **Interstitial Ad Unit ID:** `ca-app-pub-2797060940023450/5643236119`

---

## 📲 3. App Store Connect Mağaza Görselleri

Görseller projedeki **`AppStoreAssets`** klasöründe kayıtlıdır:

- **iPhone (Mobil) Görselleri:**
  - `AppStoreAssets/iphone_screenshot_1.png` *(Tekli Mod)*
  - `AppStoreAssets/iphone_screenshot_2.png` *(Eşli Mod)*
  - `AppStoreAssets/iphone_screenshot_3.png` *(Skor Giriş Modalı)*
- **iPad (Tablet) Görselleri:**
  - `AppStoreAssets/ipad_screenshot_1.png` *(iPad Tekli)*
  - `AppStoreAssets/ipad_screenshot_2.png` *(iPad Eşli)*
  - `AppStoreAssets/ipad_screenshot_3.png` *(iPad Modal)*

---

## 🍏 4. Mac Üzerinden .IPA Derleme & Yükleme

Mac cihazında terminali açıp proje dizininde şu komutu çalıştırarak `.ipa` paketini oluşturun:

```bash
dotnet publish -f net9.0-ios -c Release -p:ArchiveOnBuild=true
```

Oluşan `.ipa` dosyası adresi:
📂 `bin/Release/net9.0-ios/ios-arm64/publish/Okey101Hesapla.ipa`

**Yükleme:** Mac App Store'dan ücretsiz **Transporter** uygulamasını indirin, oluşan `.ipa` dosyasını Transporter'a sürükleyin ve **"Deliver / Gönder"** butonuna basın.

---

## 🌐 5. Windows Üzerinden Mağaza Bilgilerini Doldurma

[appstoreconnect.apple.com](https://appstoreconnect.apple.com) adresine giderek Windows tarayıcınızdan:
1. Ekran görüntülerini (`AppStoreAssets`) yükleyin.
2. Fiyatlandırma, açıklama, anahtar kelimeler ve yaş sınırını belirleyin.
3. Transporter ile Mac'ten yüklediğiniz `.ipa` dosyasını **"Yapı / Build"** kısmından seçip İncelemeye Gönderin.
