/* =====================================================================
   05_cift_kayit_etkisi.sql  -  Fitap cift kayit etkisi (SALT-OKUNUR)
   ---------------------------------------------------------------------
   Parametreler (sqlcmd -v):
     AY  = donemin ilk gunu 'YYYY-MM-01'
     VER = maliyet versiyonu '01' / '02' / '03' (asil kullanilan 03)
   Ornek:
     sqlcmd -S <sunucu> -U <kullanici> -P <sifre> -d MALIYET -C -l 30 -W -s "|" -f 65001
            -v AY="2026-09-01" VER="03" -i 05_cift_kayit_etkisi.sql -o cikti.txt
     (Ciktiyi -o ile dosyaya yazin; konsola yazildiginda Turkce harfler bozulur.)

   Ne yapar:
   1) FITAP_H.dbo.FT_005_SEEDACT'ta donem icindeki (ACTDATE donem araliginda)
      asi odasi / asi yatagi / sera gecislerinde (TRCODE 10,11,12) birebir ayni
      girilmis kayitlari bulur: ayni PLANNO, TRCODE, IOCODE, EMCENTERREF, ACTDATE,
      ACTAMOUNT ve iki kaydin INSORTDATE farki 0-60 dk. Kural ve siniflama,
      Fitap-cift-kayit-listesi.xlsx'i ureten sorguyla (izleme\yedek.sql) aynidir:
        Bakiye = ayni PLANNO + EMCENTERREF'in TUM ZAMANLAR hareket toplami
                 (TRCODE<>3; calistirma anindaki veriyle).
        Cikis (IOCODE 3,4): Bakiye<0 ise KESIN, degilse SUPHELI.
        Giris (IOCODE 1,2): ayni plan/tarih/miktarda, 120 sn icinde girilmis
                 cikis tekrarinin turunu alir; yoksa TEK TARAFLI.
        A = KESIN ve tekrar kaydi silinse unite bakiyesi >= 0 (temiz hata)
        B = KESIN cikis, silinse de kaynak eksi kalir (orada baska hata da var)
        C = KESIN giris, silinirse hedef eksiye duser (hayali fide kullanilmis)
        D = SUPHELI: kaynakta yeterli stok var, uretim teyidi gerekir
        E = TEK TARAFLI: sadece giris tekrarlanmis, uretim teyidi gerekir
      Ek bilgi: YerAyni=1 -> MASAREF/SERAREF/SERAODAREF/CIMLENMEODAREF de ayni
      (tam kopya). YerAyni=0 olan ciftler ayni unitede farkli masa/sera
      gecisleridir; gercek ayri parti olma ihtimali daha yuksektir.
      Kayit = tekrar kaydi (3'lu kopyada 2 tekrar kaydi); CiftSatiri = eslesen
      kopya cifti sayisi. Excel listesi tekrar kaydi basina bir satirdir.
      Not: siniflama TUM ZAMANLAR bakiyesine dayandigi icin sonradan girilen
      Fitap hareketleri gecmis donemin A/B/C/D dagilimini degistirebilir.
   2) Etkilenen kayitlari donemin maliyet sonucuyla esler. Maliyette (VER 03)
      EKIMNO = urun (ITEMREF), anahtar = urun + isyeri + safha. Plan -> urun
      FT_005_SEEDPLAN.PLNNO ile, safha unitenin ML_005_UNITEGRUP koduyla,
      isyeri unite kodunun ilk harfiyle (A=0 Merkez, B=50 Adana) bulunur.
      Planda birden fazla urun varsa en kucuk ITEMREF alinir (Not_ kolonunda yazar).
      Her anahtar icin: YARIMAMUL DsStok, Cimlenme Cop (sayim duzeltmesi),
      Satis; MALIYETHESAP TRCODE 15/515 (DS miktar/tutar) ve sahte satis
      (safha 5'te ekim+ACTLINE+isyeri bazinda TRCODE 7 toplami = -1, 507 tutari).
      Yeni kodda (2026-10-08 sonrasi) safha 2/4 sayim esitlemesi cikis tekrarinin
      yarattigi eksi DS'yi +Cimlenme Cop ile kapatir; bu durum Durum kolonunda
      "sayim duzeltmesi ile kapatilmis" olarak gorunur (DS<0 gorunmez).
      NetCift = o anahtara dusen cift kayit miktarlarinin toplami
      (giris +, cikis -). DS'nin cift kayit olmasaydi degeri = DsStok - NetCift.
      K05c metnindeki Cimlenme Cop degerleri ilgili anahtarlarin TOPLAM sayim
      duzeltmesidir (normal fire dahil); cift kayit payi en fazla |NetCift| kadardir.
      Hayali giris DS=0 olan safhada kalmadiysa (sarfla sonraki safhaya/satisa
      gecmisse) "duzeltilmemis" sayilmaz, ayri gosterilir.

   SONUC satirlari ve gecme kurallari:
     K05a  KESIN (A/B/C) cift kayit sayisi.   0 -> GECTI, >0 -> UYARI
     K05b  SUPHELI (D/E) cift kayit sayisi.   0 -> GECTI, >0 -> UYARI
     K05c  Etkilenen anahtarlarda negatif DS (YARIMAMUL DsStok<0).
           0 -> GECTI, >0 -> UYARI; yarimamul tablosu yoksa ATLA.
     K05d  Etkilenen anahtarlarda maliyet: DS tutari, sahte satis, Cimlenme Cop.
           Sahte satis veya negatif DS tutari varsa UYARI, yoksa GECTI;
           MALIYETHESAP yok / TRCODE 15 henuz yoksa ATLA.
   Maliyet programinin bu donem tablolarini kullanan calisan istegi varsa
   DIKKAT satiri basilir ve K05d metnine eklenir (tutarlar eksik olabilir).
   Fitap'ta SILME/DUZELTME YAPILMAZ; bu dosya yalnizca rapor eder.
   Yazma yalnizca #gecici tablolara yapilir.
   ===================================================================== */
