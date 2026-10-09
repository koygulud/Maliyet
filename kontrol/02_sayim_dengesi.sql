/* =====================================================================================
   02_sayim_dengesi.sql  -  KONTROL GRUBU 02: KITAP - SAYIM DENGESI
   Fitap.Maliyet (Hishtil, firma 005), SQL Server 2012.  %100 SALT-OKUNUR.

   NE KONTROL EDER (safha 2 Cimlendirme, 4 Asi yataklari, 5 Seralar  x  isyeri 0 Merkez, 50 Adana)
     K02a  Kitap DS (YARIMAMUL_MIKTAR.DsStok) toplami = sayim toplami mi?
     K02b  Maliyet DS miktari (MALIYETHESAP TRCODE 15) = sayim mi, = kitap DS mi? (maliyet bittiyse)
     K02c  Farkin urun ("Ekim No") bazinda dokumu: sayimda olup kitapta olmayan, kitapta olup
           sayimda olmayan, ikisinde farkli; en buyuk 20 fark.
     K02d  Yazilan duzeltme ([Cimlenme Cop]) toplamlari + duzeltmesi yazilamayan / silinen /
           donuk satirlar.
     K02e  Sayim kaynagi butunlugu (bu kontrolun dayanagi): FT_005_ENUM ham toplam = sayim
           fonksiyonu toplami = AYSONU_<no> Excel toplami; masa-isyeri tutarliligi.

   CALISTIRMA (sifre ortam degiskeninden verilir; bu dosyada sifre YOKTUR):
     sqlcmd -S "<sunucu>" -U <kullanici> -P <sifre> -d MALIYET -C -l 30 -W -s "|" -f 65001
            -v AY="2026-09-01" VER="03" -i 02_sayim_dengesi.sql
     AY  = donemin ilk gunu (YYYY-MM-01).  VER = 01 Gerceklesen / 02 Planlanan / 03 Sayim.
     Sayim esitlemesi yalniz VER=03'te vardir; diger versiyonlarda tablolar bilgi amacli
     basilir, SONUC satirlari ATLA olur.

   ONEMLI NOTLAR
   - "Ekim No" bu tablolarda URUN ref'idir (YARIMAMUL.[Ekim No] = ITEMREF; MALIYETHESAP.EKIMNO =
     ITEMREF). Program sayim esitlemesini (GRUPKODU, ITEMREF, BRANCH) anahtariyla yapar; bu dosya
     da ayni anahtarla karsilastirir. Fitap'taki gercek ekim (plan) numaralari sayim tarafinda
     "SayimEkimleri" kolonunda listelenir.
   - Sayim kaynagi programla birebir aynidir: FITAP_H.dbo.tFT_005_AYSONU2(sayimno, isyeri, trcode)
     TRCODE 1 -> safha 2, TRCODE 11 -> safha 4, TRCODE 2 + 12 -> safha 5.  Sayim no = YYAA.
   - Turkce harfli kolon adlari ([Uretim], [Cop], [Cimlenme Cop], [Satis], AYSONU.[Sayim]) NCHAR()
     ile kurulur; dosya ASCII'dir, sqlcmd kod sayfasindan bagimsiz calisir.
   - Program kurali (sqlText.cs YARIMAMULDONEMBASI_SAYIM): esitlemeden sonra Stok=0 AND Uretim=0
     AND Transfer=0 olan satirlarda Satis/[Cimlenme Cop]/[Cop] SIFIRLANIR (once *_ERROR_<donem>
     tablosuna kopyalanir). Boylece "girissiz cikis" satirina yazilan duzeltme silinir -> kitap
     sayimdan sapar. Bu dosya ERROR tablosundan bu "silinen duzeltme"yi geri bulur.
   - Safha 5'te Sarf<0 olan satirlarda duzeltme Sarf'a tasinir; [Cimlenme Cop] toplami safha 5
     icin yazilan duzeltmenin tamamini gostermez (DS toplami etkilenmez).

   GECME KURALLARI (gerekce: esitleme urun bazinda TAM yapilir; artik fark 0 olmali)
     K02a (her safha x isyeri; SONUC = en kotusu):
       GECTI : |kitap - sayim| <= 1
       KALDI : aciklanamayan BRUT fark (urun bazinda |kalan| toplami) > max(1 adet, sayimin %0,1'i)
               [esitleme o urune uygulanmamis; brut: zit isaretli urun farklari birbirini goturmez]
       KALDI : |kitapta satiri olmayan| + |silinen duzeltme| > sayimin %10'u   [sistematik veri hatasi]
       "Silinen duzeltme" MIKTAR bazinda aciklar: urun farki + silinen <> 0 ise kalan kisim aciklanamayandir.
       UYARI : diger (fark tamamen "kitapta satiri olmayan sayim" veya "silinen duzeltme" ile
               aciklaniyor ve sayimin %10'unu asmiyor) ya da segment hic sayilmamis
     K02b  GECTI |M15 - sayim| <= 1 ; UYARI |M15 - kitap| <= max(1, %0,1) (fark K02a'dan gelir;
           segment sayilmamissa da bu kural uygulanir) ; KALDI maliyet DS miktari kitaptan sapmis.
           S2/S4/S5 icin TRCODE 15 veya 515 yoksa ATLA (maliyet bitmemis). Maliyet o an calisiyorsa
           (baska oturum MALIYET'te yazma kilidi tutuyor / yedek aliyor) KALDI -> UYARI.
           "Ekim_KitaptaDS_15Yok" = kitapta DS'i olup maliyette donem sonu MIKTAR satiri olusmayan ekim:
           o miktar sonraki aya devretmez (15 -> sonraki ay TRCODE 0). Ayni ekimde 515 (DS tutari) varsa
           maliyet MIKTARSIZ devreder (515 -> sonraki ay 500); listede "Maliyet515Tutar" kolonuna bak.
     K02c  GECTI hic urun farki yok ; KALDI sayilan segmentte aciklanamayan urun farki var ;
           UYARI yalniz aciklanan farklar (kitapta satiri olmayan sayim / silinen duzeltme).
     K02d  KALDI ayni (GRUPKODU, ITEMREF, BRANCH) icin >1 satir (duzeltme katlanir) veya sayimla
           celisen donuk satir ; UYARI silinen duzeltme veya kitapta satiri olmayan sayim ; GECTI.
     K02e  KALDI masa isyeri <> sayim isyeri, fonksiyon kaybi > %1, cift sayim > %0,1 ;
           UYARI kucuk kayip/cift, tahmini (TOTAL=0) sayim, okunmayan TRCODE, Excel farki/yok ;
           GECTI hepsi tutarli.
   CIKTI: bolum basliklari + tablolar + EN SONDA  SONUC|<kod>|GECTI/UYARI/KALDI/ATLA|<aciklama>
   ===================================================================================== */
SET NOCOUNT ON;
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
SET LOCK_TIMEOUT 5000;
SET QUOTED_IDENTIFIER ON;   -- sqlcmd varsayilani OFF; FOR XML / indeksli kolonlar icin

DECLARE @ayMetin varchar(20) = '$(AY)';
DECLARE @ver nvarchar(10) = N'$(VER)';
DECLARE @ay date = NULL;
IF @ayMetin LIKE '[12][0-9][0-9][0-9]-[01][0-9]-01' SET @ay = TRY_CONVERT(date, @ayMetin, 23);

DECLARE @no int = CASE WHEN @ay IS NULL THEN NULL ELSE (YEAR(@ay) % 100) * 100 + MONTH(@ay) END;
DECLARE @donem nvarchar(30) = (SELECT TOP 1 KOD FROM MALIYET.dbo.ML_005_PERIOD WHERE TARIH1 = @ay);
-- donem adinin ASCII hali (SONUC satirlari icin): u g i s c o
DECLARE @donemA varchar(40) = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
        ISNULL(@donem, N'?') COLLATE Latin1_General_BIN,
        NCHAR(252), N'u'), NCHAR(220), N'U'), NCHAR(287), N'g'), NCHAR(286), N'G'), NCHAR(305), N'i'), NCHAR(304), N'I'),
        NCHAR(351), N's'), NCHAR(350), N'S'), NCHAR(231), N'c'), NCHAR(199), N'C'), NCHAR(246), N'o'), NCHAR(214), N'O');

-- Turkce harfli kolon adlari
DECLARE @cUretim nvarchar(30) = NCHAR(220) + N'retim';                                  -- Uretim
DECLARE @cCop    nvarchar(30) = NCHAR(199) + NCHAR(246) + N'p';                          -- Cop
DECLARE @cCC     nvarchar(30) = NCHAR(199) + N'imlenme ' + NCHAR(199) + NCHAR(246) + N'p'; -- Cimlenme Cop
DECLARE @cSatis  nvarchar(30) = N'Sat' + NCHAR(305) + NCHAR(351);                        -- Satis
DECLARE @cSayim  nvarchar(30) = N'Say' + NCHAR(305) + N'm';                              -- Sayim (AYSONU Excel)

DECLARE @tY nvarchar(200) = N'ML_005_' + @ver + N'_YARIMAMUL_MIKTAR_' + ISNULL(@donem, N'');
DECLARE @tE nvarchar(200) = N'ML_005_' + @ver + N'_YARIMAMUL_MIKTAR_ERROR_' + ISNULL(@donem, N'');
DECLARE @tM nvarchar(200) = N'ML_005_' + @ver + N'_MALIYETHESAP_' + ISNULL(@donem, N'');
DECLARE @pS nvarchar(200) = N'ML_005_' + @ver + N'_YARIMAMULDONEMBASI_SAYIM_' + ISNULL(@donem, N'');
DECLARE @tA nvarchar(200) = N'AYSONU_' + ISNULL(CAST(@no AS nvarchar(10)), N'');
DECLARE @tYA varchar(200) = 'ML_005_' + CAST(@ver AS varchar(10)) + '_YARIMAMUL_MIKTAR_' + @donemA;
DECLARE @tMA varchar(200) = 'ML_005_' + CAST(@ver AS varchar(10)) + '_MALIYETHESAP_' + @donemA;

