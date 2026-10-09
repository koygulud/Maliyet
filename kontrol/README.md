# Maliyet aylık sonuç kontrolü (Codex / asistan rehberi)

Bu klasör, Hishtil **Fitap.Maliyet** programı bir dönemi hesapladıktan sonra sonucun doğru ve eksiksiz olup olmadığını **salt-okunur** kontrol eder. Aşağıdaki sırayla ilerle, bulduklarını Deniz'e raporla.

## 1. Değişmez kurallar

- **Sadece okuma.** Buradaki dosyalar yalnızca `SELECT` yapar, yalnızca `#geçici` tablolara yazar. Canlı veritabanına (MALIYET, FITAP_H, GOLDSON) yazma, prosedür çalıştırma, `ENUM`/`SEEDACT` düzeltme gibi işleri **Deniz'in açık onayı olmadan yapma**.
- **Fitap'ta kayıt silme yok.** Çift kayıt ya da geriye tarihli kayıt bulsan bile sadece raporla.
- **Şifre hiçbir dosyaya yazılmaz.** Çalıştırıcı şifreyi `MALIYET_SQL_SIFRE` ortam değişkeninden okur. Değeri Deniz'den öğren.
- Hesaplama sürerken (`K01f1`/`K01f3` UYARI, `04` başlığında `DEVAM`) çıkan sonuçlar geçicidir. Bitmesini bekle, sonra tekrar çalıştır.

## 2. Ön koşullar

- DNZ1 ya da Tailscale ağındaki bir makine; `tailscale up --accept-routes` açık olmalı.
- Sunucu: canlı Hishtil SQL (FILE). Varsayılan `[fd7a:115c:a1e0:b1a:0:5:c0a8:32],1433` (4via6), yedek `100.90.234.32,14333`. Kullanıcı `sa`.
- `sqlcmd` (ODBC 17/18 Client SDK). Çalıştırıcı önce `C:\Program Files\Microsoft SQL Server\Client SDK\ODBC\170\Tools\Binn\sqlcmd.exe` yolunu dener.

## 3. Çalıştırma

```powershell
# repo kökünden; Ay = dönemin ilk günü, Ver = 03 (Sayım, asıl kullanılan) / 01 Gerçekleşen / 02 Planlanan
powershell -ExecutionPolicy Bypass -File kontrol\calistir.ps1 -Ay 2026-09-01 -Ver 03
# yalnız bazı dosyalar:
powershell -ExecutionPolicy Bypass -File kontrol\calistir.ps1 -Ay 2026-09-01 -Dosyalar 01,02
```

