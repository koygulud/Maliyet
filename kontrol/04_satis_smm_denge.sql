/* ============================================================================
   04_satis_smm_denge.sql   --  K04: Sahte satis, SMM ve tutar dengesi
   ----------------------------------------------------------------------------
   SALT-OKUNUR. Yalnizca SELECT; ara sonuclar TABLO DEGISKENLERINDE tutulur
   (INSERT ... EXEC sp_executesql ile doldurulur). Gercek tabloya yazma, DDL,
   ML_/sp_ prosedur cagrisi YOKTUR.

   Calistirma (parametreler sqlcmd -v ile):
     sqlcmd -S "<sunucu>" -U sa -P "<ortamdan>" -d MALIYET -C -l 30 -t 300 -W -s "|"
            -f i:65001,o:65001 -v AY="2026-09-01" VER="03" -i kontrol\04_satis_smm_denge.sql
     AY  = donemin ilk gunu (YYYY-MM-01)   VER = 01 / 02 / 03 (asil kullanilan 03)
     NOT: bu makinedeki sqlcmd (ODBC 17) yalniz "-f 65001" verilince ciktiyi OEM 857
     ile yaziyor (kalem adlarinda bozuk harf); UTF-8 cikti icin "-f i:65001,o:65001".
     Kontrol sonucu (SONUC satirlari) her iki durumda da ASCII'dir.
   Dosya bilerek saf ASCII yazildi: ozel harfli kolon adlari ([Satis], [Cimlenme Cop],
   [Kalem Adi] ...) ve fide tipi aramalari NCHAR() ile kurulur; donem adi
   (Eylul-2026 vb.) ML_005_PERIOD'dan okunur. Sure: 3-7 sn (bu ay + onceki ay okunur).

   CIKTI: PRINT bolum basliklari + tablolar + EN SONDA "SONUC|<kod>|<durum>|<aciklama>"
   satirlari (durum: GECTI / UYARI / KALDI / ATLA). <aciklama> icinde '|' kullanilmaz
   (ilk 3 ayiriciya gore bolunebilir).

   KONTROLLER
   K04a  Sahte satis (safha 5): ekim anahtari (EKIMNO, ACTLINE, BRANCH) bazinda
         TRCODE 7 miktar toplami = -1 olan satislar = "Satis=-1" yamasinin urunu.
         Sayi, 507 tutari, SMM icindeki payi; isyeri x fide tipi (Anac/Ust/Asili/Duz,
         GOLDSON LG_005_ITEMS adindan; ITEMREF TRCODE 7 satirindan alinir, 507
         satirlarinin ITEMREF'i kaynak malzemedir) ve onceki ay karsilastirmasi.
         pay  = sahte 507 TL / toplam safha 5 SMM TL
         oran = sahte anahtar / tum safha 5 satis anahtari (satis hacmi degisse de kiyaslanir)
           GECTI : pay <= %5 ve oran <= %30
           UYARI : pay > %5  veya  oran > %30
           KALDI : pay > %15
         Gecmis (VER 03): Nis %0.83 | May %1.86 (147/1074=%13.7) | Haz %3.45 (107/468=%22.9)
                          Tem %1.57 (69/343=%20.1) | Agu %1.10 (114/661=%17.2)
                          Eyl %5.28 (237/1141=%20.8; 10,0M TL, cogu Adana Ust/Asili/Anac)
         Onceki sezon (sezon sonu yuksek): Haz-25 %30.30 | Tem-25 %2.60 | Agu-25 %9.10 |
         Eyl-25 %21.58 | Eki-25 %6.89 | Kas-25 %16.31 (oran %71.8) | Ara-25 %0.37 |
         Oca-26 %9.24 | Sub-26 %2.75 | Mar-26 %1.21
   K04a2 Ara safha yamasi: YARIMAMUL_MIKTAR'da GRUPKODU <> 5 olup Satis=-1 ve DSSTOK=0
         olan satirlar (= sayim esitlemesiyle DS'i 0'a cekilmis ara safha ekimleri).
         TRCODE 7 yalnizca safha 5 icin uretildiginden bu ekimlerde kalan tutar (1 adetin
         payi, negatif devir, girisi asan cikislar) ne SMM'ye ne DS'ye gider: askida kalir
         -> K04c "DS YOK" safha 2/4. Hesaplama durumundan etkilenmez (YARIMAMUL hazirlikta
         kesinlesir).
           GECTI : 0 satir      UYARI : > 0 satir (sayi ve isyeri kirilimi verilir)
   K04b  SMM (safha 5): TRCODE 7 miktar, TRCODE 507 tutar, ortalama birim maliyet
         (toplam ve sahte satis HARIC), isyeri ve isyeri x tip kirilimi, onceki aya gore
         degisim. Hammadde satisi (SAFHA NULL TRCODE 7) bilgi olarak.
           KALDI : SMM tutari >= 0 iken satis var (isaret hatasi), >= 100.000 adet satan bir
                   isyerinde sahte-haric birim maliyet <= 0, veya tutarsiz (507'siz) satis
                   miktari toplam satisin %5'inden fazla
           UYARI : herhangi bir isyerinde sahte-haric birim maliyetin onceki aya gore
                   ETKIN degisimi %50'den fazla. Etkin degisim = karisim etkisi arindirilmis
                   endeks (bu ayin isyeri x tip adetleri onceki ayin birim maliyetiyle
                   fiyatlanir; kapsam >= %50 ise), degilse ham birim degisimi. Ham degisim
                   urun karisimiyla (Eylulde asili fide agirligi gibi) cok oynar; bilgi icindir.
                   Yalniz iki ayda da >= 100.000 adet (sahte haric) satan isyerleri degerlendirilir
                   (sezon disi Adana gibi dusuk hacimde birim maliyet anlamsizlasir).
           GECTI : aksi halde
         Gecmis etkin (endeks) degisim Merkez/Adana %: May +23.0/+5.8 | Haz +19.8/+20.4 |
         Tem -14.1/+47.0 | Agu +12.1/-6.4 | Eyl -7.8/+24.6.  Ham: May +22.8/-15.1 |
         Haz +13.4/+31.0 | Tem -18.7/-14.8 | Agu -4.8/-6.6 | Eyl +69.3/+47.5.
         Birim (sahte haric, TL/adet): May 13.87, Haz 16.62, Tem 14.17, Agu 13.65, Eyl 21.79.
         2025-07..2026-03 taramasinda kural UYARI verirdi: Tem-25 (Adana -60.9), Agu-25 (Adana
         +160.7); digerleri GECTI (Kas-25 Adana 58.543 adet, Mar-26 onceki Adana 26.817 adet ->
         hacim alti, degerlendirilmez).
   K04b2 SMM anomalileri: tutarsiz satis (TRCODE 7 var, 507 yok/0), pozitif 507
         (ters isaretli SMM: ekimin net maliyeti eksi), 7'siz 507. Esik:
           GECTI : pozitif 507 <= 10 anahtar ve <= 250.000 TL, 507'siz satis <= 1.000 adet,
                   7'siz 507 |tutar| <= 10.000 TL
           UYARI : aksi halde
         Gecmis: pozitif 507 May 5 anahtar/100.391 TL, Haz 2/133.740, Tem 1/3.024, Agu 2/85;
                 507'siz satis yalniz Haz 1 anahtar/1 adet; 7'siz 507 hic yok.
   K04c  Ekim tutar dengesi: KATEGORI tutarlari ile (fark_eyl.sql mantigi)
         FARK = SUM(TRCODE 15/515/590 disi) - SUM(TRCODE 15/515), EKIMNO > 0 anahtarlar.
         590 (D2 sayim duzeltmesi, 2026-10) HARIC tutulur: 590 DS'i 0 olan anahtarin farkini
         tanim geregi sifirlar; dahil edilseydi K04c her zaman GECTI derdi. Boylece K04c
         590 ONCESI askida farki olcer ve gecmis aylarla (590'siz) kiyaslanabilir kalir.
         Karar BRUT farka gore verilir: BRUT = anahtar bazinda SUM(ABS(fark)) (|fark| > 1 TL
         olan anahtarlar). Net fark, farkli ekimlerdeki +/- tutarlar birbirini goturdugunde
         sorunu gizler: Oca-26 net -4.984 TL ama +498.737 / -503.720 (brut 1.002.457 TL).
           GECTI : brut <= 500.000 TL   UYARI : 500.000 - 2.000.000   KALDI : > 2.000.000
         Gecmis brut (2025-07..2026-09): Oca-26 1.002.457 (UYARI), Ara-25 3.444.446 (KALDI),
         Eyl-26 15.429.768 (+2.728.076 / -12.701.692; KALDI); diger aylar <= 370.302.
   K04c2 Malzeme dengesi (EKIMNO 0/NULL): isyeri bazinda netlenmis fark.
           GECTI : her isyerinde |net| <= 1.000 TL   UYARI : <= 100.000   KALDI : > 100.000
   K04c3 Dagitim farki: DS'si OLAN ekim anahtarlarinda |fark| > 1 TL (515 dagitimi
         tutari tam tasimamis). GECTI : 0 anahtar (veya toplam |fark| <= 1.000 TL)
         Gecmis: 2025-07..2026-09 arasi yalniz Oca-26'da 1 anahtar / -243.293 TL; diger aylar 0.
         UYARI : aksi halde.
   K04c4 Sayim duzeltmesi (TRCODE 590, D2): 590 anahtar sayisi (|tutar|>1; Kritik >100.000),
         net/brut TL, KAYNAKEKIMNO=-4 (satisli ekim, SMM kalintisi) payi, safha x isyeri
         dagilimi ve 590 SONRASI kalan ekim farki (590 kapsami disi: YARIMAMUL satiri yok
         veya DS var). 590'in buyuklugu K04c esikleriyle yargilanir (K04c 590 haric).
           ATLA  : ML_005_<VER>_SAYIMDUZELTME_<donem> proseduru yok (D2 oncesi exe; K01b4)
           GECTI : 590 sonrasi kalan brut fark <= 1.000 TL
           UYARI : aksi halde (590 calismamis/eski kalmis ya da kapsam disi anahtar var)
   Hesaplama durumu: o donemde 515 satiri yoksa (maliyet bitmemis) K04c* ATLA,
   K04a/K04b/K04b2 GECTI/KALDI -> UYARI'ya cekilir (safha 5 TRCODE 7 hic yoksa ATLA);
   tabloya son 5 dakika icinde yazilmissa (sys.dm_db_index_usage_stats) "hesaplama
   devam ediyor olabilir" notuyla ayni sekilde UYARI'ya cekilir. K04a2 etkilenmez.

   ----------------------------------------------------------------------------
   TUTAR AKISI VE "TUTAR DENGESI FARKI" NE DEMEK  (kaynak: Maliyet\sqlText.cs
   DonemsonuProsedurOlustur, CimlenmeDagitimProsedurOlustur, YARIMAMULDONEMBASI
   SAYIM proc sonu; Islemler\AylikMaliyetHesaplama.xaml.cs YariMamulCikis /
   yarimamulsarfislemi)
   * MALIYETHESAP her satiri bir miktar/tutar hareketidir; tutarin kategori kirilimi
     MALIYETHESAP_KATEGORI'dedir (MALIYETHESAPREF -> LOGICAREF). Bu kontrol tutari
     KATEGORI'den okur (rapor ve DS hesabi da oradan okur).
     Girisler (+): 500 devir, -1 operasyon, 5xx uretim/transfer/sarf girisleri.
     Cikislar (-): 507 satis maliyeti (SMM), 511 cimlenme kaybi / ara safha sayim
     farki, 514 cop, transfer/sarf cikislari. Cikis tutari yarimamulsarfislemi'nde
     "cikis miktari / giris miktari" oraniyla girislerden pay alinarak yazilir.
   * DONEMSONUHESAPLAMA once 15/515 satirlarini kaldirip yeniden uretir. Her ekim
     anahtari (SAFHA, EKIMNO, ACTLINE, ITEMREF, BRANCH) icin 515 HARIC tum kategori
     tutarlarini toplar ve kalan tutari YARIMAMUL_MIKTAR.DSSTOK oraniyla unitelere
     515 olarak dagitir (KATSAYI = unite DSSTOK / toplam DSSTOK; HAVING SUM(DSSTOK)<>0).
     Ekimin toplam DSSTOK'u 0 ise HIC 515 yazilmaz: kalan tutar ne donem sonu
     stokta ne SMM'de gorunur, sonraki aya da devretmez ("askida tutar").
     => FARK > 0 : DS'siz ekimde pozitif tutar kalmis, DS'ye/SMM'ye tasinmamis
                   (maliyet kaybolmus: stok ve SMM toplam girdiden az).
        FARK < 0 : DS'siz ekimde negatif tutar kalmis (negatif devir, girisi asan
                   cikis) ve dusmus: DS + SMM toplam girdiden fazla.
   * "Satis=-1" yamasi (SAYIM proc sonu): Cop/Cimlenme Cop'u olan, Satis=0 ve DS=0
     kalan YARIMAMUL satirina Satis=-1, Cimlenme Cop+1 yazar. Safha 5'te bu 1 adet
     TRCODE 7/507'ye donusur ve ekimin kalan TUM maliyeti o 1 adetlik satisa yuklenir:
     askida tutar olusmaz ama SMM sisirilir, 1 adetin birim maliyeti anlamsizdir.
     TRCODE 7 sadece safha 5 icin uretilir; yeni sayim esitlemesi (2026-10-08) safha
     2/4'te DS'yi 0'a ceken satirlar uretince yama oralara da duser ve bu ekimlerde
     kalan tutar (pozitif ya da negatif) askida kalir (K04a2 + K04c "DS YOK" safha 2/4).
   * Malzemeler (EKIMNO 0/NULL) icin 15 satirlari ITEMREF(+LOTREF)+BRANCH bazinda
     yazilir; ACTLINE/SAFHA NULL veya 0 oldugundan anahtar bazli bakista ayni
     isyerinde onlarca milyonluk +/- sanal fark gorunur (or. Agustos-2026 Merkez
     -79.6M / +79.6M), isyeri toplaminda sifirlanir. Bu yuzden malzeme isyeri
     bazinda netlenir (K04c2); yalnizca ekim anahtarlari K04c'ye girer.
   * NORMAL BUYUKLUK (VER 03, toplam fark = ekim farki; malzeme Nis-Agu 2026 her ay 0):
       Nisan-2026 +29.445 | Mayis-2026 -43.156 | Haziran-2026 -95.900 |
       Temmuz-2026 +370.302 (safha 4 Merkez tek ekim 362.689) | Agustos-2026 +9.621
       Daha eski: Tem-25 -8.820 | Agu-25 +26.733 | Eyl-25 +15.130 | Eki-25 -26.098 |
       Kas-25 +13.339 | Ara-25 +3.347.166 (tek aykiri ay) | Oca-26 -4.984 | Sub-26 +195.594 |
       Mar-26 +174.944.  Malzeme isyeri neti her ay 0, istisna: Kas-25 Adana +35.825.179,
       Oca-26 Adana +506.277 (K04c2 bu aylarda KALDI verirdi).
     Hepsi "DS YOK" anahtarlardan (DS var anahtarlarda fark 0). Bu yuzden
     |fark| <= 500 bin normal, 0,5-2 milyon incelenmeli, > 2 milyon hata sayilir.
     (Kural brut farka uygulanir; yukaridaki net degerler brut ile ayni, istisna Oca-26:
     net -4.984, brut 1.002.457 -> UYARI.)
   * Agustos-2026 ESKI kodla hesaplandi (safha 2/4 sayim esitlemesi yoktu);
     Eylul-2026'dan itibaren yeni kod. Ay karsilastirmalarinda bunu dikkate alin.
   * Eylul-2026 ilk yeni-kod sonucu (2026-10-08 23:13): ekim farki -9.973.616 TL,
     216 DS YOK anahtar, -9.816.136 TL'si safha 2/4 (Adana safha 4: 113 anahtar
     -8.955.351 TL = 500 devir -4,58M + 511 -1,65M + 512 sarf -4,02M + 513 +1,28M;
     Merkez safha 4: 43 anahtar -685.979). Sayim esitlemesi bu ekimlerin DS'ini 0'a
     cekiyor (cogu Agustostan NEGATIF stok/tutar devreden donuk ekimler; or. 195852
     Asili Karpuz Style+Acar: Stok -113.406, Cimlenme Cop +113.407, Satis -1, DS 0,
     devir tutari -2.248.466 TL); miktar sifirlaniyor ama kalan tutar 515'e de 507'ye
     de gitmiyor -> DS toplam hareketten ~10M fazla. Bu K04c'de KALDI verir; kok
     sebep yeni kodun safha 2/4 icin tutar karsiligi uretmemesi + donuk negatifler.
   ============================================================================ */