DECLARE @varY bit = 0, @varE bit = 0, @varM bit = 0, @varA bit = 0;
DECLARE @procDurum varchar(60) = 'YOK', @esitlemeTamam bit = 0, @aktif int = 0, @m15Satir int = 0, @m515Satir int = 0;
DECLARE @sayimHata nvarchar(400) = NULL, @yHata nvarchar(400) = NULL, @mHata nvarchar(400) = NULL;
DECLARE @sql nvarchar(max), @d varchar(900), @durum varchar(6);

-- not: # tablolarda metin kolonlari COLLATE DATABASE_DEFAULT (tempdb Turkish_CI_AS, MALIYET CP1254 -> cakisma olmasin)
CREATE TABLE #SONUC (sira int IDENTITY(1,1), kod varchar(10) COLLATE DATABASE_DEFAULT, durum varchar(6) COLLATE DATABASE_DEFAULT, aciklama varchar(900) COLLATE DATABASE_DEFAULT);
CREATE TABLE #SEG (g int, b int, ad varchar(12) COLLATE DATABASE_DEFAULT);
INSERT INTO #SEG VALUES (2,0,'S2-Merkez'),(2,50,'S2-Adana'),(4,0,'S4-Merkez'),(4,50,'S4-Adana'),(5,0,'S5-Merkez'),(5,50,'S5-Adana');
-- sayim detayi (fonksiyon ciktisi)
CREATE TABLE #SD (trc int, g int, b int, ITEMREF int, EKIMNO int, ODA nvarchar(200) COLLATE DATABASE_DEFAULT, YER nvarchar(200) COLLATE DATABASE_DEFAULT, TOPLAM1 float, TOPLAM float);
-- kitap (YARIMAMUL_MIKTAR) ve esitleme sonrasi silinen satirlar (ERROR)
CREATE TABLE #Y  (g int, b int, ITEMREF int, EKIMNO int, ACTLINE int, Stok float, Uretim float, Transfer float, Sarf float,
                  Bedelsiz float, Cop float, CC float, Satis float, DS float);
CREATE TABLE #YE (g int, b int, ITEMREF int, EKIMNO int, ACTLINE int, Stok float, Uretim float, Transfer float, Sarf float,
                  Bedelsiz float, Cop float, CC float, Satis float, DS float);
-- maliyet DS miktari (TRCODE 15)
CREATE TABLE #M  (g int, b int, EKIMNO int, ACTLINE int, M15 float, n int);
-- urun bazinda kitap-sayim farki
CREATE TABLE #C  (g int, b int, ITEMREF int, KITAP float, SAYIM float, FARK float, CC float, Stok float, Uretim float,
                  Transfer float, Sarf float, YSatir int, SSatir int, SILINEN float, Kapsam bit, Tur varchar(40) COLLATE DATABASE_DEFAULT,
                  Neden varchar(120) COLLATE DATABASE_DEFAULT, Aciklanan bit,
                  KALAN float);  -- aciklanamayan kalan = FARK - aciklanan kisim (silinen duzeltme miktar bazinda dusulur)

/* ---------------------------------------------------------------- parametre kontrolu */
IF @ay IS NULL OR @donem IS NULL OR @ver NOT IN (N'01', N'02', N'03')
BEGIN
    SET @d = 'parametre/donem gecersiz: AY=' + ISNULL(@ayMetin,'?') + ' VER=' + ISNULL(CAST(@ver AS varchar(10)),'?')
           + CASE WHEN @ay IS NOT NULL AND @donem IS NULL THEN ' (ML_005_PERIOD.TARIH1 eslesmedi)' ELSE '' END;
    PRINT '=== K02 | HATA: ' + @d + ' ===';
    INSERT INTO #SONUC (kod, durum, aciklama) VALUES ('K02a','ATLA',@d),('K02b','ATLA',@d),('K02c','ATLA',@d),('K02d','ATLA',@d),('K02e','ATLA',@d);
    GOTO SON;
END

SET @varY = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@tY), N'U') IS NOT NULL THEN 1 ELSE 0 END;
SET @varE = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@tE), N'U') IS NOT NULL THEN 1 ELSE 0 END;
SET @varM = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@tM), N'U') IS NOT NULL THEN 1 ELSE 0 END;
SET @varA = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@tA), N'U') IS NOT NULL THEN 1 ELSE 0 END;

SELECT @procDurum = CASE WHEN OBJECT_DEFINITION(o.object_id) LIKE N'%#SAYIMKAPSAM%' THEN 'YENI' ELSE 'ESKI' END
       + ' (' + CONVERT(varchar(16), o.modify_date, 120) + ')'
FROM MALIYET.sys.objects o WHERE o.name = @pS;

-- esitleme adimi bu YARIMAMUL tablosu icin calismis mi? (ERROR tablosu SAYIM proc'unun sonunda olusur)
SELECT @esitlemeTamam = CASE WHEN e.create_date >= y.create_date THEN 1 ELSE 0 END
FROM MALIYET.sys.tables y JOIN MALIYET.sys.tables e ON e.name = @tE WHERE y.name = @tY;

-- maliyet su an calisiyor mu? Baska bir oturum MALIYET'te YAZMA kilidi tutuyor (X/IX/U/Sch-M...) ya da
-- MALIYET yedegi aliniyor (uygulama hesaptan once yedek alir). Salt-okunur kontrol scriptleri (#tablo
-- yazsalar bile) MALIYET'te yazma kilidi almaz -> yanlis alarm vermez. Anlik ornektir; kesin degildir.
BEGIN TRY
    SELECT @aktif =
        (SELECT COUNT(DISTINCT l.request_session_id) FROM sys.dm_tran_locks l
         WHERE l.resource_database_id = DB_ID(N'MALIYET') AND l.request_session_id <> @@SPID AND l.resource_type <> 'DATABASE'
           AND l.request_mode IN ('X', 'IX', 'SIX', 'U', 'IU', 'SIU', 'Sch-M', 'BU'))
      + (SELECT COUNT(*) FROM sys.dm_exec_requests r
         WHERE r.database_id = DB_ID(N'MALIYET') AND r.session_id <> @@SPID AND (r.command LIKE 'BACKUP%' OR r.command LIKE 'RESTORE%'));
END TRY BEGIN CATCH SET @aktif = -1; END CATCH

/* ---------------------------------------------------------------- veri yukleme */
-- 1) sayim (program ile ayni fonksiyon)
BEGIN TRY
    INSERT INTO #SD (trc, g, b, ITEMREF, EKIMNO, ODA, YER, TOPLAM1, TOPLAM)
    SELECT trc, g, b, ITEMREF, EKIMNO, LEFT(ODA, 200), LEFT(YER, 200), TOPLAM1, TOPLAM FROM (
              SELECT 1 AS trc, 2 AS g, 0 AS b, ITEMREF, EKIMNO, ODA, YER, TOPLAM1, TOPLAM FROM FITAP_H.dbo.tFT_005_AYSONU2(@no, 0 , 1)
    UNION ALL SELECT 1 , 2, 50, ITEMREF, EKIMNO, ODA, YER, TOPLAM1, TOPLAM FROM FITAP_H.dbo.tFT_005_AYSONU2(@no, 50, 1)
    UNION ALL SELECT 11, 4, 0 , ITEMREF, EKIMNO, ODA, YER, TOPLAM1, TOPLAM FROM FITAP_H.dbo.tFT_005_AYSONU2(@no, 0 , 11)
    UNION ALL SELECT 11, 4, 50, ITEMREF, EKIMNO, ODA, YER, TOPLAM1, TOPLAM FROM FITAP_H.dbo.tFT_005_AYSONU2(@no, 50, 11)
    UNION ALL SELECT 2 , 5, 0 , ITEMREF, EKIMNO, ODA, YER, TOPLAM1, TOPLAM FROM FITAP_H.dbo.tFT_005_AYSONU2(@no, 0 , 2)
    UNION ALL SELECT 12, 5, 0 , ITEMREF, EKIMNO, ODA, YER, TOPLAM1, TOPLAM FROM FITAP_H.dbo.tFT_005_AYSONU2(@no, 0 , 12)
    UNION ALL SELECT 2 , 5, 50, ITEMREF, EKIMNO, ODA, YER, TOPLAM1, TOPLAM FROM FITAP_H.dbo.tFT_005_AYSONU2(@no, 50, 2)
    UNION ALL SELECT 12, 5, 50, ITEMREF, EKIMNO, ODA, YER, TOPLAM1, TOPLAM FROM FITAP_H.dbo.tFT_005_AYSONU2(@no, 50, 12)
    ) x;
END TRY BEGIN CATCH SET @sayimHata = LEFT(ERROR_MESSAGE(), 300); END CATCH

-- 2) kitap + ERROR
DECLARE @kolonlar nvarchar(max) =
    N'GRUPKODU, CASE WHEN BRANCH IN (''0'',''50'') THEN CAST(BRANCH AS int) ELSE -1 END, ITEMREF, [Ekim No], ACTLINE, '
  + N'ISNULL(Stok,0), ISNULL(' + QUOTENAME(@cUretim) + N',0), ISNULL(Transfer,0), ISNULL(Sarf,0), ISNULL(Bedelsiz,0), '
  + N'ISNULL(' + QUOTENAME(@cCop) + N',0), ISNULL(' + QUOTENAME(@cCC) + N',0), ISNULL(' + QUOTENAME(@cSatis) + N',0), ISNULL(DsStok,0)';