- Çıktı klasörü: `kontrol\sonuc\<YYYY-MM>_v<VER>_<zaman>\`. Her SQL dosyası için ayrıntılı bir `.txt` ve tüm sonuçları içeren `ozet.txt`.
- Makinece okunur satır biçimi `NN|SONUC|<kod>|GECTI/UYARI/KALDI/ATLA|<açıklama>`.
- Çıkış kodu: `0` KALDI yok, `2` en az bir KALDI, `3` bağlantı hatası.
- Elle çalıştırmak istersen: `sqlcmd -S <sunucu> -U sa -P <şifre> -d MALIYET -C -W -s "|" -f 65001 -v AY="2026-09-01" VER="03" -i kontrol\01_onkosul.sql -o cikti.txt`. Konsolda Türkçe harfler bozulabilir, `-o` ile dosyaya yaz. Git Bash'te `-i` yolunu ters bölü ile ver.

## 4. Okuma sırası

1. **`01_onkosul`** önce okunur. Burada KALDI varsa çalıştırmanın kendisi hatalıdır; diğer dosyaların sonuçlarını yorumlama.
   - `K01b1`/`K01b2` KALDI: Hazırlık **eski exe** ile yapılmış. Sayım ve ekimhane prosedürlerinde 2026-10-08 düzeltmelerinin işaretleri yok. Yeni exe ile **Sayım Yükle → Hazırlık → Maliyet** tekrar edilmeli. 8 Ekim'de FILE'da eski exe kullanılmıştı; bu risk gerçek.
   - `K01b4` KALDI: 2026-10-09 düzeltmeleri yok, yani hazırlık ve/veya maliyet 9 Ekim öncesi bir exe ile yapılmış. Kontrol edilen işaretler:
     - D3: SAYIM prosedüründe `GRUPKODU = 5 AND (` metni.
     - D2: `SAYIMDUZELTME_<dönem>` prosedürü var ve DONEMSONU'da `515, 590` geçiyor.
     - D1: safha 2/4'te 11 kaydı 12'den önce yazılmış.
     `K01b1` 8 Ekim exe'sini de GEÇTİ sayar; asıl karar `K01b4`'te.
   - `K01a1` KALDI: adımlar yanlış sırada (örneğin Sayım Yükle, Hazırlık'tan sonra yapılmış). Hazırlık ve Maliyet tekrar çalıştırılmalı.
   - `K01d1` KALDI: Adana aşı yatağı sayımı Merkez masasına yazılmış (eski Sayım Yükle hatası). Yeni exe ile Sayım Yükle tekrar yapılmalı.
   - `K01c2`/`K01c3`: Excel'deki sayım Fitap'a eksik aktarılmış ya da masa/oda adı eşleşmemiş.
   - `K01e*`: aktarım (ünite veri) Exceli ve ICMAL.
2. **`02_sayim_dengesi`**: Safha 2/4/5 × işyeri bazında kitap DS ile sayım (`K02a`), maliyetin DS miktarı (`TRCODE 15`) ile sayım (`K02b`), ürün bazında fark (`K02c`) ve yazılan düzeltmeler (`K02d`).
3. **`03_negatif_donuk`**: Negatif DS miktar/tutar, "donuk" satırlar (miktarsız tutar ya da tutarsız miktar) ve aykırı birim maliyetler.
4. **`04_satis_smm_denge`**: Sahte 1 adetlik satışlar (`Satış=-1` yaması), SMM ve **tutar dengesi**.
   - `K04c`: 590 hariç ölçülür; sayım düzeltmesi öncesi askıdaki farkı gösterir.
   - `K04c4`: TRCODE 590 sayım düzeltmesinin net ve brüt tutarı, −4 (SMM kalıntısı) payı ve 590 sonrası kalan fark. Normalde 590 sonrası kalan fark 0'dır.
5. **`05_cift_kayit_etkisi`**: Fitap'ta dakikalar arayla birebir aynı girilmiş geçiş kayıtları (A/B/C kesin, D/E şüpheli) ve maliyete etkisi. Veri kalitesi raporudur, en fazla UYARI verir.
6. **`06_program_hata_raporu`**: Programın kendi hata raporu ekranlarındaki kontroller. `K06l`, programın "Sayım düzeltmesi" satırlarıyla (TRCODE 590) eşleşir.

Her dosyanın başında ayrıntılı kurallar ve eşikler yorum olarak yazılı. Bir KALDI ya da UYARI'yı açıklarken o dosyanın ilgili `=== Kxx ===` bölümündeki tabloya ve "en büyük 20" listesine bak, somut ekim/ürün numarası ver.

## 5. Bilinen durumlar (yeni KALDI ile karıştırma)

| Konu | Durum | İlgili kontrol |
|---|---|---|
| Malzeme/tohum negatif DS ≈ −73,8 M TL (en büyüğü Domates Kuzeyköy tohumu) | Eskiden beri var, bu düzeltmelerle ilgisiz. Yalnız aylık %10'dan fazla büyürse KALDI. | K03a3 |
| `Satış = -1` yaması: DS'i 0 olan, fire olup satışı olmayan satırlara sahte 1 adet satış yazar, kalan maliyeti satışa yükler | Eski yama, 9 Ekim'den beri yalnız safha 5'te (D3). `K04a2` artık 0 olmalı. Eylül-Kasım arasında doğal olarak artar. | K04a, K04a2, K05d |
| **TRCODE 590 Sayım düzeltmesi** (D2, 9 Ekim): DS stoku 0 olan yarımamul anahtarında kalan tutar 590 ile kapatılır. Devretmez, SMM'ye girmez. KAYNAKEKIMNO −2 = DS stok 0, −4 = satışlı ekimde SMM kalıntısı | Muhasebede "sayım düzeltmesi" kalemi. Büyüklüğü her ay `K04c4` ile izlenir; brüt 2 M üstü dikkat ister. | K04c, K04c4, K06l |
| Fitap'ta çift girilmiş geçiş kayıtları (2025'ten beri 418 kayıt) | Silme yapılmadı. Liste Seher Hanım'a teyit için gönderildi. | K05a/K05b |
| Kapanmış döneme geriye tarihli kayıt (örnek: plan 726546, 18.09'da 27.08 tarihli giriş) | Önceki ayda hesaba girmez, bu ayda girişsiz çıkış bırakır. | K01g2, K02a/c, K03c |
| Safha 1 (ekimhane) ve safha 3 (aşı odası) kronik donuk stok, 4 ekim / 40.110 adet | Eskiden beri var. | K03b3, K06g |
| Önceki ay ESKİ kodla hesaplandıysa (Ağustos-2026 ve öncesi) | Safha 2/4 karşılaştırmaları (K03d/K03e) kod farkını da yansıtır. Dosyalar bunu not eder. | K03d, K03e |

## 6. Eylül-2026 referans sonucu (v03, 8 Ekim 23:46; D1–D3 ÖNCESİ kodla)

> 9 Ekim düzeltmeleriyle (D1 ara safha sırası, D2 sayım düzeltmesi 590, D3 yama yalnız safha 5) Eylül yeniden hesaplanınca beklenenler:
> - `K04c4`: 590 net ≈ +7,6 M (D1'siz +9,97 M); 590 sonrası kalan fark 0.
> - `K04a2`: 0.
> - Safha 2/4'ten seraya giden 512 yaklaşık 2,4 M azalır.
>
> **Gerçekleşen (9 Ekim 09:17, D1–D3 exe):**
> - Tutar dengesi 0,00 (590 sonrası kalan fark 0 anahtar).
> - 590: 139 kayıt (19 tanesi 100 bin üstü), net +7.620.619 TL, brüt 12,65 M. Bunun +7.472.916'sı safha 4 Adana; −4 SMM kalıntısı +171.626.
> - Satış maliyeti (SMM, safha 5) 189,58 M'den 187,41 M'ye indi (−2,16 M). Fide dönem sonu stok tutarı (DS) 50,63 M'den 50,29 M'ye indi. Miktarlar değişmedi.
> - `K04a2` 0, `K01b4` GEÇTİ.
> - Kalan KALDI'lar: `K02b` (Merkez sera −5.740, işyerleri arası geçiş, eski hata) ve `K03d`/`K03e` (birim maliyet; Adana TRCODE 9 eksikliği ve önceki ayın eski kodla hesaplanması).
> - `K04c` artık 590 hariç ölçer; tanım gereği 590 kadar fark gösterir. Karar `K04c4`'tedir.
>
> Aşağıdaki liste eski kodla (8 Ekim) hesaplanan duruma aittir.

Toplam **KALDI 4, UYARI 21, GEÇTİ 32**. Bu bir referans noktasıdır, "kabul edilmiş" anlamına gelmez:

- **K04c KALDI (yeni kodun açığı, düzeltme bekliyor):** tutar dengesi net −9,97 M TL (brüt 15,4 M); Ağustos'ta +9.621 TL idi. −9,82 M'si (%98) safha 2/4'te. Mekanizma:
  1. Fitap'taki çift aşı yatağı çıkışları ve kesimden sonra girilen geçmiş tarihli girişler, sınırsız sarf katsayısıyla (`yarimamulsarfislemi`, ekimmiktar/uretimmiktar) birleşti. Bu, Mart–Mayıs 2026'da mevcut tutarın katlarını seraya ve SMM'ye çekti.
  2. Geride kalan negatif bakiye eski kodda negatif DS olarak gizli devretti (Adana safha 4: Haziran −8,03 M, Temmuz −8,02 M, Ağustos −8,08 M).
  3. 2026-10-08'de eklenen safha 2/4 sayım eşitlemesi miktarı 0'a çekti, ama yeni `maliyet_arasafha_sayim` adımı tutarı taşıyamadı:
     - (A) giriş ≤ 0 iken `return` ediyor (−7,47 M);
     - (B) artı sayım farkında 511 tutarı 0 kalıyor, çünkü adım 12 sarfından sonra çalışıyor (−2,35 M).
  4. `DONEMSONUHESAPLAMA` DsStok = 0 olan anahtara 515 yazmıyor, bu yüzden tutar sessizce düşüyor.

  `K04a2`'deki 215 safha 2/4 `Satış=-1` satırı bu anahtarların işaretidir; yamanın kendi tutar etkisi küçüktür.
- **K04a UYARI:** sahte satış 237 anahtar, 10,0 M TL (Ağustos 1,05 M); bunun 9,2 M'si Adana'da. Yeni kodla ilgisi yok, kaynağı veri:
  - (a) Adana'da Eylül'de anaç/üst aşıya sarf (`SEEDACT TRCODE 9`) hiç girilmemiş, son kayıt 27.08'de. 33 anaç/üst ürün −5,17 M; Adana aşı odası üretimi 0 TL maliyetle kalmış.
  - (b) 03–17.09 arasında 165 HT4 satış fişi Logo'da işyeri 0, ambar 50 ile kesilmiş (457 bin adet). 66 ürün −3,65 M.
  - Ayrıca B-1 ve B-7 seraları sayım Excel'inde yok.
- **K02b KALDI:** Merkez sera maliyet DS miktarı sayımdan 5.740 adet eksik. 4 ürün (194869, 198990, 206102, 205775) Adana aşı yatağından Merkez seraya geçmiş; `Sqltext.EkimSarflar` önceki safha sarfını yalnız aynı işyerinde aradığı için 13/513 ve 15 yazılmıyor. Eski hata, Ağustos'ta da −3.875 vardı.
- **K03d/K03e KALDI:** aykırı birim maliyetler (161438 safha 5 Adana: 643 adet, 1,33 M TL) ve Adana safha 4/5 ortalama birim maliyetinde sert düşüş. Kısmen veri (TRCODE 9 eksikliği), kısmen önceki ayın eski kodla hesaplanması.
- **K01g2 / K02a UYARI:** Adana aşı yatağı ürün 198741, kitapta −2.203. Kaynak geriye tarihli kayıt (plan 726546). SAYIM prosedürü sonundaki eski ERROR kuralı (Stok = Üretim = Transfer = 0 ise düzeltmeyi sıfırla) sayım farkını sildi. Maliyet DS toplamının 35.331 çıkması tesadüf: bu satırın TRCODE 15'i yok.
- Kök sebep analizinin sorguları: `scratchpad\analiz\` (oturum klasörü). Yeni bir ay kontrol edildiğinde bu maddeler hâlâ çıkıyorsa "Eylül'deki bilinen sorun devam ediyor" diye raporla, büyüklükleri karşılaştır.

## 7. Raporlama biçimi (Deniz'e)

1. Dönem/versiyon ve çalıştırmanın geçerliliği (`01` özeti).
2. KALDI'lar: her biri için kod, bir cümlelik anlam, somut ekim/ürün/tutar ve önceki aya göre durum.
3. Yeni UYARI'lar. Bilinen durumları tek satırda topla.
4. Önerilen aksiyon. Canlıya yazma gerektirenleri ayrıca işaretle ve onay iste.

## 8. Teknik notlar

- Dosyalar dönem adını (`Eylül-2026` gibi özel harfli) `ML_005_PERIOD`'dan `TARIH1 = $(AY)` ile bulur. Sayım numarası `YYAA` biçimindedir (2609).
- Maliyet tablolarında `EKIMNO` / `[Ekim No]` yarı mamul satırlarında ürünün `ITEMREF`'idir. Fitap'taki ekim numarası `SEEDACT.PLANNO = SEEDPLAN.PLNNO`'dur.
- Aynı oturumda ilk `sqlcmd` çalışması bazen çıktıyı CP857 kodlamasıyla yazıyor. Çalıştırıcı bunun için önce bir ısınma sorgusu atar. `SONUC` satırları ASCII olduğu için etkilenmez.
- `01_onkosul.sql` içinde `USE MALIYET;` var; diğer dosyalar `-d MALIYET` ile çalıştırılmalı (çalıştırıcı bunu yapıyor).
