/* =====================================================================================
   03_negatif_donuk.sql
   KONTROL GRUBU 03 - Negatif, donuk ve aykiri birim maliyet
   Fitap.Maliyet (Hishtil fide maliyeti, SQL Server 2012) - aylik maliyet calistiktan sonra.

   SALT-OKUNUR. Yalnizca SELECT; yazma yalnizca #gecici tablolara. Hicbir ML_ / sp_
   prosedurunu calistirmaz (sp_executesql yalniz bu dosyanin kendi SELECT'leri icindir).
   Dosya ASCII'dir; ozel harfli kolon adlari NCHAR() ile kurulur (kodlama sorunu olmasin).

   CALISTIRMA (sifreyi dosyaya yazmayin, calistirici ortam degiskeninden versin):
     sqlcmd -S <sunucu> -U sa -P <sifre> -d MALIYET -C -l 30 -W -s "|" -f 65001
            -v AY="2026-09-01" VER="03" -i 03_negatif_donuk.sql
   PARAMETRELER
     AY  = donemin ilk gunu 'YYYY-MM-01' (donem adi ML_005_PERIOD.KOD'dan bulunur)
     VER = '01' Gerceklesen / '02' Planlanan / '03' Sayim (asil kullanilan 03)

   KAVRAMLAR (kaynak: Maliyet\sqlText.cs DonemsonuProsedurOlustur, CimlenmeDagitimProsedurOlustur)
     TRCODE 15  = donem sonu (DS) miktar satiri.
                  fide    : EKIMNO>0 ve SAFHA 1..5; MIKTAR = YARIMAMUL_MIKTAR.DsStok (unite bazinda), TUTAR=0
                  malzeme : EKIMNO=0 (SAFHA NULL = lotlu imlec, SAFHA 0 = lotsuz imlec); MIKTAR+TUTAR ayni satirda
     TRCODE 515 = fide DS tutar satiri (EKIMNO>0). Ekimdeki her maliyet kalemi (ITEMREF) x unite icin
                  ayri satir. 515.MIKTAR guvenilir DS miktari DEGILDIR (tum hareket miktarlarinin
                  katsayili toplami); bu dosyada DS miktari HER ZAMAN TRCODE 15'ten alinir.
     Fide ekim anahtari = SAFHA + BRANCH + EKIMNO + ACTLINE (uniteler toplanir).
       DS miktari = SUM(15.MIKTAR), DS degeri = SUM(515.TUTAR), birim maliyet BM = deger / miktar.
     SAFHA: 1 Ekimhane, 2 Cimlendirme, 3 Asi odasi, 4 Asi yataklari, 5 Seralar. BRANCH: 0 Merkez, 50 Adana.
     EKIMNO = fide kaleminin LOGICALREF'i (Agustos-2026'da 15 satirlarinin %100'unde ITEMREF=EKIMNO); kalem
     kodu/adi ve urun grubu GOLDSON.dbo.LG_005_ITEMS'ten EKIMNO ile okunur. Urun grubu = STGRPCODE (or. Domates_128).

   KONTROLLER VE GECME KURALLARI (en sonda 'SONUC|kod|durum|aciklama' satirlari)
     K03a1 fide DS negatif MIKTAR (ekim duzeyi, 15).  GECTI: yok. UYARI: negatif toplam <= %0,5 x fide
           DS miktari. KALDI: daha fazla. (Sayim esitlemesi olan safhalarda negatif DS fiziksel olarak olamaz.)
     K03a2 fide DS negatif TUTAR (ekim duzeyi, 515). GECTI: yok. UYARI: |negatif| <= %0,5 x fide DS degeri.
           KALDI: daha fazla.
     K03a3 malzeme/tohum DS negatifi (EKIMNO=0; fide sonucundan AYRI). Olcu: MIKTAR<0 olan 15 satirlarinin
           TUTAR toplami (bilinen ~-73,8 M TL olcusu). GECTI: hic negatif yok. UYARI: var ama onceki aya gore
           %10'dan fazla buyumemis (bilinen eski sorun). KALDI: onceki aya gore %10'dan fazla buyumus.
     K03b1 fide DONUK (safha 2-5): (i) DS miktari 0 iken DS tutari <> 0 (miktarsiz tutar, 515 var 15 yok dahil),
           (ii) DS miktari > 0 iken DS tutari <= 0 (maliyetsiz miktar). Etki TL: (i) |tutar|,
           (ii) miktar x safha/isyeri ortalama BM. GECTI: yok. UYARI: etki <= %0,5 x fide DS degeri. KALDI: fazla.
           Safha 1 (ekimhane) tabloda gosterilir ama kurala girmez: Ocak-Agustos 2026 hic 515 uretilmemis (yapisal).
           Tani: miktarsiz-tutarli ekimde YARIMAMUL DsStok varsa TRCODE 15 uretilmemis demektir (DS miktari
           maliyete gecmemis; aciklamada ve listede YARIMAMUL_DSSTOK kolonunda gorunur).
     K03b2 malzeme DONUK: ayni iki tip, satir duzeyi (ITEMREF+LOTREF+BRANCH). Etki = |tutar|.
           GECTI: yok. UYARI: etki <= %0,5 x malzeme DS degeri. KALDI: fazla.
     K03b3 hareketsiz DS: DS miktari onceki ayin DS miktarina birebir esit fide ekimi (safha 1-5).
           Ekimhane/asi odasi 1-2 gun, cimlendirme/asi yatagi 1-3 hafta, sera 4-8 hafta kalinir; tam bir ay
           hic hareket gormeyen ekim donuk kayit isaretidir (Fitap'ta cift girilmis gecis kayitlari vb.).
           KRONIK = iki ay once de ayni miktar (en az 2 aydir donuk, onceki aylarda zaten gorulmus; or. safha 1
           39.914 ve safha 3 196 adet Ocak 2026'dan beri). YENI = bu ay ilk kez hareketsiz.
           GECTI: hic yok. KALDI: YENI hareketsiz miktar > %0,5 x fide DS miktari. UYARI: diger (kronik
           veya kucuk). Onceki ay DS yoksa ATLA; iki ay oncesi yoksa hepsi YENI sayilir.
     K03c  YARIMAMUL_MIKTAR.DsStok < 0 (safha 1-5). Maliyet calismadan, hazirliktan hemen sonra da calisir.
           GECTI: hic negatif satir yok. UYARI: yalniz unite duzeyinde negatif (ekim toplami >= 0) veya ekim
           duzeyi negatif toplam <= %0,5 x pozitif DsStok toplami. KALDI: fazla.
     K03d  birim maliyet aykirisi (safha 2,4,5; DS miktari >= 1 ve DS tutari > 0 olan ekimler).
           Referans = ayni safha + urun grubundaki ekimlerin BM medyani (bu ay + onceki ay havuzu; havuzda en az
           5 ekim yoksa ekim referanssiz kalir ve sayisi raporlanir).
           Aykiri: BM > 10 x referans veya BM < referans / 10. Etki = |tutar - referans x miktar|.
           GECTI: aykiri yok. UYARI: toplam etki <= %0,5 x safha 2/4/5 DS degeri. KALDI: fazla.
     K03e  onceki aya gore safha+isyeri ortalama BM degisimi (safha 2,4,5; ortalama = toplam tutar / toplam
           miktar, yalniz miktar>=1 ve tutar>0 ekimler; iki ayda da en az 10.000 adet olan ciftler).
           oran = bu ay / onceki ay. GECTI: tum oranlar 1/1,5..1,5 icinde. UYARI: biri bu bandin disinda.
           KALDI: biri 1/2..2 bandinin disinda. Karsilastirilabilir cift yoksa ATLA.
     Donem uzerinde aktif hesaplama gorulurse (baska oturum, donem tablolarina yazan proc/DML), tum
     durumlar 'ATLA' olur ve aciklamaya ara sonuc yazilir.

   ESIKLER VE GEREKCELERI (asagidaki DECLARE'larda degistirilebilir)
     @ONEMLILIK = 0,005 : DS stok degerinin/miktarinin %0,5'i. Bu buyuklukteki bir sapma ayin ortalama DS
                          birim maliyetini ~%0,5 kaydirir; altindaki farklar yuvarlama/zamanlama gurultusu
                          sayilir. Tum 'UYARI mi KALDI mi' ayrimlari bu tek oranla yapilir.
     @SIFIR_ADET = 0,5  : fide adedi tamsayidir; |miktar| < 0,5 sifir sayilir (float artiklarini eler).
     @SIFIR_MALZ = 0,001: malzeme miktari kesirli olabilir (kg/lt); daha kucuk deger sifir sayilir.
     @SIFIR_TL = 1      : 1 TL altindaki tutarlar yuvarlama artigi sayilir.
     @AYKIRI_KAT = 10   : ayni safha+urun grubunda ekimlerin cogu medyanin 1/3..3 kati icindedir (yas/fire
                          farki). Temmuz/Agustos 2026 olcumu: ekimlerin %11-14'u 3 kat, %3-4'u 10 kat disinda.
                          10 kat ancak hatali dagitimla (az miktara yigilmis veya kopmus tutar) aciklanir.
     @MIN_GRUP = 5      : medyanin anlamli olmasi icin grupta (iki ay havuzunda) en az 5 ekim. Safha medyanina
                          dusulmez: marul/brokoli/lahana gibi ucuz urunler safha medyaniyla yanlis aykiri cikar.
     @DEG_UYARI = 1,5 / @DEG_KALDI = 2 : Mart-Agustos 2026 safha+isyeri ortalama BM'si aydan aya
                          cogunlukla %0-40 oynuyor (mevsim/karisim); 1/1,5..1,5 bandi disi 8/30 gecis,
                          1/2..2 disi yalniz dusuk hacimli Mayis s2/Adana cevresi (2 gecis). Aylik
                          enflasyon (%2-3) ihmal edilebilir.
     @MIN_HACIM = 10000 : bundan az adetli safha/isyeri ortalamasi gurultuludur, karsilastirilmaz.
     @MALZ_BUYUME = 0,10: malzeme negatifi Nis-Agu 2026 arasi aylik %1,5-%12 buyudu; %10 ustu yeni bir
                          negatif kaynagi demektir.

   BILINEN DURUMLAR (yorumlarken): Agustos-2026 ESKI kodla hesaplandi (safha 2/4 sayim esitlemesi yok),
   bu yuzden safha 2/4 negatif ve hareketsiz DS'ler Agustos'ta yuksektir. Malzeme/tohum negatifi
   (~-73,8 M TL) bu duzeltmelerle ilgisiz eski bir sorundur. Safha 1 (39.914 adet) ve safha 3 (196 adet)
   DS satirlari Ocak 2026'dan beri birebir ayni (donuk) - hata_rapor 'Donem sonu miktari bulunan ekimhane
   ve asi odalari' ile ayni konu. Kok sebep adaylari: Fitap SEEDACT'ta dakikalar arayla birebir ayni
   girilmis gecis kayitlari (silme YAPILMAZ, yalniz raporlanir).
   ===================================================================================== */
SET NOCOUNT ON;
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
SET LOCK_TIMEOUT 5000;
SET QUOTED_IDENTIFIER ON;   -- FOR XML ... .value() icin gerekli (sqlcmd varsayilani OFF)
SET ARITHABORT ON;

