# 🎮 Okey 101 Hesapla - Google Play Kapalı Test Rehberi

Bu rehber, uygulamanızı Google Play Console'da kapalı teste almak için gereken tüm adımları ve doldurulacak içerikleri içerir.

---

## 📋 Ön Gereksinimler 

- [ ] Google Play Developer hesabı (25$ tek seferlik ücret)
- [ ] İmzalı AAB dosyası: `PlayStoreAssets\Okey101Hesapla-v1.1-Signed.aab`
- [ ] Uygulama ikonu (512x512): `PlayStoreAssets\app_icon_512.png`
- [ ] Feature graphic (1024x500): `PlayStoreAssets\feature_graphic.png`
- [ ] Ekran görüntüleri: `PlayStoreAssets\screenshot_1.png`, `screenshot_2.png`, `screenshot_3.png`

---

## 🚀 ADIM 1: Google Play Console'a Giriş

1. [Google Play Console](https://play.google.com/console) adresine gidin
2. Developer hesabınızla giriş yapın
3. Ana sayfada **"Uygulama oluştur"** (Create app) butonuna tıklayın

---

## 🚀 ADIM 2: Uygulama Oluşturma

### Uygulama Detayları Formu

| Alan | Doldurulacak Değer |
|------|-------------------|
| **Uygulama adı** | `Okey 101 Yaz Boz` |
| **Varsayılan dil** | `Türkçe (Türkiye) - tr-TR` |
| **Uygulama veya oyun** | `Oyun` seçin |
| **Ücretsiz veya ücretli** | `Ücretsiz` seçin |

### Beyanlar (Tüm kutucukları işaretleyin)
- [x] Geliştirici Programı Politikaları
- [x] ABD ihracat yasaları

**"Uygulama oluştur"** butonuna tıklayın.

---

## 🚀 ADIM 3: Gösterge Tablosu Görevleri

Uygulama oluşturulduktan sonra sol menüde birçok bölüm göreceksiniz. Bunları sırasıyla tamamlayın:

---
  
### 📱 3.1 Uygulama İçeriği (App content)

Sol menüden **"Uygulama içeriği"** (Policy > App content) seçin.

#### 3.1.1 Gizlilik Politikası

| Alan | Değer |
|------|-------|
| **Gizlilik politikası URL'si** | `https://sites.google.com/view/okey101-privacy` |

> ⚠️ Henüz gizlilik politikası sayfanız yoksa, Google Sites'ta ücretsiz oluşturabilirsiniz.

<details>
<summary>📄 Gizlilik Politikası Örnek Metni (Kopyala-Yapıştır)</summary>

```
Okey 101 Yaz Boz Gizlilik Politikası

Son güncelleme: 15 Aralık 2024

1. Genel Bakış
Okey 101 Yaz Boz uygulaması, kullanıcı gizliliğine saygı gösterir.

2. Toplanan Veriler
Bu uygulama herhangi bir kişisel veri TOPLAMAZ. Tüm oyun verileri
(oyuncu isimleri, skorlar) yalnızca cihazınızda yerel olarak saklanır.

3. Veri Paylaşımı
Hiçbir veri üçüncü taraflarla paylaşılmaz.

4. Reklamlar
Uygulama Google AdMob reklamları gösterebilir. AdMob'un kendi
gizlilik politikası için: https://policies.google.com/privacy

5. Çocukların Gizliliği
Bu uygulama çocuklara yönelik değildir ve 13 yaş altı kullanıcılardan
kasıtlı olarak veri toplamaz.

6. İletişim
Sorularınız için: [e-posta adresiniz]

7. Değişiklikler
Bu politika önceden haber verilmeksizin güncellenebilir.
```

</details>

#### 3.1.2 Reklam (Ads)

| Soru | Cevap |
|------|-------|
| Uygulamanız reklam içeriyor mu? | **Evet** (AdMob kullanıldığı için) |

#### 3.1.3 Uygulama Erişimi (App access)

| Soru | Cevap |
|------|-------|
| Tüm işlevler kısıtlama olmadan kullanılabilir mi? | **Evet, tüm işlevler özel erişim olmadan kullanılabilir** |

#### 3.1.4 İçerik Derecelendirmesi (Content ratings)

**"Anketi başlat"** butonuna tıklayın ve şu şekilde doldurun:

| Soru | Cevap |
|------|-------|
| E-posta adresi | `[kendi e-postanız]` |
| Kategori | `Oyun` → `Tüm diğer oyun türleri` |

**IARC Anketi Cevapları:**

| Soru | Cevap |
|------|-------|
| Şiddet | Hayır |
| Cinsel içerik | Hayır |
| Küfür/kaba dil | Hayır |
| Kontrollü maddeler (alkol, uyuşturucu) | Hayır |
| Kullanıcı tarafından oluşturulan içerik | Hayır |
| Kullanıcılar arası iletişim | Hayır |
| Konum paylaşımı | Hayır |
| Dijital satın alma | Hayır |
| Kumar/bahis (gerçek para) | Hayır |

> ✅ Sonuç: Muhtemelen **PEGI 3** veya **Herkes** derecelendirmesi alacaksınız.

#### 3.1.5 Hedef Kitle (Target audience)

| Soru | Cevap |
|------|-------|
| Hedef yaş grubu | `13-15`, `16-17`, `18 ve üzeri` (hepsini seçin) |
| Çocuklara yönelik mi? | **Hayır** |

#### 3.1.6 Veri Güvenliği (Data safety)

| Soru | Cevap |
|------|-------|
| Uygulama zorunlu kullanıcı verisi türlerinden herhangi birini topluyor veya paylaşıyor mu? | **Hayır** |
| Kullanıcı verilerini şifreliyor musunuz? | **Evet** (yerel depolama) |
| Kullanıcılar veri silme talebinde bulunabilir mi? | **Hayır** (çünkü veri toplamıyoruz) |

**Reklam bölümü için:**

| Soru | Cevap |
|------|-------|
| Reklam kimlikleri toplanıyor mu? | **Evet** (AdMob için) |
| Amaç | **Reklam veya pazarlama** |

#### 3.1.7 Haber Uygulamaları
- **"Bu bir haber uygulaması değil"** seçin

#### 3.1.8 COVID-19 İletişim Uygulaması
- **"Bu bir COVID-19 uygulaması değil"** seçin

#### 3.1.9 Devlet Uygulamaları
- **"Bu bir devlet uygulaması değil"** seçin

#### 3.1.10 Finansal Özellikler
- **"Finansal özellik yok"** seçin

---

### 🏪 3.2 Mağaza Girişi (Store listing)

Sol menüden **"Ana mağaza girişi"** (Store presence > Main store listing) seçin.

#### Uygulama Detayları

| Alan | İçerik |
|------|--------|
| **Uygulama adı** | `Okey 101 Yaz Boz` |

---

#### 📝 Kısa Açıklama (80 karakter max)

```
Okey 101 skor takip uygulaması. Tekli ve eşli modda kolayca puan hesapla!
```

---

#### 📝 Tam Açıklama (4000 karakter max)

```
🎮 OKEY 101 YAZ BOZ - Pratik Skor Takip Uygulaması

Okey 101 oynayan herkes için vazgeçilmez yardımcı! Artık kağıt kalem derdini unutun, skorları anında kaydedin ve oyunun keyfini çıkarın.

✨ ÖNE ÇIKAN ÖZELLİKLER:

🎯 TEKLİ MOD (4 Oyuncu)
• 4 oyuncuya kadar bireysel skor takibi
• Her oyuncu için ayrı puan hesaplama
• Anlık toplam skor görüntüleme

👥 EŞLİ MOD (2 Takım)
• 2 takım halinde eşli oyun desteği
• Takım bazlı skor hesaplama
• Ortaklar için kolay puan takibi

📊 AKILLI SKOR GİRİŞİ:

🏆 Bitiren Seç Modu:
• Eli bitiren oyuncuyu seçin
• Normal (-101), Okey (-202) bitişleri
• Çiftten Normal (-202), Çiftten Okey (-404)
• Açanlar için otomatik taş toplam hesabı
• Açmayanlar için 202 ceza puanı

✏️ Manuel Skor Modu:
• İstediğiniz puanı doğrudan girin
• Eksi ve artı değerler desteklenir
• Hatalı giriş düzeltme imkanı

⚙️ ESNEK OYUN AYARLARI:

• 5 El, 7 El, 11 El hazır seçenekleri
• Manuel el sayısı belirleme
• Oyun ortasında el sayısı değiştirme
• Oyuncu isimlerini özelleştirme
• Yeni oyun başlatma

🎨 MODERN TASARIM:

• Koyu tema ile göz yorulmaz tasarım
• Büyük ve okunaklı skorlar
• Tek dokunuşla kolay skor girişi
• Hızlı ve akıcı kullanım deneyimi

📱 TEKNİK ÖZELLİKLER:

• Tüm veriler cihazınızda güvenle saklanır
• İnternet bağlantısı gerektirmez (reklamlar hariç)
• Düşük pil tüketimi
• Küçük uygulama boyutu

🎲 NASIL KULLANILIR?

1. Oyun modunu seçin (Tekli/Eşli)
2. El sayısını belirleyin
3. Oyuncu/Takım isimlerini girin
4. Her el sonunda skoru girin
5. Toplamları anlık takip edin!

💡 İPUÇLARI:

• Skor satırına dokunarak hızlıca puan girin
• "Bitiren Seç" ile otomatik hesaplama yapın
• "Manuel Skor Gir" ile özel durumları kaydedin
• İsim değiştirmek için oyuncu adına dokunun

🃏 OKEY 101 KURALLARI HATIRLATMA:

• Eli bitiren: -101 puan (Okey ile -202)
• Açamayanlar: 202 ceza puanı
• Açanlar: Elindeki taşların toplamı
• Çiftten bitirme: Tüm puanlar x2

Ailece, arkadaşlarla veya kahvehanede - Okey 101 Yaz Boz ile skorları artık akıllıca takip edin!

📞 Destek ve önerileriniz için bizimle iletişime geçebilirsiniz.

Keyifli oyunlar! 🎯
```

---

#### 🖼️ Grafikler

| Grafik Türü | Dosya | Gereksinim |
|-------------|-------|------------|
| **Uygulama ikonu** | `app_icon_512.png` | 512x512 PNG |
| **Feature graphic** | `feature_graphic.png` | 1024x500 PNG/JPG |
| **Telefon ekran görüntüleri** (min 2-8) | `screenshot_1.png`, `screenshot_2.png`, `screenshot_3.png` | 16:9 veya 9:16 |

---

#### 📞 İletişim Bilgileri

| Alan | Değer |
|------|-------|
| **E-posta** | `[kendi e-postanız]` |
| **Telefon** | `[opsiyonel]` |
| **Web sitesi** | `[opsiyonel]` |

---

### 📦 3.3 Sürüm Oluşturma (Releases)

Sol menüden **"Test"** → **"Kapalı test"** (Testing > Closed testing) seçin.

#### 3.3.1 Test İzini Oluşturma

1. **"Test izi oluştur"** (Create track) butonuna tıklayın
2. İz adı: `Kapalı Alfa Testi` veya varsayılanı kullanın

#### 3.3.2 Test Grubunu Ayarlama

1. **"Test kullanıcılarını yönet"** (Manage testers) seçeneğine tıklayın
2. **"E-posta listesi oluştur"** seçin

| Alan | Değer |
|------|-------|
| **Liste adı** | `Alfa Test Grubu` |
| **E-postalar** | Test edecek kişilerin Gmail adresleri (satır satır) |

Örnek e-posta listesi:
```
tester1@gmail.com
tester2@gmail.com
tester3@gmail.com
```

#### 3.3.3 Sürüm Yükleme

1. **"Yeni sürüm oluştur"** (Create new release) butonuna tıklayın
2. **"App bundles ve APK'lar"** bölümünde **"Yükle"** butonuna tıklayın
3. `PlayStoreAssets\Okey101Hesapla-v1.1-Signed.aab` dosyasını yükleyin
4. Yükleme tamamlandıktan sonra aşağıdaki bilgileri doldurun:

| Alan | Değer |
|------|-------|
| **Sürüm adı** | `1.0 (1)` veya otomatik oluşan değer |

---

#### 📝 Sürüm Notları

```
⭐ Okey 101 Yaz Boz - İlk Sürüm (v1.0)

🆕 Bu sürümdeki özellikler:
• Tekli mod (4 oyuncu) desteği
• Eşli mod (2 takım) desteği
• Akıllı skor girişi (Bitiren Seç / Manuel)
• Normal, Okey, Çiftten bitirme seçenekleri
• Özelleştirilebilir el sayısı
• Oyuncu ismi düzenleme
• Modern koyu tema tasarım
• Yerel veri saklama

📱 İyi oyunlar!
```

---

5. **"Kaydet"** butonuna tıklayın
6. **"İncelemeye gönder"** (Submit for review) butonuna tıklayın

---

## 🚀 ADIM 4: İnceleme Sonrası

### Test Bağlantısını Paylaşma

İnceleme onaylandıktan sonra (genellikle birkaç saat - birkaç gün):

1. **"Kapalı test"** sayfasına gidin
2. **"Test kullanıcıları"** sekmesinde **"Bağlantıyı kopyala"** seçeneğini kullanın
3. Bu bağlantıyı test kullanıcılarınızla paylaşın

Test kullanıcıları:
1. Bağlantıya tıklar
2. "Test programına katıl" der
3. Birkaç dakika bekler
4. Play Store'dan uygulamayı indirir

---

## 🚀 ADIM 5: Canlıya Alma (Opsiyonel)

Kapalı test başarılı olduktan sonra:

1. Sol menüden **"Üretim"** (Production) seçin
2. **"Yeni sürüm oluştur"** butonuna tıklayın
3. **"Kapalı testten sürümü yükselt"** seçeneğini kullanın
4. Veya AAB'yi tekrar yükleyin
5. Sürüm notlarını yazın
6. **"İncelemeye gönder"** butonuna tıklayın

---

## 📋 Kontrol Listesi

### Uygulama İçeriği ✓
- [ ] Gizlilik politikası URL'si eklendi
- [ ] Reklam beyanı yapıldı
- [ ] Uygulama erişimi tanımlandı
- [ ] İçerik derecelendirmesi tamamlandı
- [ ] Hedef kitle belirlendi
- [ ] Veri güvenliği formu dolduruldu

### Mağaza Girişi ✓
- [ ] Uygulama adı eklendi
- [ ] Kısa açıklama yazıldı
- [ ] Tam açıklama yazıldı
- [ ] Uygulama ikonu yüklendi
- [ ] Feature graphic yüklendi
- [ ] Ekran görüntüleri yüklendi (min 2)
- [ ] İletişim bilgileri eklendi

### Sürüm ✓
- [ ] AAB dosyası yüklendi
- [ ] Sürüm notları yazıldı
- [ ] Test kullanıcıları eklendi
- [ ] İncelemeye gönderildi

---

## ⚠️ Sık Karşılaşılan Hatalar

| Hata | Çözüm |
|------|-------|
| "Gizlilik politikası gerekli" | Gizlilik politikası URL'si eklenmemiş |
| "İçerik derecelendirmesi eksik" | IARC anketini tamamlayın |
| "Veri güvenliği formu eksik" | Tüm veri güvenliği sorularını cevaplayın |
| "Minimum 2 ekran görüntüsü gerekli" | Daha fazla screenshot yükleyin |
| "Feature graphic gerekli" | 1024x500 görsel yükleyin |

---

## 📞 Destek

Sorunlarla karşılaşırsanız:
- Google Play Console Yardım: https://support.google.com/googleplay/android-developer
- Stack Overflow: android + google-play-console tagları

---

**Son güncelleme:** 15 Aralık 2024