SET NOCOUNT ON;
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
SET LOCK_TIMEOUT 5000;

DECLARE @ay date = '$(AY)';
DECLARE @ver nvarchar(2) = N'$(VER)';
DECLARE @bas datetime = CAST(@ay AS datetime);
DECLARE @son datetime = DATEADD(month, 1, CAST(@ay AS datetime));
DECLARE @donem nvarchar(30) = (SELECT TOP 1 KOD FROM MALIYET.dbo.ML_005_PERIOD WHERE TARIH1 = @bas);
DECLARE @donemA nvarchar(30);
DECLARE @yTab sysname, @mTab sysname, @sql nvarchar(max), @hata nvarchar(400);
DECLARE @yVar bit = 0, @mVar bit = 0, @dsVar bit = 0;
DECLARE @n int, @adet bigint, @t1 nvarchar(400);

SET @donemA = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
    ISNULL(@donem, N'?'), NCHAR(252), N'u'), NCHAR(220), N'U'), NCHAR(287), N'g'), NCHAR(286), N'G'),
    NCHAR(305), N'i'), NCHAR(304), N'I'), NCHAR(351), N's'), NCHAR(350), N'S'),
    NCHAR(231), N'c'), NCHAR(199), N'C'), NCHAR(246), N'o'), NCHAR(214), N'O');

PRINT '=== K05 Fitap cift kayit etkisi | AY=' + CONVERT(varchar(10), @ay, 120) + ' VER=' + @ver + ' donem=' + @donemA + ' ===';

IF @donem IS NULL
BEGIN
    PRINT 'Donem ML_005_PERIOD tablosunda bulunamadi.';
    SELECT 'SONUC|K05a|ATLA|donem bulunamadi: AY=' + CONVERT(varchar(10), @ay, 120) AS SONUC
    UNION ALL SELECT 'SONUC|K05b|ATLA|donem bulunamadi'
    UNION ALL SELECT 'SONUC|K05c|ATLA|donem bulunamadi'
    UNION ALL SELECT 'SONUC|K05d|ATLA|donem bulunamadi';
    RETURN;
END

SET @yTab = N'ML_005_' + @ver + N'_YARIMAMUL_MIKTAR_' + @donem;
SET @mTab = N'ML_005_' + @ver + N'_MALIYETHESAP_' + @donem;
IF OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@yTab), N'U') IS NOT NULL SET @yVar = 1;
IF OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@mTab), N'U') IS NOT NULL SET @mVar = 1;

/* Maliyet programinin (SqlClient/EntityFramework baglantisi) bu donem tablolarini kullanan calisan istegi var mi */
DECLARE @calisan int = 0;
BEGIN TRY
    SELECT @calisan = COUNT(*)
    FROM sys.dm_exec_requests r
    JOIN sys.dm_exec_sessions es ON es.session_id = r.session_id
    CROSS APPLY sys.dm_exec_sql_text(r.sql_handle) t
    WHERE r.session_id <> @@SPID AND r.database_id = DB_ID(N'MALIYET')
      AND (es.program_name LIKE N'.Net SqlClient%' OR es.program_name LIKE N'EntityFramework%' OR es.program_name LIKE N'%Maliyet%')
      AND t.text LIKE N'%' + @donem + N'%';
END TRY
BEGIN CATCH
    SET @calisan = 0;
END CATCH
IF @calisan > 0
    PRINT 'DIKKAT: MALIYET veritabaninda bu donem tablolarini kullanan ' + CAST(@calisan AS varchar(10)) + ' calisan istek var; maliyet hesaplaniyor olabilir, tutarlar eksik olabilir.';

/* ---------------- 1) Donem icindeki tekrar ciftleri ---------------- */
IF OBJECT_ID('tempdb..#P') IS NOT NULL DROP TABLE #P;
SELECT A.LOGICALREF, B.LOGICALREF AS ILKREF, A.PLANNO, A.TRCODE, A.IOCODE, A.EMCENTERREF,
       A.ACTDATE, A.ACTAMOUNT, A.INSORTDATE, B.INSORTDATE AS ILKINSORTDATE, A.INSORTUSER,
       CASE WHEN ISNULL(A.MASAREF, -1) = ISNULL(B.MASAREF, -1) AND ISNULL(A.SERAREF, -1) = ISNULL(B.SERAREF, -1)
             AND ISNULL(A.SERAODAREF, -1) = ISNULL(B.SERAODAREF, -1) AND ISNULL(A.CIMLENMEODAREF, -1) = ISNULL(B.CIMLENMEODAREF, -1)
            THEN 1 ELSE 0 END AS YERAYNI
INTO #P
FROM FITAP_H.dbo.FT_005_SEEDACT A
JOIN FITAP_H.dbo.FT_005_SEEDACT B
  ON B.PLANNO = A.PLANNO AND B.TRCODE = A.TRCODE AND B.IOCODE = A.IOCODE AND B.EMCENTERREF = A.EMCENTERREF
 AND B.ACTDATE = A.ACTDATE AND B.ACTAMOUNT = A.ACTAMOUNT AND B.LOGICALREF < A.LOGICALREF