DECLARE @AY_METIN nvarchar(30) = N'$(AY)';
DECLARE @VER nvarchar(10) = LTRIM(RTRIM(N'$(VER)'));

/* ---- esikler (gerekceler dosya basinda) ---- */
DECLARE @ONEMLILIK   float = 0.005;
DECLARE @SIFIR_ADET  float = 0.5;
DECLARE @SIFIR_MALZ  float = 0.001;
DECLARE @SIFIR_TL    float = 1.0;
DECLARE @AYKIRI_KAT  float = 10.0;
DECLARE @MIN_GRUP    int   = 5;
DECLARE @DEG_UYARI   float = 1.5;
DECLARE @DEG_KALDI   float = 2.0;
DECLARE @MIN_HACIM   float = 10000;
DECLARE @MALZ_BUYUME float = 0.10;

/* ---- ozel harfli kolon adlari (YARIMAMUL_MIKTAR) ---- */
DECLARE @C_URETIM nvarchar(60) = QUOTENAME(NCHAR(220) + N'retim');                                  -- Uretim
DECLARE @C_COP    nvarchar(60) = QUOTENAME(NCHAR(199) + NCHAR(246) + N'p');                          -- Cop
DECLARE @C_CIMCOP nvarchar(60) = QUOTENAME(NCHAR(199) + N'imlenme ' + NCHAR(199) + NCHAR(246) + N'p'); -- Cimlenme Cop
DECLARE @C_SATIS  nvarchar(60) = QUOTENAME(N'Sat' + NCHAR(305) + NCHAR(351));                       -- Satis
DECLARE @C_KALEM  nvarchar(60) = QUOTENAME(N'Kalem Ad' + NCHAR(305));                                -- Kalem Adi

DECLARE @AY datetime = TRY_CONVERT(datetime, @AY_METIN, 120);
DECLARE @DONEM nvarchar(30), @ONCEKI nvarchar(30), @ONCEKI2 nvarchar(30);
DECLARE @M nvarchar(260), @Y nvarchar(260), @MP nvarchar(260), @MP2 nvarchar(260);
DECLARE @OK int = 1, @NEDEN_M nvarchar(400) = N'', @NEDEN_Y nvarchar(400) = N'', @NEDEN_P nvarchar(400) = N'', @NEDEN_P2 nvarchar(400) = N'';
DECLARE @SQL nvarchar(max), @PRM nvarchar(400), @DURUM varchar(10), @T1 nvarchar(max), @HATA nvarchar(600);
DECLARE @AKTIF int = 0;
DECLARE @N15 int = 0, @N515 int = 0, @N515_DISI int = 0, @N15P int = 0, @N515P int = 0;
DECLARE @KOD_SIMDI nvarchar(10) = N'YOK', @KOD_ONCEKI nvarchar(10) = N'YOK', @KOD_NOT nvarchar(300) = N'';
DECLARE @REF_M float = 0, @REF_T float = 0, @REF_T245 float = 0, @REF_MT float = 0;
DECLARE @XN int, @XM float, @XT float, @XN2 int, @XM2 float, @XT2 float, @XE float;

IF OBJECT_ID('tempdb..#SONUC') IS NOT NULL DROP TABLE #SONUC;
IF OBJECT_ID('tempdb..#DS') IS NOT NULL DROP TABLE #DS;
IF OBJECT_ID('tempdb..#MZ') IS NOT NULL DROP TABLE #MZ;
IF OBJECT_ID('tempdb..#YM') IS NOT NULL DROP TABLE #YM;
IF OBJECT_ID('tempdb..#IT') IS NOT NULL DROP TABLE #IT;
IF OBJECT_ID('tempdb..#ORT') IS NOT NULL DROP TABLE #ORT;
IF OBJECT_ID('tempdb..#BM') IS NOT NULL DROP TABLE #BM;
IF OBJECT_ID('tempdb..#GM') IS NOT NULL DROP TABLE #GM;
IF OBJECT_ID('tempdb..#AYK') IS NOT NULL DROP TABLE #AYK;
IF OBJECT_ID('tempdb..#DON') IS NOT NULL DROP TABLE #DON;
IF OBJECT_ID('tempdb..#KAR') IS NOT NULL DROP TABLE #KAR;
IF OBJECT_ID('tempdb..#HR') IS NOT NULL DROP TABLE #HR;

CREATE TABLE #SONUC (SIRA int IDENTITY(1,1), KOD varchar(10), DURUM varchar(10), ACIKLAMA nvarchar(1500));
CREATE TABLE #DS  (D int, SAFHA int, BRANCH int, EKIMNO int, ACTLINE int, ITEMREF int, M float, T float,
                   N15 int, N515 int, NNEG15 int, NNEG515 int);
CREATE TABLE #MZ  (D int, BRANCH int, SAFHA_HAM nvarchar(50), EKIMNO int, ITEMREF int, LOTREF int, M float, T float);
CREATE TABLE #YM  (GRUPKODU int, BRANCH int, EKIMNO int, ACTLINE int, ITEMREF int, KALEM nvarchar(300), STGRP nvarchar(100),
                   DS float, NEGSATIR int, NEGSATIR_TOPLAM float, SATIR int,
                   STOK float, URETIM float, TRANSFER float, SARF float, BEDELSIZ float, COP float, CIMCOP float, SATIS float);
CREATE TABLE #IT  (LOGICALREF int PRIMARY KEY, CODE nvarchar(100), NAME nvarchar(300), STGRPCODE nvarchar(100));
CREATE TABLE #ORT (D int, SAFHA int, BRANCH int, N int, M float, T float);

/* =====================================================================================
   0) Parametre, donem, tablo ve calisma durumu
   ===================================================================================== */
IF @AY IS NULL OR DATEPART(day, @AY) <> 1
BEGIN
    SET @OK = 0;
    SET @NEDEN_M = N'AY parametresi gecersiz (YYYY-MM-01 bekleniyor): ' + ISNULL(@AY_METIN, N'NULL');
END
ELSE IF @VER NOT IN (N'01', N'02', N'03')
BEGIN
    SET @OK = 0;
    SET @NEDEN_M = N'VER parametresi gecersiz (01/02/03 bekleniyor): ' + ISNULL(@VER, N'NULL');
END

IF @OK = 1
BEGIN
    SELECT TOP 1 @DONEM  = KOD FROM MALIYET.dbo.ML_005_PERIOD WHERE TARIH1 = @AY ORDER BY LOGICALREF DESC;
    SELECT TOP 1 @ONCEKI = KOD FROM MALIYET.dbo.ML_005_PERIOD WHERE TARIH1 = DATEADD(month, -1, @AY) ORDER BY LOGICALREF DESC;
    SELECT TOP 1 @ONCEKI2 = KOD FROM MALIYET.dbo.ML_005_PERIOD WHERE TARIH1 = DATEADD(month, -2, @AY) ORDER BY LOGICALREF DESC;
    IF @DONEM IS NULL
    BEGIN
        SET @OK = 0;
        SET @NEDEN_M = N'ML_005_PERIOD icinde TARIH1=' + @AY_METIN + N' donemi yok';
    END
END

IF @OK = 0
BEGIN
    SET @NEDEN_Y = @NEDEN_M;
    SET @NEDEN_P = @NEDEN_M;
    SET @NEDEN_P2 = @NEDEN_M;
END
ELSE
BEGIN
    SET @M  = N'ML_005_' + @VER + N'_MALIYETHESAP_' + @DONEM;
    SET @Y  = N'ML_005_' + @VER + N'_YARIMAMUL_MIKTAR_' + @DONEM;
    SET @MP = N'ML_005_' + @VER + N'_MALIYETHESAP_' + @ONCEKI;    -- @ONCEKI NULL ise @MP NULL
    SET @MP2 = N'ML_005_' + @VER + N'_MALIYETHESAP_' + @ONCEKI2;  -- iki ay once (yalniz K03b3 kronik ayrimi)

    IF OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@M), N'U') IS NULL
        SET @NEDEN_M = N'tablo yok: ML_005_' + @VER + N'_MALIYETHESAP_<donem> (AY=' + @AY_METIN + N')';
    IF OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@Y), N'U') IS NULL
        SET @NEDEN_Y = N'tablo yok: ML_005_' + @VER + N'_YARIMAMUL_MIKTAR_<donem> (AY=' + @AY_METIN + N')';
    IF @MP IS NULL
        SET @NEDEN_P = N'onceki donem ML_005_PERIOD icinde yok';
    ELSE IF OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@MP), N'U') IS NULL
        SET @NEDEN_P = N'tablo yok: onceki donem ML_005_' + @VER + N'_MALIYETHESAP';
    IF @MP2 IS NULL
        SET @NEDEN_P2 = N'iki ay onceki donem ML_005_PERIOD icinde yok';
    ELSE IF OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@MP2), N'U') IS NULL
        SET @NEDEN_P2 = N'tablo yok: iki ay onceki ML_005_' + @VER + N'_MALIYETHESAP';

    /* kod surumu: sayim proseduru '#SAYIMKAPSAM' iceriyorsa 2026-10-08 duzeltmeleri (safha 2/4 sayim esitlemesi) var */
    SELECT @KOD_SIMDI = CASE WHEN MD.definition LIKE N'%#SAYIMKAPSAM%' THEN N'YENI' ELSE N'ESKI' END
    FROM MALIYET.sys.objects O JOIN MALIYET.sys.sql_modules MD ON MD.object_id = O.object_id
    WHERE O.name = N'ML_005_' + @VER + N'_YARIMAMULDONEMBASI_SAYIM_' + @DONEM;
    IF @ONCEKI IS NOT NULL
        SELECT @KOD_ONCEKI = CASE WHEN MD.definition LIKE N'%#SAYIMKAPSAM%' THEN N'YENI' ELSE N'ESKI' END
        FROM MALIYET.sys.objects O JOIN MALIYET.sys.sql_modules MD ON MD.object_id = O.object_id
        WHERE O.name = N'ML_005_' + @VER + N'_YARIMAMULDONEMBASI_SAYIM_' + @ONCEKI;
    IF @KOD_SIMDI <> @KOD_ONCEKI
        SET @KOD_NOT = N' NOT: sayim kodu bu ay ' + @KOD_SIMDI + N', onceki ay ' + @KOD_ONCEKI
                     + N' (ESKI = safha 2/4 sayim esitlemesi yok); safha 2/4 farki kod farkindan olabilir.';

    /* aktif hesaplama: baska oturumda, MALIYET'te, donem adini iceren proc veya DML/DDL calisiyor mu.
       sqlcmd oturumlari ve READ UNCOMMITTED istekler (diger kontrol dosyalari) sayilmaz. Adimlar arasindaki
       bosluklarda yakalanmayabilir; DS satirlari yoksa zaten ATLA verilir. */
    BEGIN TRY
        SELECT @AKTIF = COUNT(*)
        FROM sys.dm_exec_requests R
        JOIN sys.dm_exec_sessions S ON S.session_id = R.session_id
        CROSS APPLY sys.dm_exec_sql_text(R.sql_handle) TX
        WHERE R.session_id <> @@SPID AND S.is_user_process = 1
          AND R.database_id = DB_ID(N'MALIYET')
          AND ISNULL(S.program_name, N'') NOT LIKE N'%sqlcmd%'
          AND R.transaction_isolation_level <> 1      -- READ UNCOMMITTED = kontrol sorgulari (uygulama READ COMMITTED calisir)
          AND (TX.objectid IS NOT NULL OR R.command <> N'SELECT')
          AND TX.text LIKE N'%' + @DONEM + N'%';
    END TRY
    BEGIN CATCH
        SET @AKTIF = -1;   -- DMV okunamadi (yetki); bilinmiyor
    END CATCH