BEGIN TRY
    IF @varY = 1
    BEGIN
        SET @sql = N'INSERT INTO #Y SELECT ' + @kolonlar + N' FROM MALIYET.dbo.' + QUOTENAME(@tY);
        EXEC sp_executesql @sql;
    END
    IF @varE = 1
    BEGIN
        SET @sql = N'INSERT INTO #YE SELECT ' + @kolonlar + N' FROM MALIYET.dbo.' + QUOTENAME(@tE);
        EXEC sp_executesql @sql;
    END
END TRY BEGIN CATCH SET @yHata = LEFT(ERROR_MESSAGE(), 300); END CATCH

-- 3) maliyet DS miktari (TRCODE 15), SAFHA nvarchar
BEGIN TRY
    IF @varM = 1
    BEGIN
        SET @sql = N'INSERT INTO #M SELECT CAST(SAFHA AS int), BRANCH, EKIMNO, ACTLINE, SUM(ISNULL(MIKTAR,0)), COUNT(*) FROM MALIYET.dbo.'
                 + QUOTENAME(@tM) + N' WHERE TRCODE = 15 AND SAFHA IN (N''2'', N''4'', N''5'') GROUP BY SAFHA, BRANCH, EKIMNO, ACTLINE; '
                 + N'SELECT @n515 = COUNT(*) FROM MALIYET.dbo.' + QUOTENAME(@tM) + N' WHERE TRCODE = 515 AND SAFHA IN (N''2'', N''4'', N''5'');';
        EXEC sp_executesql @sql, N'@n515 int OUTPUT', @n515 = @m515Satir OUTPUT;
        SELECT @m15Satir = ISNULL(SUM(n), 0) FROM #M;
    END
END TRY BEGIN CATCH SET @mHata = LEFT(ERROR_MESSAGE(), 300); END CATCH

