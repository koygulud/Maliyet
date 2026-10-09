/* =====================================================================
   06_program_hata_raporu.sql  -  Programin kendi hata raporu (SALT-OKUNUR)
   ---------------------------------------------------------------------
   Parametreler (sqlcmd -v):
     AY  = donemin ilk gunu 'YYYY-MM-01'
     VER = maliyet versiyonu '01' / '02' / '03' (asil kullanilan 03)
   Ornek:
     sqlcmd -S <sunucu> -U <kullanici> -P <sifre> -d MALIYET -C -l 30 -W -s "|" -f 65001
            -v AY="2026-09-01" VER="03" -i 06_program_hata_raporu.sql -o cikti.txt
     (Ciktiyi -o ile dosyaya yazin; konsola yazildiginda Turkce harfler bozulur.)

   Ne yapar:
   Aylik Maliyet Hesaplama ekranindaki uc analiz panelinin sorgularini
   (Maliyet\sqlText.cs: YarimamulHataTespitRaporu, MaliyetSonucHataTespitRaporu,
   DagitimsizUniteHataTespitRaporu) donem/versiyon parametreli olarak calistirir,
   hem secilen donem (CARI) hem bir onceki donem (ONCEKI) icin, ve kategori
   bazinda ozetler. Mantik programla aynidir; yalnizca hiz icin:
     - FITAP_H.dbo.F(kod)='T' yerine esdegeri LEFT(kod,2)='03' kullanilir,
     - satis (7/507) ve kategori ara sonuclari bir kez #gecici tabloya alinir.
   Onem siniflari programdaki gibi (AylikMaliyetHesaplama.xaml.cs):
     Kritik: DS negatif, DS formul farki, asi girisi olmayan, satis birden fazla ekime
     Yuksek: sarf/uretim esit degil;  Uyari: erken safhada DS kalan
     Etki = |DS Stok|, sifirsa |Miktar|.
   Ek: sarf/uretim farkinda, ayni ekimin Merkez ve Adana satirlari toplamda
   sifirlaniyorsa satir "isyeri arasi dengeli" sayilir (ekim bir isyerinden
   digerine gecmis); "dengesiz" = toplamda da tutmayan ekimler.

   SONUC kodlari ve gecme kurallari (yalnizca CARI donem; ONCEKI kiyas icin yazilir):
     K06a  Sarf/uretim farki safha1 sarf - safha2 uretim: dengesiz 0 -> GECTI, >0 -> UYARI
     K06b  Sarf/uretim farki safha2+4 sarf - safha5 uretim: dengesiz 0 -> GECTI, >0 -> UYARI
     K06c  DS formul farki (DsStok <> hareket toplami): 0 -> GECTI, >0 -> KALDI
     K06d  Satis birden fazla ekime yazilmis: 0 -> GECTI, >0 -> UYARI
     K06e  Donem sonu negatif satirlar: 0 -> GECTI, >0 -> UYARI
     K06f  Asi girisi olmayan anac/ust: 0 -> GECTI, >0 -> UYARI
     K06g  Ekimhane/asi odasinda DS kalan: 0 -> GECTI, >0 -> UYARI
     K06h  Kayit-kategori tutar farki: 0 -> GECTI, Kritik>0 -> KALDI, yalniz Uyari -> UYARI
     K06i  SMM/tohum tekrar riski (ayni ekim-safhada >1 adet 507). Yapisal: 507 satirlari kaynak
           kalem bazinda oldugu icin pratikte her ekim isaretlenir. Oran = isaretli grup / tum 507
           gruplari. 0 satir -> GECTI; oran onceki donemden en fazla 5 puan yuksek -> GECTI;
           daha fazla artis veya onceki donem yok -> UYARI
     K06j  Miktarsiz maliyet kaydi (7/507 miktar 0, tutar>0). Yapisal (507'nin miktarsiz kaynak
           satirlari). Oran = satir / tum 7+507 satirlari; kural K06i ile ayni
     K06k  Dagitimsiz unite (yarimamulde olup operasyon tablosunda olmayan): 0 -> GECTI, >0 -> UYARI
     K06l  Sayim duzeltmesi (TRCODE 590, D2 2026-10; programdaki UNION blogu): |TUTAR|>1 satirlar,
           Onem |TUTAR|>100.000 Kritik, Risk = |TUTAR|. 0 -> GECTI, >0 -> UYARI (buyukluk K04c/K04c4'te
           yargilanir; burada programin ekrani/ozet kutulari ile birebir eslesme icin sayilir)
     K06z  Genel: en kotu durum + programin ozet kutulari
   Ilgili tablo yoksa ATLA. Yazma yalnizca #gecici tablolara yapilir.
   ===================================================================== */
SET NOCOUNT ON;
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
SET LOCK_TIMEOUT 5000;

DECLARE @ay date = '$(AY)';
DECLARE @ver nvarchar(2) = N'$(VER)';
DECLARE @bas datetime = CAST(@ay AS datetime);
DECLARE @donem nvarchar(30) = (SELECT TOP 1 KOD FROM MALIYET.dbo.ML_005_PERIOD WHERE TARIH1 = @bas);
DECLARE @onceki nvarchar(30) = (SELECT TOP 1 KOD FROM MALIYET.dbo.ML_005_PERIOD WHERE TARIH1 = DATEADD(month, -1, @bas));
DECLARE @donemA nvarchar(30), @oncekiA nvarchar(30);
DECLARE @sql nvarchar(max), @tY nvarchar(max), @tM nvarchar(max), @tD nvarchar(max);
DECLARE @i int, @tip varchar(6), @p nvarchar(30), @hata nvarchar(400);
DECLARE @yTab sysname, @sTab sysname, @mTab sysname, @kTab sysname, @oTab sysname;
DECLARE @yC bit = 0, @mC bit = 0, @oC bit = 0, @yO bit = 0, @mO bit = 0;
DECLARE @hataY nvarchar(400), @hataM nvarchar(400), @hataD nvarchar(400);

SET @donemA = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
    ISNULL(@donem, N'?'), NCHAR(252), N'u'), NCHAR(220), N'U'), NCHAR(287), N'g'), NCHAR(286), N'G'),
    NCHAR(305), N'i'), NCHAR(304), N'I'), NCHAR(351), N's'), NCHAR(350), N'S'),
    NCHAR(231), N'c'), NCHAR(199), N'C'), NCHAR(246), N'o'), NCHAR(214), N'O');
SET @oncekiA = REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
    ISNULL(@onceki, N'?'), NCHAR(252), N'u'), NCHAR(220), N'U'), NCHAR(287), N'g'), NCHAR(286), N'G'),
    NCHAR(305), N'i'), NCHAR(304), N'I'), NCHAR(351), N's'), NCHAR(350), N'S'),
    NCHAR(231), N'c'), NCHAR(199), N'C'), NCHAR(246), N'o'), NCHAR(214), N'O');

PRINT '=== K06 Program hata raporu | AY=' + CONVERT(varchar(10), @ay, 120) + ' VER=' + @ver + ' donem=' + @donemA + ' onceki=' + @oncekiA + ' ===';

IF @donem IS NULL
BEGIN
    PRINT 'Donem ML_005_PERIOD tablosunda bulunamadi.';
    SELECT 'SONUC|' + K + '|ATLA|donem bulunamadi: AY=' + CONVERT(varchar(10), @ay, 120) AS SONUC
    FROM (VALUES ('K06a'), ('K06b'), ('K06c'), ('K06d'), ('K06e'), ('K06f'), ('K06g'), ('K06h'), ('K06i'), ('K06j'), ('K06k'), ('K06l'), ('K06z')) V(K);
    RETURN;