END

/* =====================================================================================
   1) Veri yukleme (#DS fide ekim duzeyi, #MZ malzeme satirlari) - bu ay (D=1), onceki ay (D=0)
   ===================================================================================== */
SET @PRM = N'@D int, @SA float, @STL float';
SET @T1 = N'
INSERT #DS (D, SAFHA, BRANCH, EKIMNO, ACTLINE, ITEMREF, M, T, N15, N515, NNEG15, NNEG515)
SELECT @D, X.S, X.BRANCH, X.EKIMNO, X.ACTLINE,
       X.EKIMNO,
       SUM(CASE WHEN X.TRCODE = 15 THEN ISNULL(X.MIKTAR, 0) ELSE 0 END),
       SUM(CASE WHEN X.TRCODE = 515 THEN ISNULL(X.TUTAR, 0) ELSE 0 END),
       SUM(CASE WHEN X.TRCODE = 15 THEN 1 ELSE 0 END),
       SUM(CASE WHEN X.TRCODE = 515 THEN 1 ELSE 0 END),
       SUM(CASE WHEN X.TRCODE = 15 AND X.MIKTAR < -@SA THEN 1 ELSE 0 END),
       SUM(CASE WHEN X.TRCODE = 515 AND X.TUTAR <= -@STL THEN 1 ELSE 0 END)
FROM (SELECT TRCODE, ISNULL(TRY_CONVERT(int, SAFHA), 0) AS S, ISNULL(BRANCH, 0) AS BRANCH, EKIMNO,
             ISNULL(ACTLINE, 0) AS ACTLINE, ITEMREF, MIKTAR, TUTAR
      FROM MALIYET.dbo.<TABLO> WITH (NOLOCK)
      WHERE TRCODE IN (15, 515) AND EKIMNO > 0) X
WHERE X.S BETWEEN 1 AND 5
GROUP BY X.S, X.BRANCH, X.EKIMNO, X.ACTLINE;

IF @D >= 0
INSERT #MZ (D, BRANCH, SAFHA_HAM, EKIMNO, ITEMREF, LOTREF, M, T)
SELECT @D, ISNULL(BRANCH, 0), SAFHA, ISNULL(EKIMNO, 0), ITEMREF, ISNULL(LOTREF, 0), ISNULL(MIKTAR, 0), ISNULL(TUTAR, 0)
FROM MALIYET.dbo.<TABLO> WITH (NOLOCK)
WHERE TRCODE = 15 AND NOT (ISNULL(EKIMNO, 0) > 0 AND ISNULL(TRY_CONVERT(int, SAFHA), 0) BETWEEN 1 AND 5);';

IF @OK = 1 AND @NEDEN_M = N''
BEGIN
    BEGIN TRY
        SET @SQL = N'SELECT @A = SUM(CASE WHEN TRCODE = 15 THEN 1 ELSE 0 END),
                            @B = SUM(CASE WHEN TRCODE = 515 THEN 1 ELSE 0 END),
                            @C = SUM(CASE WHEN TRCODE = 515 AND EKIMNO > 0 AND ISNULL(TRY_CONVERT(int, SAFHA), 0) NOT BETWEEN 1 AND 5 THEN 1 ELSE 0 END)
                     FROM MALIYET.dbo.' + QUOTENAME(@M) + N' WITH (NOLOCK) WHERE TRCODE IN (15, 515)';
        EXEC sp_executesql @SQL, N'@A int OUTPUT, @B int OUTPUT, @C int OUTPUT', @A = @N15 OUTPUT, @B = @N515 OUTPUT, @C = @N515_DISI OUTPUT;
        SET @N15 = ISNULL(@N15, 0); SET @N515 = ISNULL(@N515, 0); SET @N515_DISI = ISNULL(@N515_DISI, 0);
        IF @N15 = 0
            SET @NEDEN_M = N'MALIYETHESAP tablosu var ama TRCODE 15 (DS miktar) satiri yok - donem sonu hesaplama adimi henuz calismamis';
        ELSE IF @N515 = 0
            SET @NEDEN_M = N'TRCODE 15 var ama TRCODE 515 (DS tutar) satiri yok - donem sonu hesaplama tamamlanmamis';
        ELSE
        BEGIN
            SET @SQL = REPLACE(@T1, N'<TABLO>', QUOTENAME(@M));
            EXEC sp_executesql @SQL, @PRM, @D = 1, @SA = @SIFIR_ADET, @STL = @SIFIR_TL;
        END
    END TRY
    BEGIN CATCH
        SET @NEDEN_M = N'okuma hatasi ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + LEFT(ERROR_MESSAGE(), 300);
        DELETE FROM #DS WHERE D = 1;
        DELETE FROM #MZ WHERE D = 1;
    END CATCH
END

IF @OK = 1 AND @NEDEN_P = N''
BEGIN
    BEGIN TRY
        SET @SQL = N'SELECT @A = SUM(CASE WHEN TRCODE = 15 THEN 1 ELSE 0 END), @B = SUM(CASE WHEN TRCODE = 515 THEN 1 ELSE 0 END)
                     FROM MALIYET.dbo.' + QUOTENAME(@MP) + N' WITH (NOLOCK) WHERE TRCODE IN (15, 515)';
        EXEC sp_executesql @SQL, N'@A int OUTPUT, @B int OUTPUT', @A = @N15P OUTPUT, @B = @N515P OUTPUT;
        IF ISNULL(@N15P, 0) = 0 OR ISNULL(@N515P, 0) = 0
            SET @NEDEN_P = N'onceki donem MALIYETHESAP tablosunda DS (TRCODE 15/515) yok';
        ELSE
        BEGIN
            SET @SQL = REPLACE(@T1, N'<TABLO>', QUOTENAME(@MP));
            EXEC sp_executesql @SQL, @PRM, @D = 0, @SA = @SIFIR_ADET, @STL = @SIFIR_TL;
        END
    END TRY
    BEGIN CATCH
        SET @NEDEN_P = N'onceki donem okuma hatasi ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + LEFT(ERROR_MESSAGE(), 300);
        DELETE FROM #DS WHERE D = 0;
        DELETE FROM #MZ WHERE D = 0;
    END CATCH
END