SET NOCOUNT ON;
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
SET LOCK_TIMEOUT 5000;

DECLARE @SONUC TABLE (sira int IDENTITY(1,1), satir nvarchar(800));

BEGIN TRY

DECLARE @ay date = '$(AY)';
DECLARE @ver nvarchar(10) = N'$(VER)';
DECLARE @donem nvarchar(30), @onceki nvarchar(30);
SELECT @donem  = MAX(KOD) FROM MALIYET.dbo.ML_005_PERIOD WHERE TARIH1 = @ay;
SELECT @onceki = MAX(KOD) FROM MALIYET.dbo.ML_005_PERIOD WHERE TARIH1 = DATEADD(month, -1, @ay);

-- ozel harfli kolon adlari / arama kaliplari (dosya ASCII kalsin diye NCHAR ile)
DECLARE @cSatis  nvarchar(60) = QUOTENAME(N'Sat' + NCHAR(305) + NCHAR(351));                                  -- [Satis]
DECLARE @cCimCop nvarchar(60) = QUOTENAME(NCHAR(199) + N'imlenme ' + NCHAR(199) + NCHAR(246) + N'p');         -- [Cimlenme Cop]
DECLARE @cCop    nvarchar(60) = QUOTENAME(NCHAR(199) + NCHAR(246) + N'p');                                    -- [Cop]
DECLARE @cKalem  nvarchar(60) = QUOTENAME(N'Kalem Ad' + NCHAR(305));                                          -- [Kalem Adi]
DECLARE @cUretim nvarchar(60) = QUOTENAME(NCHAR(220) + N'retim');                                             -- [Uretim]
DECLARE @pAnac  nvarchar(40) = N'%Ana' + NCHAR(231) + N'%';
DECLARE @pUst   nvarchar(40) = N'%' + NCHAR(220) + N'st%';
DECLARE @pAsili nvarchar(40) = N'%A' + NCHAR(351) + NCHAR(305) + N'l' + NCHAR(305) + N'%';