END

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
    PRINT 'DIKKAT: MALIYET veritabaninda bu donem tablolarini kullanan ' + CAST(@calisan AS varchar(10)) + ' calisan istek var; maliyet hesaplaniyor olabilir, sonuclar eksik olabilir.';

/* ---------------- sonuc tablolari (#gecici) ---------------- */
IF OBJECT_ID('tempdb..#H') IS NOT NULL DROP TABLE #H;
CREATE TABLE #H (TIP varchar(6), KOD varchar(10), DONEM nvarchar(50), DURUM nvarchar(200), ISYERI varchar(10),
    GRUPADI nvarchar(100), EKIMNO int, KALEMADI nvarchar(200), KALEMKODU nvarchar(50), UNITEKODU nvarchar(50),
    UNITEADI nvarchar(200), MIKTAR float, STOK float, URETIM float, TRANSFER float, SARF float, BEDELSIZ float,
    COP float, CIMCOP float, SATIS float, DSSTOK float, NEDEN nvarchar(300));
IF OBJECT_ID('tempdb..#MS') IS NOT NULL DROP TABLE #MS;
CREATE TABLE #MS (TIP varchar(6), KOD varchar(10), ONEM varchar(10), ISYERI int, EKIMNO int, SAFHA nvarchar(20),
    ITEMREF int, KAYIT int, MIKTAR float, MALIYET decimal(28, 2), KATEGORI decimal(28, 2), TOHUM decimal(28, 2),
    RISK decimal(28, 2), REF int, NEDEN varchar(40));
IF OBJECT_ID('tempdb..#DU') IS NOT NULL DROP TABLE #DU;
CREATE TABLE #DU (TIP varchar(6), UNITEKODU nvarchar(50), UNITEADI nvarchar(200));
IF OBJECT_ID('tempdb..#S7') IS NOT NULL DROP TABLE #S7;
CREATE TABLE #S7 (TIP varchar(6), TOPLAM int, T507 int, GRUP507 int, DSVAR int);

/* ---------------- 1) YarimamulHataTespitRaporu sablonu ----------------
   {Y}=yarimamul tablosu, {S}=STCOMPLN tablosu, {P}=donem adi, {T}=CARI/ONCEKI */
SET @tY = N'
INSERT INTO #H (TIP,KOD,DONEM,DURUM,ISYERI,GRUPADI,EKIMNO,KALEMADI,KALEMKODU,UNITEKODU,UNITEADI,MIKTAR,STOK,URETIM,TRANSFER,SARF,BEDELSIZ,COP,CIMCOP,SATIS,DSSTOK,NEDEN)
SELECT ''{T}'',''SU12'',N''{P}'',N''Sarf ve üretim miktarları eşit olmayan satırlar'',BRANCH,'''',[Ekim No],[Kalem Adı]
 ,(SELECT ITEMS.CODE FROM GOLDSON.DBO.LG_005_ITEMS ITEMS WHERE ITEMS.LOGICALREF=v.[Ekim No]),'''','''',SUM(Miktar)
 ,0,0,0,0,0,0,0,0,0,N''Önceki safha sarfı ile sonraki safha üretimi eşleşmiyor''
FROM (SELECT SUM(SARF) AS Miktar,[Ekim No],[Kalem Adı],BRANCH FROM MALIYET.dbo.{Y} WHERE GRUPKODU IN (1) GROUP BY [Ekim No],[Kalem Adı],BRANCH
      UNION ALL
      SELECT SUM([Üretim]) AS Miktar,[Ekim No],[Kalem Adı],BRANCH FROM MALIYET.dbo.{Y} WHERE GRUPKODU IN (2) GROUP BY [Ekim No],[Kalem Adı],BRANCH) v
GROUP BY [Ekim No],BRANCH,[Kalem Adı] HAVING SUM(Miktar)<>0;

INSERT INTO #H (TIP,KOD,DONEM,DURUM,ISYERI,GRUPADI,EKIMNO,KALEMADI,KALEMKODU,UNITEKODU,UNITEADI,MIKTAR,STOK,URETIM,TRANSFER,SARF,BEDELSIZ,COP,CIMCOP,SATIS,DSSTOK,NEDEN)
SELECT ''{T}'',''SU45'',N''{P}'',N''Sarf ve üretim miktarları eşit olmayan satırlar'',BRANCH,'''',[Ekim No],[Kalem Adı]
 ,(SELECT ITEMS.CODE FROM GOLDSON.DBO.LG_005_ITEMS ITEMS WHERE ITEMS.LOGICALREF=v.[Ekim No]),'''','''',SUM(Miktar)
 ,0,0,0,0,0,0,0,0,0,N''Önceki safha sarfı ile sonraki safha üretimi eşleşmiyor''
FROM (SELECT SUM(SARF) AS Miktar,[Ekim No],[Kalem Adı],BRANCH FROM MALIYET.dbo.{Y} WHERE GRUPKODU IN (2,4) GROUP BY [Ekim No],[Kalem Adı],BRANCH
      UNION ALL
      SELECT SUM([Üretim]) AS Miktar,[Ekim No],[Kalem Adı],BRANCH FROM MALIYET.dbo.{Y} WHERE GRUPKODU IN (5) GROUP BY [Ekim No],[Kalem Adı],BRANCH) v
GROUP BY [Ekim No],BRANCH,[Kalem Adı] HAVING SUM(Miktar)<>0;

INSERT INTO #H (TIP,KOD,DONEM,DURUM,ISYERI,GRUPADI,EKIMNO,KALEMADI,KALEMKODU,UNITEKODU,UNITEADI,MIKTAR,STOK,URETIM,TRANSFER,SARF,BEDELSIZ,COP,CIMCOP,SATIS,DSSTOK,NEDEN)
SELECT ''{T}'',''FORMUL'',N''{P}'',N''Dönem sonu formül farkı olan satırlar'',BRANCH,GRUPADI,[Ekim No],[Kalem Adı]
 ,(SELECT ITEMS.CODE FROM GOLDSON.DBO.LG_005_ITEMS ITEMS WHERE ITEMS.LOGICALREF=DIS.ITEMREF),[Ünite Kodu],[Ünite Adı]
 ,SUM(ISNULL(DSSTOK,0))-SUM(ISNULL(Stok,0)+ISNULL([Üretim],0)+ISNULL([Transfer],0)+ISNULL([Sarf],0)+ISNULL([Bedelsiz],0)+ISNULL([Çöp],0)+ISNULL([Çimlenme Çöp],0)+ISNULL([Satış],0))
 ,SUM(ISNULL(Stok,0)),SUM(ISNULL([Üretim],0)),SUM(ISNULL([Transfer],0)),SUM(ISNULL([Sarf],0)),SUM(ISNULL([Bedelsiz],0)),SUM(ISNULL([Çöp],0))
 ,SUM(ISNULL([Çimlenme Çöp],0)),SUM(ISNULL([Satış],0)),SUM(ISNULL(DSSTOK,0))
 ,N''DS stok alanı hareket toplamı ile eşleşmiyor; dönem sonu hesaplama adımı eksik veya eski kalmış olabilir''
FROM MALIYET.dbo.{Y} DIS
GROUP BY BRANCH,GRUPADI,[Ünite Kodu],[Ünite Adı],ACTLINE,[Ekim No],[Kalem Adı],ITEMREF
HAVING ABS(SUM(ISNULL(DSSTOK,0))-SUM(ISNULL(Stok,0)+ISNULL([Üretim],0)+ISNULL([Transfer],0)+ISNULL([Sarf],0)+ISNULL([Bedelsiz],0)+ISNULL([Çöp],0)+ISNULL([Çimlenme Çöp],0)+ISNULL([Satış],0)))>0.001;