WHERE A.TRCODE IN (10, 11, 12) AND A.ACTDATE >= @bas AND A.ACTDATE < @son AND A.ACTAMOUNT <> 0
  AND DATEDIFF(minute, B.INSORTDATE, A.INSORTDATE) BETWEEN 0 AND 60;

/* tekrar kaydi basina tek satir (3'lu kopyada ilk kayit = en kucuk ref; tam kopya oncelikli) */
IF OBJECT_ID('tempdb..#D') IS NOT NULL DROP TABLE #D;
SELECT X.LOGICALREF, X.ILKREF, X.PLANNO, X.TRCODE, X.IOCODE, X.EMCENTERREF, X.ACTDATE, X.ACTAMOUNT,
       X.INSORTDATE, X.ILKINSORTDATE, X.INSORTUSER, X.YERAYNI, X.CIFTSAYI
INTO #D
FROM (SELECT P.*, ROW_NUMBER() OVER (PARTITION BY P.LOGICALREF ORDER BY P.YERAYNI DESC, P.ILKREF) AS RN,
             COUNT(*) OVER (PARTITION BY P.LOGICALREF) AS CIFTSAYI
      FROM #P P) X
WHERE X.RN = 1;

/* plan + unite tum zamanlar bakiyesi (giris +, cikis -), sadece etkilenen planlar (PLANNO indeksi) */
IF OBJECT_ID('tempdb..#B') IS NOT NULL DROP TABLE #B;
SELECT S.PLANNO, S.EMCENTERREF, SUM(S.ACTAMOUNT) AS BAKIYE
INTO #B
FROM (SELECT DISTINCT PLANNO FROM #D) K
JOIN FITAP_H.dbo.FT_005_SEEDACT S ON S.PLANNO = K.PLANNO
WHERE S.TRCODE <> 3
  AND EXISTS (SELECT 1 FROM #D D WHERE D.PLANNO = S.PLANNO AND D.EMCENTERREF = S.EMCENTERREF)
GROUP BY S.PLANNO, S.EMCENTERREF;

IF OBJECT_ID('tempdb..#K') IS NOT NULL DROP TABLE #K;
SELECT D.*, B.BAKIYE,
       CAST(CASE WHEN D.IOCODE IN (3, 4) THEN CASE WHEN B.BAKIYE < 0 THEN 'KESIN' ELSE 'SUPHELI' END END AS varchar(10)) AS TUR
INTO #K
FROM #D D LEFT JOIN #B B ON B.PLANNO = D.PLANNO AND B.EMCENTERREF = D.EMCENTERREF;

/* giris tarafi: ayni dakikalarda girilmis eslesen cikis tekrarinin turunu alir */
UPDATE G SET TUR = ISNULL((SELECT TOP 1 C.TUR FROM #K C
                           WHERE C.PLANNO = G.PLANNO AND C.ACTDATE = G.ACTDATE AND C.ACTAMOUNT = -G.ACTAMOUNT
                             AND C.IOCODE IN (3, 4) AND ABS(DATEDIFF(second, C.INSORTDATE, G.INSORTDATE)) <= 120
                           ORDER BY ABS(DATEDIFF(second, C.INSORTDATE, G.INSORTDATE)), C.LOGICALREF), 'TEK')
FROM #K G WHERE G.IOCODE IN (1, 2);

IF OBJECT_ID('tempdb..#F') IS NOT NULL DROP TABLE #F;
SELECT K.*,
       CAST(CASE WHEN K.TUR = 'KESIN' AND K.BAKIYE - K.ACTAMOUNT >= 0 THEN 'A'
                 WHEN K.TUR = 'KESIN' AND K.IOCODE IN (3, 4) THEN 'B'
                 WHEN K.TUR = 'KESIN' THEN 'C'
                 WHEN K.TUR = 'SUPHELI' THEN 'D'
                 ELSE 'E' END AS char(1)) AS SINIF,
       EM.CODE AS UNITE, LEFT(EM.CODE, 3) AS UNITE3,
       CASE LEFT(EM.CODE, 1) WHEN 'B' THEN 50 ELSE 0 END AS ISY,
       TRY_CONVERT(int, UG.CODE) AS SAFHA,
       PL.ITEMREF, PL.ITEMSAYI
INTO #F
FROM #K K
LEFT JOIN GOLDSON.dbo.LG_005_EMCENTER EM ON EM.LOGICALREF = K.EMCENTERREF
OUTER APPLY (SELECT TOP 1 G.CODE FROM MALIYET.dbo.ML_005_UNITE U
             JOIN MALIYET.dbo.ML_005_UNITEGRUP G ON G.LOGICALREF = U.GRUPREF
             WHERE U.EMCENTERREF = K.EMCENTERREF) UG
OUTER APPLY (SELECT MIN(SP.ITEMREF) AS ITEMREF, COUNT(DISTINCT SP.ITEMREF) AS ITEMSAYI
             FROM FITAP_H.dbo.FT_005_SEEDPLAN SP WHERE SP.PLNNO = K.PLANNO) PL;

PRINT '';
PRINT '=== 1. Donem ici cift kayit siniflari (Kayit = tekrar kaydi, CiftSatiri = eslesen kopya cifti) ===';
SELECT S.SINIF AS Sinif,
       CASE S.SINIF WHEN 'A' THEN 'KESIN, silinse unite duzelir'
                    WHEN 'B' THEN 'KESIN, silinse de kaynak eksi'
                    WHEN 'C' THEN 'KESIN, silinse hedef eksiye duser'
                    WHEN 'D' THEN 'SUPHELI, kaynakta yeterli stok var'
                    ELSE 'TEK TARAFLI, sadece giris tekrari' END AS Aciklama,
       ISNULL(F.Kayit, 0) AS Kayit, ISNULL(F.CiftSatiri, 0) AS CiftSatiri, ISNULL(F.Adet, 0) AS Adet,
       ISNULL(F.TamKopya, 0) AS TamKopya_YerAyni, ISNULL(F.Merkez, 0) AS Merkez, ISNULL(F.Adana, 0) AS Adana
FROM (VALUES ('A'), ('B'), ('C'), ('D'), ('E')) S(SINIF)
LEFT JOIN (SELECT SINIF, COUNT(*) AS Kayit, SUM(CIFTSAYI) AS CiftSatiri, CAST(SUM(ABS(ACTAMOUNT)) AS bigint) AS Adet,
                  SUM(YERAYNI) AS TamKopya, SUM(CASE WHEN ISY = 0 THEN 1 ELSE 0 END) AS Merkez,
                  SUM(CASE WHEN ISY = 50 THEN 1 ELSE 0 END) AS Adana
           FROM #F GROUP BY SINIF) F ON F.SINIF = S.SINIF
UNION ALL
SELECT 'T', 'TOPLAM', COUNT(*), ISNULL(SUM(CIFTSAYI), 0), ISNULL(CAST(SUM(ABS(ACTAMOUNT)) AS bigint), 0), ISNULL(SUM(YERAYNI), 0),
       ISNULL(SUM(CASE WHEN ISY = 0 THEN 1 ELSE 0 END), 0), ISNULL(SUM(CASE WHEN ISY = 50 THEN 1 ELSE 0 END), 0)
FROM #F
ORDER BY 1;

PRINT '';
PRINT '=== 2. Cift kayit listesi (Bakiye = plan+unite tum zamanlar bakiyesi; Dakika = ilk kayitla giris farki) ===';
SELECT F.SINIF AS Sinif, CASE F.ISY WHEN 50 THEN 'Adana' ELSE 'Merkez' END AS Isyeri, F.PLANNO AS PlanNo,
       ISNULL(IT.CODE, '') AS UrunKodu, F.ITEMREF AS UrunRef, F.SAFHA AS Safha, ISNULL(F.UNITE, '') AS Unite,
       CASE F.TRCODE WHEN 10 THEN 'Asi odasi' WHEN 11 THEN 'Asi yatagi' WHEN 12 THEN 'Sera' END AS Hareket,
       CASE F.IOCODE WHEN 1 THEN 'Giris' WHEN 4 THEN 'Cikis' WHEN 2 THEN 'Transfer giris' WHEN 3 THEN 'Transfer cikis' ELSE CAST(F.IOCODE AS varchar(5)) END AS Yon,
       CONVERT(varchar(10), F.ACTDATE, 120) AS Tarih, CAST(F.ACTAMOUNT AS bigint) AS Miktar,
       F.ILKREF AS IlkKayit, F.LOGICALREF AS TekrarKayit, CONVERT(varchar(16), F.INSORTDATE, 120) AS TekrarGiris,
       DATEDIFF(minute, F.ILKINSORTDATE, F.INSORTDATE) AS Dakika, F.CIFTSAYI AS CiftSayisi, F.YERAYNI AS YerAyni,
       CAST(F.BAKIYE AS bigint) AS Bakiye, ISNULL(F.INSORTUSER, '') AS Kullanici
FROM #F F
LEFT JOIN GOLDSON.dbo.LG_005_ITEMS IT ON IT.LOGICALREF = F.ITEMREF
ORDER BY F.SINIF, F.ACTDATE DESC, F.PLANNO, F.LOGICALREF;

/* ---------------- 2) Maliyet sonucuyla esleme ---------------- */
IF OBJECT_ID('tempdb..#E') IS NOT NULL DROP TABLE #E;
SELECT F.ITEMREF, F.ISY, F.SAFHA, MAX(F.UNITE3) AS UNITE3,
       COUNT(*) AS KAYIT,
       MIN(F.SINIF) AS ENKESIN,
       SUM(CASE WHEN F.SINIF IN ('A', 'B', 'C') THEN 1 ELSE 0 END) AS KESINKAYIT,
       CAST(SUM(F.ACTAMOUNT) AS float) AS NETCIFT,
       CAST(SUM(CASE WHEN F.SINIF IN ('A', 'B', 'C') THEN F.ACTAMOUNT ELSE 0 END) AS float) AS NETKESIN,
       CAST(SUM(CASE WHEN F.IOCODE IN (1, 2) THEN F.ACTAMOUNT ELSE 0 END) AS float) AS GIRISCIFT,
       CAST(SUM(CASE WHEN F.IOCODE IN (3, 4) THEN F.ACTAMOUNT ELSE 0 END) AS float) AS CIKISCIFT,
       MAX(F.ITEMSAYI) AS ITEMSAYI,
       CAST(NULL AS int) AS Y_SATIR, CAST(NULL AS float) AS STOK, CAST(NULL AS float) AS URETIM,
       CAST(NULL AS float) AS SARF, CAST(NULL AS float) AS CIMCOP, CAST(NULL AS float) AS SATIS,
       CAST(NULL AS float) AS DSSTOK,
       CAST(NULL AS decimal(28, 4)) AS M_DSMIKTAR, CAST(NULL AS decimal(28, 4)) AS M_DSTUTAR,
       CAST(NULL AS int) AS SAHTE_SATIR, CAST(NULL AS decimal(28, 4)) AS SAHTE_TUTAR
INTO #E
FROM #F F
WHERE F.ITEMREF IS NOT NULL AND F.SAFHA IS NOT NULL
GROUP BY F.ITEMREF, F.ISY, F.SAFHA;

SET @hata = NULL;
IF @yVar = 1
BEGIN
BEGIN TRY
    SET @sql = N'
    UPDATE E SET Y_SATIR = X.N, STOK = X.STOK, URETIM = X.URETIM, SARF = X.SARF, CIMCOP = X.CIMCOP,
                 SATIS = X.SATIS, DSSTOK = X.DSSTOK
    FROM #E E
    JOIN (SELECT Y.ITEMREF, Y.GRUPKODU, Y.BRANCH, COUNT(*) AS N,
                 SUM(ISNULL(Y.Stok, 0)) AS STOK, SUM(ISNULL(Y.[Üretim], 0)) AS URETIM, SUM(ISNULL(Y.Sarf, 0)) AS SARF,
                 SUM(ISNULL(Y.[Çimlenme Çöp], 0)) AS CIMCOP, SUM(ISNULL(Y.[Satış], 0)) AS SATIS,
                 SUM(ISNULL(Y.DsStok, 0)) AS DSSTOK
          FROM MALIYET.dbo.' + QUOTENAME(@yTab) + N' Y
          WHERE Y.ITEMREF IN (SELECT ITEMREF FROM #E)
          GROUP BY Y.ITEMREF, Y.GRUPKODU, Y.BRANCH) X
      ON X.ITEMREF = E.ITEMREF AND X.GRUPKODU = E.SAFHA AND X.BRANCH = CAST(E.ISY AS varchar(10));';
    EXEC sp_executesql @sql;
END TRY
BEGIN CATCH
    SET @hata = LEFT(ERROR_MESSAGE(), 200); SET @yVar = 0;
    PRINT 'UYARI: yarimamul tablosu okunamadi: ' + @hata;
END CATCH
END

IF @mVar = 1
BEGIN
BEGIN TRY
    SET @sql = N'SELECT @v = CASE WHEN EXISTS (SELECT 1 FROM MALIYET.dbo.' + QUOTENAME(@mTab) + N' WHERE TRCODE = 15) THEN 1 ELSE 0 END;';
    EXEC sp_executesql @sql, N'@v bit OUTPUT', @v = @dsVar OUTPUT;
    IF @dsVar = 1
    BEGIN
        SET @sql = N'
        UPDATE E SET M_DSMIKTAR = ISNULL(X.DSM, 0), M_DSTUTAR = ISNULL(X.DST, 0)
        FROM #E E
        LEFT JOIN (SELECT M.EKIMNO, M.BRANCH, M.SAFHA,
                          SUM(CASE WHEN M.TRCODE = 15 THEN M.MIKTAR ELSE 0 END) AS DSM,
                          SUM(CASE WHEN M.TRCODE = 515 THEN M.TUTAR ELSE 0 END) AS DST
                   FROM MALIYET.dbo.' + QUOTENAME(@mTab) + N' M
                   WHERE M.TRCODE IN (15, 515) AND M.EKIMNO IN (SELECT ITEMREF FROM #E)
                   GROUP BY M.EKIMNO, M.BRANCH, M.SAFHA) X
          ON X.EKIMNO = E.ITEMREF AND X.BRANCH = E.ISY AND X.SAFHA = CAST(E.SAFHA AS nvarchar(10));
        UPDATE E SET SAHTE_SATIR = ISNULL(X.N, 0), SAHTE_TUTAR = ISNULL(X.T, 0)
        FROM #E E
        LEFT JOIN (SELECT V.EKIMNO, V.BRANCH, COUNT(*) AS N, SUM(V.T) AS T
                   FROM (SELECT M.EKIMNO, M.ACTLINE, M.BRANCH,
                                SUM(CASE WHEN M.TRCODE = 7 THEN ISNULL(M.MIKTAR, 0) ELSE 0 END) AS Q,
                                SUM(CASE WHEN M.TRCODE = 507 THEN ISNULL(M.TUTAR, 0) ELSE 0 END) AS T
                         FROM MALIYET.dbo.' + QUOTENAME(@mTab) + N' M
                         WHERE M.TRCODE IN (7, 507) AND M.SAFHA = N''5'' AND M.EKIMNO IN (SELECT ITEMREF FROM #E)
                         GROUP BY M.EKIMNO, M.ACTLINE, M.BRANCH) V
                   WHERE V.Q = -1
                   GROUP BY V.EKIMNO, V.BRANCH) X
          ON X.EKIMNO = E.ITEMREF AND X.BRANCH = E.ISY
        WHERE E.SAFHA = 5;';
        EXEC sp_executesql @sql;
    END
END TRY
BEGIN CATCH
    SET @hata = LEFT(ERROR_MESSAGE(), 200); SET @dsVar = 0;
    PRINT 'UYARI: maliyet tablosu okunamadi: ' + @hata;
END CATCH
END

PRINT '';
PRINT '=== 3. Etkilenen ekimler (urun+isyeri+safha) ve maliyet sonucu ===';
PRINT '    NetCift: giris +, cikis -. DsCiftsiz = DsStok - NetCift (cift kayit olmasaydi DS).';
PRINT '    YaklasikCiftTL = NetCift x (DS tutar / DS miktar); yalnizca DS miktari varsa, kaba tahmin.';
IF @yVar = 0 PRINT '    (yarimamul tablosu yok: DS/Cimlenme Cop kolonlari bos)';
IF @dsVar = 0 PRINT '    (MALIYETHESAP TRCODE 15/515 yok: maliyet tamamlanmamis, tutar kolonlari bos)';
SELECT CASE E.ISY WHEN 50 THEN 'Adana' ELSE 'Merkez' END AS Isyeri, E.SAFHA AS Safha, E.UNITE3 AS Unite,
       E.ITEMREF AS UrunRef, ISNULL(IT.CODE, '') AS UrunKodu, E.ENKESIN AS EnKesinSinif, E.KAYIT AS CiftKayit,
       CAST(E.NETCIFT AS bigint) AS NetCift, CAST(E.NETKESIN AS bigint) AS NetKesin,
       CAST(E.STOK AS bigint) AS Stok, CAST(E.URETIM AS bigint) AS Uretim, CAST(E.SARF AS bigint) AS Sarf,
       CAST(E.CIMCOP AS bigint) AS CimlenmeCop, CAST(E.SATIS AS bigint) AS Satis,
       CAST(E.DSSTOK AS bigint) AS DsStok, CAST(E.DSSTOK - E.NETCIFT AS bigint) AS DsCiftsiz,
       CAST(E.M_DSMIKTAR AS bigint) AS M_DsMiktar, CAST(E.M_DSTUTAR AS decimal(18, 0)) AS M_DsTutarTL,
       CAST(CASE WHEN ABS(E.M_DSMIKTAR) >= 1 THEN E.NETCIFT * (E.M_DSTUTAR / E.M_DSMIKTAR) END AS decimal(18, 0)) AS YaklasikCiftTL,
       E.SAHTE_SATIR AS SahteSatis, CAST(E.SAHTE_TUTAR AS decimal(18, 0)) AS SahteSatisTL,
       CASE WHEN E.Y_SATIR IS NULL THEN 'maliyette satir yok'
            WHEN E.DSSTOK < 0 AND E.DSSTOK - E.NETCIFT >= 0 THEN 'DS NEGATIF, cift kayit olmasa >=0'
            WHEN E.DSSTOK < 0 THEN 'DS NEGATIF, cift kayit tek basina aciklamiyor'
            WHEN E.NETCIFT > 0 AND E.CIMCOP < 0 THEN 'hayali giris, sayim duzeltmesi (-Cimlenme Cop) ile dusulmus'
            WHEN E.NETCIFT > 0 AND ABS(ISNULL(E.DSSTOK, 0)) < 0.5 THEN 'hayali giris, bu safhada DS=0 (sonraki safhaya/satisa gecmis)'
            WHEN E.NETCIFT > 0 THEN 'hayali giris, sayim duzeltmesi yok (DS sisik olabilir)'
            WHEN E.NETCIFT < 0 AND E.CIMCOP > 0 THEN 'cikis tekrari, eksi DS sayim duzeltmesi (+Cimlenme Cop) ile kapatilmis'
            WHEN E.NETCIFT < 0 THEN 'cikis tekrari, DS >= 0'
            ELSE 'net etki yok (ayni safha ici)' END AS Durum,
       CASE WHEN E.ITEMSAYI > 1 THEN 'planda birden fazla urun; ' ELSE '' END
     + CASE WHEN E.SATIS = -1 AND E.DSSTOK = 0 THEN 'yarimamul Satis=-1 (DS=0 yamasi)' ELSE '' END AS Not_
FROM #E E
LEFT JOIN GOLDSON.dbo.LG_005_ITEMS IT ON IT.LOGICALREF = E.ITEMREF
ORDER BY E.ENKESIN, E.ISY, E.SAFHA, E.ITEMREF;

PRINT '';
PRINT '=== 4. Etki ozeti (Grup: KESIN = en az bir A/B/C kaydi olan anahtar) ===';
SELECT CASE WHEN E.KESINKAYIT > 0 THEN 'KESIN(A-C)' ELSE 'SUPHELI(D-E)' END AS Grup,
       E.SAFHA AS Safha,
       COUNT(*) AS Anahtar,
       CAST(SUM(E.NETCIFT) AS bigint) AS NetCift,
       SUM(CASE WHEN E.DSSTOK < 0 THEN 1 ELSE 0 END) AS DsNegatif,
       SUM(CASE WHEN E.DSSTOK < 0 AND E.DSSTOK - E.NETCIFT >= 0 THEN 1 ELSE 0 END) AS DsNegatif_CiftAcikliyor,
       CAST(SUM(CASE WHEN E.DSSTOK < 0 THEN E.DSSTOK ELSE 0 END) AS bigint) AS DsNegatifAdet,
       CAST(SUM(ISNULL(E.CIMCOP, 0)) AS bigint) AS CimlenmeCop,
       CAST(SUM(ISNULL(E.M_DSTUTAR, 0)) AS decimal(18, 0)) AS DsTutarTL,
       CAST(SUM(CASE WHEN E.M_DSTUTAR < 0 THEN E.M_DSTUTAR ELSE 0 END) AS decimal(18, 0)) AS NegatifDsTutarTL,
       SUM(ISNULL(E.SAHTE_SATIR, 0)) AS SahteSatis,
       CAST(SUM(ISNULL(E.SAHTE_TUTAR, 0)) AS decimal(18, 0)) AS SahteSatisTL
FROM #E E
GROUP BY CASE WHEN E.KESINKAYIT > 0 THEN 'KESIN(A-C)' ELSE 'SUPHELI(D-E)' END, E.SAFHA
ORDER BY 1, 2;

/* ---------------- SONUC ---------------- */
PRINT '';
PRINT '=== SONUC ===';
DECLARE @sonuc TABLE (SIRA int IDENTITY(1, 1), SATIR nvarchar(1000));
DECLARE @nA int, @nB int, @nC int, @nD int, @nE int, @adKesin bigint, @adSup bigint, @eKesin int, @eSup int;
SELECT @nA = SUM(CASE WHEN SINIF = 'A' THEN 1 ELSE 0 END), @nB = SUM(CASE WHEN SINIF = 'B' THEN 1 ELSE 0 END),
       @nC = SUM(CASE WHEN SINIF = 'C' THEN 1 ELSE 0 END), @nD = SUM(CASE WHEN SINIF = 'D' THEN 1 ELSE 0 END),
       @nE = SUM(CASE WHEN SINIF = 'E' THEN 1 ELSE 0 END),
       @adKesin = CAST(SUM(CASE WHEN SINIF IN ('A', 'B', 'C') THEN ABS(ACTAMOUNT) ELSE 0 END) AS bigint),
       @adSup = CAST(SUM(CASE WHEN SINIF IN ('D', 'E') THEN ABS(ACTAMOUNT) ELSE 0 END) AS bigint)
FROM #F;
SELECT @eKesin = SUM(CASE WHEN KESINKAYIT > 0 THEN 1 ELSE 0 END), @eSup = SUM(CASE WHEN KESINKAYIT = 0 THEN 1 ELSE 0 END) FROM #E;
SELECT @nA = ISNULL(@nA, 0), @nB = ISNULL(@nB, 0), @nC = ISNULL(@nC, 0), @nD = ISNULL(@nD, 0), @nE = ISNULL(@nE, 0),
       @adKesin = ISNULL(@adKesin, 0), @adSup = ISNULL(@adSup, 0), @eKesin = ISNULL(@eKesin, 0), @eSup = ISNULL(@eSup, 0);

INSERT @sonuc (SATIR)
SELECT 'SONUC|K05a|' + CASE WHEN @nA + @nB + @nC = 0 THEN 'GECTI' ELSE 'UYARI' END
     + '|KESIN cift kayit ' + CAST(@nA + @nB + @nC AS varchar(10)) + ' (A=' + CAST(@nA AS varchar(10)) + ' B=' + CAST(@nB AS varchar(10))
     + ' C=' + CAST(@nC AS varchar(10)) + '), adet=' + CAST(@adKesin AS varchar(20)) + ', etkilenen urun-safha=' + CAST(@eKesin AS varchar(10))
     + CASE WHEN @nA + @nB + @nC > 0 THEN '; Fitap''ta duzeltilmeli (silme bu kontrolle yapilmaz)' ELSE '' END;

INSERT @sonuc (SATIR)
SELECT 'SONUC|K05b|' + CASE WHEN @nD + @nE = 0 THEN 'GECTI' ELSE 'UYARI' END
     + '|SUPHELI cift kayit ' + CAST(@nD + @nE AS varchar(10)) + ' (D=' + CAST(@nD AS varchar(10)) + ' E=' + CAST(@nE AS varchar(10))
     + '), adet=' + CAST(@adSup AS varchar(20)) + ', tam kopya(yer ayni)=' + CAST((SELECT ISNULL(SUM(YERAYNI), 0) FROM #F WHERE SINIF IN ('D', 'E')) AS varchar(10))
     + ', etkilenen urun-safha=' + CAST(@eSup AS varchar(10)) + CASE WHEN @nD + @nE > 0 THEN '; uretim teyidi gerekir' ELSE '' END;

IF @yVar = 0
    INSERT @sonuc (SATIR) SELECT 'SONUC|K05c|ATLA|yarimamul tablosu yok: ' + REPLACE(@yTab, @donem, @donemA) + ISNULL(' (' + @hata + ')', '');
ELSE
    INSERT @sonuc (SATIR)
    SELECT 'SONUC|K05c|' + CASE WHEN SUM(CASE WHEN E.DSSTOK < 0 THEN 1 ELSE 0 END) > 0 THEN 'UYARI' ELSE 'GECTI' END
         + '|etkilenen ' + CAST(COUNT(*) AS varchar(10)) + ' urun-safhanin ' + CAST(SUM(CASE WHEN E.DSSTOK < 0 THEN 1 ELSE 0 END) AS varchar(10))
         + ' tanesinde DS<0 (toplam ' + CAST(CAST(SUM(CASE WHEN E.DSSTOK < 0 THEN E.DSSTOK ELSE 0 END) AS bigint) AS varchar(20)) + ' adet), '
         + CAST(SUM(CASE WHEN E.DSSTOK < 0 AND E.DSSTOK - E.NETCIFT >= 0 THEN 1 ELSE 0 END) AS varchar(10))
         + ' tanesi cift kayit olmasa >=0 olurdu, KESIN grupta DS<0=' + CAST(SUM(CASE WHEN E.DSSTOK < 0 AND E.KESINKAYIT > 0 THEN 1 ELSE 0 END) AS varchar(10))
         + '; sayimla kapatilan cikis tekrari=' + CAST(SUM(CASE WHEN E.NETCIFT < 0 AND E.CIMCOP > 0 THEN 1 ELSE 0 END) AS varchar(10))
         + ' anahtar (NetCift ' + CAST(CAST(SUM(CASE WHEN E.NETCIFT < 0 AND E.CIMCOP > 0 THEN E.NETCIFT ELSE 0 END) AS bigint) AS varchar(20))
         + ', toplam Cimlenme Cop +' + CAST(CAST(SUM(CASE WHEN E.NETCIFT < 0 AND E.CIMCOP > 0 THEN E.CIMCOP ELSE 0 END) AS bigint) AS varchar(20)) + ')'
         + ', sayimla dusulen hayali giris=' + CAST(SUM(CASE WHEN E.NETCIFT > 0 AND E.CIMCOP < 0 THEN 1 ELSE 0 END) AS varchar(10))
         + ' anahtar (NetCift +' + CAST(CAST(SUM(CASE WHEN E.NETCIFT > 0 AND E.CIMCOP < 0 THEN E.NETCIFT ELSE 0 END) AS bigint) AS varchar(20))
         + ', toplam Cimlenme Cop ' + CAST(CAST(SUM(CASE WHEN E.NETCIFT > 0 AND E.CIMCOP < 0 THEN E.CIMCOP ELSE 0 END) AS bigint) AS varchar(20)) + ')'
         + ', duzeltilmemis hayali giris (DS>0)=' + CAST(SUM(CASE WHEN E.NETCIFT > 0 AND ISNULL(E.CIMCOP, 0) = 0 AND E.Y_SATIR IS NOT NULL AND E.DSSTOK >= 0.5 THEN 1 ELSE 0 END) AS varchar(10))
         + ' anahtar (' + CAST(CAST(SUM(CASE WHEN E.NETCIFT > 0 AND ISNULL(E.CIMCOP, 0) = 0 AND E.Y_SATIR IS NOT NULL AND E.DSSTOK >= 0.5 THEN E.NETCIFT ELSE 0 END) AS bigint) AS varchar(20)) + ' adet)'
         + ', DS=0 olup sonraki safhaya gecen hayali giris=' + CAST(SUM(CASE WHEN E.NETCIFT > 0 AND ISNULL(E.CIMCOP, 0) = 0 AND E.Y_SATIR IS NOT NULL AND ABS(ISNULL(E.DSSTOK, 0)) < 0.5 THEN 1 ELSE 0 END) AS varchar(10))
         + ' anahtar (' + CAST(CAST(SUM(CASE WHEN E.NETCIFT > 0 AND ISNULL(E.CIMCOP, 0) = 0 AND E.Y_SATIR IS NOT NULL AND ABS(ISNULL(E.DSSTOK, 0)) < 0.5 THEN E.NETCIFT ELSE 0 END) AS bigint) AS varchar(20)) + ' adet)'
    FROM #E E;

IF @mVar = 0
    INSERT @sonuc (SATIR) SELECT 'SONUC|K05d|ATLA|maliyet tablosu yok: ' + REPLACE(@mTab, @donem, @donemA) + ISNULL(' (' + @hata + ')', '');
ELSE IF @dsVar = 0
    INSERT @sonuc (SATIR) SELECT 'SONUC|K05d|ATLA|maliyet DS satirlari (TRCODE 15) henuz yok; maliyet tamamlaninca tekrar calistirin' + ISNULL(' (' + @hata + ')', '');
ELSE
    INSERT @sonuc (SATIR)
    SELECT 'SONUC|K05d|' + CASE WHEN SUM(ISNULL(E.SAHTE_SATIR, 0)) > 0 OR SUM(CASE WHEN E.M_DSTUTAR < 0 THEN 1 ELSE 0 END) > 0 THEN 'UYARI' ELSE 'GECTI' END
         + '|etkilenen urun-safha DS tutari=' + CAST(CAST(SUM(ISNULL(E.M_DSTUTAR, 0)) AS decimal(18, 0)) AS varchar(30))
         + ' TL, negatif DS tutari=' + CAST(CAST(SUM(CASE WHEN E.M_DSTUTAR < 0 THEN E.M_DSTUTAR ELSE 0 END) AS decimal(18, 0)) AS varchar(30))
         + ' TL (' + CAST(SUM(CASE WHEN E.M_DSTUTAR < 0 THEN 1 ELSE 0 END) AS varchar(10)) + ' anahtar), sahte satis (TRCODE 7=-1)='
         + CAST(SUM(ISNULL(E.SAHTE_SATIR, 0)) AS varchar(10)) + ' (' + CAST(CAST(SUM(ISNULL(E.SAHTE_TUTAR, 0)) AS decimal(18, 0)) AS varchar(30)) + ' TL)'
         + ', yarimamul Satis=-1 ve DS=0=' + CAST(SUM(CASE WHEN E.SATIS = -1 AND E.DSSTOK = 0 THEN 1 ELSE 0 END) AS varchar(10))
         + ', yaklasik cift TL=' + CAST(CAST(SUM(CASE WHEN ABS(E.M_DSMIKTAR) >= 1 THEN E.NETCIFT * (E.M_DSTUTAR / E.M_DSMIKTAR) ELSE 0 END) AS decimal(18, 0)) AS varchar(30))
         + CASE WHEN @calisan > 0 THEN '; DIKKAT: bu donem icin calisan maliyet istegi var, sonuc eksik olabilir' ELSE '' END
    FROM #E E;

SELECT SATIR AS SONUC FROM @sonuc ORDER BY SIRA;