DECLARE @mB nvarchar(300) = N'MALIYET.dbo.' + QUOTENAME(N'ML_005_' + @ver + N'_MALIYETHESAP_' + @donem);
DECLARE @kB nvarchar(300) = N'MALIYET.dbo.' + QUOTENAME(N'ML_005_' + @ver + N'_MALIYETHESAP_KATEGORI_' + @donem);
DECLARE @yB nvarchar(300) = N'MALIYET.dbo.' + QUOTENAME(N'ML_005_' + @ver + N'_YARIMAMUL_MIKTAR_' + @donem);
DECLARE @mO nvarchar(300) = N'MALIYET.dbo.' + QUOTENAME(N'ML_005_' + @ver + N'_MALIYETHESAP_' + @onceki);
DECLARE @kO nvarchar(300) = N'MALIYET.dbo.' + QUOTENAME(N'ML_005_' + @ver + N'_MALIYETHESAP_KATEGORI_' + @onceki);
DECLARE @yO nvarchar(300) = N'MALIYET.dbo.' + QUOTENAME(N'ML_005_' + @ver + N'_YARIMAMUL_MIKTAR_' + @onceki);

DECLARE @varMB bit = CASE WHEN OBJECT_ID(@mB, 'U') IS NOT NULL THEN 1 ELSE 0 END;
DECLARE @varKB bit = CASE WHEN OBJECT_ID(@kB, 'U') IS NOT NULL THEN 1 ELSE 0 END;
DECLARE @varYB bit = CASE WHEN OBJECT_ID(@yB, 'U') IS NOT NULL THEN 1 ELSE 0 END;
DECLARE @varMO bit = CASE WHEN OBJECT_ID(@mO, 'U') IS NOT NULL THEN 1 ELSE 0 END;
DECLARE @varKO bit = CASE WHEN OBJECT_ID(@kO, 'U') IS NOT NULL THEN 1 ELSE 0 END;
DECLARE @varYO bit = CASE WHEN OBJECT_ID(@yO, 'U') IS NOT NULL THEN 1 ELSE 0 END;

DECLARE @sql nvarchar(max), @tpl nvarchar(max);
DECLARE @n515B int = 0, @n7B int = 0, @n515O int = 0, @n7O int = 0;
DECLARE @sonYazma datetime, @durum varchar(10), @not nvarchar(100) = N'';

PRINT '=== K04 Sahte satis, SMM ve tutar dengesi ===';
PRINT 'Donem: AY=$(AY) VER=$(VER)  (onceki donem tablolari: '
      + CASE WHEN @varMO = 1 THEN 'var' ELSE 'YOK' END + ')';

IF @donem IS NULL OR @varMB = 0
BEGIN
    INSERT @SONUC(satir) SELECT N'SONUC|' + k + N'|ATLA|' +
        CASE WHEN @donem IS NULL THEN N'ML_005_PERIOD icinde TARIH1=$(AY) yok'
             ELSE N'tablo yok: ML_005_$(VER)_MALIYETHESAP_<donem>' END
    FROM (VALUES ('K04a'),('K04a2'),('K04b'),('K04b2'),('K04c'),('K04c2'),('K04c3'),('K04c4')) v(k);