/* iki ay onceki DS (D=-1): yalniz fide ekim duzeyi, yalniz K03b3 'kronik' ayrimi icin */
IF @OK = 1 AND @NEDEN_P = N'' AND @NEDEN_P2 = N''
BEGIN
    BEGIN TRY
        SET @SQL = REPLACE(@T1, N'<TABLO>', QUOTENAME(@MP2));
        EXEC sp_executesql @SQL, @PRM, @D = -1, @SA = @SIFIR_ADET, @STL = @SIFIR_TL;
        IF NOT EXISTS (SELECT 1 FROM #DS WHERE D = -1)
            SET @NEDEN_P2 = N'iki ay onceki MALIYETHESAP tablosunda fide DS yok';
    END TRY
    BEGIN CATCH
        SET @NEDEN_P2 = N'iki ay onceki donem okuma hatasi ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + LEFT(ERROR_MESSAGE(), 300);
        DELETE FROM #DS WHERE D = -1;
    END CATCH
END

/* YARIMAMUL_MIKTAR ekim duzeyi (#YM): K03c ve K03b1 tanisi (15 uretilmemis ama DsStok olan ekimler) */
IF @OK = 1 AND @NEDEN_Y = N''
BEGIN
    BEGIN TRY
        SET @SQL = N'INSERT #YM (GRUPKODU, BRANCH, EKIMNO, ACTLINE, ITEMREF, KALEM, STGRP, DS, NEGSATIR, NEGSATIR_TOPLAM, SATIR,
                                 STOK, URETIM, TRANSFER, SARF, BEDELSIZ, COP, CIMCOP, SATIS)
        SELECT GRUPKODU, ISNULL(TRY_CONVERT(int, BRANCH), 0), [Ekim No], ISNULL(ACTLINE, 0), MAX(ISNULL(ITEMREF, 0)),
               MAX(' + @C_KALEM + N'), MAX(ISNULL(STGRPCODE, '''')),
               SUM(ISNULL(DsStok, 0)),
               SUM(CASE WHEN DsStok < -@SA THEN 1 ELSE 0 END),
               SUM(CASE WHEN DsStok < -@SA THEN DsStok ELSE 0 END),
               COUNT(*),
               SUM(ISNULL(Stok, 0)), SUM(ISNULL(' + @C_URETIM + N', 0)), SUM(ISNULL(Transfer, 0)), SUM(ISNULL(Sarf, 0)),
               SUM(ISNULL(Bedelsiz, 0)), SUM(ISNULL(' + @C_COP + N', 0)), SUM(ISNULL(' + @C_CIMCOP + N', 0)), SUM(ISNULL(' + @C_SATIS + N', 0))
        FROM MALIYET.dbo.' + QUOTENAME(@Y) + N' WITH (NOLOCK)
        WHERE GRUPKODU BETWEEN 1 AND 5
        GROUP BY GRUPKODU, ISNULL(TRY_CONVERT(int, BRANCH), 0), [Ekim No], ISNULL(ACTLINE, 0)';
        EXEC sp_executesql @SQL, N'@SA float', @SA = @SIFIR_ADET;
    END TRY
    BEGIN CATCH
        SET @NEDEN_Y = N'YARIMAMUL okuma hatasi ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + LEFT(ERROR_MESSAGE(), 300);
        DELETE FROM #YM;
    END CATCH
END

/* kalem kodu / adi / urun grubu (GOLDSON) - okunamazsa gruplar bos kalir */
BEGIN TRY
    IF EXISTS (SELECT 1 FROM #DS) OR EXISTS (SELECT 1 FROM #MZ)
    BEGIN
        SET @SQL = N'INSERT #IT (LOGICALREF, CODE, NAME, STGRPCODE)
                     SELECT I.LOGICALREF, I.CODE, I.NAME, I.STGRPCODE FROM GOLDSON.dbo.LG_005_ITEMS I WITH (NOLOCK)
                     WHERE I.LOGICALREF IN (SELECT ITEMREF FROM #DS UNION SELECT ITEMREF FROM #MZ)';
        EXEC sp_executesql @SQL;
    END
END TRY
BEGIN CATCH
    PRINT 'UYARI: GOLDSON.dbo.LG_005_ITEMS okunamadi, kalem/urun grubu bos kalacak: ' + ERROR_MESSAGE();
END CATCH

/* safha + isyeri temiz ortalama (miktar >= 1, tutar > 0) */
INSERT #ORT (D, SAFHA, BRANCH, N, M, T)
SELECT D, SAFHA, BRANCH, COUNT(*), SUM(M), SUM(T)
FROM #DS WHERE D >= 0 AND M >= @SIFIR_ADET AND T > 0
GROUP BY D, SAFHA, BRANCH;

SELECT @REF_M    = ISNULL(SUM(CASE WHEN M > 0 THEN M ELSE 0 END), 0),
       @REF_T    = ISNULL(SUM(CASE WHEN T > 0 THEN T ELSE 0 END), 0),
       @REF_T245 = ISNULL(SUM(CASE WHEN T > 0 AND SAFHA IN (2, 4, 5) THEN T ELSE 0 END), 0)
FROM #DS WHERE D = 1;
SELECT @REF_MT = ISNULL(SUM(CASE WHEN T > 0 THEN T ELSE 0 END), 0) FROM #MZ WHERE D = 1;

/* ---- baslik ---- */
PRINT '=== K03 Negatif, donuk ve aykiri birim maliyet ===';
SELECT 'AY' AS BILGI, CAST(@AY_METIN AS nvarchar(100)) AS DEGER
UNION ALL SELECT 'VER', @VER
UNION ALL SELECT 'DONEM', ISNULL(@DONEM, N'-')
UNION ALL SELECT 'ONCEKI_DONEM', ISNULL(@ONCEKI, N'-')
UNION ALL SELECT 'SAYIM_KODU_BU_AY/ONCEKI', @KOD_SIMDI + N' / ' + @KOD_ONCEKI
UNION ALL SELECT 'AKTIF_HESAPLAMA_SORGUSU', CASE WHEN @AKTIF < 0 THEN N'bilinmiyor (DMV yetkisi yok)' ELSE CAST(@AKTIF AS nvarchar(10)) END
UNION ALL SELECT 'TRCODE15_SATIR / 515_SATIR', CAST(@N15 AS nvarchar(10)) + N' / ' + CAST(@N515 AS nvarchar(10))
UNION ALL SELECT '515_EKIMLI_SAFHA_1_5_DISI', CAST(@N515_DISI AS nvarchar(10))
UNION ALL SELECT 'ONCEKI_AY_15 / 515', CAST(ISNULL(@N15P, 0) AS nvarchar(10)) + N' / ' + CAST(ISNULL(@N515P, 0) AS nvarchar(10))
UNION ALL SELECT 'FIDE_DS_MIKTAR (pozitif)', CAST(CAST(@REF_M AS decimal(18, 0)) AS nvarchar(30))
UNION ALL SELECT 'FIDE_DS_DEGER_TL (pozitif)', CAST(CAST(@REF_T AS decimal(18, 0)) AS nvarchar(30))
UNION ALL SELECT 'MALZEME_DS_DEGER_TL (pozitif)', CAST(CAST(@REF_MT AS decimal(18, 0)) AS nvarchar(30))
UNION ALL SELECT 'DS_DURUMU', CASE WHEN @NEDEN_M = N'' THEN N'hazir' ELSE @NEDEN_M END
UNION ALL SELECT 'ONCEKI_DS_DURUMU', CASE WHEN @NEDEN_P = N'' THEN N'hazir' ELSE @NEDEN_P END
UNION ALL SELECT 'IKI_AY_ONCE_DS_DURUMU (' + ISNULL(@ONCEKI2, N'-') + N')', CASE WHEN @NEDEN_P2 = N'' THEN N'hazir' ELSE @NEDEN_P2 END;

/* =====================================================================================
   K03a  Negatif DS
   ===================================================================================== */
IF @NEDEN_M <> N''
BEGIN
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03a1', 'ATLA', @NEDEN_M), ('K03a2', 'ATLA', @NEDEN_M), ('K03a3', 'ATLA', @NEDEN_M);
END
ELSE
BEGIN TRY
    PRINT '';
    PRINT '=== K03a Negatif DS - FIDE (safha 1-5, ekim duzeyi; miktar=TRCODE 15, tutar=TRCODE 515) ===';
    SELECT D.SAFHA, CASE D.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(D.BRANCH AS varchar(10)) END AS ISYERI,
           COUNT(*) AS EKIM,
           CAST(SUM(D.M) AS decimal(18, 0)) AS DS_MIKTAR,
           CAST(SUM(D.T) AS decimal(18, 0)) AS DS_TUTAR,
           SUM(D.NNEG15) AS NEG_MIKTAR_SATIR,
           SUM(CASE WHEN D.M < -@SIFIR_ADET THEN 1 ELSE 0 END) AS NEG_MIKTAR_EKIM,
           CAST(SUM(CASE WHEN D.M < -@SIFIR_ADET THEN D.M ELSE 0 END) AS decimal(18, 0)) AS NEG_MIKTAR,
           SUM(D.NNEG515) AS NEG_TUTAR_SATIR,
           SUM(CASE WHEN D.T <= -@SIFIR_TL THEN 1 ELSE 0 END) AS NEG_TUTAR_EKIM,
           CAST(SUM(CASE WHEN D.T <= -@SIFIR_TL THEN D.T ELSE 0 END) AS decimal(18, 0)) AS NEG_TUTAR
    FROM #DS D WHERE D.D = 1
    GROUP BY D.SAFHA, D.BRANCH ORDER BY D.SAFHA, D.BRANCH;

    PRINT '--- K03a En buyuk 20 negatif fide ekimi (sira: negatif tutar; tutari negatif olmayanda negatif miktar x safha ort. BM) ---';
    SELECT TOP 20 D.SAFHA, CASE D.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(D.BRANCH AS varchar(10)) END AS ISYERI,
           D.EKIMNO, D.ACTLINE, I.CODE AS KALEM_KODU, I.NAME AS KALEM_ADI, I.STGRPCODE AS URUN_GRUBU,
           CAST(D.M AS decimal(18, 0)) AS DS_MIKTAR, CAST(D.T AS decimal(18, 2)) AS DS_TUTAR,
           CAST(CASE WHEN D.T < 0 THEN -D.T ELSE -D.M * ISNULL(O.T / NULLIF(O.M, 0), 0) END AS decimal(18, 0)) AS ETKI_TL
    FROM #DS D
    LEFT JOIN #IT I ON I.LOGICALREF = D.ITEMREF
    LEFT JOIN #ORT O ON O.D = 1 AND O.SAFHA = D.SAFHA AND O.BRANCH = D.BRANCH
    WHERE D.D = 1 AND (D.M < -@SIFIR_ADET OR D.T <= -@SIFIR_TL)
    ORDER BY CASE WHEN D.T < 0 THEN -D.T ELSE -D.M * ISNULL(O.T / NULLIF(O.M, 0), 0) END DESC;

    PRINT '';
    PRINT '=== K03a Negatif DS - MALZEME/TOHUM (TRCODE 15, EKIMNO=0; fide sonucundan AYRI) ===';
    SELECT CASE M.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(M.BRANCH AS varchar(10)) END AS ISYERI,
           CASE WHEN M.SAFHA_HAM IS NULL THEN 'lotlu' WHEN M.EKIMNO > 0 THEN 'ekimli-safhasiz' ELSE 'lotsuz' END AS TIP,
           COUNT(*) AS SATIR,
           CAST(SUM(M.T) AS decimal(18, 0)) AS DS_TUTAR,
           SUM(CASE WHEN M.M < -@SIFIR_MALZ THEN 1 ELSE 0 END) AS NEG_MIKTAR_SATIR,
           CAST(SUM(CASE WHEN M.M < -@SIFIR_MALZ THEN M.T ELSE 0 END) AS decimal(18, 0)) AS NEG_MIKTAR_SATIR_TUTARI,
           SUM(CASE WHEN M.T <= -@SIFIR_TL THEN 1 ELSE 0 END) AS NEG_TUTAR_SATIR,
           CAST(SUM(CASE WHEN M.T <= -@SIFIR_TL THEN M.T ELSE 0 END) AS decimal(18, 0)) AS NEG_TUTAR
    FROM #MZ M WHERE M.D = 1
    GROUP BY M.BRANCH, CASE WHEN M.SAFHA_HAM IS NULL THEN 'lotlu' WHEN M.EKIMNO > 0 THEN 'ekimli-safhasiz' ELSE 'lotsuz' END
    ORDER BY 1, 2;

    PRINT '--- K03a Malzeme negatifi: bu ay / onceki ay (olcu = MIKTAR<0 satirlarin TUTAR toplami) ---';
    SELECT CASE WHEN M.D = 1 THEN 'BU_AY' ELSE 'ONCEKI_AY' END AS AY,
           CASE M.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(M.BRANCH AS varchar(10)) END AS ISYERI,
           SUM(CASE WHEN M.M < -@SIFIR_MALZ THEN 1 ELSE 0 END) AS NEG_MIKTAR_SATIR,
           CAST(SUM(CASE WHEN M.M < -@SIFIR_MALZ THEN M.M ELSE 0 END) AS decimal(18, 2)) AS NEG_MIKTAR,
           CAST(SUM(CASE WHEN M.M < -@SIFIR_MALZ THEN M.T ELSE 0 END) AS decimal(18, 0)) AS NEG_MIKTAR_SATIR_TUTARI
    FROM #MZ M GROUP BY M.D, M.BRANCH ORDER BY M.D DESC, M.BRANCH;

    PRINT '--- K03a En buyuk 20 negatif malzeme/tohum satiri ---';
    SELECT TOP 20 CASE M.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(M.BRANCH AS varchar(10)) END AS ISYERI,
           M.ITEMREF, I.CODE AS KALEM_KODU, I.NAME AS KALEM_ADI, M.LOTREF,
           CAST(M.M AS decimal(18, 3)) AS DS_MIKTAR, CAST(M.T AS decimal(18, 2)) AS DS_TUTAR
    FROM #MZ M LEFT JOIN #IT I ON I.LOGICALREF = M.ITEMREF
    WHERE M.D = 1 AND (M.M < -@SIFIR_MALZ OR M.T <= -@SIFIR_TL)
    ORDER BY M.T ASC;

    /* K03a1 */
    SELECT @XN = COUNT(*), @XM = ISNULL(SUM(M), 0) FROM #DS WHERE D = 1 AND M < -@SIFIR_ADET;
    SET @T1 = ISNULL(STUFF((SELECT N', s' + CAST(SAFHA AS nvarchar(5)) + CASE BRANCH WHEN 0 THEN N'/M:' WHEN 50 THEN N'/A:' ELSE N'/' + CAST(BRANCH AS nvarchar(5)) + N':' END
                                   + CAST(COUNT(*) AS nvarchar(10)) + N' ekim ' + CAST(CAST(SUM(M) AS decimal(18, 0)) AS nvarchar(30))
                            FROM #DS WHERE D = 1 AND M < -@SIFIR_ADET GROUP BY SAFHA, BRANCH ORDER BY SAFHA, BRANCH
                            FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N''), N'-');
    SET @DURUM = CASE WHEN @XN = 0 THEN 'GECTI' WHEN -@XM <= @ONEMLILIK * @REF_M THEN 'UYARI' ELSE 'KALDI' END;
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03a1', @DURUM,
        N'fide DS negatif miktar: ' + CAST(@XN AS nvarchar(10)) + N' ekim, toplam ' + CAST(CAST(@XM AS decimal(18, 0)) AS nvarchar(30))
        + N' adet (fide DS ' + CAST(CAST(@REF_M AS decimal(18, 0)) AS nvarchar(30)) + N' adetin %'
        + CAST(CAST(100.0 * -@XM / NULLIF(@REF_M, 0) AS decimal(9, 2)) AS nvarchar(20)) + N', esik %' + CAST(CAST(100 * @ONEMLILIK AS decimal(9, 2)) AS nvarchar(20))
        + N'); ' + @T1 + @KOD_NOT);

    /* K03a2 */
    SELECT @XN = COUNT(*), @XT = ISNULL(SUM(T), 0) FROM #DS WHERE D = 1 AND T <= -@SIFIR_TL;
    SET @T1 = ISNULL(STUFF((SELECT N', s' + CAST(SAFHA AS nvarchar(5)) + CASE BRANCH WHEN 0 THEN N'/M:' WHEN 50 THEN N'/A:' ELSE N'/' + CAST(BRANCH AS nvarchar(5)) + N':' END
                                   + CAST(COUNT(*) AS nvarchar(10)) + N' ekim ' + CAST(CAST(SUM(T) AS decimal(18, 0)) AS nvarchar(30)) + N' TL'
                            FROM #DS WHERE D = 1 AND T <= -@SIFIR_TL GROUP BY SAFHA, BRANCH ORDER BY SAFHA, BRANCH
                            FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N''), N'-');
    SET @DURUM = CASE WHEN @XN = 0 THEN 'GECTI' WHEN -@XT <= @ONEMLILIK * @REF_T THEN 'UYARI' ELSE 'KALDI' END;
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03a2', @DURUM,
        N'fide DS negatif tutar: ' + CAST(@XN AS nvarchar(10)) + N' ekim, toplam ' + CAST(CAST(@XT AS decimal(18, 0)) AS nvarchar(30))
        + N' TL (fide DS degeri ' + CAST(CAST(@REF_T AS decimal(18, 0)) AS nvarchar(30)) + N' TL nin %'
        + CAST(CAST(100.0 * -@XT / NULLIF(@REF_T, 0) AS decimal(9, 2)) AS nvarchar(20)) + N', esik %' + CAST(CAST(100 * @ONEMLILIK AS decimal(9, 2)) AS nvarchar(20))
        + N'); ' + @T1 + @KOD_NOT);

    /* K03a3 */
    SELECT @XN  = SUM(CASE WHEN D = 1 AND M < -@SIFIR_MALZ THEN 1 ELSE 0 END),
           @XT  = ISNULL(SUM(CASE WHEN D = 1 AND M < -@SIFIR_MALZ THEN T ELSE 0 END), 0),
           @XN2 = SUM(CASE WHEN D = 0 AND M < -@SIFIR_MALZ THEN 1 ELSE 0 END),
           @XT2 = ISNULL(SUM(CASE WHEN D = 0 AND M < -@SIFIR_MALZ THEN T ELSE 0 END), 0),
           @XE  = ISNULL(SUM(CASE WHEN D = 1 AND T <= -@SIFIR_TL THEN T ELSE 0 END), 0)
    FROM #MZ;
    SET @XN = ISNULL(@XN, 0); SET @XN2 = ISNULL(@XN2, 0);
    SET @DURUM = CASE WHEN @XN = 0 AND @XE = 0 THEN 'GECTI'
                      WHEN @NEDEN_P = N'' AND ABS(@XT) > ABS(@XT2) * (1 + @MALZ_BUYUME) + @SIFIR_TL THEN 'KALDI'
                      ELSE 'UYARI' END;
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03a3', @DURUM,
        N'malzeme/tohum DS negatif miktar: ' + CAST(@XN AS nvarchar(10)) + N' satir, tutari ' + CAST(CAST(@XT AS decimal(18, 0)) AS nvarchar(30)) + N' TL'
        + CASE WHEN @NEDEN_P = N'' THEN N' (onceki ay ' + CAST(@XN2 AS nvarchar(10)) + N' satir ' + CAST(CAST(@XT2 AS decimal(18, 0)) AS nvarchar(30))
                    + N' TL, degisim %' + ISNULL(CAST(CAST(100.0 * (ABS(@XT) - ABS(@XT2)) / NULLIF(ABS(@XT2), 0) AS decimal(9, 1)) AS nvarchar(20)), N'-')
                    + N', KALDI esigi +%' + CAST(CAST(100 * @MALZ_BUYUME AS decimal(9, 0)) AS nvarchar(10)) + N')'
               ELSE N' (onceki ay karsilastirilamadi: ' + @NEDEN_P + N')' END
        + N'; tum negatif tutarli satirlar ' + CAST(CAST(@XE AS decimal(18, 0)) AS nvarchar(30))
        + N' TL. Bilinen eski sorun, bu duzeltmelerle ilgisiz; fide sonucuna katilmaz.');
END TRY
BEGIN CATCH
    SET @HATA = N'calisma hatasi ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + LEFT(ERROR_MESSAGE(), 300);
    INSERT #SONUC (KOD, DURUM, ACIKLAMA)
    SELECT V.KOD, 'ATLA', @HATA FROM (VALUES ('K03a1'), ('K03a2'), ('K03a3')) V(KOD)
    WHERE NOT EXISTS (SELECT 1 FROM #SONUC S WHERE S.KOD = V.KOD);
END CATCH

/* =====================================================================================
   K03b  Donuk DS
   ===================================================================================== */
IF @NEDEN_M <> N''
BEGIN
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03b1', 'ATLA', @NEDEN_M), ('K03b2', 'ATLA', @NEDEN_M),
                                                ('K03b3', 'ATLA', @NEDEN_M);
END
ELSE
BEGIN TRY
    /* fide donuk siniflandirma (safha 1 dahil gosterilir, kurala safha 2-5 girer) */
    SELECT D.SAFHA, D.BRANCH, D.EKIMNO, D.ACTLINE, D.ITEMREF, D.M, D.T, D.N15, D.N515,
           CASE WHEN ABS(D.M) < @SIFIR_ADET AND ABS(D.T) >= @SIFIR_TL THEN 'MIKTARSIZ_TUTAR'
                ELSE 'MALIYETSIZ_MIKTAR' END AS TIP,
           CASE WHEN ABS(D.M) < @SIFIR_ADET AND ABS(D.T) >= @SIFIR_TL THEN ABS(D.T)
                ELSE D.M * ISNULL(O.T / NULLIF(O.M, 0), ISNULL(OS.BM, 0)) END AS ETKI
    INTO #DON
    FROM #DS D
    LEFT JOIN #ORT O ON O.D = 1 AND O.SAFHA = D.SAFHA AND O.BRANCH = D.BRANCH
    OUTER APPLY (SELECT SUM(O2.T) / NULLIF(SUM(O2.M), 0) AS BM FROM #ORT O2 WHERE O2.D = 1 AND O2.SAFHA = D.SAFHA) OS
    WHERE D.D = 1
      AND ((ABS(D.M) < @SIFIR_ADET AND ABS(D.T) >= @SIFIR_TL) OR (D.M >= @SIFIR_ADET AND D.T <= 0));

    PRINT '';
    PRINT '=== K03b Donuk DS - FIDE (MIKTARSIZ_TUTAR: miktar 0, tutar<>0 | MALIYETSIZ_MIKTAR: miktar>0, tutar<=0) ===';
    SELECT X.SAFHA, CASE X.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(X.BRANCH AS varchar(10)) END AS ISYERI,
           X.TIP, COUNT(*) AS EKIM, SUM(CASE WHEN X.N15 = 0 THEN 1 ELSE 0 END) AS TRCODE15_YOK,
           CAST(SUM(X.M) AS decimal(18, 0)) AS DS_MIKTAR, CAST(SUM(X.T) AS decimal(18, 0)) AS DS_TUTAR,
           CAST(SUM(X.ETKI) AS decimal(18, 0)) AS ETKI_TL,
           CASE WHEN X.SAFHA = 1 THEN 'kurala girmez (ekimhanede 515 hic yok)' ELSE '' END AS NOT_
    FROM #DON X GROUP BY X.SAFHA, X.BRANCH, X.TIP ORDER BY X.SAFHA, X.BRANCH, X.TIP;

    PRINT '--- K03b En buyuk 20 donuk fide ekimi (safha 2-5, etkiye gore) ---';
    SELECT TOP 20 X.SAFHA, CASE X.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(X.BRANCH AS varchar(10)) END AS ISYERI,
           X.EKIMNO, X.ACTLINE, X.TIP, I.CODE AS KALEM_KODU, I.NAME AS KALEM_ADI,
           CAST(X.M AS decimal(18, 0)) AS DS_MIKTAR, CAST(X.T AS decimal(18, 2)) AS DS_TUTAR, CAST(X.ETKI AS decimal(18, 0)) AS ETKI_TL,
           X.N15 AS TRCODE15_SATIR, CAST(Y.DS AS decimal(18, 0)) AS YARIMAMUL_DSSTOK
    FROM #DON X LEFT JOIN #IT I ON I.LOGICALREF = X.ITEMREF
    LEFT JOIN #YM Y ON Y.GRUPKODU = X.SAFHA AND Y.BRANCH = X.BRANCH AND Y.EKIMNO = X.EKIMNO AND Y.ACTLINE = X.ACTLINE
    WHERE X.SAFHA BETWEEN 2 AND 5
    ORDER BY X.ETKI DESC;

    /* K03b1 */
    SELECT @XN  = SUM(CASE WHEN TIP = 'MIKTARSIZ_TUTAR' THEN 1 ELSE 0 END),
           @XT  = ISNULL(SUM(CASE WHEN TIP = 'MIKTARSIZ_TUTAR' THEN T ELSE 0 END), 0),
           @XN2 = SUM(CASE WHEN TIP = 'MALIYETSIZ_MIKTAR' THEN 1 ELSE 0 END),
           @XM2 = ISNULL(SUM(CASE WHEN TIP = 'MALIYETSIZ_MIKTAR' THEN M ELSE 0 END), 0),
           @XE  = ISNULL(SUM(ETKI), 0)
    FROM #DON WHERE SAFHA BETWEEN 2 AND 5;
    SET @XN = ISNULL(@XN, 0); SET @XN2 = ISNULL(@XN2, 0);
    SET @DURUM = CASE WHEN @XN + @XN2 = 0 THEN 'GECTI' WHEN @XE <= @ONEMLILIK * @REF_T THEN 'UYARI' ELSE 'KALDI' END;
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03b1', @DURUM,
        N'fide donuk (safha 2-5): miktarsiz tutar ' + CAST(@XN AS nvarchar(10)) + N' ekim ' + CAST(CAST(@XT AS decimal(18, 0)) AS nvarchar(30))
        + N' TL; maliyetsiz miktar ' + CAST(@XN2 AS nvarchar(10)) + N' ekim ' + CAST(CAST(@XM2 AS decimal(18, 0)) AS nvarchar(30))
        + N' adet; toplam etki ' + CAST(CAST(@XE AS decimal(18, 0)) AS nvarchar(30)) + N' TL (fide DS degerinin %'
        + CAST(CAST(100.0 * @XE / NULLIF(@REF_T, 0) AS decimal(9, 2)) AS nvarchar(20)) + N', esik %' + CAST(CAST(100 * @ONEMLILIK AS decimal(9, 2)) AS nvarchar(20)) + N')'
        + ISNULL((SELECT N'; safha 1 (kural disi): ' + CAST(COUNT(*) AS nvarchar(10)) + N' ekim ' + CAST(CAST(SUM(M) AS decimal(18, 0)) AS nvarchar(30)) + N' adet tutarsiz'
                  FROM #DON WHERE SAFHA = 1 HAVING COUNT(*) > 0), N'')
        + ISNULL((SELECT N'; tani: ' + CAST(COUNT(*) AS nvarchar(10)) + N' miktarsiz ekimde YARIMAMUL pozitif DsStok var ama TRCODE 15 uretilmemis ('
                         + CAST(CAST(SUM(Y.DS) AS decimal(18, 0)) AS nvarchar(30)) + N' adet DS maliyet DS miktarina gecmemis)'
                  FROM #DON X JOIN #YM Y ON Y.GRUPKODU = X.SAFHA AND Y.BRANCH = X.BRANCH AND Y.EKIMNO = X.EKIMNO AND Y.ACTLINE = X.ACTLINE
                  WHERE X.SAFHA BETWEEN 2 AND 5 AND X.TIP = 'MIKTARSIZ_TUTAR' AND X.N15 = 0 AND Y.DS >= @SIFIR_ADET
                  HAVING COUNT(*) > 0), N'')
        + CASE WHEN @N515_DISI > 0 THEN N'; DIKKAT: safhasi 1-5 disinda ' + CAST(@N515_DISI AS nvarchar(10)) + N' ekimli 515 satiri (kapsam disi kaldi)' ELSE N'' END);

    /* K03b2 malzeme donuk */
    PRINT '';
    PRINT '=== K03b Donuk DS - MALZEME/TOHUM (satir duzeyi) ===';
    SELECT CASE M.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(M.BRANCH AS varchar(10)) END AS ISYERI,
           CASE WHEN ABS(M.M) < @SIFIR_MALZ THEN 'MIKTARSIZ_TUTAR' ELSE 'MALIYETSIZ_MIKTAR' END AS TIP,
           COUNT(*) AS SATIR, CAST(SUM(M.M) AS decimal(18, 2)) AS DS_MIKTAR, CAST(SUM(M.T) AS decimal(18, 0)) AS DS_TUTAR
    FROM #MZ M
    WHERE M.D = 1 AND ((ABS(M.M) < @SIFIR_MALZ AND ABS(M.T) >= @SIFIR_TL) OR (M.M >= @SIFIR_MALZ AND M.T <= 0))
    GROUP BY M.BRANCH, CASE WHEN ABS(M.M) < @SIFIR_MALZ THEN 'MIKTARSIZ_TUTAR' ELSE 'MALIYETSIZ_MIKTAR' END
    ORDER BY 1, 2;

    PRINT '--- K03b En buyuk 20 donuk malzeme satiri (|tutar| sirasi) ---';
    SELECT TOP 20 CASE M.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(M.BRANCH AS varchar(10)) END AS ISYERI,
           CASE WHEN ABS(M.M) < @SIFIR_MALZ THEN 'MIKTARSIZ_TUTAR' ELSE 'MALIYETSIZ_MIKTAR' END AS TIP,
           M.ITEMREF, I.CODE AS KALEM_KODU, I.NAME AS KALEM_ADI, M.LOTREF,
           CAST(M.M AS decimal(18, 3)) AS DS_MIKTAR, CAST(M.T AS decimal(18, 2)) AS DS_TUTAR
    FROM #MZ M LEFT JOIN #IT I ON I.LOGICALREF = M.ITEMREF
    WHERE M.D = 1 AND ((ABS(M.M) < @SIFIR_MALZ AND ABS(M.T) >= @SIFIR_TL) OR (M.M >= @SIFIR_MALZ AND M.T <= 0))
    ORDER BY ABS(M.T) DESC, M.M DESC;

    SELECT @XN  = SUM(CASE WHEN ABS(M) < @SIFIR_MALZ THEN 1 ELSE 0 END),
           @XT  = ISNULL(SUM(CASE WHEN ABS(M) < @SIFIR_MALZ THEN T ELSE 0 END), 0),
           @XN2 = SUM(CASE WHEN ABS(M) >= @SIFIR_MALZ THEN 1 ELSE 0 END),
           @XE  = ISNULL(SUM(ABS(T)), 0)
    FROM #MZ
    WHERE D = 1 AND ((ABS(M) < @SIFIR_MALZ AND ABS(T) >= @SIFIR_TL) OR (M >= @SIFIR_MALZ AND T <= 0));
    SET @XN = ISNULL(@XN, 0); SET @XN2 = ISNULL(@XN2, 0);
    SET @DURUM = CASE WHEN @XN + @XN2 = 0 THEN 'GECTI' WHEN @XE <= @ONEMLILIK * @REF_MT THEN 'UYARI' ELSE 'KALDI' END;
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03b2', @DURUM,
        N'malzeme donuk: miktarsiz tutar ' + CAST(@XN AS nvarchar(10)) + N' satir ' + CAST(CAST(@XT AS decimal(18, 0)) AS nvarchar(30))
        + N' TL; maliyetsiz miktar ' + CAST(@XN2 AS nvarchar(10)) + N' satir; toplam mutlak tutar ' + CAST(CAST(@XE AS decimal(18, 0)) AS nvarchar(30))
        + N' TL (malzeme DS degerinin %' + CAST(CAST(100.0 * @XE / NULLIF(@REF_MT, 0) AS decimal(9, 2)) AS nvarchar(20))
        + N', esik %' + CAST(CAST(100 * @ONEMLILIK AS decimal(9, 2)) AS nvarchar(20)) + N')');

    /* K03b3 hareketsiz: DS miktari onceki ayla ayni; KRONIK = iki ay once de ayni */
    IF @NEDEN_P <> N''
        INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03b3', 'ATLA', @NEDEN_P);
    ELSE
    BEGIN
        SELECT C.SAFHA, C.BRANCH, C.EKIMNO, C.ACTLINE, C.ITEMREF, C.M, C.T, P.T AS PT,
               CASE WHEN P2.EKIMNO IS NOT NULL AND ABS(P.M - P2.M) < @SIFIR_ADET THEN 'KRONIK' ELSE 'YENI' END AS SINIF
        INTO #HR
        FROM #DS C
        JOIN #DS P ON P.D = 0 AND P.SAFHA = C.SAFHA AND P.BRANCH = C.BRANCH AND P.EKIMNO = C.EKIMNO AND P.ACTLINE = C.ACTLINE
        LEFT JOIN #DS P2 ON P2.D = -1 AND P2.SAFHA = C.SAFHA AND P2.BRANCH = C.BRANCH AND P2.EKIMNO = C.EKIMNO AND P2.ACTLINE = C.ACTLINE
        WHERE C.D = 1 AND ABS(C.M) >= @SIFIR_ADET AND ABS(C.M - P.M) < @SIFIR_ADET;

        PRINT '';
        PRINT '=== K03b Hareketsiz DS - FIDE (DS miktari onceki ayin DS miktarina esit; KRONIK = iki ay once de ayni) ===';
        SELECT H.SAFHA, CASE H.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(H.BRANCH AS varchar(10)) END AS ISYERI,
               H.SINIF, COUNT(*) AS EKIM,
               CAST(SUM(H.M) AS decimal(18, 0)) AS DS_MIKTAR, CAST(SUM(H.T) AS decimal(18, 0)) AS DS_TUTAR,
               SUM(CASE WHEN ABS(H.T - H.PT) < @SIFIR_TL THEN 1 ELSE 0 END) AS TUTARI_DA_AYNI_EKIM,
               SUM(CASE WHEN H.M < 0 THEN 1 ELSE 0 END) AS NEGATIF_EKIM
        FROM #HR H GROUP BY H.SAFHA, H.BRANCH, H.SINIF ORDER BY H.SAFHA, H.BRANCH, H.SINIF;

        PRINT '--- K03b En buyuk 20 hareketsiz fide ekimi (once YENI, sonra |miktar|) ---';
        SELECT TOP 20 H.SAFHA, CASE H.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(H.BRANCH AS varchar(10)) END AS ISYERI,
               H.SINIF, H.EKIMNO, H.ACTLINE, I.CODE AS KALEM_KODU, I.NAME AS KALEM_ADI,
               CAST(H.M AS decimal(18, 0)) AS DS_MIKTAR, CAST(H.PT AS decimal(18, 0)) AS ONCEKI_TUTAR, CAST(H.T AS decimal(18, 0)) AS DS_TUTAR
        FROM #HR H LEFT JOIN #IT I ON I.LOGICALREF = H.ITEMREF
        ORDER BY CASE H.SINIF WHEN 'YENI' THEN 0 ELSE 1 END, ABS(H.M) DESC;

        SELECT @XN  = SUM(CASE WHEN SINIF = 'YENI' THEN 1 ELSE 0 END),
               @XM  = ISNULL(SUM(CASE WHEN SINIF = 'YENI' THEN ABS(M) ELSE 0 END), 0),
               @XN2 = SUM(CASE WHEN SINIF = 'KRONIK' THEN 1 ELSE 0 END),
               @XM2 = ISNULL(SUM(CASE WHEN SINIF = 'KRONIK' THEN ABS(M) ELSE 0 END), 0)
        FROM #HR;
        SET @XN = ISNULL(@XN, 0); SET @XN2 = ISNULL(@XN2, 0);
        SET @T1 = ISNULL(STUFF((SELECT N', s' + CAST(SAFHA AS nvarchar(5)) + CASE BRANCH WHEN 0 THEN N'/M:' WHEN 50 THEN N'/A:' ELSE N'/' + CAST(BRANCH AS nvarchar(5)) + N':' END
                                       + CAST(COUNT(*) AS nvarchar(10)) + N' ekim ' + CAST(CAST(SUM(M) AS decimal(18, 0)) AS nvarchar(30))
                                FROM #HR WHERE SINIF = 'YENI'
                                GROUP BY SAFHA, BRANCH ORDER BY SAFHA, BRANCH
                                FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N''), N'-');
        SET @DURUM = CASE WHEN @XN + @XN2 = 0 THEN 'GECTI' WHEN @XM > @ONEMLILIK * @REF_M THEN 'KALDI' ELSE 'UYARI' END;
        INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03b3', @DURUM,
            N'hareketsiz DS (miktar onceki ayla ayni): YENI ' + CAST(@XN AS nvarchar(10)) + N' ekim ' + CAST(CAST(@XM AS decimal(18, 0)) AS nvarchar(30))
            + N' adet (fide DS miktarinin %' + CAST(CAST(100.0 * @XM / NULLIF(@REF_M, 0) AS decimal(9, 2)) AS nvarchar(20))
            + N', esik %' + CAST(CAST(100 * @ONEMLILIK AS decimal(9, 2)) AS nvarchar(20)) + N') [' + @T1 + N']; KRONIK (2+ ay) '
            + CAST(@XN2 AS nvarchar(10)) + N' ekim ' + CAST(CAST(@XM2 AS decimal(18, 0)) AS nvarchar(30)) + N' adet'
            + CASE WHEN @NEDEN_P2 <> N'' THEN N'; iki ay oncesi okunamadi (' + @NEDEN_P2 + N'), hepsi YENI sayildi' ELSE N'' END
            + @KOD_NOT);
    END
END TRY
BEGIN CATCH
    SET @HATA = N'calisma hatasi ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + LEFT(ERROR_MESSAGE(), 300);
    INSERT #SONUC (KOD, DURUM, ACIKLAMA)
    SELECT V.KOD, 'ATLA', @HATA FROM (VALUES ('K03b1'), ('K03b2'), ('K03b3')) V(KOD)
    WHERE NOT EXISTS (SELECT 1 FROM #SONUC S WHERE S.KOD = V.KOD);
END CATCH

/* =====================================================================================
   K03c  YARIMAMUL_MIKTAR.DsStok < 0
   ===================================================================================== */
IF @NEDEN_Y <> N''
BEGIN
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03c', 'ATLA', @NEDEN_Y);
END
ELSE
BEGIN TRY
    PRINT '';
    PRINT '=== K03c YARIMAMUL_MIKTAR DsStok < 0 (safha 1-5; NEG_SATIR unite duzeyi, NEG_EKIM ekim toplami) ===';
    SELECT Y.GRUPKODU AS SAFHA, CASE Y.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(Y.BRANCH AS varchar(10)) END AS ISYERI,
           SUM(Y.SATIR) AS SATIR, COUNT(*) AS EKIM,
           CAST(SUM(Y.DS) AS decimal(18, 0)) AS DS_STOK,
           SUM(Y.NEGSATIR) AS NEG_SATIR, CAST(SUM(Y.NEGSATIR_TOPLAM) AS decimal(18, 0)) AS NEG_SATIR_TOPLAM,
           SUM(CASE WHEN Y.DS < -@SIFIR_ADET THEN 1 ELSE 0 END) AS NEG_EKIM,
           CAST(SUM(CASE WHEN Y.DS < -@SIFIR_ADET THEN Y.DS ELSE 0 END) AS decimal(18, 0)) AS NEG_EKIM_TOPLAM
    FROM #YM Y GROUP BY Y.GRUPKODU, Y.BRANCH ORDER BY Y.GRUPKODU, Y.BRANCH;

    PRINT '--- K03c En buyuk 20 negatif DsStok ekimi (bilesenlerle) ---';
    SELECT TOP 20 Y.GRUPKODU AS SAFHA, CASE Y.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(Y.BRANCH AS varchar(10)) END AS ISYERI,
           Y.EKIMNO, Y.ACTLINE, Y.KALEM AS KALEM_ADI, Y.STGRP AS URUN_GRUBU,
           CAST(Y.DS AS decimal(18, 0)) AS DS_STOK, CAST(Y.STOK AS decimal(18, 0)) AS STOK, CAST(Y.URETIM AS decimal(18, 0)) AS URETIM,
           CAST(Y.TRANSFER AS decimal(18, 0)) AS TRANSFER, CAST(Y.SARF AS decimal(18, 0)) AS SARF, CAST(Y.BEDELSIZ AS decimal(18, 0)) AS BEDELSIZ,
           CAST(Y.COP AS decimal(18, 0)) AS COP, CAST(Y.CIMCOP AS decimal(18, 0)) AS CIMLENME_COP, CAST(Y.SATIS AS decimal(18, 0)) AS SATIS
    FROM #YM Y
    WHERE Y.DS < -@SIFIR_ADET OR Y.NEGSATIR > 0
    ORDER BY Y.DS ASC, Y.NEGSATIR_TOPLAM ASC;

    SELECT @XN  = ISNULL(SUM(NEGSATIR), 0),
           @XN2 = SUM(CASE WHEN DS < -@SIFIR_ADET THEN 1 ELSE 0 END),
           @XM2 = ISNULL(SUM(CASE WHEN DS < -@SIFIR_ADET THEN DS ELSE 0 END), 0),
           @XM  = ISNULL(SUM(CASE WHEN DS > 0 THEN DS ELSE 0 END), 0)
    FROM #YM;
    SET @XN2 = ISNULL(@XN2, 0);
    SET @T1 = ISNULL(STUFF((SELECT N', s' + CAST(GRUPKODU AS nvarchar(5)) + CASE BRANCH WHEN 0 THEN N'/M:' WHEN 50 THEN N'/A:' ELSE N'/' + CAST(BRANCH AS nvarchar(5)) + N':' END
                                   + CAST(COUNT(*) AS nvarchar(10)) + N' ekim ' + CAST(CAST(SUM(DS) AS decimal(18, 0)) AS nvarchar(30))
                            FROM #YM WHERE DS < -@SIFIR_ADET GROUP BY GRUPKODU, BRANCH ORDER BY GRUPKODU, BRANCH
                            FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N''), N'-');
    SET @DURUM = CASE WHEN @XN = 0 AND @XN2 = 0 THEN 'GECTI'
                      WHEN @XN2 = 0 THEN 'UYARI'
                      WHEN -@XM2 <= @ONEMLILIK * @XM THEN 'UYARI' ELSE 'KALDI' END;
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03c', @DURUM,
        N'YARIMAMUL DsStok<0: ' + CAST(@XN AS nvarchar(10)) + N' unite satiri; ekim duzeyinde ' + CAST(@XN2 AS nvarchar(10)) + N' ekim toplam '
        + CAST(CAST(@XM2 AS decimal(18, 0)) AS nvarchar(30)) + N' adet (pozitif DsStok ' + CAST(CAST(@XM AS decimal(18, 0)) AS nvarchar(30)) + N' adetin %'
        + CAST(CAST(100.0 * -@XM2 / NULLIF(@XM, 0) AS decimal(9, 2)) AS nvarchar(20)) + N', esik %' + CAST(CAST(100 * @ONEMLILIK AS decimal(9, 2)) AS nvarchar(20))
        + N'); ' + @T1
        + CASE WHEN @KOD_SIMDI = N'ESKI' THEN N' NOT: sayim kodu ESKI (safha 2/4 sayim esitlemesi yok).' ELSE N'' END);
END TRY
BEGIN CATCH
    SET @HATA = N'calisma hatasi ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + LEFT(ERROR_MESSAGE(), 300);
    INSERT #SONUC (KOD, DURUM, ACIKLAMA)
    SELECT V.KOD, 'ATLA', @HATA FROM (VALUES ('K03c')) V(KOD)
    WHERE NOT EXISTS (SELECT 1 FROM #SONUC S WHERE S.KOD = V.KOD);
END CATCH

/* =====================================================================================
   K03d  Birim maliyet aykirilari (safha 2,4,5)
   ===================================================================================== */
IF @NEDEN_M <> N''
BEGIN
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03d', 'ATLA', @NEDEN_M);
END
ELSE
BEGIN TRY
    /* BM havuzu: bu ay (D=1) + onceki ay (D=0, varsa). Medyan referansi iki ayin havuzundan hesaplanir
       (kucuk gruplarda da yeterli ornek olsun); aykiri yalniz bu ayin ekimlerinde aranir. Havuzda
       @MIN_GRUP'tan az ekimi olan urun grubu referanssiz kalir (safha medyanina DUSULMEZ: marul/brokoli
       gibi ucuz urunler safha medyaniyla yanlis aykiri cikiyordu). */
    SELECT D.D, D.SAFHA, D.BRANCH, D.EKIMNO, D.ACTLINE, D.ITEMREF, D.M, D.T, D.T / D.M AS BM,
           ISNULL(I.STGRPCODE, N'(grupsuz)') AS GRUP
    INTO #BM
    FROM #DS D LEFT JOIN #IT I ON I.LOGICALREF = D.ITEMREF
    WHERE D.D >= 0 AND D.SAFHA IN (2, 4, 5) AND D.M >= @SIFIR_ADET AND D.T > 0;

    SELECT DISTINCT B.SAFHA, B.GRUP,
           COUNT(*) OVER (PARTITION BY B.SAFHA, B.GRUP) AS N,
           PERCENTILE_CONT(0.5) WITHIN GROUP (ORDER BY B.BM) OVER (PARTITION BY B.SAFHA, B.GRUP) AS MED
    INTO #GM FROM #BM B;

    SELECT B.*, G.MED AS REF, G.N AS GRUP_N
    INTO #AYK
    FROM #BM B JOIN #GM G ON G.SAFHA = B.SAFHA AND G.GRUP = B.GRUP
    WHERE B.D = 1 AND G.N >= @MIN_GRUP AND G.MED > 0
      AND (B.BM > @AYKIRI_KAT * G.MED OR B.BM < G.MED / @AYKIRI_KAT);

    PRINT '';
    PRINT '=== K03d Birim maliyet aykirilari (BM = 515 tutar / 15 miktar; referans = safha+urun grubu medyani, bu ay+onceki ay havuzu) ===';
    SELECT B.SAFHA, COUNT(*) AS EKIM,
           SUM(CASE WHEN G.N >= @MIN_GRUP THEN 1 ELSE 0 END) AS REFERANSLI_EKIM,
           SUM(CASE WHEN G.N >= @MIN_GRUP THEN 0 ELSE 1 END) AS REFERANSSIZ_EKIM,
           (SELECT COUNT(*) FROM #GM G2 WHERE G2.SAFHA = B.SAFHA AND G2.N >= @MIN_GRUP) AS REFERANSLI_GRUP,
           (SELECT COUNT(*) FROM #AYK A WHERE A.SAFHA = B.SAFHA AND A.BM > A.REF) AS UST_AYKIRI,
           (SELECT COUNT(*) FROM #AYK A WHERE A.SAFHA = B.SAFHA AND A.BM < A.REF) AS ALT_AYKIRI,
           (SELECT CAST(ISNULL(SUM(ABS(A.T - A.REF * A.M)), 0) AS decimal(18, 0)) FROM #AYK A WHERE A.SAFHA = B.SAFHA) AS ETKI_TL
    FROM #BM B JOIN #GM G ON G.SAFHA = B.SAFHA AND G.GRUP = B.GRUP
    WHERE B.D = 1
    GROUP BY B.SAFHA ORDER BY B.SAFHA;

    PRINT '--- K03d En buyuk 20 aykiri ekim (etki = |tutar - referans BM x miktar|) ---';
    SELECT TOP 20 A.SAFHA, CASE A.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(A.BRANCH AS varchar(10)) END AS ISYERI,
           A.EKIMNO, A.ACTLINE, A.GRUP AS URUN_GRUBU, I.NAME AS KALEM_ADI,
           CAST(A.M AS decimal(18, 0)) AS DS_MIKTAR, CAST(A.T AS decimal(18, 0)) AS DS_TUTAR,
           CAST(A.BM AS decimal(18, 3)) AS BM, CAST(A.REF AS decimal(18, 3)) AS REF_BM, A.GRUP_N,
           CAST(A.BM / A.REF AS decimal(18, 2)) AS KAT, CAST(ABS(A.T - A.REF * A.M) AS decimal(18, 0)) AS ETKI_TL
    FROM #AYK A LEFT JOIN #IT I ON I.LOGICALREF = A.ITEMREF
    ORDER BY ABS(A.T - A.REF * A.M) DESC;

    SELECT @XN = COUNT(*), @XN2 = SUM(CASE WHEN BM > REF THEN 1 ELSE 0 END), @XE = ISNULL(SUM(ABS(T - REF * M)), 0) FROM #AYK;
    SET @XN2 = ISNULL(@XN2, 0);
    SELECT @XM = COUNT(*), @XM2 = SUM(CASE WHEN G.N >= @MIN_GRUP THEN 0 ELSE 1 END)
    FROM #BM B JOIN #GM G ON G.SAFHA = B.SAFHA AND G.GRUP = B.GRUP WHERE B.D = 1;
    SET @DURUM = CASE WHEN @XN = 0 THEN 'GECTI' WHEN @XE <= @ONEMLILIK * @REF_T245 THEN 'UYARI' ELSE 'KALDI' END;
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03d', @DURUM,
        N'BM aykiri (10 kat): ' + CAST(@XN AS nvarchar(10)) + N' ekim (' + CAST(@XN2 AS nvarchar(10)) + N' ust, '
        + CAST(@XN - @XN2 AS nvarchar(10)) + N' alt) / ' + CAST(CAST(@XM AS int) AS nvarchar(10)) + N' ekim ('
        + CAST(CAST(ISNULL(@XM2, 0) AS int) AS nvarchar(10)) + N' referanssiz); etki '
        + CAST(CAST(@XE AS decimal(18, 0)) AS nvarchar(30)) + N' TL (safha 2/4/5 DS degeri ' + CAST(CAST(@REF_T245 AS decimal(18, 0)) AS nvarchar(30))
        + N' TL nin %' + CAST(CAST(100.0 * @XE / NULLIF(@REF_T245, 0) AS decimal(9, 2)) AS nvarchar(20)) + N', esik %'
        + CAST(CAST(100 * @ONEMLILIK AS decimal(9, 2)) AS nvarchar(20)) + N')'
        /* medyan havuzunda onceki ay da var: sayim kodu iki ayda farkliysa referans bundan etkilenir */
        + CASE WHEN @NEDEN_P = N'' THEN @KOD_NOT ELSE N'' END);
END TRY
BEGIN CATCH
    SET @HATA = N'calisma hatasi ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + LEFT(ERROR_MESSAGE(), 300);
    INSERT #SONUC (KOD, DURUM, ACIKLAMA)
    SELECT V.KOD, 'ATLA', @HATA FROM (VALUES ('K03d')) V(KOD)
    WHERE NOT EXISTS (SELECT 1 FROM #SONUC S WHERE S.KOD = V.KOD);
END CATCH

/* =====================================================================================
   K03e  Onceki aya gore safha ortalama birim maliyet degisimi
   ===================================================================================== */
IF @NEDEN_M <> N'' OR @NEDEN_P <> N''
BEGIN
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03e', 'ATLA', CASE WHEN @NEDEN_M <> N'' THEN @NEDEN_M ELSE @NEDEN_P END);
END
ELSE
BEGIN TRY
    SELECT ISNULL(C.SAFHA, P.SAFHA) AS SAFHA, ISNULL(C.BRANCH, P.BRANCH) AS BRANCH,
           P.N AS ONCEKI_EKIM, P.M AS ONCEKI_M, P.T / NULLIF(P.M, 0) AS ONCEKI_BM,
           C.N AS BU_EKIM, C.M AS BU_M, C.T / NULLIF(C.M, 0) AS BU_BM,
           CASE WHEN ISNULL(C.M, 0) >= @MIN_HACIM AND ISNULL(P.M, 0) >= @MIN_HACIM AND P.T > 0
                THEN (C.T / C.M) / (P.T / P.M) END AS ORAN
    INTO #KAR
    FROM (SELECT * FROM #ORT WHERE D = 1 AND SAFHA IN (2, 4, 5)) C
    FULL JOIN (SELECT * FROM #ORT WHERE D = 0 AND SAFHA IN (2, 4, 5)) P ON P.SAFHA = C.SAFHA AND P.BRANCH = C.BRANCH;

    PRINT '';
    PRINT '=== K03e Safha+isyeri ortalama DS birim maliyeti: onceki ay -> bu ay (miktar>=1 ve tutar>0 ekimler) ===';
    SELECT K.SAFHA, CASE K.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE CAST(K.BRANCH AS varchar(10)) END AS ISYERI,
           K.ONCEKI_EKIM, CAST(K.ONCEKI_M AS decimal(18, 0)) AS ONCEKI_MIKTAR, CAST(K.ONCEKI_BM AS decimal(18, 3)) AS ONCEKI_BM,
           K.BU_EKIM, CAST(K.BU_M AS decimal(18, 0)) AS BU_MIKTAR, CAST(K.BU_BM AS decimal(18, 3)) AS BU_BM,
           CAST(K.ORAN AS decimal(9, 3)) AS ORAN,
           CASE WHEN K.ORAN IS NULL THEN 'AZ_HACIM'
                WHEN K.ORAN > @DEG_KALDI OR K.ORAN < 1 / @DEG_KALDI THEN 'KALDI'
                WHEN K.ORAN > @DEG_UYARI OR K.ORAN < 1 / @DEG_UYARI THEN 'UYARI' ELSE 'NORMAL' END AS DEGERLENDIRME
    FROM #KAR K ORDER BY K.SAFHA, K.BRANCH;

    PRINT '--- K03e Bilgi: urun grubu bazinda en cok degisen 15 (iki ayda da >=5000 adet; kurala girmez) ---';
    SELECT TOP 15 G.SAFHA, G.GRUP AS URUN_GRUBU,
           CAST(G.PM AS decimal(18, 0)) AS ONCEKI_MIKTAR, CAST(G.PT / G.PM AS decimal(18, 3)) AS ONCEKI_BM,
           CAST(G.CM AS decimal(18, 0)) AS BU_MIKTAR, CAST(G.CT / G.CM AS decimal(18, 3)) AS BU_BM,
           CAST(G.ORAN AS decimal(9, 3)) AS ORAN
    FROM (SELECT Z.*, CASE WHEN Z.CM > 0 AND Z.PM > 0 AND Z.CT > 0 AND Z.PT > 0 THEN (Z.CT / Z.CM) / (Z.PT / Z.PM) ELSE 1 END AS ORAN
          FROM (SELECT D.SAFHA, ISNULL(I.STGRPCODE, N'(grupsuz)') AS GRUP,
                       SUM(CASE WHEN D.D = 1 THEN D.M ELSE 0 END) AS CM, SUM(CASE WHEN D.D = 1 THEN D.T ELSE 0 END) AS CT,
                       SUM(CASE WHEN D.D = 0 THEN D.M ELSE 0 END) AS PM, SUM(CASE WHEN D.D = 0 THEN D.T ELSE 0 END) AS PT
                FROM #DS D LEFT JOIN #IT I ON I.LOGICALREF = D.ITEMREF
                WHERE D.D >= 0 AND D.SAFHA IN (2, 4, 5) AND D.M >= @SIFIR_ADET AND D.T > 0
                GROUP BY D.SAFHA, ISNULL(I.STGRPCODE, N'(grupsuz)')) Z) G
    WHERE G.CM >= 5000 AND G.PM >= 5000 AND G.PT > 0 AND G.CT > 0
    ORDER BY ABS(LOG(CASE WHEN G.ORAN > 0 THEN G.ORAN ELSE 1 END)) DESC;

    SELECT @XN  = SUM(CASE WHEN ORAN IS NOT NULL THEN 1 ELSE 0 END),
           @XN2 = SUM(CASE WHEN ORAN > @DEG_KALDI OR ORAN < 1 / @DEG_KALDI THEN 1 ELSE 0 END),
           @XE  = SUM(CASE WHEN ORAN > @DEG_UYARI OR ORAN < 1 / @DEG_UYARI THEN 1 ELSE 0 END)
    FROM #KAR;
    SET @XN = ISNULL(@XN, 0); SET @XN2 = ISNULL(@XN2, 0); SET @XE = ISNULL(@XE, 0);
    SET @T1 = ISNULL(STUFF((SELECT N', s' + CAST(SAFHA AS nvarchar(5)) + CASE BRANCH WHEN 0 THEN N'/M ' WHEN 50 THEN N'/A ' ELSE N'/' + CAST(BRANCH AS nvarchar(5)) + N' ' END
                                   + CAST(CAST(ONCEKI_BM AS decimal(18, 2)) AS nvarchar(30)) + N'->' + CAST(CAST(BU_BM AS decimal(18, 2)) AS nvarchar(30))
                                   + N' (x' + CAST(CAST(ORAN AS decimal(9, 2)) AS nvarchar(20)) + N')'
                            FROM #KAR WHERE ORAN IS NOT NULL ORDER BY SAFHA, BRANCH
                            FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 2, N''), N'-');
    SET @DURUM = CASE WHEN @XN = 0 THEN 'ATLA' WHEN @XN2 > 0 THEN 'KALDI' WHEN @XE > 0 THEN 'UYARI' ELSE 'GECTI' END;
    INSERT #SONUC (KOD, DURUM, ACIKLAMA) VALUES ('K03e', @DURUM,
        CASE WHEN @XN = 0 THEN N'karsilastirilabilir safha/isyeri yok (iki ayda da >= ' + CAST(CAST(@MIN_HACIM AS int) AS nvarchar(10)) + N' adet gerekli)'
             ELSE N'safha ort. BM degisimi (UYARI x' + CAST(CAST(@DEG_UYARI AS decimal(9, 2)) AS nvarchar(10)) + N', KALDI x'
                  + CAST(CAST(@DEG_KALDI AS decimal(9, 2)) AS nvarchar(10)) + N'): ' + @T1 END
        + @KOD_NOT);
END TRY
BEGIN CATCH
    SET @HATA = N'calisma hatasi ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + LEFT(ERROR_MESSAGE(), 300);
    INSERT #SONUC (KOD, DURUM, ACIKLAMA)
    SELECT V.KOD, 'ATLA', @HATA FROM (VALUES ('K03e')) V(KOD)
    WHERE NOT EXISTS (SELECT 1 FROM #SONUC S WHERE S.KOD = V.KOD);
END CATCH

/* =====================================================================================
   SONUC  (aktif hesaplama varsa ara sonuc olarak ATLA'ya cevrilir)
   ===================================================================================== */
IF @AKTIF > 0
    UPDATE #SONUC
       SET ACIKLAMA = N'donem uzerinde aktif hesaplama var (' + CAST(@AKTIF AS nvarchar(10)) + N' sorgu), ara sonuc ' + DURUM + N': ' + ACIKLAMA,
           DURUM = 'ATLA'
     WHERE DURUM <> 'ATLA';

PRINT '';
PRINT '=== SONUC ===';
SELECT N'SONUC|' + KOD + N'|' + DURUM + N'|' + REPLACE(REPLACE(REPLACE(ACIKLAMA, N'|', N'/'), CHAR(13), N' '), CHAR(10), N' ') AS SONUC
FROM #SONUC ORDER BY SIRA;