/* ---------------------------------------------------------------- 0) baglam */
PRINT '=== K02 | 0) Baglam: donem, versiyon, tablolar, esitleme kodu ===';
SELECT @donemA AS Donem, CAST(@ver AS varchar(10)) AS Ver, @no AS SayimNo,
       @procDurum AS SayimProcKodu,
       CASE @varY WHEN 1 THEN 'VAR' ELSE 'YOK' END AS YarimamulTablo,
       CASE WHEN @varE = 0 THEN 'YOK' WHEN @esitlemeTamam = 1 THEN 'TAMAM' ELSE 'ESKI/EKSIK' END AS EsitlemeAdimi,
       CASE @varM WHEN 1 THEN 'VAR' ELSE 'YOK' END AS MaliyetTablo,
       @m15Satir AS Trcode15Satir_S245, @m515Satir AS Trcode515Satir_S245,
       CASE WHEN @aktif < 0 THEN 'bilinmiyor' WHEN @aktif > 0 THEN 'EVET (' + CAST(@aktif AS varchar(10)) + ' oturum yaziyor)' ELSE 'hayir' END AS MaliyetCalisiyorMu,
       (SELECT COUNT(*) FROM #SD) AS SayimSatir, CAST((SELECT SUM(TOPLAM) FROM #SD) AS decimal(18,0)) AS SayimToplam,
       ISNULL(CAST(@sayimHata AS varchar(300)), '') + ISNULL(' ' + CAST(@yHata AS varchar(300)), '') + ISNULL(' ' + CAST(@mHata AS varchar(300)), '') AS Hata;
IF @procDurum LIKE 'ESKI%'
    PRINT 'NOT: SAYIM proc ESKI kod (#SAYIMKAPSAM yok) -> safha 2/4 sayim esitlemesi yapilmamis; S2/S4 farklari beklenen.';

-- urun bazinda karsilastirma (#C) - safha 2,4,5
IF @sayimHata IS NULL AND @yHata IS NULL AND @varY = 1
BEGIN
    ;WITH YB AS (SELECT g, b, ITEMREF, SUM(DS) KITAP, SUM(CC) CC, SUM(Stok) Stok, SUM(Uretim) Uretim, SUM(Transfer) Transfer,
                        SUM(Sarf) Sarf, COUNT(*) YSatir FROM #Y WHERE g IN (2,4,5) GROUP BY g, b, ITEMREF),
          SB AS (SELECT g, b, ITEMREF, SUM(TOPLAM) SAYIM, COUNT(*) SSatir FROM #SD GROUP BY g, b, ITEMREF),
          W  AS (SELECT g, b, ITEMREF, SUM(CC + Cop + Satis) SILINEN FROM #YE WHERE g IN (2,4,5)
                 GROUP BY g, b, ITEMREF HAVING ABS(SUM(CC + Cop + Satis)) > 0.5)
    INSERT INTO #C (g, b, ITEMREF, KITAP, SAYIM, FARK, CC, Stok, Uretim, Transfer, Sarf, YSatir, SSatir, SILINEN)
    SELECT ISNULL(YB.g, SB.g), ISNULL(YB.b, SB.b), ISNULL(YB.ITEMREF, SB.ITEMREF), ISNULL(YB.KITAP, 0), ISNULL(SB.SAYIM, 0),
           ISNULL(YB.KITAP, 0) - ISNULL(SB.SAYIM, 0), YB.CC, YB.Stok, YB.Uretim, YB.Transfer, YB.Sarf, YB.YSatir, SB.SSatir, W.SILINEN
    FROM YB FULL JOIN SB ON SB.g = YB.g AND SB.b = YB.b AND SB.ITEMREF = YB.ITEMREF
    LEFT JOIN W ON W.g = ISNULL(YB.g, SB.g) AND W.b = ISNULL(YB.b, SB.b) AND W.ITEMREF = ISNULL(YB.ITEMREF, SB.ITEMREF)
    WHERE ABS(ISNULL(YB.KITAP, 0) - ISNULL(SB.SAYIM, 0)) > 0.5;

    UPDATE C SET
        Kapsam = CASE WHEN EXISTS (SELECT 1 FROM #SD S WHERE S.g = C.g AND S.b = C.b) THEN 1 ELSE 0 END,
        Tur = CASE WHEN C.YSatir IS NULL THEN 'A-SAYIMDA VAR, KITAPTA SATIR YOK'
                   WHEN C.SSatir IS NULL THEN 'B-KITAPTA VAR, SAYIMDA YOK'
                   ELSE 'C-IKISINDE VAR, FARKLI' END
    FROM #C C;
    -- silinen duzeltme farki MIKTAR bazinda aciklar: kitap - sayim = -SILINEN olmali; artan kisim aciklanamayandir
    -- (ornek: ayni urunde cift satir ya da silinen duzeltmeye ek esitlenmemis fark)
    UPDATE #C SET KALAN = CASE WHEN Kapsam = 0 OR YSatir IS NULL THEN 0
                               WHEN SILINEN IS NOT NULL THEN FARK + SILINEN
                               ELSE FARK END;
    UPDATE #C SET
        Neden = CASE WHEN Kapsam = 0 THEN 'segment hic sayilmamis; esitleme yapilmaz (kapsam korumasi)'
                     WHEN YSatir IS NULL THEN 'kitapta bu safha/isyerinde satir yok; duzeltme yazilacak yer yok'
                     WHEN SILINEN IS NOT NULL AND ABS(KALAN) <= 0.5 THEN 'duzeltme yazildi ama Stok=Uretim=Transfer=0 kurali sildi (girissiz cikis)'
                     WHEN SILINEN IS NOT NULL THEN 'ACIKLANAMAYAN (kismen): silinen duzeltme farkin tamamini aciklamiyor'
                     ELSE 'ACIKLANAMAYAN: esitleme bu urune uygulanmamis' END,
        Aciklanan = CASE WHEN ABS(KALAN) <= 0.5 THEN 1 ELSE 0 END;
END

/* ---------------------------------------------------------------- K02a */
PRINT '';
PRINT '=== K02a | Kitap DS (YARIMAMUL_MIKTAR) - sayim, safha x isyeri ===';
IF @varY = 0 OR @sayimHata IS NOT NULL OR @yHata IS NOT NULL
BEGIN
    SET @d = CASE WHEN @varY = 0 THEN 'tablo yok: ' + @tYA ELSE 'okuma hatasi: ' + CAST(ISNULL(@sayimHata, @yHata) AS varchar(300)) END;
    INSERT INTO #SONUC (kod, durum, aciklama) VALUES ('K02a', 'ATLA', @d);
    PRINT @d;
END
ELSE
BEGIN
    IF OBJECT_ID('tempdb..#A') IS NOT NULL DROP TABLE #A;
    SELECT S.g, S.b, S.ad,
           ISNULL((SELECT COUNT(*) FROM #SD x WHERE x.g = S.g AND x.b = S.b), 0) AS SayimSatir,
           ISNULL((SELECT SUM(x.TOPLAM) FROM #SD x WHERE x.g = S.g AND x.b = S.b), 0) AS Sayim,
           ISNULL((SELECT SUM(y.DS) FROM #Y y WHERE y.g = S.g AND y.b = S.b), 0) AS Kitap,
           ISNULL((SELECT SUM(c.FARK) FROM #C c WHERE c.g = S.g AND c.b = S.b AND c.YSatir IS NULL), 0) AS FarkA,
           ISNULL((SELECT SUM(c.FARK - c.KALAN) FROM #C c WHERE c.g = S.g AND c.b = S.b AND c.YSatir IS NOT NULL AND c.SILINEN IS NOT NULL), 0) AS FarkW,
           ISNULL((SELECT SUM(c.KALAN) FROM #C c WHERE c.g = S.g AND c.b = S.b AND c.Kapsam = 1 AND c.Aciklanan = 0), 0) AS FarkU,
           -- brut: urun farklari birbirini goturmesin (esik brut uzerinden)
           ISNULL((SELECT SUM(ABS(c.KALAN)) FROM #C c WHERE c.g = S.g AND c.b = S.b AND c.Kapsam = 1 AND c.Aciklanan = 0), 0) AS FarkUBrut,
           ISNULL((SELECT COUNT(*) FROM #C c WHERE c.g = S.g AND c.b = S.b AND c.Kapsam = 1 AND c.Aciklanan = 0), 0) AS nU,
           CAST(NULL AS varchar(6)) AS Durum, CAST(NULL AS varchar(200)) AS Notu
    INTO #A FROM #SEG S;
    UPDATE #A SET Durum =
        CASE WHEN SayimSatir = 0 AND ABS(Kitap) <= 1 THEN 'GECTI'
             WHEN SayimSatir = 0 THEN 'UYARI'
             WHEN ABS(Kitap - Sayim) <= 1 THEN 'GECTI'
             WHEN FarkUBrut > CASE WHEN Sayim * 0.001 > 1 THEN Sayim * 0.001 ELSE 1 END THEN 'KALDI'
             WHEN ABS(FarkA) + ABS(FarkW) > 0.10 * Sayim THEN 'KALDI'
             ELSE 'UYARI' END;
    UPDATE #A SET Notu =
        CASE WHEN SayimSatir = 0 AND Durum = 'GECTI' THEN 'sayim yok, kitap 0'
             WHEN SayimSatir = 0 THEN 'segment sayilmamis: esitleme yapilmadi, kitap DS dogrulanamadi'
             WHEN Durum = 'GECTI' THEN 'kitap = sayim'
             ELSE LTRIM(
                  CASE WHEN FarkUBrut > 0.5 THEN 'aciklanamayan ' + CAST(CAST(FarkU AS decimal(18,0)) AS varchar(20)) + ' (' + CAST(nU AS varchar(10)) + ' urun'
                       + CASE WHEN ABS(FarkUBrut - ABS(FarkU)) > 0.5 THEN ', brut ' + CAST(CAST(FarkUBrut AS decimal(18,0)) AS varchar(20)) ELSE '' END + '); ' ELSE '' END
                + CASE WHEN ABS(FarkA) > 0.5 THEN 'kitapta satiri olmayan sayim ' + CAST(CAST(FarkA AS decimal(18,0)) AS varchar(20)) + '; ' ELSE '' END
                + CASE WHEN ABS(FarkW) > 0.5 THEN 'silinen duzeltme ' + CAST(CAST(FarkW AS decimal(18,0)) AS varchar(20)) + '; ' ELSE '' END
                + CASE WHEN ABS(FarkA) + ABS(FarkW) > 0.10 * Sayim THEN 'aciklanan fark sayimin %10unu asiyor; ' ELSE '' END) END;
    UPDATE #A SET Notu = LEFT(Notu, LEN(Notu) - 1) WHERE Notu LIKE '%;';

    SELECT ad AS Segment, SayimSatir, CAST(Sayim AS decimal(18,0)) AS Sayim, CAST(Kitap AS decimal(18,0)) AS KitapDS,
           CAST(Kitap - Sayim AS decimal(18,0)) AS Fark,
           CAST(FarkA AS decimal(18,0)) AS Fark_KitaptaSatirYok, CAST(FarkW AS decimal(18,0)) AS Fark_SilinenDuzeltme,
           CAST(FarkU AS decimal(18,0)) AS Fark_Aciklanamayan, CAST(FarkUBrut AS decimal(18,0)) AS Fark_AciklanamayanBrut, Durum, Notu
    FROM #A ORDER BY g, b;

    SELECT @durum = CASE MAX(CASE Durum WHEN 'KALDI' THEN 3 WHEN 'UYARI' THEN 2 ELSE 1 END) WHEN 3 THEN 'KALDI' WHEN 2 THEN 'UYARI' ELSE 'GECTI' END FROM #A;
    SET @d = CASE WHEN @durum = 'GECTI' THEN '6/6 segment kitap DS = sayim (|fark|<=1)' ELSE '' END;
    SELECT @d = @d + ad + ':' + Durum + ' fark=' + CAST(CAST(Kitap - Sayim AS decimal(18,0)) AS varchar(20))
              + CASE WHEN Notu IS NOT NULL THEN ' (' + Notu + ')' ELSE '' END + ' | '
    FROM #A WHERE Durum <> 'GECTI' ORDER BY g, b;
    IF RIGHT(RTRIM(@d), 1) = '|' SET @d = LEFT(RTRIM(@d), LEN(RTRIM(@d)) - 1);
    IF @procDurum LIKE 'ESKI%' SET @d = @d + ' [SAYIM proc ESKI kod: S2/S4 esitlemesi yok]';
    IF @esitlemeTamam = 0 SET @d = @d + ' [ERROR tablosu yok/eski: esitleme adimi tamamlanmamis olabilir]';
    INSERT INTO #SONUC (kod, durum, aciklama) VALUES ('K02a', @durum, LEFT(@d, 900));
END

/* ---------------------------------------------------------------- K02b */
PRINT '';
PRINT '=== K02b | Maliyet DS miktari (MALIYETHESAP TRCODE 15) - sayim / kitap ===';
IF @varM = 0 OR @varY = 0 OR @mHata IS NOT NULL OR @sayimHata IS NOT NULL OR @yHata IS NOT NULL OR @m15Satir = 0 OR @m515Satir = 0
BEGIN
    SET @d = CASE WHEN @varM = 0 THEN 'tablo yok: ' + @tMA
                  WHEN @varY = 0 THEN 'tablo yok: ' + @tYA
                  WHEN @m15Satir = 0 OR @m515Satir = 0 THEN 'maliyet tamamlanmamis: S2/S4/S5 icin TRCODE 15/515 (donem sonu) satiri yok'
                       + CASE WHEN @aktif > 0 THEN ' (maliyet su an calisiyor)' ELSE '' END
                  ELSE 'okuma hatasi: ' + CAST(ISNULL(@mHata, ISNULL(@sayimHata, @yHata)) AS varchar(300)) END;
    INSERT INTO #SONUC (kod, durum, aciklama) VALUES ('K02b', 'ATLA', @d);
    PRINT @d;
END
ELSE
BEGIN
    IF OBJECT_ID('tempdb..#BK') IS NOT NULL DROP TABLE #BK;
    ;WITH YK AS (SELECT g, b, EKIMNO, ACTLINE, SUM(DS) KITAP FROM #Y WHERE g IN (2,4,5) GROUP BY g, b, EKIMNO, ACTLINE)
    SELECT ISNULL(YK.g, M.g) g, ISNULL(YK.b, M.b) b, ISNULL(YK.EKIMNO, M.EKIMNO) EKIMNO, ISNULL(YK.ACTLINE, M.ACTLINE) ACTLINE,
           ISNULL(YK.KITAP, 0) KITAP, ISNULL(M.M15, 0) M15,
           CASE WHEN M.EKIMNO IS NULL THEN 'KITAPTA DS VAR, TRCODE 15 YOK'
                WHEN YK.EKIMNO IS NULL THEN 'TRCODE 15 VAR, KITAPTA YOK'
                ELSE 'IKISINDE VAR, FARKLI' END AS Tur
    INTO #BK
    FROM YK FULL JOIN #M M ON M.g = YK.g AND M.b = YK.b AND M.EKIMNO = YK.EKIMNO AND M.ACTLINE = YK.ACTLINE
    WHERE ABS(ISNULL(YK.KITAP, 0) - ISNULL(M.M15, 0)) > 0.5;

    IF OBJECT_ID('tempdb..#B') IS NOT NULL DROP TABLE #B;
    SELECT S.g, S.b, S.ad,
           ISNULL((SELECT COUNT(*) FROM #SD x WHERE x.g = S.g AND x.b = S.b), 0) AS SayimSatir,
           ISNULL((SELECT SUM(x.TOPLAM) FROM #SD x WHERE x.g = S.g AND x.b = S.b), 0) AS Sayim,
           ISNULL((SELECT SUM(y.DS) FROM #Y y WHERE y.g = S.g AND y.b = S.b), 0) AS Kitap,
           ISNULL((SELECT SUM(m.M15) FROM #M m WHERE m.g = S.g AND m.b = S.b), 0) AS M15,
           ISNULL((SELECT COUNT(*) FROM #BK k WHERE k.g = S.g AND k.b = S.b AND k.Tur LIKE 'KITAPTA%'), 0) AS nKitapta15Yok,
           ISNULL((SELECT SUM(k.KITAP) FROM #BK k WHERE k.g = S.g AND k.b = S.b AND k.Tur LIKE 'KITAPTA%'), 0) AS dsKitapta15Yok,
           ISNULL((SELECT COUNT(*) FROM #BK k WHERE k.g = S.g AND k.b = S.b AND k.Tur LIKE 'TRCODE%'), 0) AS n15KitaptaYok,
           ISNULL((SELECT COUNT(*) FROM #BK k WHERE k.g = S.g AND k.b = S.b AND k.Tur LIKE 'IKISINDE%'), 0) AS nFarkli,
           CAST(NULL AS varchar(6)) AS Durum
    INTO #B FROM #SEG S;
    UPDATE #B SET Durum =
        CASE WHEN SayimSatir > 0 AND ABS(M15 - Sayim) <= 1 THEN 'GECTI'
             WHEN ABS(M15 - Kitap) <= CASE WHEN 0.001 * (CASE WHEN Sayim > ABS(Kitap) THEN Sayim ELSE ABS(Kitap) END) > 1
                                           THEN 0.001 * (CASE WHEN Sayim > ABS(Kitap) THEN Sayim ELSE ABS(Kitap) END) ELSE 1 END THEN 'UYARI'
             WHEN @aktif > 0 THEN 'UYARI'
             ELSE 'KALDI' END;

    SELECT ad AS Segment, CAST(Sayim AS decimal(18,0)) AS Sayim, CAST(Kitap AS decimal(18,0)) AS KitapDS, CAST(M15 AS decimal(18,0)) AS Maliyet15,
           CAST(M15 - Sayim AS decimal(18,0)) AS M15_eksi_Sayim, CAST(M15 - Kitap AS decimal(18,0)) AS M15_eksi_Kitap,
           nKitapta15Yok AS Ekim_KitaptaDS_15Yok, CAST(dsKitapta15Yok AS decimal(18,0)) AS DS_KitaptaDS_15Yok,
           n15KitaptaYok AS Ekim_15Var_KitaptaYok, nFarkli AS Ekim_Farkli, Durum
    FROM #B ORDER BY g, b;

    -- bu ekimlerin maliyette hangi safha/isyerinde miktar hareketi var (TRCODE<500, -1 haric)
    IF OBJECT_ID('tempdb..#MH') IS NOT NULL DROP TABLE #MH;
    CREATE TABLE #MH (EKIMNO int, g int, b int, n int);
    BEGIN TRY
        SET @sql = N'INSERT INTO #MH SELECT M.EKIMNO, CASE WHEN ISNUMERIC(M.SAFHA) = 1 THEN CAST(M.SAFHA AS int) ELSE 0 END, M.BRANCH, COUNT(*) FROM MALIYET.dbo.'
                 + QUOTENAME(@tM) + N' M WHERE M.EKIMNO IN (SELECT TOP 20 EKIMNO FROM #BK ORDER BY ABS(M15 - KITAP) DESC)'
                 + N' AND M.TRCODE BETWEEN 0 AND 499 AND M.TRCODE <> 15 AND ISNULL(M.MIKTAR, 0) <> 0 GROUP BY M.EKIMNO, M.SAFHA, M.BRANCH';
        EXEC sp_executesql @sql;
    END TRY BEGIN CATCH PRINT 'MH okunamadi: ' + LEFT(ERROR_MESSAGE(), 200); END CATCH
    -- ayni ekimin donem sonu TUTAR satiri (TRCODE 515): 15 yokken 515 varsa maliyet MIKTARSIZ devreder
    IF OBJECT_ID('tempdb..#T5') IS NOT NULL DROP TABLE #T5;
    CREATE TABLE #T5 (g int, b int, EKIMNO int, ACTLINE int, T float);
    BEGIN TRY
        SET @sql = N'INSERT INTO #T5 SELECT CAST(M.SAFHA AS int), M.BRANCH, M.EKIMNO, M.ACTLINE, SUM(ISNULL(M.TUTAR, 0)) FROM MALIYET.dbo.'
                 + QUOTENAME(@tM) + N' M WHERE M.EKIMNO IN (SELECT TOP 20 EKIMNO FROM #BK ORDER BY ABS(M15 - KITAP) DESC)'
                 + N' AND M.TRCODE = 515 AND M.SAFHA IN (N''2'', N''4'', N''5'') GROUP BY M.SAFHA, M.BRANCH, M.EKIMNO, M.ACTLINE';
        EXEC sp_executesql @sql;
    END TRY BEGIN CATCH PRINT 'T515 okunamadi: ' + LEFT(ERROR_MESSAGE(), 200); END CATCH

    PRINT '--- K02b: maliyet DS miktari kitaptan farkli en buyuk 20 ekim (Ekim No = urun ref) ---';
    SELECT TOP 20 'S' + CAST(k.g AS varchar(2)) + CASE k.b WHEN 0 THEN '-Merkez' ELSE '-Adana' END AS Segment, k.EKIMNO AS EkimNo, k.ACTLINE,
           I.CODE AS UrunKodu, LEFT(I.NAME, 40) AS Urun, CAST(k.KITAP AS decimal(18,0)) AS KitapDS, CAST(k.M15 AS decimal(18,0)) AS Maliyet15,
           CAST(k.M15 - k.KITAP AS decimal(18,0)) AS Fark, k.Tur,
           CAST((SELECT SUM(t.T) FROM #T5 t WHERE t.g = k.g AND t.b = k.b AND t.EKIMNO = k.EKIMNO AND t.ACTLINE = k.ACTLINE) AS decimal(18,2)) AS Maliyet515Tutar,
           ISNULL(STUFF((SELECT ' S' + CAST(h.g AS varchar(2)) + CASE h.b WHEN 0 THEN 'M' ELSE 'A' END FROM #MH h WHERE h.EKIMNO = k.EKIMNO
                         ORDER BY h.g, h.b FOR XML PATH('')), 1, 1, ''), '-') AS MaliyetteMiktarHareketiOlanYer,
           ISNULL(STUFF((SELECT ' S' + CAST(y.g AS varchar(2)) + CASE y.b WHEN 0 THEN 'M' ELSE 'A' END + '=' + CAST(CAST(SUM(y.DS) AS decimal(18,0)) AS varchar(20))
                         FROM #Y y WHERE y.ITEMREF = k.EKIMNO AND NOT (y.g = k.g AND y.b = k.b) GROUP BY y.g, y.b ORDER BY y.g, y.b FOR XML PATH('')), 1, 1, ''), '-') AS KitaptaBaskaYerdeDS
    FROM #BK k LEFT JOIN GOLDSON.dbo.LG_005_ITEMS I ON I.LOGICALREF = k.EKIMNO
    ORDER BY ABS(k.M15 - k.KITAP) DESC;

    SELECT @durum = CASE MAX(CASE Durum WHEN 'KALDI' THEN 3 WHEN 'UYARI' THEN 2 ELSE 1 END) WHEN 3 THEN 'KALDI' WHEN 2 THEN 'UYARI' ELSE 'GECTI' END FROM #B;
    SET @d = CASE WHEN @durum = 'GECTI' THEN '6/6 segment maliyet DS miktari (TRCODE 15) = sayim' ELSE '' END;
    SELECT @d = @d + ad + ':' + Durum + ' M15-sayim=' + CAST(CAST(M15 - Sayim AS decimal(18,0)) AS varchar(20))
              + ' M15-kitap=' + CAST(CAST(M15 - Kitap AS decimal(18,0)) AS varchar(20))
              + CASE WHEN nKitapta15Yok > 0 THEN ' (' + CAST(nKitapta15Yok AS varchar(10)) + ' ekim kitapta DS var 15 yok: '
                     + CAST(CAST(dsKitapta15Yok AS decimal(18,0)) AS varchar(20)) + ')' ELSE '' END
              + CASE WHEN SayimSatir = 0 THEN ' (sayim yok)' ELSE '' END + ' | '
    FROM #B WHERE Durum <> 'GECTI' ORDER BY g, b;
    IF RIGHT(RTRIM(@d), 1) = '|' SET @d = LEFT(RTRIM(@d), LEN(RTRIM(@d)) - 1);
    IF @aktif > 0 SET @d = @d + ' [maliyet su an calisiyor olabilir: sonuc gecici, bitince tekrar calistir]';
    INSERT INTO #SONUC (kod, durum, aciklama) VALUES ('K02b', @durum, LEFT(@d, 900));
END

/* ---------------------------------------------------------------- K02c */
PRINT '';
PRINT '=== K02c | Urun (Ekim No) bazinda kitap-sayim farki ===';
IF @varY = 0 OR @sayimHata IS NOT NULL OR @yHata IS NOT NULL
BEGIN
    SET @d = CASE WHEN @varY = 0 THEN 'tablo yok: ' + @tYA ELSE 'okuma hatasi: ' + CAST(ISNULL(@sayimHata, @yHata) AS varchar(300)) END;
    INSERT INTO #SONUC (kod, durum, aciklama) VALUES ('K02c', 'ATLA', @d);
    PRINT @d;
END
ELSE
BEGIN
    PRINT '--- K02c-1: ozet (segment x tur x neden); |fark|>0,5 olan urunler ---';
    SELECT 'S' + CAST(g AS varchar(2)) + CASE b WHEN 0 THEN '-Merkez' ELSE '-Adana' END AS Segment, Tur, Neden,
           COUNT(*) AS Urun, CAST(SUM(FARK) AS decimal(18,0)) AS FarkToplam,
           CAST(SUM(KITAP) AS decimal(18,0)) AS Kitap, CAST(SUM(SAYIM) AS decimal(18,0)) AS Sayim
    FROM #C GROUP BY g, b, Tur, Neden ORDER BY g, b, Tur, Neden;

    PRINT '--- K02c-2: SAYIMDA OLUP KITAPTA SATIRI OLMAYAN urunler (en buyuk 50) ---';
    SELECT TOP 50 'S' + CAST(c.g AS varchar(2)) + CASE c.b WHEN 0 THEN '-Merkez' ELSE '-Adana' END AS Segment,
           c.ITEMREF AS EkimNo_Urun, I.CODE AS UrunKodu, LEFT(I.NAME, 40) AS Urun, CAST(c.SAYIM AS decimal(18,0)) AS Sayim,
           LEFT(STUFF((SELECT ',' + CAST(x.EKIMNO AS varchar(12)) FROM #SD x WHERE x.g = c.g AND x.b = c.b AND ISNULL(x.ITEMREF, -1) = ISNULL(c.ITEMREF, -1)
                       GROUP BY x.EKIMNO ORDER BY x.EKIMNO FOR XML PATH('')), 1, 1, ''), 120) AS SayimEkimleri_PlanNo,
           LEFT(STUFF((SELECT N',' + ISNULL(x.ODA, N'') + N'/' + ISNULL(x.YER, N'') FROM #SD x WHERE x.g = c.g AND x.b = c.b AND ISNULL(x.ITEMREF, -1) = ISNULL(c.ITEMREF, -1)
                       GROUP BY x.ODA, x.YER FOR XML PATH('')), 1, 1, N''), 120) AS SayimYeri,
           ISNULL(STUFF((SELECT ' S' + CAST(y.g AS varchar(2)) + CASE y.b WHEN 0 THEN 'M' ELSE 'A' END + '=' + CAST(CAST(SUM(y.DS) AS decimal(18,0)) AS varchar(20))
                         FROM #Y y WHERE y.ITEMREF = c.ITEMREF AND NOT (y.g = c.g AND y.b = c.b) GROUP BY y.g, y.b ORDER BY y.g, y.b FOR XML PATH('')), 1, 1, ''), '-') AS KitaptaBaskaYerdeDS
    FROM #C c LEFT JOIN GOLDSON.dbo.LG_005_ITEMS I ON I.LOGICALREF = c.ITEMREF
    WHERE c.YSatir IS NULL ORDER BY ABS(c.SAYIM) DESC;

    PRINT '--- K02c-3: KITAPTA OLUP SAYIMDA OLMAYAN urunler, DS<>0 (en buyuk 50) ---';
    SELECT TOP 50 'S' + CAST(c.g AS varchar(2)) + CASE c.b WHEN 0 THEN '-Merkez' ELSE '-Adana' END AS Segment,
           c.ITEMREF AS EkimNo_Urun, I.CODE AS UrunKodu, LEFT(I.NAME, 40) AS Urun, CAST(c.KITAP AS decimal(18,0)) AS KitapDS,
           CAST(c.Stok AS decimal(18,0)) AS Stok, CAST(c.Uretim AS decimal(18,0)) AS Uretim, CAST(c.Transfer AS decimal(18,0)) AS Transfer,
           CAST(c.Sarf AS decimal(18,0)) AS Sarf, CAST(c.CC AS decimal(18,0)) AS Duzeltme, CAST(c.SILINEN AS decimal(18,0)) AS SilinenDuzeltme,
           c.Neden,
           ISNULL(STUFF((SELECT ' S' + CAST(y.g AS varchar(2)) + CASE y.b WHEN 0 THEN 'M' ELSE 'A' END + '=' + CAST(CAST(SUM(y.DS) AS decimal(18,0)) AS varchar(20))
                         FROM #Y y WHERE y.ITEMREF = c.ITEMREF AND NOT (y.g = c.g AND y.b = c.b) GROUP BY y.g, y.b ORDER BY y.g, y.b FOR XML PATH('')), 1, 1, ''), '-') AS KitaptaBaskaYerdeDS
    FROM #C c LEFT JOIN GOLDSON.dbo.LG_005_ITEMS I ON I.LOGICALREF = c.ITEMREF
    WHERE c.SSatir IS NULL ORDER BY ABS(c.KITAP) DESC;

    PRINT '--- K02c-4: EN BUYUK 20 FARK (tum turler; Fark = kitap - sayim) ---';
    SELECT TOP 20 'S' + CAST(c.g AS varchar(2)) + CASE c.b WHEN 0 THEN '-Merkez' ELSE '-Adana' END AS Segment,
           c.ITEMREF AS EkimNo_Urun, I.CODE AS UrunKodu, LEFT(I.NAME, 40) AS Urun,
           CAST(c.KITAP AS decimal(18,0)) AS KitapDS, CAST(c.SAYIM AS decimal(18,0)) AS Sayim, CAST(c.FARK AS decimal(18,0)) AS Fark,
           CAST(c.Stok AS decimal(18,0)) AS Stok, CAST(c.Sarf AS decimal(18,0)) AS Sarf, CAST(c.CC AS decimal(18,0)) AS Duzeltme,
           CAST(c.SILINEN AS decimal(18,0)) AS SilinenDuzeltme, CAST(c.KALAN AS decimal(18,0)) AS Aciklanamayan, LEFT(c.Tur, 1) AS Tur, c.Neden
    FROM #C c LEFT JOIN GOLDSON.dbo.LG_005_ITEMS I ON I.LOGICALREF = c.ITEMREF
    ORDER BY ABS(c.FARK) DESC;

    DECLARE @nU int, @fU float, @nA int, @fA float, @nW int, @fW float, @enBuyuk varchar(200);
    SELECT @nU = SUM(CASE WHEN Kapsam = 1 AND Aciklanan = 0 THEN 1 ELSE 0 END), @fU = SUM(CASE WHEN Kapsam = 1 AND Aciklanan = 0 THEN KALAN ELSE 0 END),
           @nA = SUM(CASE WHEN Kapsam = 1 AND YSatir IS NULL THEN 1 ELSE 0 END),   @fA = SUM(CASE WHEN Kapsam = 1 AND YSatir IS NULL THEN FARK ELSE 0 END),
           @nW = SUM(CASE WHEN Kapsam = 1 AND YSatir IS NOT NULL AND SILINEN IS NOT NULL THEN 1 ELSE 0 END),
           @fW = SUM(CASE WHEN Kapsam = 1 AND YSatir IS NOT NULL AND SILINEN IS NOT NULL THEN FARK - KALAN ELSE 0 END)
    FROM #C;
    SELECT TOP 1 @enBuyuk = 'en buyuk: S' + CAST(g AS varchar(2)) + CASE b WHEN 0 THEN 'M' ELSE 'A' END + ' urun ' + ISNULL(CAST(ITEMREF AS varchar(12)), 'NULL')
                 + ' fark=' + CAST(CAST(FARK AS decimal(18,0)) AS varchar(20)) + ' (' + LEFT(Tur, 1) + ')'
    FROM #C WHERE Kapsam = 1 ORDER BY ABS(FARK) DESC;
    SET @durum = CASE WHEN ISNULL(@nU, 0) > 0 THEN 'KALDI' WHEN ISNULL(@nA, 0) + ISNULL(@nW, 0) > 0 THEN 'UYARI' ELSE 'GECTI' END;
    SET @d = CASE WHEN @durum = 'GECTI' THEN 'sayilan segmentlerde urun bazinda fark yok'
                  ELSE 'aciklanamayan ' + CAST(ISNULL(@nU, 0) AS varchar(10)) + ' urun (' + CAST(CAST(ISNULL(@fU, 0) AS decimal(18,0)) AS varchar(20)) + ')'
                     + '; sayimda olup kitapta olmayan ' + CAST(ISNULL(@nA, 0) AS varchar(10)) + ' urun (' + CAST(CAST(ISNULL(@fA, 0) AS decimal(18,0)) AS varchar(20)) + ')'
                     + '; silinen duzeltme ' + CAST(ISNULL(@nW, 0) AS varchar(10)) + ' urun (' + CAST(CAST(ISNULL(@fW, 0) AS decimal(18,0)) AS varchar(20)) + ')'
                     + '; ' + ISNULL(@enBuyuk, '') END;
    IF @procDurum LIKE 'ESKI%' SET @d = @d + ' [SAYIM proc ESKI kod]';
    INSERT INTO #SONUC (kod, durum, aciklama) VALUES ('K02c', @durum, LEFT(@d, 900));
END

/* ---------------------------------------------------------------- K02d */
PRINT '';
PRINT '=== K02d | Yazilan duzeltme ([Cimlenme Cop]) ve duzeltmesi yazilamayan / donuk satirlar ===';
IF @varY = 0 OR @yHata IS NOT NULL
BEGIN
    SET @d = CASE WHEN @varY = 0 THEN 'tablo yok: ' + @tYA ELSE 'okuma hatasi: ' + CAST(@yHata AS varchar(300)) END;
    INSERT INTO #SONUC (kod, durum, aciklama) VALUES ('K02d', 'ATLA', @d);
    PRINT @d;
END
ELSE
BEGIN
    PRINT 'Donuk satir = Stok<>0, Uretim=Transfer=Sarf=Cop=Duzeltme=Satis=0 (stok hic hareketsiz devretmis).';
    PRINT 'SayimlaCelisen = donuk satirin urunu sayilan segmentte kitap<>sayim (duzeltme yazilmasi gerekirdi).';
    PRINT 'Silinen = ERROR tablosundaki (Stok=Uretim=Transfer=0) satirlarda sifirlanan Duzeltme+Cop+Satis.';
    PRINT 'Safha 1 ve 3 sayilmaz (bilgi amacli). Safha 5: Sarf<0 satirlarda duzeltme Sarfa tasinir, Duzeltme toplami eksik gorunur.';
    IF OBJECT_ID('tempdb..#D') IS NOT NULL DROP TABLE #D;
    SELECT y.g, y.b,
           COUNT(*) AS Satir,
           SUM(CASE WHEN y.CC <> 0 THEN 1 ELSE 0 END) AS DuzeltmeSatir,
           SUM(y.CC) AS Duzeltme,
           SUM(CASE WHEN y.CC > 0 THEN y.CC ELSE 0 END) AS DuzeltmeArti,
           SUM(CASE WHEN y.CC < 0 THEN y.CC ELSE 0 END) AS DuzeltmeEksi,
           SUM(CASE WHEN y.Satis = -1 THEN 1 ELSE 0 END) AS SatisEksi1Satir,
           SUM(CASE WHEN y.Stok <> 0 AND y.Uretim = 0 AND y.Transfer = 0 AND y.Sarf = 0 AND y.Cop = 0 AND y.CC = 0 AND y.Satis = 0 THEN 1 ELSE 0 END) AS DonukSatir,
           SUM(CASE WHEN y.Stok <> 0 AND y.Uretim = 0 AND y.Transfer = 0 AND y.Sarf = 0 AND y.Cop = 0 AND y.CC = 0 AND y.Satis = 0 THEN y.Stok ELSE 0 END) AS DonukStok,
           SUM(CASE WHEN y.Stok <> 0 AND y.Uretim = 0 AND y.Transfer = 0 AND y.Sarf = 0 AND y.Cop = 0 AND y.CC = 0 AND y.Satis = 0
                     AND cf.ITEMREF IS NOT NULL THEN 1 ELSE 0 END) AS DonukSayimlaCelisen,
           SUM(CASE WHEN y.DS < 0 THEN 1 ELSE 0 END) AS NegatifDSSatir,
           SUM(CASE WHEN y.DS < 0 THEN y.DS ELSE 0 END) AS NegatifDS
    INTO #D FROM #Y y
    LEFT JOIN (SELECT DISTINCT g, b, ITEMREF FROM #C WHERE Kapsam = 1) cf ON cf.g = y.g AND cf.b = y.b AND cf.ITEMREF = y.ITEMREF
    GROUP BY y.g, y.b;

    IF OBJECT_ID('tempdb..#DK') IS NOT NULL DROP TABLE #DK;
    SELECT g, b, COUNT(*) AS CiftAnahtar INTO #DK FROM (SELECT g, b, ITEMREF FROM #Y GROUP BY g, b, ITEMREF HAVING COUNT(*) > 1) x GROUP BY g, b;
    IF OBJECT_ID('tempdb..#DW') IS NOT NULL DROP TABLE #DW;
    SELECT g, b, SUM(CASE WHEN ABS(CC + Cop + Satis) > 0.5 THEN 1 ELSE 0 END) AS SilinenSatir, SUM(CC + Cop + Satis) AS Silinen
    INTO #DW FROM #YE GROUP BY g, b;

    SELECT 'S' + CAST(d.g AS varchar(2)) + CASE d.b WHEN 0 THEN '-Merkez' WHEN 50 THEN '-Adana' ELSE '-?' END AS Segment,
           CASE WHEN d.g IN (2,4,5) THEN 'evet' ELSE 'hayir' END AS SayimSafhasi,
           d.Satir, d.DuzeltmeSatir, CAST(d.Duzeltme AS decimal(18,0)) AS DuzeltmeToplam,
           CAST(d.DuzeltmeArti AS decimal(18,0)) AS DuzeltmeArti, CAST(d.DuzeltmeEksi AS decimal(18,0)) AS DuzeltmeEksi,
           d.SatisEksi1Satir AS SahteSatisEksi1, ISNULL(w.SilinenSatir, 0) AS SilinenDuzeltmeSatir, CAST(ISNULL(w.Silinen, 0) AS decimal(18,0)) AS SilinenDuzeltme,
           d.DonukSatir, CAST(d.DonukStok AS decimal(18,0)) AS DonukStok, d.DonukSayimlaCelisen,
           ISNULL(k.CiftAnahtar, 0) AS CiftAnahtar, d.NegatifDSSatir, CAST(d.NegatifDS AS decimal(18,0)) AS NegatifDS
    FROM #D d LEFT JOIN #DW w ON w.g = d.g AND w.b = d.b LEFT JOIN #DK k ON k.g = d.g AND k.b = d.b
    ORDER BY d.g, d.b;

    PRINT '--- K02d-2: duzeltmesi SILINEN satirlar (ERROR tablosu; safha 2,4,5) ---';
    SELECT TOP 50 'S' + CAST(e.g AS varchar(2)) + CASE e.b WHEN 0 THEN '-Merkez' ELSE '-Adana' END AS Segment, e.ITEMREF AS EkimNo_Urun,
           I.CODE AS UrunKodu, LEFT(I.NAME, 40) AS Urun, CAST(e.Sarf AS decimal(18,0)) AS Sarf, CAST(e.Bedelsiz AS decimal(18,0)) AS Bedelsiz,
           CAST(e.CC AS decimal(18,0)) AS SilinenDuzeltme, CAST(e.Cop AS decimal(18,0)) AS SilinenCop, CAST(e.Satis AS decimal(18,0)) AS SilinenSatis,
           CAST(e.DS AS decimal(18,0)) AS DS_Silinmeden, CAST(e.DS - e.CC - e.Cop - e.Satis AS decimal(18,0)) AS DS_Sonra,
           CAST(ISNULL((SELECT SUM(s.TOPLAM) FROM #SD s WHERE s.g = e.g AND s.b = e.b AND s.ITEMREF = e.ITEMREF), 0) AS decimal(18,0)) AS Sayim,
           ISNULL(STUFF((SELECT ' S' + CAST(y.g AS varchar(2)) + CASE y.b WHEN 0 THEN 'M' ELSE 'A' END + '=' + CAST(CAST(SUM(y.DS) AS decimal(18,0)) AS varchar(20))
                         FROM #Y y WHERE y.ITEMREF = e.ITEMREF AND NOT (y.g = e.g AND y.b = e.b) GROUP BY y.g, y.b ORDER BY y.g, y.b FOR XML PATH('')), 1, 1, ''), '-') AS KitaptaBaskaYerdeDS
    FROM #YE e LEFT JOIN GOLDSON.dbo.LG_005_ITEMS I ON I.LOGICALREF = e.ITEMREF
    WHERE e.g IN (2,4,5) AND ABS(e.CC + e.Cop + e.Satis) > 0.5
    ORDER BY ABS(e.CC + e.Cop + e.Satis) DESC;

    PRINT '--- K02d-3: sayimla CELISEN donuk satirlar (en buyuk 30) ---';
    SELECT TOP 30 'S' + CAST(y.g AS varchar(2)) + CASE y.b WHEN 0 THEN '-Merkez' ELSE '-Adana' END AS Segment, y.ITEMREF AS EkimNo_Urun,
           I.CODE AS UrunKodu, LEFT(I.NAME, 40) AS Urun, CAST(y.Stok AS decimal(18,0)) AS Stok, CAST(y.DS AS decimal(18,0)) AS KitapDS,
           CAST(c.SAYIM AS decimal(18,0)) AS Sayim, CAST(c.FARK AS decimal(18,0)) AS Fark
    FROM #Y y JOIN #C c ON c.g = y.g AND c.b = y.b AND c.ITEMREF = y.ITEMREF AND c.Kapsam = 1
    LEFT JOIN GOLDSON.dbo.LG_005_ITEMS I ON I.LOGICALREF = y.ITEMREF
    WHERE y.Stok <> 0 AND y.Uretim = 0 AND y.Transfer = 0 AND y.Sarf = 0 AND y.Cop = 0 AND y.CC = 0 AND y.Satis = 0
    ORDER BY ABS(c.FARK) DESC;

    DECLARE @celisen int, @cift int, @silSatir int, @silTop float, @sayimYok int, @ccTop varchar(300) = '';
    SELECT @celisen = ISNULL(SUM(DonukSayimlaCelisen), 0) FROM #D WHERE g IN (2,4,5);
    SELECT @cift = ISNULL(SUM(CiftAnahtar), 0) FROM #DK WHERE g IN (2,4,5);
    SELECT @silSatir = ISNULL(SUM(SilinenSatir), 0), @silTop = ISNULL(SUM(Silinen), 0) FROM #DW WHERE g IN (2,4,5);
    SELECT @sayimYok = COUNT(*) FROM #C WHERE YSatir IS NULL AND Kapsam = 1;
    SELECT @ccTop = @ccTop + 'S' + CAST(g AS varchar(2)) + CASE b WHEN 0 THEN 'M' ELSE 'A' END + '=' + CAST(CAST(Duzeltme AS decimal(18,0)) AS varchar(20)) + ' '
    FROM #D WHERE g IN (2,4,5) ORDER BY g, b;
    SET @durum = CASE WHEN @celisen > 0 OR @cift > 0 THEN 'KALDI' WHEN @silSatir > 0 OR @sayimYok > 0 THEN 'UYARI' ELSE 'GECTI' END;
    SET @d = 'duzeltme ' + RTRIM(@ccTop)
           + '; sayimla celisen donuk ' + CAST(@celisen AS varchar(10))
           + '; silinen duzeltme ' + CAST(@silSatir AS varchar(10)) + ' satir (' + CAST(CAST(@silTop AS decimal(18,0)) AS varchar(20)) + ')'
           + '; kitapta satiri olmayan sayim ' + CAST(@sayimYok AS varchar(10)) + ' urun'
           + '; cift anahtar ' + CAST(@cift AS varchar(10))
           + '; sahte satis(-1) ' + CAST((SELECT ISNULL(SUM(SatisEksi1Satir), 0) FROM #D WHERE g IN (2,4,5)) AS varchar(10)) + ' satir';
    IF @varE = 0 SET @d = @d + ' [ERROR tablosu yok: silinen duzeltme olculemedi]';
    IF @procDurum LIKE 'ESKI%' SET @d = @d + ' [SAYIM proc ESKI kod]';
    INSERT INTO #SONUC (kod, durum, aciklama) VALUES ('K02d', @durum, LEFT(@d, 900));
END

/* ---------------------------------------------------------------- K02e */
PRINT '';
PRINT '=== K02e | Sayim kaynagi butunlugu: FT_005_ENUM ham = sayim fonksiyonu = AYSONU Excel ===';
IF @sayimHata IS NOT NULL
BEGIN
    SET @d = 'sayim fonksiyonu okunamadi: ' + CAST(@sayimHata AS varchar(300));
    INSERT INTO #SONUC (kod, durum, aciklama) VALUES ('K02e', 'ATLA', @d);
    PRINT @d;
END
ELSE
BEGIN
BEGIN TRY
    IF OBJECT_ID('tempdb..#EN') IS NOT NULL DROP TABLE #EN;
    SELECT E.TRCODE, COUNT(*) AS Satir, SUM(ISNULL(E.TOTAL, 0)) AS Toplam,
           SUM(CASE WHEN MB.mb IS NULL THEN 1 ELSE 0 END) AS MasasizSatir,
           SUM(CASE WHEN MB.mb IS NULL THEN ISNULL(E.TOTAL, 0) ELSE 0 END) AS MasasizAdet,
           SUM(CASE WHEN MB.mb IS NOT NULL AND E.BRANCH IS NOT NULL AND E.BRANCH <> MB.mb THEN 1 ELSE 0 END) AS IsyeriUyusmazSatir,
           SUM(CASE WHEN MB.mb IS NOT NULL AND E.BRANCH IS NOT NULL AND E.BRANCH <> MB.mb THEN ISNULL(E.TOTAL, 0) ELSE 0 END) AS IsyeriUyusmazAdet
    INTO #EN
    FROM FITAP_H.dbo.FT_005_ENUM E
    LEFT JOIN FITAP_H.dbo.FT_005_FMASA FM ON FM.LOGICALREF = E.MASAREF AND E.TRCODE IN (2, 12)
    LEFT JOIN FITAP_H.dbo.FT_005_CIMLENMEODA CO ON CO.LOGICALREF = E.MASAREF AND E.TRCODE = 1
    LEFT JOIN FITAP_H.dbo.FT_005_GRAFTTABLE GT ON GT.LOGICALREF = E.MASAREF AND E.TRCODE = 11
    CROSS APPLY (SELECT CASE WHEN E.TRCODE IN (2, 12) THEN FM.BRANCH WHEN E.TRCODE = 1 THEN CO.BRANCH WHEN E.TRCODE = 11 THEN GT.BRANCH END AS mb) MB
    WHERE E.NR = @no AND E.TYPE = 2
    GROUP BY E.TRCODE;

    IF OBJECT_ID('tempdb..#EF') IS NOT NULL DROP TABLE #EF;
    SELECT trc, COUNT(*) AS Satir, SUM(ISNULL(TOPLAM1, 0)) AS Toplam1, SUM(ISNULL(TOPLAM, 0)) AS Toplam,
           SUM(CASE WHEN ISNULL(TOPLAM1, 0) = 0 AND ISNULL(TOPLAM, 0) <> 0 THEN 1 ELSE 0 END) AS TahminiSatir,
           SUM(CASE WHEN ISNULL(TOPLAM1, 0) = 0 THEN ISNULL(TOPLAM, 0) ELSE 0 END) AS TahminiAdet,
           SUM(CASE WHEN ITEMREF IS NULL THEN 1 ELSE 0 END) AS UrunsuzSatir
    INTO #EF FROM #SD GROUP BY trc;

    SELECT ISNULL(n.TRCODE, f.trc) AS TRCODE,
           CASE ISNULL(n.TRCODE, f.trc) WHEN 1 THEN 'S2 Cimlendirme' WHEN 11 THEN 'S4 Asi yatagi' WHEN 2 THEN 'S5 Sera' WHEN 12 THEN 'S5 Sera' ELSE 'OKUNMUYOR' END AS Safha,
           ISNULL(n.Satir, 0) AS EnumSatir, CAST(ISNULL(n.Toplam, 0) AS decimal(18,0)) AS EnumToplam,
           ISNULL(f.Satir, 0) AS FonksiyonSatir, CAST(ISNULL(f.Toplam1, 0) AS decimal(18,0)) AS FonksiyonHam, CAST(ISNULL(f.Toplam, 0) AS decimal(18,0)) AS FonksiyonToplam,
           CAST(ISNULL(n.Toplam, 0) - ISNULL(f.Toplam1, 0) AS decimal(18,0)) AS Kayip_EksiCift,
           ISNULL(n.MasasizSatir, 0) AS MasasizSatir, CAST(ISNULL(n.MasasizAdet, 0) AS decimal(18,0)) AS MasasizAdet,
           ISNULL(n.IsyeriUyusmazSatir, 0) AS IsyeriUyusmazSatir, CAST(ISNULL(n.IsyeriUyusmazAdet, 0) AS decimal(18,0)) AS IsyeriUyusmazAdet,
           ISNULL(f.TahminiSatir, 0) AS TahminiSatir, CAST(ISNULL(f.TahminiAdet, 0) AS decimal(18,0)) AS TahminiAdet, ISNULL(f.UrunsuzSatir, 0) AS UrunsuzSatir
    FROM #EN n FULL JOIN #EF f ON f.trc = n.TRCODE ORDER BY 1;

    DECLARE @enumTop float, @fnHam float, @kayip float, @cift2 float, @uyusmaz float, @tahmini int, @okunmayan float, @urunsuz int,
            @xlTop float = NULL, @xlSatir int = NULL, @enumSatir int;
    SELECT @enumTop = ISNULL(SUM(Toplam), 0), @enumSatir = ISNULL(SUM(Satir), 0), @uyusmaz = ISNULL(SUM(IsyeriUyusmazAdet), 0),
           @okunmayan = ISNULL(SUM(CASE WHEN TRCODE NOT IN (1, 2, 11, 12) THEN Toplam ELSE 0 END), 0) FROM #EN;
    SELECT @fnHam = ISNULL(SUM(Toplam1), 0), @tahmini = ISNULL(SUM(TahminiSatir), 0), @urunsuz = ISNULL(SUM(UrunsuzSatir), 0) FROM #EF;
    SELECT @kayip = ISNULL(SUM(CASE WHEN d > 0 THEN d ELSE 0 END), 0), @cift2 = ISNULL(SUM(CASE WHEN d < 0 THEN -d ELSE 0 END), 0)
    FROM (SELECT ISNULL(n.Toplam, 0) - ISNULL(f.Toplam1, 0) AS d FROM #EN n FULL JOIN #EF f ON f.trc = n.TRCODE WHERE ISNULL(n.TRCODE, f.trc) IN (1, 2, 11, 12)) x;
    IF @varA = 1
    BEGIN
        SET @sql = N'SELECT @s = SUM(ISNULL(' + QUOTENAME(@cSayim) + N', 0)), @n = COUNT(*) FROM MALIYET.dbo.' + QUOTENAME(@tA);
        EXEC sp_executesql @sql, N'@s float OUTPUT, @n int OUTPUT', @s = @xlTop OUTPUT, @n = @xlSatir OUTPUT;
    END
    PRINT '--- K02e-2: yuklenen sayim Exceli (AYSONU_<sayimno>) ---';
    SELECT 'AYSONU_' + CAST(@no AS varchar(10)) AS ExcelTablo, CASE @varA WHEN 1 THEN 'VAR' ELSE 'YOK' END AS Durum,
           @xlSatir AS ExcelSatir, CAST(@xlTop AS decimal(18,0)) AS ExcelSayim, @enumSatir AS EnumSatir, CAST(@enumTop AS decimal(18,0)) AS EnumToplam,
           CAST(ISNULL(@xlTop, 0) - @enumTop AS decimal(18,0)) AS Fark;

    SET @durum = CASE WHEN @enumSatir = 0 THEN 'KALDI'
                      WHEN @uyusmaz > 0 OR @kayip > 0.01 * @enumTop OR @cift2 > 0.001 * @enumTop THEN 'KALDI'
                      WHEN @kayip > 1 OR @cift2 > 1 OR @tahmini > 0 OR @okunmayan > 0 OR @urunsuz > 0 OR @varA = 0 OR ABS(ISNULL(@xlTop, 0) - @enumTop) > 1 THEN 'UYARI'
                      ELSE 'GECTI' END;
    SET @d = CASE WHEN @enumSatir = 0 THEN 'FT_005_ENUM''da sayim no ' + CAST(@no AS varchar(10)) + ' (TYPE=2) icin satir yok'
                  ELSE 'ENUM=' + CAST(CAST(@enumTop AS decimal(18,0)) AS varchar(20)) + ' fonksiyon=' + CAST(CAST(@fnHam AS decimal(18,0)) AS varchar(20))
                     + ' Excel=' + ISNULL(CAST(CAST(@xlTop AS decimal(18,0)) AS varchar(20)), 'YOK')
                     + CASE WHEN @kayip > 1 THEN '; fonksiyon kaybi ' + CAST(CAST(@kayip AS decimal(18,0)) AS varchar(20)) + ' (masasiz/siparissiz satir)' ELSE '' END
                     + CASE WHEN @cift2 > 1 THEN '; fonksiyonda cift sayim ' + CAST(CAST(@cift2 AS decimal(18,0)) AS varchar(20)) ELSE '' END
                     + CASE WHEN @uyusmaz > 0 THEN '; masa isyeri <> sayim isyeri ' + CAST(CAST(@uyusmaz AS decimal(18,0)) AS varchar(20)) + ' adet (yanlis isyerine yaziliyor)' ELSE '' END
                     + CASE WHEN @tahmini > 0 THEN '; TOTAL=0 tahmini satir ' + CAST(@tahmini AS varchar(10)) ELSE '' END
                     + CASE WHEN @okunmayan > 0 THEN '; programin okumadigi TRCODE ' + CAST(CAST(@okunmayan AS decimal(18,0)) AS varchar(20)) + ' adet' ELSE '' END
                     + CASE WHEN @urunsuz > 0 THEN '; urunu bos sayim satiri ' + CAST(@urunsuz AS varchar(10)) ELSE '' END END;
    INSERT INTO #SONUC (kod, durum, aciklama) VALUES ('K02e', @durum, LEFT(@d, 900));
END TRY
BEGIN CATCH
    SET @d = 'okuma hatasi: ' + LEFT(ERROR_MESSAGE(), 300);
    INSERT INTO #SONUC (kod, durum, aciklama) VALUES ('K02e', 'ATLA', @d);
    PRINT @d;
END CATCH
END

/* ---------------------------------------------------------------- SONUC */
SON:
IF @ver <> N'03' AND EXISTS (SELECT 1 FROM #SONUC WHERE kod IN ('K02a','K02b','K02c','K02d') AND durum <> 'ATLA')
    UPDATE #SONUC SET durum = 'ATLA', aciklama = LEFT('VER=' + CAST(@ver AS varchar(10)) + ': sayim esitlemesi yalniz VER=03; bilgi: ' + durum + ' ' + aciklama, 900)
    WHERE kod IN ('K02a','K02b','K02c','K02d');
PRINT '';
PRINT '=== K02 | SONUC ===';
SELECT 'SONUC|' + kod + '|' + durum + '|' + RTRIM(REPLACE(aciklama, '|', '/')) AS SONUC FROM #SONUC ORDER BY sira;