END
ELSE
BEGIN
    ------------------------------------------------------------------------
    -- 0) Hesaplama durumu
    ------------------------------------------------------------------------
    SET @sql = N'SELECT @a = ISNULL(SUM(CASE WHEN TRCODE = 515 THEN 1 ELSE 0 END),0),
                        @b = ISNULL(SUM(CASE WHEN TRCODE = 7 AND SAFHA = 5 THEN 1 ELSE 0 END),0)
                 FROM ' + @mB + N' WHERE TRCODE IN (7,515)';
    EXEC sp_executesql @sql, N'@a int OUTPUT, @b int OUTPUT', @n515B OUTPUT, @n7B OUTPUT;
    IF @varMO = 1
    BEGIN
        SET @sql = REPLACE(@sql, @mB, @mO);
        EXEC sp_executesql @sql, N'@a int OUTPUT, @b int OUTPUT', @n515O OUTPUT, @n7O OUTPUT;
    END
    BEGIN TRY
        SELECT @sonYazma = MAX(last_user_update) FROM sys.dm_db_index_usage_stats
        WHERE database_id = DB_ID('MALIYET') AND object_id IN (OBJECT_ID(@mB), OBJECT_ID(@kB))
          AND last_user_update IS NOT NULL;
    END TRY
    BEGIN CATCH
        SET @sonYazma = NULL;
    END CATCH

    SET @durum = CASE WHEN @n515B = 0 THEN 'EKSIK'
                      WHEN @sonYazma IS NOT NULL AND DATEDIFF(second, @sonYazma, GETDATE()) < 300 THEN 'DEVAM'
                      ELSE 'TAMAM' END;
    SET @not = CASE @durum WHEN 'EKSIK' THEN N'[hesaplama tamamlanmamis: 515 yok] '
                           WHEN 'DEVAM' THEN N'[tabloya son 5 dk icinde yazilmis, hesaplama devam ediyor olabilir] '
                           ELSE N'' END;

    PRINT '';
    PRINT '=== 0) Hesaplama durumu ===';
    SELECT CAST('$(AY)' AS varchar(10)) AS AY, @durum AS Durum, @n515B AS TRCODE515_satir, @n7B AS TRCODE7_safha5_satir,
           CONVERT(varchar(19), @sonYazma, 120) AS SonYazma, CONVERT(varchar(19), GETDATE(), 120) AS Simdi,
           CASE WHEN @varKB = 1 THEN 'var' ELSE 'YOK' END AS KategoriTablo,
           CASE WHEN @varYB = 1 THEN 'var' ELSE 'YOK' END AS YarimamulTablo,
           @n515O AS Onceki_TRCODE515_satir, @n7O AS Onceki_TRCODE7_safha5_satir;

    ------------------------------------------------------------------------
    -- 1) Satis anahtarlari (safha 5): bu ay + onceki ay
    ------------------------------------------------------------------------
    DECLARE @SS TABLE (Donem varchar(6), EKIMNO int, ACTLINE int, BRANCH int, ITEMREF int,
                       M7 decimal(38,6), T507 decimal(38,6), N7 int, N507 int, Tip varchar(6), Kalem nvarchar(200));
    SET @tpl = N'SELECT @e, V.EKIMNO, V.ACTLINE, V.BRANCH, V.I7, V.M7, V.T507, V.N7, V.N507,
        CASE WHEN I.NAME IS NULL THEN ''?'' WHEN I.NAME LIKE @pAnac THEN ''Anac'' WHEN I.NAME LIKE @pUst THEN ''Ust''
             WHEN I.NAME LIKE @pAsili THEN ''Asili'' ELSE ''Duz'' END, I.NAME
      FROM (SELECT EKIMNO, ACTLINE, BRANCH,
                   NULLIF(MAX(CASE WHEN TRCODE = 7 THEN ISNULL(ITEMREF,0) ELSE -2147483647 END), -2147483647) AS I7,
                   CAST(SUM(CASE WHEN TRCODE = 7 THEN ISNULL(MIKTAR,0) ELSE 0 END) AS decimal(38,6)) AS M7,
                   CAST(SUM(CASE WHEN TRCODE = 507 THEN ISNULL(TUTAR,0) ELSE 0 END) AS decimal(38,6)) AS T507,
                   SUM(CASE WHEN TRCODE = 7 THEN 1 ELSE 0 END) AS N7,
                   SUM(CASE WHEN TRCODE = 507 THEN 1 ELSE 0 END) AS N507
            FROM {M} WHERE TRCODE IN (7,507) AND SAFHA = 5
            GROUP BY EKIMNO, ACTLINE, BRANCH) V
      LEFT JOIN GOLDSON.dbo.LG_005_ITEMS I ON I.LOGICALREF = V.I7';
    SET @sql = REPLACE(@tpl, N'{M}', @mB);
    INSERT @SS EXEC sp_executesql @sql, N'@e varchar(6), @pAnac nvarchar(40), @pUst nvarchar(40), @pAsili nvarchar(40)',
                    'BU', @pAnac, @pUst, @pAsili;
    IF @varMO = 1
    BEGIN
        SET @sql = REPLACE(@tpl, N'{M}', @mO);
        INSERT @SS EXEC sp_executesql @sql, N'@e varchar(6), @pAnac nvarchar(40), @pUst nvarchar(40), @pAsili nvarchar(40)',
                        'ONCEKI', @pAnac, @pUst, @pAsili;
    END

    -- ozet degerler
    DECLARE @sahteB int, @sahteO int, @sahteTLB decimal(38,2), @sahteTLO decimal(38,2),
            @smmTLB decimal(38,2), @smmTLO decimal(38,2), @smmMB decimal(38,2), @smmMO decimal(38,2),
            @payB decimal(9,2), @payO decimal(9,2), @keysB int, @keysO int, @oranB decimal(9,1), @oranO decimal(9,1);
    SELECT @keysB    = ISNULL(SUM(CASE WHEN Donem = 'BU'     THEN 1 ELSE 0 END),0),
           @keysO    = ISNULL(SUM(CASE WHEN Donem = 'ONCEKI' THEN 1 ELSE 0 END),0),
           @sahteB   = ISNULL(SUM(CASE WHEN Donem = 'BU'     AND ROUND(M7,4) = -1 THEN 1 ELSE 0 END),0),
           @sahteO   = ISNULL(SUM(CASE WHEN Donem = 'ONCEKI' AND ROUND(M7,4) = -1 THEN 1 ELSE 0 END),0),
           @sahteTLB = ISNULL(-SUM(CASE WHEN Donem = 'BU'     AND ROUND(M7,4) = -1 THEN T507 ELSE 0 END),0),
           @sahteTLO = ISNULL(-SUM(CASE WHEN Donem = 'ONCEKI' AND ROUND(M7,4) = -1 THEN T507 ELSE 0 END),0),
           @smmTLB   = ISNULL(-SUM(CASE WHEN Donem = 'BU'     THEN T507 ELSE 0 END),0),
           @smmTLO   = ISNULL(-SUM(CASE WHEN Donem = 'ONCEKI' THEN T507 ELSE 0 END),0),
           @smmMB    = ISNULL(-SUM(CASE WHEN Donem = 'BU'     THEN M7 ELSE 0 END),0),
           @smmMO    = ISNULL(-SUM(CASE WHEN Donem = 'ONCEKI' THEN M7 ELSE 0 END),0)
    FROM @SS;
    SET @payB = CASE WHEN @smmTLB <> 0 THEN 100.0 * @sahteTLB / @smmTLB END;
    SET @payO = CASE WHEN @smmTLO <> 0 THEN 100.0 * @sahteTLO / @smmTLO END;
    SET @oranB = CASE WHEN @keysB > 0 THEN 100.0 * @sahteB / @keysB END;
    SET @oranO = CASE WHEN @keysO > 0 THEN 100.0 * @sahteO / @keysO END;

    ------------------------------------------------------------------------
    -- 1a) Sahte satis
    ------------------------------------------------------------------------
    PRINT '';
    PRINT '=== K04a) Sahte satis (safha 5, ekim bazinda TRCODE 7 toplami = -1) ===';
    PRINT '--- ozet: sahte anahtar / tum satis anahtari (oran %), 507 tutari (pozitif = maliyet), SMM payi (%) ---';
    SELECT 'BU' AS Donem, @sahteB AS SahteAnahtar, @keysB AS SatisAnahtar, @oranB AS OranYuzde,
           CAST(@sahteTLB AS decimal(18,0)) AS SahteTL, CAST(@smmTLB AS decimal(18,0)) AS ToplamSMM_TL, @payB AS PayYuzde
    UNION ALL
    SELECT 'ONCEKI', @sahteO, @keysO, @oranO, CAST(@sahteTLO AS decimal(18,0)), CAST(@smmTLO AS decimal(18,0)), @payO;

    PRINT '--- isyeri x fide tipi (BU ve ONCEKI yan yana) ---';
    SELECT CASE BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(BRANCH AS varchar(10)) END AS Isyeri, Tip,
           SUM(CASE WHEN Donem = 'BU' THEN 1 ELSE 0 END) AS Satir_BU,
           CAST(-SUM(CASE WHEN Donem = 'BU' THEN T507 ELSE 0 END) AS decimal(18,0)) AS TL_BU,
           SUM(CASE WHEN Donem = 'ONCEKI' THEN 1 ELSE 0 END) AS Satir_ONCEKI,
           CAST(-SUM(CASE WHEN Donem = 'ONCEKI' THEN T507 ELSE 0 END) AS decimal(18,0)) AS TL_ONCEKI
    FROM @SS WHERE ROUND(M7,4) = -1
    GROUP BY BRANCH, Tip ORDER BY BRANCH, Tip;

    PRINT '--- bu ayin en buyuk 15 sahte satisi (1 adetlik satisa yuklenen maliyet) ---';
    SELECT TOP 15 CASE BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(BRANCH AS varchar(10)) END AS Isyeri,
           EKIMNO, ACTLINE, Tip, Kalem, CAST(-T507 AS decimal(18,0)) AS SahteTL, N507 AS Satir507
    FROM @SS WHERE Donem = 'BU' AND ROUND(M7,4) = -1 ORDER BY ABS(T507) DESC;

    -- K04a kurali
    DECLARE @dK04a varchar(6), @mK04a nvarchar(400);
    IF @n7B = 0 AND @durum = 'EKSIK'
        SELECT @dK04a = 'ATLA', @mK04a = N'safha 5 TRCODE 7 satiri henuz yok (hesaplama satis adimina gelmemis)';
    ELSE
    BEGIN
        SET @dK04a = CASE WHEN ISNULL(@payB,0) > 15 THEN 'KALDI'
                          WHEN ISNULL(@payB,0) > 5 OR ISNULL(@oranB,0) > 30 THEN 'UYARI'
                          ELSE 'GECTI' END;
        SET @mK04a = N'sahte satis ' + CAST(@sahteB AS nvarchar(20)) + N'/' + CAST(@keysB AS nvarchar(20)) + N' anahtar (%'
                   + ISNULL(CONVERT(nvarchar(20), @oranB), N'-') + N'), '
                   + CONVERT(nvarchar(40), CAST(@sahteTLB AS decimal(18,0))) + N' TL (SMM payi %'
                   + ISNULL(CONVERT(nvarchar(20), @payB), N'-') + N'); onceki ay '
                   + CASE WHEN @varMO = 1 THEN CAST(@sahteO AS nvarchar(20)) + N'/' + CAST(@keysO AS nvarchar(20)) + N' (%'
                          + ISNULL(CONVERT(nvarchar(20), @oranO), N'-') + N'), '
                          + CONVERT(nvarchar(40), CAST(@sahteTLO AS decimal(18,0))) + N' TL (%' + ISNULL(CONVERT(nvarchar(20), @payO), N'-') + N')'
                          ELSE N'tablo yok' END
                   + N'; esik pay>%5 / oran>%30 UYARI';
    END

    ------------------------------------------------------------------------
    -- 1a2) YARIMAMUL yama satirlari (Satis=-1, DSSTOK=0) safha bazinda
    ------------------------------------------------------------------------
    DECLARE @YP TABLE (Donem varchar(6), GRUPKODU int, BRANCH int, FIDETIP varchar(5), Satir int, Yama int);
    DECLARE @dK04a2 varchar(6), @mK04a2 nvarchar(400), @yamaAraB int = 0, @yamaAraO int = 0;
    IF @varYB = 1
    BEGIN
        SET @tpl = N'SELECT @e, GRUPKODU, BRANCH, FIDETIP, COUNT(*),
                     SUM(CASE WHEN ' + @cSatis + N' = -1 AND ISNULL(DSSTOK,0) = 0 THEN 1 ELSE 0 END)
                     FROM {Y} GROUP BY GRUPKODU, BRANCH, FIDETIP';
        SET @sql = REPLACE(@tpl, N'{Y}', @yB);
        INSERT @YP EXEC sp_executesql @sql, N'@e varchar(6)', 'BU';
        IF @varYO = 1
        BEGIN
            SET @sql = REPLACE(@tpl, N'{Y}', @yO);
            INSERT @YP EXEC sp_executesql @sql, N'@e varchar(6)', 'ONCEKI';
        END
        SELECT @yamaAraB = ISNULL(SUM(CASE WHEN Donem = 'BU'     AND GRUPKODU <> 5 THEN Yama ELSE 0 END),0),
               @yamaAraO = ISNULL(SUM(CASE WHEN Donem = 'ONCEKI' AND GRUPKODU <> 5 THEN Yama ELSE 0 END),0)
        FROM @YP;

        PRINT '';
        PRINT '=== K04a2) YARIMAMUL "Satis=-1" yama satirlari (Satis=-1 ve DSSTOK=0), safha x isyeri ===';
        PRINT '    (safha 5 disindakilerin TRCODE 7/507 karsiligi yoktur; DS=0 bu ekimlerde kalan tutar askida kalir)';
        SELECT GRUPKODU AS Safha, CASE BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(BRANCH AS varchar(10)) END AS Isyeri,
               SUM(CASE WHEN Donem = 'BU' THEN Yama ELSE 0 END) AS Yama_BU,
               SUM(CASE WHEN Donem = 'BU' THEN Satir ELSE 0 END) AS YarimamulSatir_BU,
               SUM(CASE WHEN Donem = 'ONCEKI' THEN Yama ELSE 0 END) AS Yama_ONCEKI,
               SUM(CASE WHEN Donem = 'ONCEKI' THEN Satir ELSE 0 END) AS YarimamulSatir_ONCEKI
        FROM @YP GROUP BY GRUPKODU, BRANCH
        HAVING SUM(Yama) > 0 ORDER BY GRUPKODU, BRANCH;

        SET @dK04a2 = CASE WHEN @yamaAraB > 0 THEN 'UYARI' ELSE 'GECTI' END;
        SET @mK04a2 = N'safha 5 disinda Satis=-1/DS=0 yama satiri: ' + CAST(@yamaAraB AS nvarchar(20))
                    + N' (onceki ay ' + CASE WHEN @varYO = 1 THEN CAST(@yamaAraO AS nvarchar(20)) ELSE N'tablo yok' END
                    + N')' + CASE WHEN @yamaAraB > 0 THEN N'; 507 karsiligi yok, DS=0 bu ekimlerin kalan tutari askida -> K04c DS YOK safha 2/4' ELSE N'' END;
    END
    ELSE
        SELECT @dK04a2 = 'ATLA', @mK04a2 = N'tablo yok: ML_005_$(VER)_YARIMAMUL_MIKTAR_<donem>';

    ------------------------------------------------------------------------
    -- 2) SMM
    ------------------------------------------------------------------------
    PRINT '';
    PRINT '=== K04b) SMM (safha 5): TRCODE 7 miktar, 507 tutar, birim maliyet (TL/adet) ===';
    PRINT '--- isyeri bazinda; "_SH" = sahte satis haric ---';
    DECLARE @SMM TABLE (Donem varchar(6), BRANCH int, Anahtar int, Miktar decimal(38,2), TL decimal(38,2), Birim decimal(38,4),
                        Miktar_SH decimal(38,2), TL_SH decimal(38,2), Birim_SH decimal(38,4));
    INSERT @SMM
    SELECT Donem, BRANCH, COUNT(*), -SUM(M7), -SUM(T507),
           CASE WHEN SUM(M7) <> 0 THEN SUM(T507) / SUM(M7) END,
           -SUM(CASE WHEN ROUND(M7,4) <> -1 THEN M7 ELSE 0 END), -SUM(CASE WHEN ROUND(M7,4) <> -1 THEN T507 ELSE 0 END),
           CASE WHEN SUM(CASE WHEN ROUND(M7,4) <> -1 THEN M7 ELSE 0 END) <> 0
                THEN SUM(CASE WHEN ROUND(M7,4) <> -1 THEN T507 ELSE 0 END) / SUM(CASE WHEN ROUND(M7,4) <> -1 THEN M7 ELSE 0 END) END
    FROM @SS GROUP BY Donem, BRANCH;
    INSERT @SMM
    SELECT Donem, -1, SUM(Anahtar), SUM(Miktar), SUM(TL), CASE WHEN SUM(Miktar) <> 0 THEN SUM(TL) / SUM(Miktar) END,
           SUM(Miktar_SH), SUM(TL_SH), CASE WHEN SUM(Miktar_SH) <> 0 THEN SUM(TL_SH) / SUM(Miktar_SH) END
    FROM @SMM GROUP BY Donem;

    SELECT CASE B.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' WHEN -1 THEN 'TOPLAM' ELSE CAST(B.BRANCH AS varchar(10)) END AS Isyeri,
           B.Anahtar, CAST(B.Miktar AS decimal(18,0)) AS SatisAdet, CAST(B.TL AS decimal(18,0)) AS SMM_TL, CAST(B.Birim AS decimal(18,4)) AS Birim,
           CAST(B.Birim_SH AS decimal(18,4)) AS Birim_SH,
           CAST(O.Miktar AS decimal(18,0)) AS SatisAdet_ONCEKI, CAST(O.TL AS decimal(18,0)) AS SMM_TL_ONCEKI,
           CAST(O.Birim_SH AS decimal(18,4)) AS Birim_SH_ONCEKI,
           CAST(CASE WHEN O.Birim_SH <> 0 THEN 100.0 * (B.Birim_SH - O.Birim_SH) / O.Birim_SH END AS decimal(9,1)) AS BirimSH_DegisimYuzde
    FROM @SMM B LEFT JOIN @SMM O ON O.Donem = 'ONCEKI' AND O.BRANCH = B.BRANCH
    WHERE B.Donem = 'BU' ORDER BY CASE WHEN B.BRANCH = -1 THEN 999 ELSE B.BRANCH END;

    PRINT '--- isyeri x fide tipi, sahte satis haric birim maliyet ---';
    SELECT CASE BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(BRANCH AS varchar(10)) END AS Isyeri, Tip,
           CAST(-SUM(CASE WHEN Donem = 'BU' THEN M7 ELSE 0 END) AS decimal(18,0)) AS Adet_BU,
           CAST(-SUM(CASE WHEN Donem = 'BU' THEN T507 ELSE 0 END) AS decimal(18,0)) AS TL_BU,
           CAST(CASE WHEN SUM(CASE WHEN Donem = 'BU' THEN M7 ELSE 0 END) <> 0
                THEN SUM(CASE WHEN Donem = 'BU' THEN T507 ELSE 0 END) / SUM(CASE WHEN Donem = 'BU' THEN M7 ELSE 0 END) END AS decimal(18,4)) AS Birim_BU,
           CAST(-SUM(CASE WHEN Donem = 'ONCEKI' THEN M7 ELSE 0 END) AS decimal(18,0)) AS Adet_ONCEKI,
           CAST(CASE WHEN SUM(CASE WHEN Donem = 'ONCEKI' THEN M7 ELSE 0 END) <> 0
                THEN SUM(CASE WHEN Donem = 'ONCEKI' THEN T507 ELSE 0 END) / SUM(CASE WHEN Donem = 'ONCEKI' THEN M7 ELSE 0 END) END AS decimal(18,4)) AS Birim_ONCEKI
    FROM @SS WHERE ROUND(M7,4) <> -1
    GROUP BY BRANCH, Tip ORDER BY BRANCH, Tip;

    PRINT '--- karisim etkisi arindirilmis birim maliyet degisimi (sahte haric) ---';
    PRINT '    Endeks = SUM(TL_BU) / SUM(Adet_BU x Birim_ONCEKI) - 1, iki ayda da satilan isyeri x tip hucreleri;';
    PRINT '    Kapsam = endekse giren adet / bu ayin adedi. Kural kapsam >= %50 ise endeksi, degilse ham degisimi kullanir.';
    DECLARE @TT TABLE (Donem varchar(6), BRANCH int, Tip varchar(6), Adet decimal(38,2), TL decimal(38,2));
    INSERT @TT SELECT Donem, BRANCH, Tip, -SUM(M7), -SUM(T507) FROM @SS WHERE ROUND(M7,4) <> -1 GROUP BY Donem, BRANCH, Tip;
    DECLARE @FX TABLE (BRANCH int, AdetBU float, KapsAdet float, TL1 float, TL0 float);
    INSERT @FX
    SELECT B.BRANCH, SUM(CAST(B.Adet AS float)),
           SUM(CASE WHEN O.Adet > 0 AND B.Adet > 0 THEN CAST(B.Adet AS float) ELSE 0 END),
           SUM(CASE WHEN O.Adet > 0 AND B.Adet > 0 THEN CAST(B.TL AS float) ELSE 0 END),
           SUM(CASE WHEN O.Adet > 0 AND B.Adet > 0 THEN CAST(B.Adet AS float) * CAST(O.TL AS float) / CAST(O.Adet AS float) ELSE 0 END)
    FROM @TT B LEFT JOIN @TT O ON O.Donem = 'ONCEKI' AND O.BRANCH = B.BRANCH AND O.Tip = B.Tip
    WHERE B.Donem = 'BU' GROUP BY B.BRANCH;
    INSERT @FX SELECT -1, SUM(AdetBU), SUM(KapsAdet), SUM(TL1), SUM(TL0) FROM @FX;
    SELECT CASE F.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' WHEN -1 THEN 'TOPLAM' ELSE CAST(F.BRANCH AS varchar(10)) END AS Isyeri,
           CAST(CASE WHEN F.AdetBU > 0 THEN 100.0 * F.KapsAdet / F.AdetBU END AS decimal(9,1)) AS KapsamYuzde,
           CAST(CASE WHEN F.TL0 > 0 THEN 100.0 * (F.TL1 / F.TL0 - 1) END AS decimal(9,1)) AS Endeks_DegisimYuzde,
           CAST(CASE WHEN O.Birim_SH <> 0 THEN 100.0 * (B.Birim_SH - O.Birim_SH) / O.Birim_SH END AS decimal(9,1)) AS Ham_DegisimYuzde
    FROM @FX F
    LEFT JOIN @SMM B ON B.Donem = 'BU' AND B.BRANCH = F.BRANCH
    LEFT JOIN @SMM O ON O.Donem = 'ONCEKI' AND O.BRANCH = F.BRANCH
    ORDER BY CASE WHEN F.BRANCH = -1 THEN 999 ELSE F.BRANCH END;

    PRINT '--- hammadde satisi (SAFHA NULL, TRCODE 7; bilgi) ---';
    DECLARE @HS TABLE (Donem varchar(6), BRANCH int, Satir int, Miktar decimal(38,2), TL decimal(38,2));
    SET @tpl = N'SELECT @e, BRANCH, COUNT(*), SUM(ISNULL(MIKTAR,0)), SUM(ISNULL(TUTAR,0)) FROM {M}
                 WHERE TRCODE = 7 AND SAFHA IS NULL GROUP BY BRANCH';
    SET @sql = REPLACE(@tpl, N'{M}', @mB);
    INSERT @HS EXEC sp_executesql @sql, N'@e varchar(6)', 'BU';
    IF @varMO = 1
    BEGIN
        SET @sql = REPLACE(@tpl, N'{M}', @mO);
        INSERT @HS EXEC sp_executesql @sql, N'@e varchar(6)', 'ONCEKI';
    END
    SELECT Donem, CASE BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(BRANCH AS varchar(10)) END AS Isyeri,
           Satir, CAST(Miktar AS decimal(18,0)) AS Miktar, CAST(TL AS decimal(18,0)) AS TL
    FROM @HS ORDER BY Donem DESC, BRANCH;

    PRINT '--- SMM anomalileri (anahtar sayisi / TL) ---';
    DECLARE @tutarsizB int, @tutarsizMB decimal(38,2), @pozB int, @pozTLB decimal(38,2), @yetimB int, @yetimTLB decimal(38,2);
    SELECT @tutarsizB  = ISNULL(SUM(CASE WHEN Donem = 'BU' AND M7 < 0 AND ABS(T507) < 0.01 THEN 1 ELSE 0 END),0),
           @tutarsizMB = ISNULL(-SUM(CASE WHEN Donem = 'BU' AND M7 < 0 AND ABS(T507) < 0.01 THEN M7 ELSE 0 END),0),
           @pozB       = ISNULL(SUM(CASE WHEN Donem = 'BU' AND T507 > 0.01 THEN 1 ELSE 0 END),0),
           @pozTLB     = ISNULL(SUM(CASE WHEN Donem = 'BU' AND T507 > 0.01 THEN T507 ELSE 0 END),0),
           @yetimB     = ISNULL(SUM(CASE WHEN Donem = 'BU' AND N7 = 0 AND ABS(T507) >= 0.01 THEN 1 ELSE 0 END),0),
           @yetimTLB   = ISNULL(-SUM(CASE WHEN Donem = 'BU' AND N7 = 0 AND ABS(T507) >= 0.01 THEN T507 ELSE 0 END),0)
    FROM @SS;
    SELECT Donem,
           SUM(CASE WHEN M7 < 0 AND ABS(T507) < 0.01 THEN 1 ELSE 0 END) AS Tutarsiz_Satis_Anahtar,
           CAST(-SUM(CASE WHEN M7 < 0 AND ABS(T507) < 0.01 THEN M7 ELSE 0 END) AS decimal(18,0)) AS Tutarsiz_Satis_Adet,
           SUM(CASE WHEN T507 > 0.01 THEN 1 ELSE 0 END) AS Pozitif507_Anahtar,
           CAST(SUM(CASE WHEN T507 > 0.01 THEN T507 ELSE 0 END) AS decimal(18,0)) AS Pozitif507_TL,
           SUM(CASE WHEN N7 = 0 AND ABS(T507) >= 0.01 THEN 1 ELSE 0 END) AS Yetim507_Anahtar,
           CAST(-SUM(CASE WHEN N7 = 0 AND ABS(T507) >= 0.01 THEN T507 ELSE 0 END) AS decimal(18,0)) AS Yetim507_TL
    FROM @SS GROUP BY Donem ORDER BY Donem DESC;

    PRINT '--- pozitif 507 (ters isaretli SMM) anahtarlari, bu ay ilk 10 ---';
    SELECT TOP 10 CASE BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(BRANCH AS varchar(10)) END AS Isyeri,
           EKIMNO, ACTLINE, Tip, Kalem, CAST(-M7 AS decimal(18,0)) AS SatisAdet, CAST(T507 AS decimal(18,2)) AS T507
    FROM @SS WHERE Donem = 'BU' AND T507 > 0.01 ORDER BY T507 DESC;

    -- K04b kurallari
    DECLARE @dK04b varchar(6), @mK04b nvarchar(600), @dK04b2 varchar(6), @mK04b2 nvarchar(400),
            @maxDegisim decimal(9,1), @maxHam decimal(9,1), @negBirim int = 0, @birimSHB decimal(38,4), @birimSHO decimal(38,4);
    -- isyeri bazinda etkin degisim: kapsam >= %50 ise karisim-arindirilmis endeks, degilse ham birim degisimi
    SELECT @maxDegisim = MAX(ABS(CASE WHEN F.TL0 > 0 AND F.AdetBU > 0 AND F.KapsAdet >= 0.5 * F.AdetBU
                                      THEN 100.0 * (F.TL1 / F.TL0 - 1)
                                      ELSE 100.0 * (B.Birim_SH - O.Birim_SH) / O.Birim_SH END))
    FROM @SMM B JOIN @SMM O ON O.Donem = 'ONCEKI' AND O.BRANCH = B.BRANCH
    LEFT JOIN @FX F ON F.BRANCH = B.BRANCH
    WHERE B.Donem = 'BU' AND B.BRANCH >= 0 AND O.Birim_SH <> 0 AND B.Birim_SH IS NOT NULL
      AND B.Miktar_SH >= 100000 AND O.Miktar_SH >= 100000;
    SELECT @maxHam = MAX(ABS(100.0 * (B.Birim_SH - O.Birim_SH) / O.Birim_SH))
    FROM @SMM B JOIN @SMM O ON O.Donem = 'ONCEKI' AND O.BRANCH = B.BRANCH
    WHERE B.Donem = 'BU' AND B.BRANCH >= 0 AND O.Birim_SH <> 0 AND B.Birim_SH IS NOT NULL
      AND B.Miktar_SH >= 100000 AND O.Miktar_SH >= 100000;
    SELECT @birimSHB = Birim_SH FROM @SMM WHERE BRANCH = -1 AND Donem = 'BU';
    SELECT @birimSHO = Birim_SH FROM @SMM WHERE BRANCH = -1 AND Donem = 'ONCEKI';

    IF @n7B = 0 AND @durum = 'EKSIK'
        SELECT @dK04b = 'ATLA', @mK04b = N'safha 5 TRCODE 7 satiri henuz yok';
    ELSE
    BEGIN
        SELECT @negBirim = COUNT(*) FROM @SMM WHERE Donem = 'BU' AND BRANCH >= 0 AND Miktar_SH >= 100000 AND ISNULL(Birim_SH,0) <= 0;
        SET @dK04b = CASE WHEN @smmMB > 0 AND @smmTLB <= 0 THEN 'KALDI'
                          WHEN @negBirim > 0 THEN 'KALDI'
                          WHEN @smmMB > 0 AND @tutarsizMB > 0.05 * @smmMB THEN 'KALDI'
                          WHEN ISNULL(@maxDegisim,0) > 50 THEN 'UYARI'
                          ELSE 'GECTI' END;
        SET @mK04b = N'SMM ' + CONVERT(nvarchar(40), CAST(@smmMB AS decimal(18,0))) + N' adet / '
                   + CONVERT(nvarchar(40), CAST(@smmTLB AS decimal(18,0))) + N' TL, birim(sahte haric) '
                   + ISNULL(CONVERT(nvarchar(40), CAST(@birimSHB AS decimal(18,4))), N'-')
                   + N'; onceki ' + CASE WHEN @varMO = 1 THEN CONVERT(nvarchar(40), CAST(@smmMO AS decimal(18,0))) + N' adet / '
                        + CONVERT(nvarchar(40), CAST(@smmTLO AS decimal(18,0))) + N' TL, birim '
                        + ISNULL(CONVERT(nvarchar(40), CAST(@birimSHO AS decimal(18,4))), N'-')
                        + N'; isyeri max birim degisimi karisim-arindirilmis %' + ISNULL(CONVERT(nvarchar(20), @maxDegisim), N'-')
                        + N' (ham %' + ISNULL(CONVERT(nvarchar(20), @maxHam), N'-') + N')'
                        ELSE N'tablo yok' END
                   + CASE WHEN @tutarsizB > 0 THEN N'; 507siz satis ' + CAST(@tutarsizB AS nvarchar(20)) + N' anahtar' ELSE N'' END
                   + CASE WHEN @negBirim > 0 THEN N'; ' + CAST(@negBirim AS nvarchar(10)) + N' isyerinde birim maliyet <= 0' ELSE N'' END;
    END

    IF @n7B = 0 AND @durum = 'EKSIK'
        SELECT @dK04b2 = 'ATLA', @mK04b2 = N'safha 5 TRCODE 7 satiri henuz yok';
    ELSE
    BEGIN
        SET @dK04b2 = CASE WHEN @pozB <= 10 AND ABS(@pozTLB) <= 250000 AND @tutarsizMB <= 1000 AND ABS(@yetimTLB) <= 10000
                           THEN 'GECTI' ELSE 'UYARI' END;
        SET @mK04b2 = N'507siz satis ' + CAST(@tutarsizB AS nvarchar(20)) + N' anahtar (' + CONVERT(nvarchar(40), CAST(@tutarsizMB AS decimal(18,0)))
                    + N' adet); pozitif 507 ' + CAST(@pozB AS nvarchar(20)) + N' anahtar (' + CONVERT(nvarchar(40), CAST(@pozTLB AS decimal(18,0)))
                    + N' TL); 7siz 507 ' + CAST(@yetimB AS nvarchar(20)) + N' anahtar (' + CONVERT(nvarchar(40), CAST(@yetimTLB AS decimal(18,0))) + N' TL)';
    END

    ------------------------------------------------------------------------
    -- 3) Tutar dengesi (KATEGORI)
    ------------------------------------------------------------------------
    DECLARE @dK04c varchar(6), @mK04c nvarchar(600), @dK04c2 varchar(6), @mK04c2 nvarchar(400), @dK04c3 varchar(6), @mK04c3 nvarchar(400),
            @dK04c4 varchar(6), @mK04c4 nvarchar(600);
    IF @varKB = 0
        SELECT @dK04c = 'ATLA', @mK04c = N'tablo yok: ML_005_$(VER)_MALIYETHESAP_KATEGORI_<donem>',
               @dK04c2 = 'ATLA', @mK04c2 = N'tablo yok: KATEGORI', @dK04c3 = 'ATLA', @mK04c3 = N'tablo yok: KATEGORI',
               @dK04c4 = 'ATLA', @mK04c4 = N'tablo yok: KATEGORI';
    ELSE IF @durum = 'EKSIK'
        SELECT @dK04c = 'ATLA', @mK04c = N'hesaplama tamamlanmamis (TRCODE 515 yok), denge anlamsiz',
               @dK04c2 = 'ATLA', @mK04c2 = N'hesaplama tamamlanmamis (TRCODE 515 yok)', @dK04c3 = 'ATLA', @mK04c3 = N'hesaplama tamamlanmamis (TRCODE 515 yok)',
               @dK04c4 = 'ATLA', @mK04c4 = N'hesaplama tamamlanmamis (TRCODE 515 yok)';
    ELSE
    BEGIN
        -- Hareket 590 HARIC (D2 oncesi askida fark); SD = 590 sayim duzeltmesi tutari (K04c4)
        DECLARE @K TABLE (Donem varchar(6), EKIMNO int, ACTLINE int, SAFHA int, BRANCH int, Hareket decimal(38,4), DS decimal(38,4), SD decimal(38,4));
        SET @tpl = N'SELECT @e, M.EKIMNO, M.ACTLINE, M.SAFHA, M.BRANCH,
              CAST(SUM(CASE WHEN M.TRCODE NOT IN (15,515,590) THEN ISNULL(K.TUTAR,0) ELSE 0 END) AS decimal(38,4)),
              CAST(SUM(CASE WHEN M.TRCODE IN (15,515) THEN ISNULL(K.TUTAR,0) ELSE 0 END) AS decimal(38,4)),
              CAST(SUM(CASE WHEN M.TRCODE = 590 THEN ISNULL(K.TUTAR,0) ELSE 0 END) AS decimal(38,4))
            FROM {M} M JOIN {K} K ON K.MALIYETHESAPREF = M.LOGICAREF
            GROUP BY M.EKIMNO, M.ACTLINE, M.SAFHA, M.BRANCH';
        SET @sql = REPLACE(REPLACE(@tpl, N'{M}', @mB), N'{K}', @kB);
        INSERT @K EXEC sp_executesql @sql, N'@e varchar(6)', 'BU';
        IF @varMO = 1 AND @varKO = 1 AND @n515O > 0
        BEGIN
            SET @sql = REPLACE(REPLACE(@tpl, N'{M}', @mO), N'{K}', @kO);
            INSERT @K EXEC sp_executesql @sql, N'@e varchar(6)', 'ONCEKI';
        END

        PRINT '';
        PRINT '=== K04c) Tutar dengesi: SUM(TRCODE 15/515/590 disi) - SUM(15/515), KATEGORI tutari (590 = K04c4) ===';
        PRINT '--- toplam (ekim = EKIMNO>0; malzeme isyeri bazinda netlenmis) ---';
        SELECT Donem,
               CAST(SUM(Hareket) AS decimal(18,0)) AS Hareket_TL, CAST(SUM(DS) AS decimal(18,0)) AS DS_TL,
               CAST(SUM(Hareket - DS) AS decimal(18,0)) AS ToplamFark,
               CAST(SUM(CASE WHEN ISNULL(EKIMNO,0) > 0 THEN Hareket - DS ELSE 0 END) AS decimal(18,0)) AS EkimFark,
               CAST(SUM(CASE WHEN ISNULL(EKIMNO,0) > 0 AND ABS(Hareket - DS) > 1 THEN ABS(Hareket - DS) ELSE 0 END) AS decimal(18,0)) AS EkimFark_Brut,
               CAST(SUM(CASE WHEN ISNULL(EKIMNO,0) > 0 AND Hareket - DS > 1 THEN Hareket - DS ELSE 0 END) AS decimal(18,0)) AS EkimFark_Pozitif,
               CAST(SUM(CASE WHEN ISNULL(EKIMNO,0) > 0 AND Hareket - DS < -1 THEN Hareket - DS ELSE 0 END) AS decimal(18,0)) AS EkimFark_Negatif,
               CAST(SUM(CASE WHEN ISNULL(EKIMNO,0) > 0 AND ABS(DS) < 1 THEN Hareket - DS ELSE 0 END) AS decimal(18,0)) AS EkimFark_DSYOK,
               CAST(SUM(CASE WHEN ISNULL(EKIMNO,0) > 0 AND ABS(DS) >= 1 THEN Hareket - DS ELSE 0 END) AS decimal(18,0)) AS EkimFark_DSVAR,
               CAST(SUM(CASE WHEN ISNULL(EKIMNO,0) <= 0 AND BRANCH = 0 THEN Hareket - DS ELSE 0 END) AS decimal(18,2)) AS MalzemeNet_Merkez,
               CAST(SUM(CASE WHEN ISNULL(EKIMNO,0) <= 0 AND BRANCH = 50 THEN Hareket - DS ELSE 0 END) AS decimal(18,2)) AS MalzemeNet_Adana,
               CAST(SUM(CASE WHEN ISNULL(EKIMNO,0) > 0 THEN DS ELSE 0 END) AS decimal(18,0)) AS EkimDS_TL
        FROM @K GROUP BY Donem ORDER BY Donem DESC;

        PRINT '--- ekim farki: safha x isyeri x DS durumu (|fark| > 1 TL olan anahtarlar) ---';
        SELECT ISNULL(CAST(SAFHA AS varchar(5)), 'NULL') AS Safha,
               CASE BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(BRANCH AS varchar(10)) END AS Isyeri,
               CASE WHEN ABS(DS) < 1 THEN 'DS YOK' ELSE 'DS var' END AS DSDurum,
               SUM(CASE WHEN Donem = 'BU' THEN 1 ELSE 0 END) AS Anahtar_BU,
               CAST(SUM(CASE WHEN Donem = 'BU' THEN Hareket - DS ELSE 0 END) AS decimal(18,0)) AS Fark_BU,
               SUM(CASE WHEN Donem = 'ONCEKI' THEN 1 ELSE 0 END) AS Anahtar_ONCEKI,
               CAST(SUM(CASE WHEN Donem = 'ONCEKI' THEN Hareket - DS ELSE 0 END) AS decimal(18,0)) AS Fark_ONCEKI
        FROM @K WHERE ISNULL(EKIMNO,0) > 0 AND ABS(Hareket - DS) > 1
        GROUP BY SAFHA, BRANCH, CASE WHEN ABS(DS) < 1 THEN 'DS YOK' ELSE 'DS var' END
        ORDER BY SAFHA, BRANCH, DSDurum;

        PRINT '--- malzeme (EKIMNO 0/NULL) anahtar bazinda (sanal +/-; isyeri toplami ~0 olmali) ---';
        SELECT Donem, CASE BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(BRANCH AS varchar(10)) END AS Isyeri,
               ISNULL(CAST(EKIMNO AS varchar(10)), 'NULL') AS EkimNo, ISNULL(CAST(SAFHA AS varchar(5)), 'NULL') AS Safha,
               ISNULL(CAST(ACTLINE AS varchar(5)), 'NULL') AS Actline,
               CAST(Hareket AS decimal(18,0)) AS Hareket_TL, CAST(DS AS decimal(18,0)) AS DS_TL, CAST(Hareket - DS AS decimal(18,0)) AS Fark
        FROM @K WHERE ISNULL(EKIMNO,0) <= 0 ORDER BY Donem DESC, BRANCH, EkimNo, Safha, Actline;

        -- bu ayin ekim detaylari icin YARIMAMUL ozeti
        DECLARE @YD TABLE (EKIMNO int, ACTLINE int, GRUPKODU int, BRANCH int, Kalem nvarchar(200),
                           Stok decimal(38,2), Uretim decimal(38,2), Cop decimal(38,2), CimCop decimal(38,2), Satis decimal(38,2), DSSTOK decimal(38,2));
        IF @varYB = 1
        BEGIN
            SET @sql = N'SELECT [Ekim No], ACTLINE, GRUPKODU, BRANCH, MAX(' + @cKalem + N'),
                         SUM(ISNULL(Stok,0)), SUM(ISNULL(' + @cUretim + N',0)), SUM(ISNULL(' + @cCop + N',0)),
                         SUM(ISNULL(' + @cCimCop + N',0)), SUM(ISNULL(' + @cSatis + N',0)), SUM(ISNULL(DSSTOK,0))
                         FROM ' + @yB + N' GROUP BY [Ekim No], ACTLINE, GRUPKODU, BRANCH';
            INSERT @YD EXEC sp_executesql @sql;
        END

        PRINT '--- bu ay en buyuk 20 ekim farki (|fark| > 1 TL; YARIMAMUL miktarlari ile) ---';
        SELECT TOP 20 K.SAFHA AS Safha, CASE K.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(K.BRANCH AS varchar(10)) END AS Isyeri,
               K.EKIMNO, K.ACTLINE, Y.Kalem,
               CAST(K.Hareket AS decimal(18,0)) AS Hareket_TL, CAST(K.DS AS decimal(18,0)) AS DS_TL, CAST(K.Hareket - K.DS AS decimal(18,0)) AS Fark,
               CASE WHEN ABS(K.DS) < 1 THEN 'DS YOK' ELSE 'DS var' END AS DSDurum,
               CAST(Y.Stok AS decimal(18,0)) AS Stok, CAST(Y.Uretim AS decimal(18,0)) AS Uretim, CAST(Y.Cop AS decimal(18,0)) AS Cop,
               CAST(Y.CimCop AS decimal(18,0)) AS CimCop, CAST(Y.Satis AS decimal(18,0)) AS Satis, CAST(Y.DSSTOK AS decimal(18,0)) AS DSSTOK
        FROM @K K
        LEFT JOIN @YD Y ON Y.EKIMNO = K.EKIMNO AND Y.ACTLINE = K.ACTLINE AND Y.GRUPKODU = K.SAFHA AND Y.BRANCH = K.BRANCH
        WHERE K.Donem = 'BU' AND ISNULL(K.EKIMNO,0) > 0 AND ABS(K.Hareket - K.DS) > 1
        ORDER BY ABS(K.Hareket - K.DS) DESC;

        -- K04c kurallari
        DECLARE @ekimFarkB decimal(38,2), @ekimFarkO decimal(38,2), @ekimDSB decimal(38,2),
                @malzM decimal(38,2), @malzA decimal(38,2), @malzMax decimal(38,2),
                @dsvarN int, @dsvarTL decimal(38,2), @dsyokN int, @dsyok24 decimal(38,2),
                @ekimBrutB decimal(38,2), @ekimPozB decimal(38,2), @ekimNegB decimal(38,2);
        SELECT @ekimFarkB = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) > 0 THEN Hareket - DS ELSE 0 END),0),
               @ekimBrutB = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) > 0 AND ABS(Hareket - DS) > 1 THEN ABS(Hareket - DS) ELSE 0 END),0),
               @ekimPozB  = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) > 0 AND Hareket - DS > 1 THEN Hareket - DS ELSE 0 END),0),
               @ekimNegB  = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) > 0 AND Hareket - DS < -1 THEN Hareket - DS ELSE 0 END),0),
               @ekimDSB   = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) > 0 THEN DS ELSE 0 END),0),
               @malzM     = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) <= 0 AND BRANCH = 0 THEN Hareket - DS ELSE 0 END),0),
               @malzA     = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) <= 0 AND BRANCH = 50 THEN Hareket - DS ELSE 0 END),0),
               @dsvarN    = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) > 0 AND ABS(DS) >= 1 AND ABS(Hareket - DS) > 1 THEN 1 ELSE 0 END),0),
               @dsvarTL   = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) > 0 AND ABS(DS) >= 1 AND ABS(Hareket - DS) > 1 THEN ABS(Hareket - DS) ELSE 0 END),0),
               @dsyokN    = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) > 0 AND ABS(DS) < 1 AND ABS(Hareket - DS) > 1 THEN 1 ELSE 0 END),0),
               @dsyok24   = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) > 0 AND ABS(DS) < 1 AND SAFHA IN (2,4) THEN Hareket - DS ELSE 0 END),0)
        FROM @K;
        SELECT @ekimFarkO = SUM(Hareket - DS) FROM @K WHERE Donem = 'ONCEKI' AND ISNULL(EKIMNO,0) > 0;   -- onceki yoksa NULL
        -- diger isyerleri (0/50 disi) varsa en buyugu
        SELECT @malzMax = MAX(ABS(F)) FROM (SELECT SUM(Hareket - DS) AS F FROM @K WHERE Donem = 'BU' AND ISNULL(EKIMNO,0) <= 0 GROUP BY BRANCH) X;
        SET @malzMax = ISNULL(@malzMax, 0);

        -- karar BRUT farka gore (anahtarlar arasi +/- birbirini goturup net farki sifira yakin gosterebilir; or. Oca-26)
        SET @dK04c = CASE WHEN @ekimBrutB > 2000000 THEN 'KALDI' WHEN @ekimBrutB > 500000 THEN 'UYARI' ELSE 'GECTI' END;
        SET @mK04c = N'ekim farki net ' + CONVERT(nvarchar(40), CAST(@ekimFarkB AS decimal(18,0))) + N' TL, brut '
                   + CONVERT(nvarchar(40), CAST(@ekimBrutB AS decimal(18,0))) + N' TL (+'
                   + CONVERT(nvarchar(40), CAST(@ekimPozB AS decimal(18,0))) + N' / '
                   + CONVERT(nvarchar(40), CAST(@ekimNegB AS decimal(18,0))) + N'); '
                   + CAST(@dsyokN AS nvarchar(20)) + N' DS YOK anahtar; safha 2/4 DS YOK '
                   + CONVERT(nvarchar(40), CAST(@dsyok24 AS decimal(18,0))) + N' TL; ekim DS '
                   + CONVERT(nvarchar(40), CAST(@ekimDSB AS decimal(18,0))) + N' TL; onceki ay net '
                   + ISNULL(CONVERT(nvarchar(40), CAST(@ekimFarkO AS decimal(18,0))) + N' TL', N'yok')
                   + N'; esik brut<=500.000 GECTI, >2.000.000 KALDI (Nis..Agu-2026 brut: 31K,44K,106K,370K,10K)';

        SET @dK04c2 = CASE WHEN @malzMax > 100000 THEN 'KALDI' WHEN @malzMax > 1000 THEN 'UYARI' ELSE 'GECTI' END;
        SET @mK04c2 = N'malzeme isyeri neti: Merkez ' + CONVERT(nvarchar(40), CAST(@malzM AS decimal(18,2)))
                    + N' TL, Adana ' + CONVERT(nvarchar(40), CAST(@malzA AS decimal(18,2))) + N' TL (beklenen ~0)';

        SET @dK04c3 = CASE WHEN @dsvarN = 0 OR ABS(@dsvarTL) <= 1000 THEN 'GECTI' ELSE 'UYARI' END;
        SET @mK04c3 = N'DS si olan ekim anahtarinda abs(fark)>1 TL: ' + CAST(@dsvarN AS nvarchar(20)) + N' anahtar, toplam abs(fark) '
                    + CONVERT(nvarchar(40), CAST(@dsvarTL AS decimal(18,0))) + N' TL (515 dagitimi tutari tasimamis)';

        -- K04c4 sayim duzeltmesi (TRCODE 590, D2)
        DECLARE @sdN int, @sdKritik int, @sdNet decimal(38,2), @sdBrut decimal(38,2), @sdSmm decimal(38,2),
                @kalanN int, @kalanBrut decimal(38,2), @sdProc bit;
        SELECT @sdN       = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ABS(SD) > 1 THEN 1 ELSE 0 END),0),
               @sdKritik  = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ABS(SD) > 100000 THEN 1 ELSE 0 END),0),
               @sdNet     = ISNULL(SUM(CASE WHEN Donem = 'BU' THEN SD ELSE 0 END),0),
               @sdBrut    = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ABS(SD) > 1 THEN ABS(SD) ELSE 0 END),0),
               @kalanN    = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) > 0 AND ABS(Hareket + SD - DS) > 1 THEN 1 ELSE 0 END),0),
               @kalanBrut = ISNULL(SUM(CASE WHEN Donem = 'BU' AND ISNULL(EKIMNO,0) > 0 AND ABS(Hareket + SD - DS) > 1 THEN ABS(Hareket + SD - DS) ELSE 0 END),0)
        FROM @K;
        SET @sql = N'SELECT @x = ISNULL(SUM(CASE WHEN KAYNAKEKIMNO = -4 THEN TUTAR ELSE 0 END),0) FROM ' + @mB + N' WHERE TRCODE = 590';
        EXEC sp_executesql @sql, N'@x decimal(38,2) OUTPUT', @sdSmm OUTPUT;
        SET @sdProc = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(N'ML_005_' + @ver + N'_SAYIMDUZELTME_' + @donem), 'P') IS NULL THEN 0 ELSE 1 END;

        PRINT '';
        PRINT '=== K04c4) Sayim duzeltmesi (TRCODE 590): safha x isyeri, bu ay (Kalan = 590 sonrasi |fark| > 1 TL) ===';
        SELECT ISNULL(CAST(SAFHA AS varchar(5)), 'NULL') AS Safha,
               CASE BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(BRANCH AS varchar(10)) END AS Isyeri,
               SUM(CASE WHEN ABS(SD) > 1 THEN 1 ELSE 0 END) AS Anahtar590,
               SUM(CASE WHEN ABS(SD) > 100000 THEN 1 ELSE 0 END) AS Kritik590,
               CAST(SUM(SD) AS decimal(18,0)) AS Net590_TL,
               CAST(SUM(ABS(SD)) AS decimal(18,0)) AS Brut590_TL,
               SUM(CASE WHEN ABS(Hareket + SD - DS) > 1 THEN 1 ELSE 0 END) AS KalanAnahtar,
               CAST(SUM(CASE WHEN ABS(Hareket + SD - DS) > 1 THEN ABS(Hareket + SD - DS) ELSE 0 END) AS decimal(18,0)) AS KalanBrut_TL
        FROM @K WHERE Donem = 'BU' AND ISNULL(EKIMNO,0) > 0
        GROUP BY SAFHA, BRANCH
        HAVING SUM(ABS(SD)) > 1 OR SUM(CASE WHEN ABS(Hareket + SD - DS) > 1 THEN 1 ELSE 0 END) > 0
        ORDER BY SAFHA, BRANCH;

        SET @dK04c4 = CASE WHEN @sdProc = 0 THEN 'ATLA' WHEN @kalanBrut <= 1000 THEN 'GECTI' ELSE 'UYARI' END;
        SET @mK04c4 = CASE WHEN @sdProc = 0 THEN N'SAYIMDUZELTME proseduru yok (D2 oncesi exe; K01b4); ' ELSE N'' END
                    + N'590: ' + CAST(@sdN AS nvarchar(20)) + N' anahtar (Kritik >100.000: ' + CAST(@sdKritik AS nvarchar(20)) + N'), net '
                    + CONVERT(nvarchar(40), CAST(@sdNet AS decimal(18,0))) + N' TL, brut '
                    + CONVERT(nvarchar(40), CAST(@sdBrut AS decimal(18,0))) + N' TL; satisli ekim (KAYNAKEKIMNO -4) '
                    + CONVERT(nvarchar(40), CAST(@sdSmm AS decimal(18,0))) + N' TL; 590 sonrasi kalan fark '
                    + CAST(@kalanN AS nvarchar(20)) + N' anahtar / brut ' + CONVERT(nvarchar(40), CAST(@kalanBrut AS decimal(18,0)))
                    + N' TL (590 buyuklugu K04c esikleriyle yargilanir)';
    END

    ------------------------------------------------------------------------
    -- Sonuc satirlari (hesaplama durumu notu ile)
    ------------------------------------------------------------------------
    INSERT @SONUC(satir)
    SELECT N'SONUC|' + k + N'|' +
           CASE WHEN @durum <> 'TAMAM' AND k <> 'K04a2' AND d IN ('GECTI','KALDI') THEN 'UYARI' ELSE d END + N'|' +
           CASE WHEN @durum <> 'TAMAM' AND k <> 'K04a2' AND d <> 'ATLA' THEN @not ELSE N'' END + ISNULL(m, N'-')
    FROM (VALUES (1, 'K04a',  @dK04a,  @mK04a),
                 (2, 'K04a2', @dK04a2, @mK04a2),
                 (3, 'K04b',  @dK04b,  @mK04b),
                 (4, 'K04b2', @dK04b2, @mK04b2),
                 (5, 'K04c',  @dK04c,  @mK04c),
                 (6, 'K04c2', @dK04c2, @mK04c2),
                 (7, 'K04c3', @dK04c3, @mK04c3),
                 (8, 'K04c4', @dK04c4, @mK04c4)) v(s, k, d, m)
    ORDER BY s;
END

END TRY
BEGIN CATCH
    INSERT @SONUC(satir)
    SELECT N'SONUC|K04|ATLA|SQL hatasi ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + LEFT(ERROR_MESSAGE(), 300)
         + CASE WHEN ERROR_NUMBER() = 1222 THEN N' (kilit zaman asimi; maliyet calisiyor olabilir, sonra tekrar deneyin)' ELSE N'' END;
END CATCH

PRINT '';
PRINT '=== SONUC ===';
SELECT satir AS SONUC FROM @SONUC ORDER BY sira;