INSERT INTO #H (TIP,KOD,DONEM,DURUM,ISYERI,GRUPADI,EKIMNO,KALEMADI,KALEMKODU,UNITEKODU,UNITEADI,MIKTAR,STOK,URETIM,TRANSFER,SARF,BEDELSIZ,COP,CIMCOP,SATIS,DSSTOK,NEDEN)
SELECT ''{T}'',''SATISCOK'',N''{P}'',N''Satış birden fazla ekime yazılmış'',DIS.BRANCH,DIS.GRUPADI,DIS.[Ekim No],DIS.[Kalem Adı]
 ,(SELECT ITEMS.CODE FROM GOLDSON.DBO.LG_005_ITEMS ITEMS WHERE ITEMS.LOGICALREF=DIS.ITEMREF),DIS.[Ünite Kodu],DIS.[Ünite Adı],SUM(ISNULL(DIS.[Satış],0))
 ,SUM(ISNULL(DIS.Stok,0)),SUM(ISNULL(DIS.[Üretim],0)),SUM(ISNULL(DIS.[Transfer],0)),SUM(ISNULL(DIS.[Sarf],0)),SUM(ISNULL(DIS.[Bedelsiz],0)),SUM(ISNULL(DIS.[Çöp],0))
 ,SUM(ISNULL(DIS.[Çimlenme Çöp],0)),SUM(ISNULL(DIS.[Satış],0)),SUM(ISNULL(DIS.DSSTOK,0))
 ,N''Satış aynı ürün ve işyeri altında birden fazla ekim numarasına yazılmış; miktar ve SMM birden fazla kez etkilenebilir''
FROM MALIYET.dbo.{Y} DIS
WHERE DIS.GRUPKODU=5 AND ISNULL(DIS.[Satış],0)<>0
  AND (SELECT COUNT(DISTINCT IC.[Ekim No]) FROM MALIYET.dbo.{Y} IC WHERE IC.GRUPKODU=5 AND IC.BRANCH=DIS.BRANCH AND IC.ITEMREF=DIS.ITEMREF AND ISNULL(IC.[Satış],0)<>0)>1
GROUP BY DIS.BRANCH,DIS.GRUPADI,DIS.[Ünite Kodu],DIS.[Ünite Adı],DIS.ACTLINE,DIS.[Ekim No],DIS.[Kalem Adı],DIS.ITEMREF;

INSERT INTO #H (TIP,KOD,DONEM,DURUM,ISYERI,GRUPADI,EKIMNO,KALEMADI,KALEMKODU,UNITEKODU,UNITEADI,MIKTAR,STOK,URETIM,TRANSFER,SARF,BEDELSIZ,COP,CIMCOP,SATIS,DSSTOK,NEDEN)
SELECT ''{T}'',''DSNEG'',N''{P}'',N''Dönem sonu negatif olan satırlar'',BRANCH,GRUPADI,[Ekim No],[Kalem Adı]
 ,(SELECT ITEMS.CODE FROM GOLDSON.DBO.LG_005_ITEMS ITEMS WHERE ITEMS.LOGICALREF=DIS.ITEMREF),[Ünite Kodu],[Ünite Adı],SUM(DSSTOK)
 ,SUM(ISNULL(Stok,0)),SUM(ISNULL([Üretim],0)),SUM(ISNULL([Transfer],0)),SUM(ISNULL([Sarf],0)),SUM(ISNULL([Bedelsiz],0)),SUM(ISNULL([Çöp],0))
 ,SUM(ISNULL([Çimlenme Çöp],0)),SUM(ISNULL([Satış],0)),SUM(ISNULL(DSSTOK,0))
 ,CASE
  WHEN (SELECT COUNT(DISTINCT IC.[Ekim No]) FROM MALIYET.dbo.{Y} IC WHERE IC.GRUPKODU=5 AND IC.BRANCH=DIS.BRANCH AND IC.ITEMREF=DIS.ITEMREF AND ISNULL(IC.[Satış],0)<>0)>1 THEN N''Satış aynı ürün/işyeri altında birden fazla ekime yazılmış olabilir''
  WHEN ABS(SUM(ISNULL([Satış],0))) > ABS(SUM(ISNULL(Stok,0))+SUM(ISNULL([Üretim],0))+SUM(ISNULL([Transfer],0))+SUM(ISNULL([Bedelsiz],0))) THEN N''Satış miktarı mevcut stok/üretimden yüksek görünüyor''
  WHEN SUM(ISNULL([Çimlenme Çöp],0)) < 0 THEN N''Sayım/çimlenme çöp düzeltmesi DS stokunu negatife çekiyor''
  WHEN SUM(ISNULL([Sarf],0)) < 0 THEN N''Sarf çıkışı DS stokunu negatife çekiyor''
  ELSE N''Stok + üretim + transfer, çıkışları karşılamıyor'' END
FROM MALIYET.dbo.{Y} DIS
GROUP BY GRUPADI,[Ünite Kodu],[Ünite Adı],ACTLINE,[Ekim No],BRANCH,[Kalem Adı],ITEMREF
HAVING SUM(DSSTOK)<0;

INSERT INTO #H (TIP,KOD,DONEM,DURUM,ISYERI,GRUPADI,EKIMNO,KALEMADI,KALEMKODU,UNITEKODU,UNITEADI,MIKTAR,STOK,URETIM,TRANSFER,SARF,BEDELSIZ,COP,CIMCOP,SATIS,DSSTOK,NEDEN)
SELECT ''{T}'',''ASIGIRIS'',N''{P}'',N''Aşı girişi olmayan anaç ve üst satırları'',BRANCH,GRUPADI,[Ekim No],[Kalem Adı]
 ,(SELECT ITEMS.CODE FROM GOLDSON.DBO.LG_005_ITEMS ITEMS WHERE ITEMS.LOGICALREF=DIS.ITEMREF),[Ünite Kodu],[Ünite Adı],SUM(Sarf)
 ,0,0,0,0,0,0,0,0,0,N''Aşılı üründe anaç/üst bağlantısı veya STCOMPLN reçete eşleşmesi eksik''
FROM MALIYET.dbo.{Y} DIS
WHERE GRUPKODU=5
  AND ITEMREF NOT IN (SELECT STCREF FROM MALIYET.dbo.{S} STCOMPLN
                      WHERE MAINCREF IN (SELECT ITEMREF FROM MALIYET.dbo.{Y} IC WHERE GRUPKODU=3 AND DIS.BRANCH=IC.BRANCH AND [Üretim]>0)
                        AND STCOMPLN.LINENO_ IN (1,2))
  AND SARF<0
GROUP BY BRANCH,GRUPADI,[Ünite Adı],[Ünite Kodu],ACTLINE,[Ekim No],[Kalem Adı],ITEMREF;

INSERT INTO #H (TIP,KOD,DONEM,DURUM,ISYERI,GRUPADI,EKIMNO,KALEMADI,KALEMKODU,UNITEKODU,UNITEADI,MIKTAR,STOK,URETIM,TRANSFER,SARF,BEDELSIZ,COP,CIMCOP,SATIS,DSSTOK,NEDEN)
SELECT ''{T}'',''ERKENDS'',N''{P}'',N''Dönem sonu miktarı bulunan ekimhane ve aşı odaları'',BRANCH,GRUPADI,[Ekim No],[Kalem Adı]
 ,(SELECT ITEMS.CODE FROM GOLDSON.DBO.LG_005_ITEMS ITEMS WHERE ITEMS.LOGICALREF=DIS.ITEMREF),[Ünite Kodu],[Ünite Adı],SUM(DSSTOK)
 ,0,0,0,0,0,0,0,0,0,N''Erken safhada dönem sonu stok kalmış; sonraki safhaya üretim/transfer kontrol edilmeli''
FROM MALIYET.dbo.{Y} DIS
WHERE GRUPKODU IN (1,3)
GROUP BY BRANCH,GRUPADI,[Ünite Adı],[Ünite Kodu],ACTLINE,[Ekim No],[Kalem Adı],ITEMREF
HAVING SUM(DSSTOK)>0;';

/* ---------------- 2) MaliyetSonucHataTespitRaporu sablonu ----------------
   {M}=MALIYETHESAP, {K}=MALIYETHESAP_KATEGORI */
SET @tM = N'
IF OBJECT_ID(''tempdb..#SAT'') IS NOT NULL DROP TABLE #SAT;
IF OBJECT_ID(''tempdb..#KAT'') IS NOT NULL DROP TABLE #KAT;
SELECT M.LOGICAREF, M.ITEMREF, M.LOTREF, M.EKIMNO, M.ACTLINE, M.SAFHA, M.BRANCH, M.TRCODE,
       ISNULL(M.MIKTAR,0) AS MIKTAR, ISNULL(M.TUTAR,0) AS TUTAR
INTO #SAT FROM MALIYET.dbo.{M} M WHERE M.TRCODE IN (7,507);
SELECT K.MALIYETHESAPREF, SUM(ISNULL(K.TUTAR,0)) AS KategoriTutari,
       SUM(CASE WHEN K.KATEGORI=''D010'' THEN ISNULL(K.TUTAR,0) ELSE 0 END) AS D010Tutari
INTO #KAT FROM MALIYET.dbo.{K} K INNER JOIN #SAT S ON S.LOGICAREF=K.MALIYETHESAPREF
GROUP BY K.MALIYETHESAPREF;
INSERT INTO #S7 (TIP, TOPLAM, T507, GRUP507, DSVAR)
SELECT ''{T}'', COUNT(*), ISNULL(SUM(CASE WHEN TRCODE=507 THEN 1 ELSE 0 END), 0),
       (SELECT COUNT(*) FROM (SELECT DISTINCT BRANCH,EKIMNO,ACTLINE,SAFHA FROM #SAT WHERE TRCODE=507) G),
       CASE WHEN EXISTS (SELECT 1 FROM MALIYET.dbo.{M} WHERE TRCODE IN (15,515)) THEN 1 ELSE 0 END
FROM #SAT;

INSERT INTO #MS (TIP,KOD,ONEM,ISYERI,EKIMNO,SAFHA,ITEMREF,KAYIT,MIKTAR,MALIYET,KATEGORI,TOHUM,RISK,REF,NEDEN)
SELECT ''{T}'',''KATFARK''
 ,CASE WHEN ABS(ABS(S.TUTAR)-ABS(ISNULL(K.KategoriTutari,0)))>CASE WHEN ABS(S.TUTAR)*0.01>1 THEN ABS(S.TUTAR)*0.01 ELSE 1 END THEN ''Kritik'' ELSE ''Uyari'' END
 ,S.BRANCH,S.EKIMNO,CAST(S.SAFHA AS nvarchar(20)),S.ITEMREF,1,ABS(S.MIKTAR),ABS(S.TUTAR),ABS(ISNULL(K.KategoriTutari,0))
 ,CASE WHEN LEFT(ITEMS.CODE,2)=''03'' THEN ABS(ISNULL(K.D010Tutari,0)) ELSE 0 END
 ,ABS(ABS(S.TUTAR)-ABS(ISNULL(K.KategoriTutari,0))),S.LOGICAREF
 ,CASE WHEN K.MALIYETHESAPREF IS NULL THEN ''kategori dagilimi yok'' ELSE ''toplam-kategori esit degil'' END
FROM #SAT S LEFT JOIN #KAT K ON K.MALIYETHESAPREF=S.LOGICAREF
LEFT JOIN GOLDSON.dbo.LG_005_ITEMS ITEMS ON ITEMS.LOGICALREF=S.ITEMREF
WHERE ABS(ABS(S.TUTAR)-ABS(ISNULL(K.KategoriTutari,0)))>0.01;

INSERT INTO #MS (TIP,KOD,ONEM,ISYERI,EKIMNO,SAFHA,ITEMREF,KAYIT,MIKTAR,MALIYET,KATEGORI,TOHUM,RISK,REF,NEDEN)
SELECT ''{T}'',''SMMTEKRAR'',''Kritik'',SG.BRANCH,SG.EKIMNO,CAST(SG.SAFHA AS nvarchar(20)),SG.ITEMREF,SG.KayitSayisi,SG.Miktar
 ,SG.MaliyetTutari,SG.KategoriTutari,SG.TohumTutari,SG.MaliyetTutari*(SG.KayitSayisi-1),NULL
 ,CASE WHEN SG.UrunSayisi>1 THEN ''birden fazla urun'' ELSE ''tek urun'' END
FROM (SELECT S.BRANCH,S.EKIMNO,S.ACTLINE,S.SAFHA,MIN(S.ITEMREF) AS ITEMREF,COUNT(DISTINCT S.ITEMREF) AS UrunSayisi
             ,COUNT(*) AS KayitSayisi,SUM(ABS(S.MIKTAR)) AS Miktar,SUM(ABS(S.TUTAR)) AS MaliyetTutari
             ,SUM(ABS(ISNULL(K.KategoriTutari,0))) AS KategoriTutari
             ,SUM(CASE WHEN LEFT(SOURCEITEMS.CODE,2)=''03'' THEN ABS(ISNULL(K.D010Tutari,0)) ELSE 0 END) AS TohumTutari
      FROM #SAT S LEFT JOIN #KAT K ON K.MALIYETHESAPREF=S.LOGICAREF
      LEFT JOIN GOLDSON.dbo.LG_005_ITEMS SOURCEITEMS ON SOURCEITEMS.LOGICALREF=S.ITEMREF
      WHERE S.TRCODE=507
      GROUP BY S.BRANCH,S.EKIMNO,S.ACTLINE,S.SAFHA HAVING COUNT(*)>1) SG;

INSERT INTO #MS (TIP,KOD,ONEM,ISYERI,EKIMNO,SAFHA,ITEMREF,KAYIT,MIKTAR,MALIYET,KATEGORI,TOHUM,RISK,REF,NEDEN)
SELECT ''{T}'',''MIKTARSIZ'',''Kritik'',S.BRANCH,S.EKIMNO,CAST(S.SAFHA AS nvarchar(20)),S.ITEMREF,1,ABS(S.MIKTAR),ABS(S.TUTAR)
 ,ABS(ISNULL(K.KategoriTutari,0)),CASE WHEN LEFT(ITEMS.CODE,2)=''03'' THEN ABS(ISNULL(K.D010Tutari,0)) ELSE 0 END
 ,ABS(S.TUTAR),S.LOGICAREF,''TRCODE ''+CAST(S.TRCODE AS varchar(5))
FROM #SAT S LEFT JOIN #KAT K ON K.MALIYETHESAPREF=S.LOGICAREF
LEFT JOIN GOLDSON.dbo.LG_005_ITEMS ITEMS ON ITEMS.LOGICALREF=S.ITEMREF
WHERE ABS(S.MIKTAR)<0.000001 AND ABS(S.TUTAR)>0.01;

INSERT INTO #MS (TIP,KOD,ONEM,ISYERI,EKIMNO,SAFHA,ITEMREF,KAYIT,MIKTAR,MALIYET,KATEGORI,TOHUM,RISK,REF,NEDEN)
SELECT ''{T}'',''SAYIMDUZ'',CASE WHEN ABS(ISNULL(SD.TUTAR,0))>100000 THEN ''Kritik'' ELSE ''Uyari'' END
 ,SD.BRANCH,SD.EKIMNO,CAST(SD.SAFHA AS nvarchar(20)),SD.ITEMREF,1,ABS(ISNULL(SD.MIKTAR,0)),ISNULL(SD.TUTAR,0)
 ,(SELECT SUM(ISNULL(K2.TUTAR,0)) FROM MALIYET.dbo.{K} K2 WHERE K2.MALIYETHESAPREF=SD.LOGICAREF),NULL
 ,ABS(ISNULL(SD.TUTAR,0)),SD.LOGICAREF
 ,CASE WHEN SD.KAYNAKEKIMNO=-4 THEN ''satisli ekim (SMM kalintisi)'' ELSE ''DS stok 0'' END
FROM MALIYET.dbo.{M} SD WHERE SD.TRCODE=590 AND ABS(ISNULL(SD.TUTAR,0))>1;';

/* ---------------- 3) DagitimsizUniteHataTespitRaporu sablonu ---------------- */
SET @tD = N'
INSERT INTO #DU (TIP, UNITEKODU, UNITEADI)
SELECT ''{T}'',[Ünite Kodu],[Ünite Adı] FROM MALIYET.dbo.{Y}
WHERE [Ünite Kodu] NOT IN (SELECT [Ünite Kodu] FROM MALIYET.dbo.{O})
GROUP BY [Ünite Kodu],[Ünite Adı];';

/* ---------------- sablonlari CARI ve ONCEKI donem icin calistir ---------------- */
SET @i = 1;
WHILE @i <= 2
BEGIN
    SET @tip = CASE @i WHEN 1 THEN 'CARI' ELSE 'ONCEKI' END;
    SET @p = CASE @i WHEN 1 THEN @donem ELSE @onceki END;
    IF @p IS NOT NULL
    BEGIN
        SET @yTab = N'ML_005_' + @ver + N'_YARIMAMUL_MIKTAR_' + @p;
        SET @sTab = N'ML_005_' + @ver + N'_STCOMPLN_' + @p;
        SET @mTab = N'ML_005_' + @ver + N'_MALIYETHESAP_' + @p;
        SET @kTab = N'ML_005_' + @ver + N'_MALIYETHESAP_KATEGORI_' + @p;
        SET @oTab = N'ML_005_' + @ver + N'_MALIYETHESAP_OPERASYON_' + @p;

        IF OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@yTab), N'U') IS NOT NULL AND OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@sTab), N'U') IS NOT NULL
        BEGIN
            BEGIN TRY
                SET @sql = REPLACE(REPLACE(REPLACE(REPLACE(@tY, N'{Y}', QUOTENAME(@yTab)), N'{S}', QUOTENAME(@sTab)), N'{P}', REPLACE(@p, N'''', N'''''')), N'{T}', @tip);
                EXEC sp_executesql @sql;
                IF @i = 1 SET @yC = 1 ELSE SET @yO = 1;
            END TRY
            BEGIN CATCH
                SET @hata = LEFT(ERROR_MESSAGE(), 200);
                IF @i = 1 SET @hataY = @hata;
                PRINT 'UYARI: ' + @tip + ' yarimamul hata raporu calismadi: ' + @hata;
                DELETE FROM #H WHERE TIP = @tip;
            END CATCH
        END

        IF OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@mTab), N'U') IS NOT NULL AND OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@kTab), N'U') IS NOT NULL
        BEGIN
            BEGIN TRY
                SET @sql = REPLACE(REPLACE(REPLACE(@tM, N'{M}', QUOTENAME(@mTab)), N'{K}', QUOTENAME(@kTab)), N'{T}', @tip);
                EXEC sp_executesql @sql;
                IF @i = 1 SET @mC = 1 ELSE SET @mO = 1;
            END TRY
            BEGIN CATCH
                SET @hata = LEFT(ERROR_MESSAGE(), 200);
                IF @i = 1 SET @hataM = @hata;
                PRINT 'UYARI: ' + @tip + ' maliyet sonuc raporu calismadi: ' + @hata;
                DELETE FROM #MS WHERE TIP = @tip;
                DELETE FROM #S7 WHERE TIP = @tip;
            END CATCH
        END

        IF @i = 1 AND OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@yTab), N'U') IS NOT NULL AND OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@oTab), N'U') IS NOT NULL
        BEGIN
            BEGIN TRY
                SET @sql = REPLACE(REPLACE(REPLACE(@tD, N'{Y}', QUOTENAME(@yTab)), N'{O}', QUOTENAME(@oTab)), N'{T}', @tip);
                EXEC sp_executesql @sql;
                SET @oC = 1;
            END TRY
            BEGIN CATCH
                SET @hataD = LEFT(ERROR_MESSAGE(), 200);
                PRINT 'UYARI: dagitimsiz unite raporu calismadi: ' + @hataD;
                DELETE FROM #DU WHERE TIP = @tip;
            END CATCH
        END
    END
    SET @i = @i + 1;
END

/* maliyet tamamlanmamissa (DS satiri TRCODE 15/515 yok) maliyet sonuc kontrolleri anlamsiz -> ATLA */
IF @mC = 1 AND NOT EXISTS (SELECT 1 FROM #S7 WHERE TIP = 'CARI' AND DSVAR = 1)
BEGIN
    SET @mC = 0;
    SET @hataM = N'maliyet DS satirlari (TRCODE 15/515) yok, maliyet tamamlanmamis';
END
IF @mO = 1 AND NOT EXISTS (SELECT 1 FROM #S7 WHERE TIP = 'ONCEKI' AND DSVAR = 1) SET @mO = 0;

/* turetilmis alanlar: onem, etki, neden kodu, isyeri arasi denge */
IF OBJECT_ID('tempdb..#H2') IS NOT NULL DROP TABLE #H2;
SELECT H.*,
       CASE WHEN H.KOD IN ('DSNEG', 'FORMUL', 'ASIGIRIS', 'SATISCOK') OR H.NEDEN LIKE N'%birden fazla ekime%' THEN 'Kritik'
            WHEN H.KOD IN ('SU12', 'SU45') THEN 'Yuksek' ELSE 'Uyari' END AS ONEM,
       CASE WHEN ABS(ISNULL(H.DSSTOK, 0)) > 0 THEN ABS(H.DSSTOK) ELSE ABS(ISNULL(H.MIKTAR, 0)) END AS ETKI,
       CASE WHEN H.KOD <> 'DSNEG' THEN ''
            WHEN H.NEDEN LIKE N'%birden fazla ekime%' THEN 'SATIS_COK_EKIM'
            WHEN H.NEDEN LIKE N'%stok/%' THEN 'SATIS_STOKTAN_FAZLA'
            WHEN H.NEDEN LIKE N'Say%' THEN 'CIMCOP_NEGATIFE_CEKIYOR'
            WHEN H.NEDEN LIKE N'Sarf%' THEN 'SARF_NEGATIFE_CEKIYOR'
            ELSE 'GIRIS_CIKISI_KARSILAMIYOR' END AS NEDENKOD,
       CASE WHEN H.KOD IN ('SU12', 'SU45') AND EXISTS (
                SELECT 1 FROM #H X WHERE X.TIP = H.TIP AND X.KOD = H.KOD AND X.EKIMNO = H.EKIMNO
                GROUP BY X.EKIMNO HAVING COUNT(DISTINCT X.ISYERI) > 1 AND ABS(SUM(X.MIKTAR)) < 0.5)
            THEN 1 ELSE 0 END AS DENGELI
INTO #H2 FROM #H H;

/* ---------------- CIKTI ---------------- */
PRINT '';
PRINT '=== 1. Yarimamul kontrolleri: kategori ozeti (Etki = |DS Stok|, sifirsa |Miktar|) ===';
IF @yC = 0 PRINT '    CARI donem yarimamul tablosu yok veya okunamadi: ' + ISNULL(@hataY, 'tablo yok');
SELECT C.KOD AS Kod, C.ONEM AS Onem, C.ACIKLAMA AS Kontrol,
       ISNULL(SUM(CASE WHEN H.TIP = 'CARI' THEN 1 END), 0) AS Cari_Satir,
       ISNULL(SUM(CASE WHEN H.TIP = 'CARI' AND H.ISYERI = '0' THEN 1 END), 0) AS Cari_Merkez,
       ISNULL(SUM(CASE WHEN H.TIP = 'CARI' AND H.ISYERI = '50' THEN 1 END), 0) AS Cari_Adana,
       CAST(ISNULL(SUM(CASE WHEN H.TIP = 'CARI' THEN H.ETKI END), 0) AS bigint) AS Cari_Etki,
       ISNULL(SUM(CASE WHEN H.TIP = 'CARI' AND H.DENGELI = 1 THEN 1 END), 0) AS Cari_IsyeriArasiDengeli,
       ISNULL(SUM(CASE WHEN H.TIP = 'ONCEKI' THEN 1 END), 0) AS Onceki_Satir,
       CAST(ISNULL(SUM(CASE WHEN H.TIP = 'ONCEKI' THEN H.ETKI END), 0) AS bigint) AS Onceki_Etki
FROM (VALUES ('K06a', 'SU12', 'Yuksek', 'Sarf/uretim esit degil: safha1 sarf - safha2 uretim'),
             ('K06b', 'SU45', 'Yuksek', 'Sarf/uretim esit degil: safha2+4 sarf - safha5 uretim'),
             ('K06c', 'FORMUL', 'Kritik', 'DS formul farki (DS <> stok+hareketler)'),
             ('K06d', 'SATISCOK', 'Kritik', 'Satis birden fazla ekime yazilmis'),
             ('K06e', 'DSNEG', 'Kritik', 'Donem sonu negatif satirlar'),
             ('K06f', 'ASIGIRIS', 'Kritik', 'Asi girisi olmayan anac/ust'),
             ('K06g', 'ERKENDS', 'Uyari', 'Ekimhane/asi odasinda DS kalmis')) C(SK, KOD, ONEM, ACIKLAMA)
LEFT JOIN #H2 H ON H.KOD = C.KOD
GROUP BY C.SK, C.KOD, C.ONEM, C.ACIKLAMA
ORDER BY C.SK;

PRINT '';
PRINT '=== 2. Donem sonu negatif satirlar: muhtemel neden dagilimi (CARI) ===';
SELECT H.NEDENKOD AS Neden, LEFT(H.GRUPADI, 1) AS Safha, CASE H.ISYERI WHEN '50' THEN 'Adana' ELSE 'Merkez' END AS Isyeri,
       COUNT(*) AS Satir, CAST(SUM(H.DSSTOK) AS bigint) AS DsStok
FROM #H2 H WHERE H.TIP = 'CARI' AND H.KOD = 'DSNEG'
GROUP BY H.NEDENKOD, LEFT(H.GRUPADI, 1), H.ISYERI
ORDER BY 1, 2, 3;

PRINT '';
PRINT '=== 3. Yarimamul kontrolleri: detay (CARI, her kategoride ilk 30; once isyeri arasi dengesizler, sonra Etki) ===';
SELECT X.KOD AS Kod, X.ONEM AS Onem, CASE X.ISYERI WHEN '50' THEN 'Adana' ELSE 'Merkez' END AS Isyeri,
       LEFT(X.GRUPADI, 1) AS Safha, ISNULL(X.UNITEKODU, '') AS Unite, X.EKIMNO AS EkimNo, ISNULL(X.KALEMKODU, '') AS KalemKodu,
       CAST(X.MIKTAR AS bigint) AS Miktar, CAST(X.STOK AS bigint) AS Stok, CAST(X.URETIM AS bigint) AS Uretim,
       CAST(X.TRANSFER AS bigint) AS Transfer, CAST(X.SARF AS bigint) AS Sarf, CAST(X.COP AS bigint) AS Cop,
       CAST(X.CIMCOP AS bigint) AS CimlenmeCop, CAST(X.SATIS AS bigint) AS Satis, CAST(X.DSSTOK AS bigint) AS DsStok,
       CAST(X.ETKI AS bigint) AS Etki, X.NEDENKOD AS NedenKod, X.DENGELI AS IsyeriArasiDengeli
FROM (SELECT H.*, ROW_NUMBER() OVER (PARTITION BY H.KOD ORDER BY H.DENGELI, H.ETKI DESC, H.EKIMNO) AS RN
      FROM #H2 H WHERE H.TIP = 'CARI') X
WHERE X.RN <= 30
ORDER BY CASE X.ONEM WHEN 'Kritik' THEN 1 WHEN 'Yuksek' THEN 2 ELSE 3 END, X.KOD, X.DENGELI, X.ETKI DESC, X.EKIMNO;

PRINT '';
PRINT '=== 4. Maliyet sonuc kontrolleri: ozet (RiskTL = programin Fark/Risk Tutari toplami) ===';
IF @mC = 0 PRINT '    CARI donem MALIYETHESAP/KATEGORI tablosu yok veya okunamadi: ' + ISNULL(@hataM, 'tablo yok');
SELECT C.KOD AS Kod, C.ACIKLAMA AS Kontrol,
       ISNULL(SUM(CASE WHEN M.TIP = 'CARI' THEN 1 END), 0) AS Cari_Satir,
       ISNULL(SUM(CASE WHEN M.TIP = 'CARI' AND M.ONEM = 'Kritik' THEN 1 END), 0) AS Cari_Kritik,
       CAST(ISNULL(SUM(CASE WHEN M.TIP = 'CARI' THEN M.RISK END), 0) AS decimal(18, 0)) AS Cari_RiskTL,
       ISNULL(SUM(CASE WHEN M.TIP = 'ONCEKI' THEN 1 END), 0) AS Onceki_Satir,
       CAST(ISNULL(SUM(CASE WHEN M.TIP = 'ONCEKI' THEN M.RISK END), 0) AS decimal(18, 0)) AS Onceki_RiskTL
FROM (VALUES ('K06h', 'KATFARK', 'Kayit-kategori tutar farki'),
             ('K06i', 'SMMTEKRAR', 'SMM/tohum raporunda tekrar riski (ekime >1 adet 507)'),
             ('K06j', 'MIKTARSIZ', 'Miktarsiz maliyet kaydi (7/507 miktar 0, tutar>0)'),
             ('K06l', 'SAYIMDUZ', 'Sayim duzeltmesi (TRCODE 590, DS stok 0 anahtar kapanisi)')) C(SK, KOD, ACIKLAMA)
LEFT JOIN #MS M ON M.KOD = C.KOD
GROUP BY C.SK, C.KOD, C.ACIKLAMA
ORDER BY C.SK;
SELECT TIP AS Donem, TOPLAM AS Satis7ve507Satiri, T507 AS Satir507, GRUP507 AS EkimSafhaGrubu507 FROM #S7 ORDER BY TIP;

PRINT '';
PRINT '=== 5. Maliyet sonuc kontrolleri: detay (CARI, her kategoride RiskTL''ye gore ilk 10) ===';
SELECT X.KOD AS Kod, X.ONEM AS Onem, CASE X.ISYERI WHEN 50 THEN 'Adana' ELSE 'Merkez' END AS Isyeri, X.SAFHA AS Safha,
       X.EKIMNO AS EkimNo, ISNULL(IT.CODE, '') AS UrunKodu, X.ITEMREF AS KaynakItemRef, X.KAYIT AS Kayit, CAST(X.MIKTAR AS bigint) AS Miktar,
       CAST(X.MALIYET AS decimal(18, 2)) AS MaliyetTL, CAST(X.KATEGORI AS decimal(18, 2)) AS KategoriTL,
       CAST(X.TOHUM AS decimal(18, 2)) AS TohumTL, CAST(X.RISK AS decimal(18, 2)) AS RiskTL, X.REF AS MaliyetHesapRef, X.NEDEN AS Neden
FROM (SELECT M.*, ROW_NUMBER() OVER (PARTITION BY M.KOD ORDER BY M.RISK DESC, M.EKIMNO) AS RN FROM #MS M WHERE M.TIP = 'CARI') X
LEFT JOIN GOLDSON.dbo.LG_005_ITEMS IT ON IT.LOGICALREF = X.EKIMNO
WHERE X.RN <= 10
ORDER BY X.KOD, X.RISK DESC, X.EKIMNO;

PRINT '';
PRINT '=== 6. Dagitimsiz uniteler (CARI: yarimamulde var, MALIYETHESAP_OPERASYON''da yok) ===';
IF @oC = 0 PRINT '    yarimamul veya operasyon tablosu yok/okunamadi: ' + ISNULL(@hataD, 'tablo yok');
SELECT UNITEKODU AS Unite, UNITEADI AS UniteAdi FROM #DU WHERE TIP = 'CARI' ORDER BY UNITEKODU;

PRINT '';
PRINT '=== 7. Programin ozet kutulari (Aylik Maliyet Hesaplama ekrani) ===';
SELECT T.TIP AS Donem,
       (SELECT COUNT(*) FROM #H2 H WHERE H.TIP = T.TIP) AS Yarimamul_Toplam,
       (SELECT COUNT(*) FROM #H2 H WHERE H.TIP = T.TIP AND H.ONEM = 'Kritik') AS Yarimamul_Kritik,
       (SELECT CAST(ISNULL(SUM(ABS(H.DSSTOK)), 0) AS decimal(18, 2)) FROM #H2 H WHERE H.TIP = T.TIP AND H.KOD = 'DSNEG' AND H.DSSTOK < 0) AS Yarimamul_NegatifDS,
       (SELECT COUNT(*) FROM #H2 H WHERE H.TIP = T.TIP AND (H.KOD = 'SATISCOK' OR H.NEDEN LIKE N'%birden fazla ekime%')) AS Yarimamul_SatisRiski,
       (SELECT COUNT(*) FROM #MS M WHERE M.TIP = T.TIP) AS MaliyetSonuc_Toplam,
       (SELECT COUNT(*) FROM #MS M WHERE M.TIP = T.TIP AND M.ONEM = 'Kritik') AS MaliyetSonuc_Kritik,
       (SELECT CAST(ISNULL(SUM(ABS(M.RISK)), 0) AS decimal(18, 2)) FROM #MS M WHERE M.TIP = T.TIP) AS MaliyetSonuc_RiskTL,
       (SELECT COUNT(*) FROM #MS M WHERE M.TIP = T.TIP AND M.KOD = 'SMMTEKRAR') AS MaliyetSonuc_Tekrar,
       (SELECT COUNT(*) FROM #DU D WHERE D.TIP = T.TIP) AS DagitimsizUnite
FROM (VALUES ('CARI'), ('ONCEKI')) T(TIP);

/* ---------------- SONUC ---------------- */
PRINT '';
PRINT '=== SONUC ===';
DECLARE @R TABLE (SIRA int IDENTITY(1, 1), KOD varchar(6), DURUM varchar(6), METIN nvarchar(400));
DECLARE @c int, @o int, @d int, @e float, @eo float, @e2 float, @eo2 float, @k int, @trend varchar(60), @kod varchar(10), @sk varchar(6);
DECLARE @atlaY nvarchar(200) = N'yarimamul tablosu yok/okunamadi: ' + ISNULL(@hataY, REPLACE(N'ML_005_' + @ver + N'_YARIMAMUL_MIKTAR_' + @donem, @donem, @donemA));
DECLARE @atlaM nvarchar(200) = N'maliyet sonuc tablolari yok/okunamadi: ' + ISNULL(@hataM, REPLACE(N'ML_005_' + @ver + N'_MALIYETHESAP(_KATEGORI)_' + @donem, @donem, @donemA));

DECLARE kc CURSOR LOCAL FAST_FORWARD FOR
    SELECT SK, KOD FROM (VALUES ('K06a', 'SU12'), ('K06b', 'SU45'), ('K06c', 'FORMUL'), ('K06d', 'SATISCOK'),
                                ('K06e', 'DSNEG'), ('K06f', 'ASIGIRIS'), ('K06g', 'ERKENDS')) V(SK, KOD) ORDER BY SK;
OPEN kc;
FETCH NEXT FROM kc INTO @sk, @kod;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF @yC = 0
        INSERT @R (KOD, DURUM, METIN) VALUES (@sk, 'ATLA', @atlaY);
    ELSE
    BEGIN
        SELECT @c = COUNT(*), @d = ISNULL(SUM(CASE WHEN DENGELI = 0 THEN 1 ELSE 0 END), 0), @e = ISNULL(SUM(ETKI), 0)
        FROM #H2 WHERE TIP = 'CARI' AND KOD = @kod;
        SELECT @o = COUNT(*), @eo = ISNULL(SUM(ETKI), 0) FROM #H2 WHERE TIP = 'ONCEKI' AND KOD = @kod;
        SET @trend = CASE WHEN @yO = 0 THEN 'onceki donem yok'
                          ELSE 'onceki ' + CAST(@o AS varchar(10)) + ' satir/' + CAST(CAST(@eo AS bigint) AS varchar(20)) + ' adet' END;
        INSERT @R (KOD, DURUM, METIN)
        SELECT @sk,
               CASE WHEN @kod IN ('SU12', 'SU45') THEN CASE WHEN @d = 0 THEN 'GECTI' ELSE 'UYARI' END
                    WHEN @kod = 'FORMUL' THEN CASE WHEN @c = 0 THEN 'GECTI' ELSE 'KALDI' END
                    ELSE CASE WHEN @c = 0 THEN 'GECTI' ELSE 'UYARI' END END,
               CASE @kod WHEN 'SU12' THEN 'sarf/uretim farki safha1-2'
                         WHEN 'SU45' THEN 'sarf/uretim farki safha2+4-5'
                         WHEN 'FORMUL' THEN 'DS formul farki'
                         WHEN 'SATISCOK' THEN 'satis birden fazla ekime'
                         WHEN 'DSNEG' THEN 'donem sonu negatif'
                         WHEN 'ASIGIRIS' THEN 'asi girisi olmayan anac/ust'
                         ELSE 'ekimhane/asi odasinda DS' END
               + ': ' + CAST(@c AS varchar(10)) + ' satir, etki ' + CAST(CAST(@e AS bigint) AS varchar(20)) + ' adet'
               + CASE WHEN @kod IN ('SU12', 'SU45') THEN ' (isyeri arasi dengeli ' + CAST(@c - @d AS varchar(10)) + ', dengesiz ' + CAST(@d AS varchar(10)) + ')' ELSE '' END
               + CASE WHEN @kod = 'DSNEG' THEN ' (Merkez ' + CAST((SELECT COUNT(*) FROM #H2 WHERE TIP = 'CARI' AND KOD = 'DSNEG' AND ISYERI = '0') AS varchar(10))
                                               + ', Adana ' + CAST((SELECT COUNT(*) FROM #H2 WHERE TIP = 'CARI' AND KOD = 'DSNEG' AND ISYERI = '50') AS varchar(10)) + ')' ELSE '' END
               + CASE WHEN @kod = 'FORMUL' AND @c > 0 THEN '; DS hesaplama adimi eksik/eski olabilir' ELSE '' END
               + '; ' + @trend;
    END
    FETCH NEXT FROM kc INTO @sk, @kod;
END
CLOSE kc; DEALLOCATE kc;

DECLARE kc2 CURSOR LOCAL FAST_FORWARD FOR
    SELECT SK, KOD FROM (VALUES ('K06h', 'KATFARK'), ('K06i', 'SMMTEKRAR'), ('K06j', 'MIKTARSIZ'), ('K06l', 'SAYIMDUZ')) V(SK, KOD) ORDER BY SK;
OPEN kc2;
FETCH NEXT FROM kc2 INTO @sk, @kod;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF @mC = 0
        INSERT @R (KOD, DURUM, METIN) VALUES (@sk, 'ATLA', @atlaM);
    ELSE
    BEGIN
        SELECT @c = COUNT(*), @k = ISNULL(SUM(CASE WHEN ONEM = 'Kritik' THEN 1 ELSE 0 END), 0), @e = ISNULL(SUM(RISK), 0)
        FROM #MS WHERE TIP = 'CARI' AND KOD = @kod;
        SELECT @o = COUNT(*), @eo = ISNULL(SUM(RISK), 0) FROM #MS WHERE TIP = 'ONCEKI' AND KOD = @kod;
        SET @trend = CASE WHEN @mO = 0 THEN 'onceki donem yok'
                          ELSE 'onceki ' + CAST(@o AS varchar(10)) + ' satir/' + CAST(CAST(@eo AS decimal(18, 0)) AS varchar(30)) + ' TL' END;
        /* yapisal kontroller icin oran: cari ve onceki */
        SELECT @e2 = 100.0 * @c / NULLIF((SELECT TOP 1 CASE WHEN @kod = 'SMMTEKRAR' THEN GRUP507 ELSE TOPLAM END FROM #S7 WHERE TIP = 'CARI'), 0),
               @eo2 = 100.0 * @o / NULLIF((SELECT TOP 1 CASE WHEN @kod = 'SMMTEKRAR' THEN GRUP507 ELSE TOPLAM END FROM #S7 WHERE TIP = 'ONCEKI'), 0);
        INSERT @R (KOD, DURUM, METIN)
        SELECT @sk,
               CASE WHEN @c = 0 THEN 'GECTI'
                    WHEN @kod = 'KATFARK' AND @k > 0 THEN 'KALDI'
                    WHEN @kod = 'KATFARK' THEN 'UYARI'
                    WHEN @kod = 'SAYIMDUZ' THEN 'UYARI'
                    WHEN @mO = 1 AND @e2 IS NOT NULL AND @eo2 IS NOT NULL AND @e2 <= @eo2 + 5 THEN 'GECTI'
                    ELSE 'UYARI' END,
               CASE @kod WHEN 'KATFARK' THEN 'kayit-kategori tutar farki'
                         WHEN 'SMMTEKRAR' THEN 'SMM/tohum tekrar riski'
                         WHEN 'SAYIMDUZ' THEN 'sayim duzeltmesi 590'
                         ELSE 'miktarsiz maliyet kaydi' END
               + ': ' + CAST(@c AS varchar(10)) + ' satir (Kritik ' + CAST(@k AS varchar(10)) + '), risk '
               + CAST(CAST(@e AS decimal(18, 0)) AS varchar(30)) + ' TL'
               + CASE WHEN @kod = 'SMMTEKRAR' THEN ' (programin formulu: tutar x (kayit-1), gercek kayip degil); 507 ekim-safha gruplarinin %'
                        + ISNULL(CAST(CAST(@e2 AS decimal(9, 1)) AS varchar(20)), '?') + ', onceki %' + ISNULL(CAST(CAST(@eo2 AS decimal(9, 1)) AS varchar(20)), '?') + ' (yapisal, program Kritik sayar)'
                      WHEN @kod = 'MIKTARSIZ' THEN '; 7/507 satirlarinin %'
                        + ISNULL(CAST(CAST(@e2 AS decimal(9, 1)) AS varchar(20)), '?') + ', onceki %' + ISNULL(CAST(CAST(@eo2 AS decimal(9, 1)) AS varchar(20)), '?') + ' (yapisal, program Kritik sayar)'
                      ELSE '' END
               + '; ' + @trend
               + CASE WHEN @calisan > 0 THEN '; DIKKAT: maliyet calisiyor olabilir' ELSE '' END;
    END
    FETCH NEXT FROM kc2 INTO @sk, @kod;
END
CLOSE kc2; DEALLOCATE kc2;

IF @oC = 0
    INSERT @R (KOD, DURUM, METIN) VALUES ('K06k', 'ATLA', N'yarimamul veya MALIYETHESAP_OPERASYON tablosu yok/okunamadi' + ISNULL(': ' + @hataD, ''));
ELSE
    INSERT @R (KOD, DURUM, METIN)
    SELECT 'K06k', CASE WHEN COUNT(*) = 0 THEN 'GECTI' ELSE 'UYARI' END,
           'dagitimsiz unite: ' + CAST(COUNT(*) AS varchar(10)) + ISNULL(' (' + LEFT((SELECT TOP 10 ',' + CAST(UNITEKODU AS varchar(50)) FROM #DU WHERE TIP = 'CARI' ORDER BY UNITEKODU FOR XML PATH('')), 200) + ')', '')
    FROM #DU WHERE TIP = 'CARI';

INSERT @R (KOD, DURUM, METIN)
SELECT 'K06z',
       CASE WHEN SUM(CASE WHEN DURUM = 'KALDI' THEN 1 ELSE 0 END) > 0 THEN 'KALDI'
            WHEN SUM(CASE WHEN DURUM = 'UYARI' THEN 1 ELSE 0 END) > 0 THEN 'UYARI'
            WHEN SUM(CASE WHEN DURUM = 'GECTI' THEN 1 ELSE 0 END) > 0 THEN 'GECTI' ELSE 'ATLA' END,
       'genel: KALDI ' + CAST(SUM(CASE WHEN DURUM = 'KALDI' THEN 1 ELSE 0 END) AS varchar(5))
       + ', UYARI ' + CAST(SUM(CASE WHEN DURUM = 'UYARI' THEN 1 ELSE 0 END) AS varchar(5))
       + ', GECTI ' + CAST(SUM(CASE WHEN DURUM = 'GECTI' THEN 1 ELSE 0 END) AS varchar(5))
       + ', ATLA ' + CAST(SUM(CASE WHEN DURUM = 'ATLA' THEN 1 ELSE 0 END) AS varchar(5))
       + '; program ozeti: yarimamul ' + CAST((SELECT COUNT(*) FROM #H2 WHERE TIP = 'CARI') AS varchar(10))
       + ' satir (Kritik ' + CAST((SELECT COUNT(*) FROM #H2 WHERE TIP = 'CARI' AND ONEM = 'Kritik') AS varchar(10))
       + ', negatif DS ' + CAST((SELECT CAST(ISNULL(SUM(ABS(DSSTOK)), 0) AS bigint) FROM #H2 WHERE TIP = 'CARI' AND KOD = 'DSNEG' AND DSSTOK < 0) AS varchar(20))
       + '), maliyet sonuc ' + CAST((SELECT COUNT(*) FROM #MS WHERE TIP = 'CARI') AS varchar(10))
       + ' satir, dagitimsiz unite ' + CAST((SELECT COUNT(*) FROM #DU WHERE TIP = 'CARI') AS varchar(10))
FROM @R;

SELECT 'SONUC|' + KOD + '|' + DURUM + '|' + METIN AS SONUC FROM @R ORDER BY SIRA;
