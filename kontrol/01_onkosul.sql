/* ============================================================================
   01_onkosul.sql   --  K01: On kosul, yukleme ve kod surumu
   ----------------------------------------------------------------------------
   SALT-OKUNUR. Yalnizca SELECT (+ #gecici tablolar). Gercek tabloya yazma, DDL,
   ML_/sp_ prosedur cagrisi YOKTUR; dinamik SQL yalnizca sp_executesql ile kendi
   SELECT'lerini calistirir.

   Calistirma (parametreler sqlcmd -v ile):
     sqlcmd -S "<sunucu>" -U sa -P "<ortamdan>" -d MALIYET -C -l 30 -W -s "|" -f 65001
            -v AY="2026-09-01" VER="03" -i kontrol\01_onkosul.sql
     AY  = donemin ilk gunu (YYYY-MM-01)   VER = 01 / 02 / 03 (asil kullanilan 03)
   Dosya bilerek saf ASCII yazildi: ozel harfli kolon adlari ([Sayim], [Unite Kodu],
   [Cimlenme Cop] ...) ve Excel "Sera" aramalari NCHAR() ile kurulur; donem adi
   (Eylul-2026 vb.) ML_005_PERIOD'dan okunur, ciktiya ASCII'ye cevrilerek yazilir.
   Sure: birkac saniye (MALIYETHESAP tek gecis, SEEDACT'a hic dokunulmaz).

   CIKTI: PRINT bolum basliklari + tablolar + EN SONDA "SONUC|<kod>|<durum>|<aciklama>"
   satirlari (durum: GECTI / UYARI / KALDI / ATLA). En son satir K01 genel ozetidir.

   CALISMA SIRASI (dogru akis):
     Unite veri Exceli (UNITE_VERI_<donem> + ICMAL_PERIOD)  -> Gider dagitimi
     (ML_005_MALIYETDAGITIMGECICI_<donem>)  -> Sayim Exceli (AYSONU_<YYAA> + FT_005_ENUM)
     -> Hazirlik (DEVREDENDONEMBASINSERT ... YARIMAMULDONEMBASI_SAYIM ...
        MALIYETINSERT_EKIMHANE_HIZLI, MALIYETHESAP_OPERASYON)
     -> Maliyet (son adim "donem sonu": DONEMSONUHESAPLAMA proseduru o an olusturulur,
        sonra TRCODE 15/515 yazilir, ardindan CIMLENMETUTARDAGITIM calisir).
   Nesnelerin create_date'i adimin calistigi ani verir (her adim DROP+CREATE yapar).

   KONTROLLER VE GECME KURALLARI
   K01a1 SIRA      : yukaridaki sira bozulmamis olmali.
           KALDI : hazirlik nesneleri yok; sayim (AYSONU/ENUM) hazirliktan SONRA
                   yuklenmis; gider dagitimi hazirliktan SONRA calismis; maliyetin
                   donem sonu adimi yok/hazirliktan eski ve calisan maliyet yok.
           UYARI : unite verisi gider dagitimindan SONRA yuklenmis; dagitim tablosu
                   yok; maliyet hazirliktan sonra henuz bitmemis AMA uygulama su an
                   calisiyor (bitince tekrar calistir).
           GECTI : aksi halde (aciklamada adim saatleri).
   K01a2 TAZELIK   : son maliyet (yoksa hazirlik) son 24 saat icinde mi.
           GECTI : evet   UYARI : hayir (eski donem kontrol ediliyorsa normaldir).
   K01a3 ONCEKI    : onceki donemin maliyeti tamam (DONEMSONUHESAPLAMA var, TRCODE 15
                     satiri var) ve bu donemin hazirligindan (DEVREDENDONEMBASINSERT)
                     ONCE bitmis mi. Degilse donem basi eski/bos olabilir.
           GECTI : evet   UYARI : hayir
   K01b1 SAYIM_PROC   : ML_005_<VER>_YARIMAMULDONEMBASI_SAYIM_<donem> tanimi
                        '#SAYIMKAPSAM' iceriyor mu (2026-10-08 duzeltmesi).
           GECTI : YENI   KALDI : ESKI (eski exe ile hazirlik) veya YOK.  ATLA : VER<>03
   K01b2 EKIMHANE_PROC: ML_005_<VER>_MALIYETINSERT_EKIMHANE_HIZLI_<donem> tanimi
                        'NULLIF(YARIMAMUL_KATSAYI' iceriyor mu.
           GECTI : YENI   KALDI : ESKI veya YOK
   K01b3 ENUM_PROC    : sp_ML_005_INSERT_ENUM_FROM_EXCEL_<YYAA> tanimi 'GRAFTTABLE GT'
                        iceriyor mu (Sayim Yukle asi yatagi masa duzeltmesi).
           GECTI : YENI   UYARI : ESKI veya YOK (asil sonuc K01d1'dedir: ENUM elle
                   duzeltilmis olabilir)
   K01b4 KOD_20261009 : 2026-10-09 duzeltmeleri (D1/D2/D3) isaretleri.
                        D3: SAYIM proc tanimi 'GRUPKODU = 5 AND (' iceriyor mu (Satis=-1
                            yamasi yalniz safha 5; #SAYIMKAPSAM 10-08 exe'de de var, ayirt etmez).
                        D2: ML_005_<VER>_SAYIMDUZELTME_<donem> var, olusma >= DONEMSONUHESAPLAMA
                            olusma ve DONEMSONU tanimi '515, 590' iceriyor mu.
                        D1 (sezgisel, yalniz VER=03): safha 2/4'te 11 ve 12 satiri olan
                            anahtarlarda MIN(LOGICAREF 11) < MIN(LOGICAREF 12) mi (11 artik 12
                            sarfindan once yazilir; eski sira: Eylul-2026 76/76 anahtar 11 sonra).
           KALDI : D3 ESKI/YOK (VER=03) veya D2 ESKI (maliyet 10-09 oncesi exe ile)
           UYARI : D2 BEKLE (maliyet DS adimi yok) veya tum anahtarlarda eski sira (D1)
           GECTI : aksi halde
   K01c1 AYSONU       : AYSONU_<YYAA> var ve dolu mu (satir/toplam sayim bilgi olarak).
           GECTI : var ve satir > 0   KALDI : yok/bos (VER=03)   UYARI : yok/bos (VER<>03)
   K01c2 ENUM_AKTARIM : FT_005_ENUM (TYPE=2, NR=YYAA) tipe gore AYSONU ile ayni mi.
                        Tip eslemesi Sayim Yukle prosedurundeki gibidir:
                        SERA (Sera NOT LIKE '%ASI YAT%' AND NOT LIKE '%CIMLEN%') -> TRCODE 2/12,
                        ASI  (Sera LIKE '%ASI YAT%') -> TRCODE 11, CIM (LIKE '%cim%') -> TRCODE 1.
           GECTI : her tipte satir ve toplam esit
           UYARI : toplamlar esit, satir sayisi farkli veya beklenmeyen TRCODE var
           KALDI : herhangi bir tipte toplam farki > 0,5 adet; ENUM bos; ENUM aktarimi
                   AYSONU yuklemesinden eski (prosedur hata verip yarim kalmis)
   K01c3 ESLESMEYEN   : ENUM'da MASAREF veya BRANCH bos satir (Excel'deki sera/masa/oda
                        adi Fitap'ta bulunamamis -> bu sayim maliyete hic girmez).
           GECTI : 0 satir   UYARI : > 0 satir (adet ve toplam verilir)
   K01d1 ADANA_ASI    : ENUM TRCODE 11 (asi yatagi) BRANCH=50 olup masasi
                        (FT_005_GRAFTTABLE.BRANCH) 50 olmayan veya bulunamayan satir.
           GECTI : 0   KALDI : > 0 (Adana asi sayimi Merkez masasina yazilmis)
   K01d2 TERS_ESLEME  : ENUM TRCODE 11 BRANCH=0 olup masasi Adana (50) olan veya
                        masasi bulunamayan satir.   GECTI : 0   UYARI : > 0
   K01e1 UNITE_VERI   : UNITE_VERI_<donem> var ve [Hizmet Miktar]<>0 satiri var mi.
           GECTI : evet   KALDI : tablo yok veya dolu satir yok
   K01e2 ICMAL        : ML_005_ICMAL_PERIOD bu donem icin dolu mu ve
                        ICMAL_PERIOD_DETAY (AUTOINSERT bos/0) toplami = UNITE_VERI toplami mi.
           GECTI : dolu ve fark <= 0,01   UYARI : fark > 0,01   KALDI : ICMAL bos
   K01e3 HEDEF_UNITE  : ICMAL_PERIOD_DETAY'da EMCENTERREF bos satir ([Hedef Unite Kodu]
                        Logo LG_005_EMCENTER'da yok -> bu hizmet payi dagitilamaz).
           GECTI : 0 satir, veya eksik hedef kodlarinin HEPSI onceki ayin UNITE_VERI'sinde
                   de eksikti (bilinen; ornek B1A011 -> B1A014, B3F004..7, B2P014)
           UYARI : onceki ayda olmayan YENI eksik hedef kodu var veya onceki ay
                   UNITE_VERI tablosu yok (karsilastirilamadi)
   K01f1 DS_SATIRLARI : MALIYETHESAP'ta TRCODE 15 ve 515 var, donem sonu adimi
                        hazirliktan yeni ve su an calisan maliyet sorgusu yok.
           GECTI : evet   UYARI : satirlar var/yok ama maliyet su an calisiyor
           KALDI : TRCODE 15 veya 515 yok ve calisan maliyet yok / tablo yok
   K01f2 ARA_SAFHA    : YARIMAMUL_MIKTAR'da safha 2/4 [Cimlenme Cop]<>0 (sayim farki)
                        olan her safha icin MALIYETHESAP'ta SAFHA 2/4 TRCODE 11 ve 511
                        satiri var mi (yeni adim "maliyet_arasafha_sayim").
           GECTI : var (veya fark yok)   ATLA : VER<>03 veya SAYIM_PROC eski (eski kod,
                   ornek Agustos-2026: ara safha esitlemesi yoktu)
           UYARI : eksik ama maliyet bitmemis/calisiyor   KALDI : eksik ve maliyet bitmis
   K01f3 CALISMA      : MALIYET veritabaninda su an calisan ya da son 2 dk icinde sorgu
                        calistirmis uygulama oturumu (SQLCMD/SSMS ve BACKUP haric) var mi;
                        MALIYETHESAP son 2 dk icinde yazilmis mi (index_usage_stats).
           GECTI : yok   UYARI : var (hesaplama devam ediyor olabilir; bitince tekrar)
   K01g1 SAYIM_LOG    : ML_005_<VER>_SAYIM_LOG_<donem> var mi; satir/STATUS ozeti.
                        (Mevcut kod tabloyu olusturur ama yazmaz; 0 satir normaldir.)
           GECTI : var, 0 satir   UYARI : yok veya satir var (incele)   ATLA : VER<>03
   K01g2 SAYIM_ERROR  : ML_005_<VER>_YARIMAMUL_MIKTAR_ERROR_<donem>: Stok=Uretim=Transfer=0
                        oldugu icin Satis/Cop/Cimlenme Cop'u sifirlanan satirlar
                        (sayimda olup kitapta karsiligi olmayan ekimler -> fark maliyete
                        girmez). GECTI : 0 satir   UYARI : > 0 satir   ATLA : VER<>03
   K01   (ozet)      : en kotu durum (KALDI > UYARI > GECTI; ATLA sayilmaz).
   ============================================================================ */
SET NOCOUNT ON;
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
SET LOCK_TIMEOUT 5000;
/* sa'nin varsayilan veritabani master: -d MALIYET unutulursa sys.objects / OBJECT_DEFINITION
   yanlis veritabanina bakar ve sahte KALDI/NULL satir uretir. Bu yuzden baglam burada sabitlenir. */
USE MALIYET;

DECLARE @ayTxt varchar(20) = '$(AY)', @verTxt varchar(10) = '$(VER)';
DECLARE @ay date = TRY_CONVERT(date, @ayTxt, 120);
DECLARE @ver nvarchar(2) = CASE WHEN @verTxt IN ('01','02','03') THEN @verTxt END;
DECLARE @donem nvarchar(30), @donemA varchar(40), @periodref int, @onceki nvarchar(30), @oncekiA varchar(40), @nr int;
DECLARE @sql nvarchar(max), @s varchar(6), @m nvarchar(1000), @simdi datetime = GETDATE();

IF OBJECT_ID('tempdb..#sonuc') IS NOT NULL DROP TABLE #sonuc;
CREATE TABLE #sonuc (sira int IDENTITY(1,1), kod varchar(10), durum varchar(6), aciklama nvarchar(1000));

IF DB_NAME() <> 'MALIYET'
BEGIN
  PRINT 'UYARI: MALIYET veritabaninda calistirilmali (sqlcmd -d MALIYET). Su anki: ' + DB_NAME();
END

IF @ay IS NOT NULL
  SELECT TOP 1 @donem = KOD, @periodref = LOGICALREF FROM MALIYET.dbo.ML_005_PERIOD WHERE TARIH1 = @ay ORDER BY LOGICALREF DESC;
IF @ay IS NOT NULL
  SELECT TOP 1 @onceki = KOD FROM MALIYET.dbo.ML_005_PERIOD WHERE TARIH1 = DATEADD(month, -1, @ay) ORDER BY LOGICALREF DESC;
SET @nr = (YEAR(@ay) % 100) * 100 + MONTH(@ay);

/* ASCII'ye cevirme (Turkce harfler) - yalnizca cikti metni icin */
SET @donemA = CAST(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
      CAST(ISNULL(@donem, N'?') AS nvarchar(60)) COLLATE Latin1_General_BIN,
      NCHAR(199),N'C'),NCHAR(231),N'c'),NCHAR(286),N'G'),NCHAR(287),N'g'),NCHAR(304),N'I'),NCHAR(305),N'i'),
      NCHAR(214),N'O'),NCHAR(246),N'o'),NCHAR(350),N'S'),NCHAR(351),N's'),NCHAR(220),N'U'),NCHAR(252),N'u') AS varchar(40));
SET @oncekiA = CAST(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
      CAST(ISNULL(@onceki, N'?') AS nvarchar(60)) COLLATE Latin1_General_BIN,
      NCHAR(199),N'C'),NCHAR(231),N'c'),NCHAR(286),N'G'),NCHAR(287),N'g'),NCHAR(304),N'I'),NCHAR(305),N'i'),
      NCHAR(214),N'O'),NCHAR(246),N'o'),NCHAR(350),N'S'),NCHAR(351),N's'),NCHAR(220),N'U'),NCHAR(252),N'u') AS varchar(40));

PRINT '=== K01 ON KOSUL / YUKLEME / KOD SURUMU ===';
PRINT 'Parametre AY=' + ISNULL(@ayTxt,'?') + '  VER=' + ISNULL(@verTxt,'?') + '  donem=' + @donemA
    + '  sayim no=' + ISNULL(CAST(@nr AS varchar(10)),'?') + '  onceki donem=' + @oncekiA
    + '  kontrol zamani=' + CONVERT(varchar(19), @simdi, 120);

IF @ay IS NULL OR @ver IS NULL OR @donem IS NULL
BEGIN
  SET @m = CASE WHEN @ay IS NULL THEN N'AY parametresi gecersiz: ' + ISNULL(@ayTxt,'')
                WHEN @ver IS NULL THEN N'VER parametresi gecersiz (01/02/03): ' + ISNULL(@verTxt,'')
                ELSE N'ML_005_PERIOD icinde TARIH1=' + @ayTxt + N' donemi yok' END;
  INSERT #sonuc (kod, durum, aciklama)
  SELECT k, 'ATLA', @m FROM (VALUES ('K01a1'),('K01a2'),('K01a3'),('K01b1'),('K01b2'),('K01b3'),('K01b4'),('K01c1'),('K01c2'),('K01c3'),
                                    ('K01d1'),('K01d2'),('K01e1'),('K01e2'),('K01e3'),('K01f1'),('K01f2'),('K01f3'),('K01g1'),('K01g2')) v(k);
  GOTO SONUC_YAZ;
END

/* ---------------- Nesne adlari ---------------- */
DECLARE @pfx nvarchar(20) = N'ML_005_' + @ver + N'_';
DECLARE @nUV  sysname = N'UNITE_VERI_' + @donem,
        @nDAG sysname = N'ML_005_MALIYETDAGITIMGECICI_' + @donem,
        @nAY  sysname = N'AYSONU_' + CAST(@nr AS nvarchar(10)),
        @nENP sysname = N'sp_ML_005_INSERT_ENUM_FROM_EXCEL_' + CAST(@nr AS nvarchar(10)),
        @nDEV sysname = @pfx + N'DEVREDENDONEMBASINSERT_' + @donem,
        @nMH  sysname = @pfx + N'MALIYETHESAP_' + @donem,
        @nYM  sysname = @pfx + N'YARIMAMUL_MIKTAR_' + @donem,
        @nSAY sysname = @pfx + N'YARIMAMULDONEMBASI_SAYIM_' + @donem,
        @nEKH sysname = @pfx + N'MALIYETINSERT_EKIMHANE_HIZLI_' + @donem,
        @nOPR sysname = @pfx + N'MALIYETHESAP_OPERASYON_' + @donem,
        @nOPT sysname = @pfx + N'MALIYETHESAP_OPERASYON_TEMP_' + @donem,
        @nDS  sysname = @pfx + N'DONEMSONUHESAPLAMA_' + @donem,
        @nLOG sysname = @pfx + N'SAYIM_LOG_' + @donem,
        @nERR sysname = @pfx + N'YARIMAMUL_MIKTAR_ERROR_' + @donem,
        @nDSo sysname = @pfx + N'DONEMSONUHESAPLAMA_' + ISNULL(@onceki, N'?'),
        @nMHo sysname = @pfx + N'MALIYETHESAP_' + ISNULL(@onceki, N'?');

/* Ozel harfli kolon adlari ve Excel "Sera" aramalari (NCHAR ile) */
DECLARE @cSayim nvarchar(30) = QUOTENAME(N'Say' + NCHAR(305) + N'm'),                              -- [Sayim]
        @cUnite nvarchar(30) = QUOTENAME(NCHAR(220) + N'nite Kodu'),                               -- [Unite Kodu]
        @cCC    nvarchar(30) = QUOTENAME(NCHAR(199) + N'imlenme ' + NCHAR(199) + NCHAR(246) + N'p'), -- [Cimlenme Cop]
        @cCop   nvarchar(30) = QUOTENAME(NCHAR(199) + NCHAR(246) + N'p'),                          -- [Cop]
        @cSatis nvarchar(30) = QUOTENAME(N'Sat' + NCHAR(305) + NCHAR(351)),                        -- [Satis]
        @lAsi    nvarchar(40) = N'%A' + NCHAR(350) + N'I YAT%',                                    -- '%ASI YAT%'
        @lCimlen nvarchar(40) = N'%' + NCHAR(199) + NCHAR(304) + N'MLEN%',                         -- '%CIMLEN%'
        @lCim    nvarchar(40) = N'%' + NCHAR(231) + N'im%';                                        -- '%cim%'

/* ---------------- Calisan maliyet oturumu (K01a1, K01f*) ---------------- */
DECLARE @calisan int = 0, @yakin int = 0, @aktifMsg nvarchar(400) = N'', @mhSonYazma datetime, @aktifHata nvarchar(400);
IF OBJECT_ID('tempdb..#aktif') IS NOT NULL DROP TABLE #aktif;
CREATE TABLE #aktif (session_id int, host nvarchar(128), program nvarchar(60), durum nvarchar(30), komut nvarchar(32),
                     bosta_sn int, calisiyor bit, son_sorgu nvarchar(400));
BEGIN TRY
  INSERT #aktif (session_id, host, program, durum, komut, bosta_sn, calisiyor, son_sorgu)
  SELECT s.session_id, s.host_name, LEFT(s.program_name, 60), ISNULL(r.status, s.status), r.command,
         DATEDIFF(second, s.last_request_end_time, GETDATE()),
         CASE WHEN r.session_id IS NOT NULL THEN 1 ELSE 0 END,
         LEFT(REPLACE(REPLACE(REPLACE(LTRIM(CAST(t.text AS nvarchar(max))), CHAR(13), ' '), CHAR(10), ' '), CHAR(9), ' '), 400)
  FROM sys.dm_exec_sessions s
  LEFT JOIN sys.dm_exec_requests r ON r.session_id = s.session_id
  LEFT JOIN sys.dm_exec_connections c ON c.session_id = s.session_id AND c.parent_connection_id IS NULL
  OUTER APPLY sys.dm_exec_sql_text(COALESCE(r.sql_handle, c.most_recent_sql_handle)) t
  WHERE s.is_user_process = 1 AND s.session_id <> @@SPID AND s.database_id = DB_ID('MALIYET')
    AND ISNULL(s.program_name, '') NOT LIKE 'SQLCMD%' AND ISNULL(s.program_name, '') NOT LIKE '%Management Studio%'
    AND (r.session_id IS NOT NULL OR s.last_request_end_time >= DATEADD(second, -120, GETDATE()))
    AND ISNULL(r.command, '') NOT LIKE 'BACKUP%' AND ISNULL(LTRIM(CAST(t.text AS nvarchar(max))), '') NOT LIKE 'BACKUP%';

  SELECT @calisan = ISNULL(SUM(CASE WHEN calisiyor = 1 THEN 1 ELSE 0 END), 0),
         @yakin   = ISNULL(SUM(CASE WHEN calisiyor = 0 THEN 1 ELSE 0 END), 0) FROM #aktif;

  SELECT @mhSonYazma = MAX(u.last_user_update)
  FROM sys.dm_db_index_usage_stats u
  WHERE u.database_id = DB_ID('MALIYET') AND u.object_id = OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nMH));
END TRY
BEGIN CATCH
  SET @aktifHata = N'oturum bilgisi okunamadi: ' + ERROR_MESSAGE();
END CATCH
IF @mhSonYazma >= DATEADD(second, -120, @simdi) SET @yakin = @yakin + 1;
SET @aktifMsg = CASE WHEN @calisan + @yakin = 0 THEN N''
                     ELSE N'calisan sorgu=' + CAST(@calisan AS nvarchar(10)) + N', son 2 dk aktif oturum/yazma=' + CAST(@yakin AS nvarchar(10))
                          + ISNULL(N', MALIYETHESAP son yazma ' + CONVERT(nvarchar(19), @mhSonYazma, 120), N'') END;

/* =====================================================================
   (a) Olusma saatleri ve sira
   ===================================================================== */
DECLARE @tUV datetime, @tDAG datetime, @tAY datetime, @tENUM datetime, @tDEV datetime, @tMH datetime, @tYM datetime,
        @tYMm datetime, @tSAY datetime, @tEKH datetime, @tOPR datetime, @tOPT datetime, @tDS datetime, @tDSo datetime,
        @tHazSon datetime, @tENP datetime, @enumSatir int = 0;
BEGIN TRY
  PRINT '';
  PRINT '=== (a) Adim olusma saatleri (create_date) ve sira ===';
  SELECT @tUV  = create_date FROM sys.objects WHERE name = @nUV  AND type = 'U';
  SELECT @tDAG = create_date FROM sys.objects WHERE name = @nDAG AND type = 'U';
  SELECT @tAY  = create_date FROM sys.objects WHERE name = @nAY  AND type = 'U';
  SELECT @tENP = create_date FROM sys.objects WHERE name = @nENP AND type = 'P';
  SELECT @tDEV = create_date FROM sys.objects WHERE name = @nDEV AND type = 'P';
  SELECT @tMH  = create_date FROM sys.objects WHERE name = @nMH  AND type = 'U';
  SELECT @tYM  = create_date, @tYMm = modify_date FROM sys.objects WHERE name = @nYM AND type = 'U';
  SELECT @tSAY = create_date FROM sys.objects WHERE name = @nSAY AND type = 'P';
  SELECT @tEKH = create_date FROM sys.objects WHERE name = @nEKH AND type = 'P';
  SELECT @tOPR = create_date FROM sys.objects WHERE name = @nOPR AND type = 'U';
  SELECT @tOPT = create_date FROM sys.objects WHERE name = @nOPT AND type = 'U';
  SELECT @tDS  = create_date FROM sys.objects WHERE name = @nDS  AND type = 'P';
  SELECT @tDSo = create_date FROM sys.objects WHERE name = @nDSo AND type = 'P';
  SELECT @tENUM = MAX(INSERTDATE), @enumSatir = COUNT(*) FROM FITAP_H.dbo.FT_005_ENUM WHERE TYPE = 2 AND NR = @nr;
  SELECT @tHazSon = MAX(x) FROM (VALUES (@tDEV), (@tMH), (@tYM), (@tYMm), (@tSAY), (@tEKH), (@tOPR), (@tOPT)) v(x);

  SELECT a.Sira, a.Adim, a.Nesne,
         ISNULL(CONVERT(varchar(19), a.Zaman, 120), 'YOK') AS Zaman,
         CASE WHEN a.Zaman IS NULL THEN '-' ELSE CAST(DATEDIFF(minute, a.Zaman, @simdi) AS varchar(12)) END AS Dk_once
  FROM (VALUES
     (1,  'Unite veri Exceli yuklendi',                       'UNITE_VERI_<donem>',                          @tUV),
     (2,  'Gider dagitimi calisti',                           'ML_005_MALIYETDAGITIMGECICI_<donem>',         @tDAG),
     (3,  'Sayim Exceli yuklendi',                            'AYSONU_' + CAST(@nr AS varchar(10)),          @tAY),
     (4,  'Sayim ENUM aktarimi (max INSERTDATE)',             'FITAP_H..FT_005_ENUM NR=' + CAST(@nr AS varchar(10)), @tENUM),
     (5,  'Hazirlik basladi (donem basi aktarimi)',           'ML_005_' + @ver + '_DEVREDENDONEMBASINSERT_<donem>', @tDEV),
     (6,  'Hazirlik: yarimamul miktar tablosu',               'ML_005_' + @ver + '_YARIMAMUL_MIKTAR_<donem>', @tYM),
     (7,  'Hazirlik: sayim esitleme proseduru',               'ML_005_' + @ver + '_YARIMAMULDONEMBASI_SAYIM_<donem>', @tSAY),
     (8,  'Hazirlik: ekimhane proseduru',                     'ML_005_' + @ver + '_MALIYETINSERT_EKIMHANE_HIZLI_<donem>', @tEKH),
     (9,  'Hazirlik bitti (son hazirlik nesnesi)',            '(max)',                                       @tHazSon),
     (10, 'Maliyet: donem sonu adimi basladi',                'ML_005_' + @ver + '_DONEMSONUHESAPLAMA_<donem>', @tDS),
     (11, 'Onceki donem: donem sonu adimi',                   'ML_005_' + @ver + '_DONEMSONUHESAPLAMA_' + @oncekiA, @tDSo)
  ) a(Sira, Adim, Nesne, Zaman)
  ORDER BY a.Sira;

  /* K01a1 SIRA */
  SET @s = 'GECTI'; SET @m = N'';
  IF @tDEV IS NULL OR @tYM IS NULL OR @tMH IS NULL
  BEGIN SET @s = 'KALDI'; SET @m = @m + N'; hazirlik nesneleri yok (DEVREDENDONEMBASINSERT/YARIMAMUL_MIKTAR/MALIYETHESAP)'; END
  IF @tAY IS NULL
  BEGIN IF @s <> 'KALDI' SET @s = 'UYARI'; SET @m = @m + N'; AYSONU_' + CAST(@nr AS nvarchar(10)) + N' yok (sayim sirasi kontrol edilemedi)'; END
  IF @ver = N'03' AND @tSAY IS NOT NULL AND (@tAY > @tSAY OR @tENUM > @tSAY)
  BEGIN SET @s = 'KALDI'; SET @m = @m + N'; sayim (AYSONU ' + ISNULL(CONVERT(nvarchar(16), @tAY, 120), N'YOK') + N' / ENUM ' + ISNULL(CONVERT(nvarchar(16), @tENUM, 120), N'BOS')
        + N') hazirliktan (SAYIM proc ' + CONVERT(nvarchar(16), @tSAY, 120) + N') SONRA yuklenmis -> hazirlik ve maliyet tekrar'; END
  IF @tDAG IS NULL
  BEGIN IF @s <> 'KALDI' SET @s = 'UYARI'; SET @m = @m + N'; gider dagitimi tablosu (MALIYETDAGITIMGECICI) yok'; END
  IF @tUV IS NOT NULL AND @tDAG IS NOT NULL AND @tUV > @tDAG
  BEGIN IF @s <> 'KALDI' SET @s = 'UYARI'; SET @m = @m + N'; unite verisi (' + CONVERT(nvarchar(16), @tUV, 120)
        + N') gider dagitimindan (' + CONVERT(nvarchar(16), @tDAG, 120) + N') SONRA yuklenmis -> dagitim tekrar gerekebilir'; END
  IF @tDAG IS NOT NULL AND ISNULL(@tOPR, @tHazSon) IS NOT NULL AND @tDAG > ISNULL(@tOPR, @tHazSon)
  BEGIN SET @s = 'KALDI'; SET @m = @m + N'; gider dagitimi (' + CONVERT(nvarchar(16), @tDAG, 120)
        + N') hazirliktan (' + CONVERT(nvarchar(16), ISNULL(@tOPR, @tHazSon), 120) + N') SONRA calismis -> hazirlik ve maliyet tekrar'; END
  IF @tHazSon IS NOT NULL AND (@tDS IS NULL OR @tDS < @tHazSon)
  BEGIN
    IF @calisan + @yakin > 0
    BEGIN IF @s <> 'KALDI' SET @s = 'UYARI'; SET @m = @m + N'; maliyet hazirliktan sonra henuz donem sonu adimina gelmemis ama uygulama calisiyor (' + @aktifMsg + N') - bitince tekrar calistir'; END
    ELSE
    BEGIN SET @s = 'KALDI'; SET @m = @m + N'; maliyet hazirliktan (' + CONVERT(nvarchar(16), @tHazSon, 120) + N') sonra calistirilmamis/tamamlanmamis (donem sonu adimi '
          + ISNULL(CONVERT(nvarchar(16), @tDS, 120), N'YOK') + N')'; END
  END
  INSERT #sonuc (kod, durum, aciklama) VALUES ('K01a1', @s,
    CASE WHEN @m = N'' THEN N'SIRA dogru: unite ' + ISNULL(CONVERT(nvarchar(16), @tUV, 120), N'-') + N' < dagitim ' + ISNULL(CONVERT(nvarchar(16), @tDAG, 120), N'-')
         + N' < sayim ' + ISNULL(CONVERT(nvarchar(16), @tAY, 120), N'-') + N' < hazirlik ' + ISNULL(CONVERT(nvarchar(16), @tDEV, 120), N'-')
         + N'..' + ISNULL(CONVERT(nvarchar(16), @tHazSon, 120), N'-') + N' < maliyet DS ' + ISNULL(CONVERT(nvarchar(16), @tDS, 120), N'-')
         ELSE N'SIRA:' + STUFF(@m, 1, 1, N'') END);

  /* K01a2 TAZELIK */
  DECLARE @tRef datetime = ISNULL(@tDS, @tHazSon);
  IF @tRef IS NULL
    INSERT #sonuc VALUES ('K01a2', 'UYARI', N'TAZELIK: ne hazirlik ne maliyet nesnesi var');
  ELSE IF DATEDIFF(minute, @tRef, @simdi) < 24 * 60
    INSERT #sonuc VALUES ('K01a2', 'GECTI', N'TAZELIK: son ' + CASE WHEN @tDS IS NULL THEN N'hazirlik ' ELSE N'maliyet (DS adimi) ' END
           + CONVERT(nvarchar(16), @tRef, 120) + N' (' + CAST(DATEDIFF(minute, @tRef, @simdi) AS nvarchar(12)) + N' dk once)');
  ELSE
    INSERT #sonuc VALUES ('K01a2', 'UYARI', N'TAZELIK: son ' + CASE WHEN @tDS IS NULL THEN N'hazirlik ' ELSE N'maliyet (DS adimi) ' END
           + CONVERT(nvarchar(16), @tRef, 120) + N' - ' + CAST(DATEDIFF(day, @tRef, @simdi) AS nvarchar(12))
           + N' gun once (eski donem kontrol ediliyorsa normal; yeni calistirma bekleniyorsa calismamis)');

  /* K01a3 ONCEKI DONEM */
  DECLARE @oncekiDS int = NULL;
  IF @onceki IS NOT NULL AND OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nMHo), 'U') IS NOT NULL
  BEGIN
    SET @sql = N'SELECT @x = CASE WHEN EXISTS (SELECT 1 FROM MALIYET.dbo.' + QUOTENAME(@nMHo) + N' WHERE TRCODE = 15) THEN 1 ELSE 0 END';
    EXEC sp_executesql @sql, N'@x int OUTPUT', @x = @oncekiDS OUTPUT;
  END
  SET @s = 'GECTI'; SET @m = N'';
  IF @onceki IS NULL
  BEGIN SET @s = 'UYARI'; SET @m = @m + N'; onceki donem ML_005_PERIOD icinde yok'; END
  ELSE
  BEGIN
    IF @tDSo IS NULL BEGIN SET @s = 'UYARI'; SET @m = @m + N'; ' + @oncekiA + N' donem sonu adimi (DONEMSONUHESAPLAMA) yok'; END
    IF ISNULL(@oncekiDS, 0) = 0 BEGIN SET @s = 'UYARI'; SET @m = @m + N'; ' + @oncekiA + N' MALIYETHESAP''ta TRCODE 15 (DS) yok -> donem basi bos olabilir'; END
    IF @tDSo IS NOT NULL AND @tDEV IS NOT NULL AND @tDSo > @tDEV
    BEGIN SET @s = 'UYARI'; SET @m = @m + N'; ' + @oncekiA + N' maliyeti (' + CONVERT(nvarchar(16), @tDSo, 120) + N') bu donemin donem basi aktarimindan ('
          + CONVERT(nvarchar(16), @tDEV, 120) + N') SONRA yeniden calismis -> donem basi guncel olmayabilir, hazirlik tekrar'; END
  END
  INSERT #sonuc VALUES ('K01a3', @s, CASE WHEN @m = N'' THEN N'ONCEKI: ' + @oncekiA + N' DS adimi ' + ISNULL(CONVERT(nvarchar(16), @tDSo, 120), N'-')
         + N', TRCODE 15 var, ' + ISNULL(N'bu donemin donem basi aktarimindan (' + CONVERT(nvarchar(16), @tDEV, 120) + N') once',
                                         N'bu donemin hazirligi (donem basi aktarimi) henuz yok')
         ELSE N'ONCEKI:' + STUFF(@m, 1, 1, N'') END);
END TRY
BEGIN CATCH
  INSERT #sonuc VALUES ('K01a', 'UYARI', N'bolum (a) calisma hatasi: ' + ERROR_MESSAGE());
END CATCH

/* =====================================================================
   (b) Yeni kod isaretleri
   ===================================================================== */
DECLARE @kodSAY varchar(5), @kodEKH varchar(5), @kodENP varchar(5), @kodD3 varchar(5), @kodD2 varchar(5),
        @tSD datetime, @d1Once int = 0, @d1Sonra int = 0;
DECLARE @nSD sysname = @pfx + N'SAYIMDUZELTME_' + @donem;
BEGIN TRY
  PRINT '';
  PRINT '=== (b) Kod surumu isaretleri (prosedur tanimlari) ===';
  SET @kodSAY = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nSAY), 'P') IS NULL THEN 'YOK'
                     WHEN OBJECT_DEFINITION(OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nSAY), 'P')) LIKE N'%#SAYIMKAPSAM%' THEN 'YENI' ELSE 'ESKI' END;
  SET @kodEKH = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nEKH), 'P') IS NULL THEN 'YOK'
                     WHEN OBJECT_DEFINITION(OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nEKH), 'P')) LIKE N'%NULLIF(YARIMAMUL[_]KATSAYI%' THEN 'YENI' ELSE 'ESKI' END;
  SET @kodENP = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nENP), 'P') IS NULL THEN 'YOK'
                     WHEN OBJECT_DEFINITION(OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nENP), 'P')) LIKE N'%GRAFTTABLE GT%' THEN 'YENI' ELSE 'ESKI' END;
  /* 2026-10-09: D3 (Satis=-1 yamasi yalniz safha 5), D2 (TRCODE 590 sayim duzeltmesi), D1 (11 -> 12 sirasi) */
  SET @kodD3 = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nSAY), 'P') IS NULL THEN 'YOK'
                    WHEN OBJECT_DEFINITION(OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nSAY), 'P')) LIKE N'%GRUPKODU = 5 AND (%' THEN 'YENI' ELSE 'ESKI' END;
  SELECT @tSD = create_date FROM sys.objects WHERE name = @nSD AND type = 'P';
  SET @kodD2 = CASE WHEN @tDS IS NULL THEN 'BEKLE'
                    WHEN @tSD IS NULL OR @tSD < @tDS
                      OR ISNULL(OBJECT_DEFINITION(OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nDS), 'P')), N'') NOT LIKE N'%515, 590%' THEN 'ESKI'
                    ELSE 'YENI' END;
  IF @ver = N'03' AND OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nMH), 'U') IS NOT NULL
  BEGIN
    SET @sql = N'SELECT @a = ISNULL(SUM(CASE WHEN X.min11 < X.min12 THEN 1 ELSE 0 END), 0),
                        @b = ISNULL(SUM(CASE WHEN X.min11 > X.min12 THEN 1 ELSE 0 END), 0)
                 FROM (SELECT MIN(CASE WHEN TRCODE = 11 THEN LOGICAREF END) AS min11,
                              MIN(CASE WHEN TRCODE = 12 THEN LOGICAREF END) AS min12
                       FROM MALIYET.dbo.' + QUOTENAME(@nMH) + N' WHERE SAFHA IN (N''2'', N''4'') AND TRCODE IN (11, 12)
                       GROUP BY EKIMNO, ACTLINE, SAFHA, BRANCH) X
                 WHERE X.min11 IS NOT NULL AND X.min12 IS NOT NULL';
    EXEC sp_executesql @sql, N'@a int OUTPUT, @b int OUTPUT', @d1Once OUTPUT, @d1Sonra OUTPUT;
  END

  SELECT v.Prosedur, v.Isaret, ISNULL(CONVERT(varchar(19), v.Olusma, 120), 'YOK') AS Olusma, v.Durum
  FROM (VALUES
    ('ML_005_' + @ver + '_YARIMAMULDONEMBASI_SAYIM_<donem>',     '#SAYIMKAPSAM',              @tSAY, @kodSAY),
    ('ML_005_' + @ver + '_MALIYETINSERT_EKIMHANE_HIZLI_<donem>', 'NULLIF(YARIMAMUL_KATSAYI',  @tEKH, @kodEKH),
    ('sp_ML_005_INSERT_ENUM_FROM_EXCEL_' + CAST(@nr AS varchar(10)), 'GRAFTTABLE GT',         @tENP, @kodENP),
    ('ML_005_' + @ver + '_YARIMAMULDONEMBASI_SAYIM_<donem> (D3)', 'GRUPKODU = 5 AND (',     @tSAY, @kodD3),
    ('ML_005_' + @ver + '_SAYIMDUZELTME_<donem> (D2)',          '>= DONEMSONU, 515, 590',  @tSD,  @kodD2)
  ) v(Prosedur, Isaret, Olusma, Durum);

  IF @ver <> N'03'
    INSERT #sonuc VALUES ('K01b1', 'ATLA', N'SAYIM_PROC: sayim esitlemesi yalniz VER=03''te var');
  ELSE
    INSERT #sonuc VALUES ('K01b1', CASE @kodSAY WHEN 'YENI' THEN 'GECTI' ELSE 'KALDI' END,
      N'SAYIM_PROC: ' + @kodSAY + CASE @kodSAY WHEN 'YENI' THEN N' (#SAYIMKAPSAM var, olusma ' + CONVERT(nvarchar(16), @tSAY, 120) + N')'
                                             WHEN 'ESKI' THEN N' - hazirlik ESKI exe ile yapilmis (#SAYIMKAPSAM yok; olusma ' + CONVERT(nvarchar(16), @tSAY, 120) + N')'
                                             ELSE N' - prosedur yok, hazirlik yapilmamis' END);
  INSERT #sonuc VALUES ('K01b2', CASE @kodEKH WHEN 'YENI' THEN 'GECTI' ELSE 'KALDI' END,
      N'EKIMHANE_PROC: ' + @kodEKH + CASE @kodEKH WHEN 'YENI' THEN N' (NULLIF(YARIMAMUL_KATSAYI var, olusma ' + CONVERT(nvarchar(16), @tEKH, 120) + N')'
                                                 WHEN 'ESKI' THEN N' - hazirlik ESKI exe ile yapilmis (sifira bolme korumasi yok; olusma ' + CONVERT(nvarchar(16), @tEKH, 120) + N')'
                                                 ELSE N' - prosedur yok, hazirlik yapilmamis' END);
  INSERT #sonuc VALUES ('K01b3', CASE @kodENP WHEN 'YENI' THEN 'GECTI' ELSE 'UYARI' END,
      N'ENUM_PROC: ' + @kodENP + CASE @kodENP WHEN 'YENI' THEN N' (asi yatagi masa eslemesi GRAFTTABLE uzerinden, olusma ' + CONVERT(nvarchar(16), @tENP, 120) + N')'
                                             WHEN 'ESKI' THEN N' - sayim ESKI exe ile yuklenmis (asi yatagi MASAREF oda no olabilir; K01d1''e bak; olusma ' + CONVERT(nvarchar(16), @tENP, 120) + N')'
                                             ELSE N' - Sayim Yukle proseduru yok (sayim bu exe ile yuklenmemis olabilir)' END);
  INSERT #sonuc VALUES ('K01b4',
      CASE WHEN (@ver = N'03' AND @kodD3 <> 'YENI') OR @kodD2 = 'ESKI' THEN 'KALDI'
           WHEN @kodD2 = 'BEKLE' OR (@ver = N'03' AND @d1Once = 0 AND @d1Sonra > 0) THEN 'UYARI'
           ELSE 'GECTI' END,
      N'KOD_20261009: D3 ' + CASE WHEN @ver = N'03' THEN @kodD3 ELSE 'ATLA' END
      + N', D2 ' + @kodD2 + N' (SAYIMDUZELTME ' + ISNULL(CONVERT(nvarchar(16), @tSD, 120), N'YOK')
      + N', DONEMSONU ' + ISNULL(CONVERT(nvarchar(16), @tDS, 120), N'YOK') + N')'
      + N', D1 sira safha 2/4: 11 once ' + CAST(@d1Once AS nvarchar(10)) + N' / 11 sonra ' + CAST(@d1Sonra AS nvarchar(10)) + N' anahtar'
      + CASE WHEN @ver = N'03' AND @kodD3 <> 'YENI' THEN N' - hazirlik 10-09 oncesi exe (Satis=-1 yamasi safha 2/4''e de yazilir)' ELSE N'' END
      + CASE WHEN @kodD2 = 'ESKI' THEN N' - maliyet 10-09 oncesi exe (590 yok/eski; K04c4)' ELSE N'' END);
END TRY
BEGIN CATCH
  INSERT #sonuc VALUES ('K01b', 'UYARI', N'bolum (b) calisma hatasi: ' + ERROR_MESSAGE());
END CATCH

/* =====================================================================
   (c) Sayim Exceli (AYSONU) ve ENUM aktarimi
   ===================================================================== */
BEGIN TRY
  PRINT '';
  PRINT '=== (c) Sayim yukleme: AYSONU_' + CAST(@nr AS varchar(10)) + ' (Excel) -> FITAP_H..FT_005_ENUM (TYPE=2, NR=' + CAST(@nr AS varchar(10)) + ') ===';
  IF OBJECT_ID('tempdb..#ays') IS NOT NULL DROP TABLE #ays;
  CREATE TABLE #ays (tip varchar(12), satir int, toplam float);
  IF OBJECT_ID('tempdb..#enm') IS NOT NULL DROP TABLE #enm;
  CREATE TABLE #enm (tip varchar(12), satir int, toplam float, masasiz int, masasiz_top float, isyerisiz int);

  DECLARE @aysVar bit = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nAY), 'U') IS NULL THEN 0 ELSE 1 END;
  IF @aysVar = 1
  BEGIN
    SET @sql = N'
      SELECT v.tip, SUM(v.f), SUM(v.f * x.s)
      FROM (SELECT CASE WHEN Sera NOT LIKE @lAsi AND Sera NOT LIKE @lCimlen THEN 1 ELSE 0 END AS f_sera,
                   CASE WHEN Sera LIKE @lAsi THEN 1 ELSE 0 END AS f_asi,
                   CASE WHEN Sera LIKE @lCim THEN 1 ELSE 0 END AS f_cim,
                   ISNULL(' + @cSayim + N', 0) AS s
            FROM MALIYET.dbo.' + QUOTENAME(@nAY) + N') x
      CROSS APPLY (VALUES (''SERA'', x.f_sera), (''ASI'', x.f_asi), (''CIM'', x.f_cim), (''TOPLAM'', 1),
                          (''ESLESMEYEN'', CASE WHEN x.f_sera + x.f_asi + x.f_cim = 0 THEN 1 ELSE 0 END),
                          (''CIFT'', CASE WHEN x.f_sera + x.f_asi + x.f_cim > 1 THEN 1 ELSE 0 END)) v(tip, f)
      GROUP BY v.tip;';
    INSERT #ays (tip, satir, toplam)
    EXEC sp_executesql @sql, N'@lAsi nvarchar(40), @lCimlen nvarchar(40), @lCim nvarchar(40)', @lAsi = @lAsi, @lCimlen = @lCimlen, @lCim = @lCim;
  END

  INSERT #enm (tip, satir, toplam, masasiz, masasiz_top, isyerisiz)
  SELECT CASE WHEN E.TRCODE IN (2, 12) THEN 'SERA' WHEN E.TRCODE = 11 THEN 'ASI' WHEN E.TRCODE = 1 THEN 'CIM' ELSE 'DIGER' END,
         COUNT(*), SUM(ISNULL(E.TOTAL, 0)),
         SUM(CASE WHEN E.MASAREF IS NULL OR E.BRANCH IS NULL THEN 1 ELSE 0 END),
         SUM(CASE WHEN E.MASAREF IS NULL OR E.BRANCH IS NULL THEN ISNULL(E.TOTAL, 0) ELSE 0 END),
         SUM(CASE WHEN E.BRANCH IS NULL THEN 1 ELSE 0 END)
  FROM FITAP_H.dbo.FT_005_ENUM E
  WHERE E.TYPE = 2 AND E.NR = @nr
  GROUP BY CASE WHEN E.TRCODE IN (2, 12) THEN 'SERA' WHEN E.TRCODE = 11 THEN 'ASI' WHEN E.TRCODE = 1 THEN 'CIM' ELSE 'DIGER' END;

  PRINT '--- AYSONU / ENUM karsilastirma (tip: SERA=TRCODE 2/12, ASI=11 asi yatagi, CIM=1 cimlendirme) ---';
  SELECT t.tip AS Tip,
         a.satir AS AYSONU_Satir, CAST(a.toplam AS decimal(18,2)) AS AYSONU_Sayim,
         e.satir AS ENUM_Satir,   CAST(e.toplam AS decimal(18,2)) AS ENUM_Sayim,
         CAST(ISNULL(e.toplam, 0) - ISNULL(a.toplam, 0) AS decimal(18,2)) AS Fark,
         e.masasiz AS ENUM_Masasiz, CAST(e.masasiz_top AS decimal(18,2)) AS Masasiz_Sayim
  FROM (VALUES (1,'SERA'),(2,'ASI'),(3,'CIM'),(4,'DIGER'),(5,'ESLESMEYEN'),(6,'CIFT'),(7,'TOPLAM')) t(o, tip)
  LEFT JOIN #ays a ON a.tip = t.tip
  LEFT JOIN (SELECT tip, satir, toplam, masasiz, masasiz_top FROM #enm
             UNION ALL SELECT 'TOPLAM', SUM(satir), SUM(toplam), SUM(masasiz), SUM(masasiz_top) FROM #enm) e ON e.tip = t.tip
  ORDER BY t.o;

  PRINT '--- ENUM ayrinti (TRCODE x isyeri) ---';
  SELECT E.TRCODE, ISNULL(CAST(E.BRANCH AS varchar(6)), 'NULL') AS Isyeri, COUNT(*) AS Satir,
         CAST(SUM(ISNULL(E.TOTAL, 0)) AS decimal(18,2)) AS Sayim,
         SUM(CASE WHEN E.MASAREF IS NULL THEN 1 ELSE 0 END) AS MasaBos,
         CONVERT(varchar(19), MIN(E.INSERTDATE), 120) AS Ilk_Yukleme, CONVERT(varchar(19), MAX(E.INSERTDATE), 120) AS Son_Yukleme
  FROM FITAP_H.dbo.FT_005_ENUM E
  WHERE E.TYPE = 2 AND E.NR = @nr
  GROUP BY E.TRCODE, E.BRANCH ORDER BY E.TRCODE, E.BRANCH;

  /* K01c1 AYSONU */
  DECLARE @aysSatir int = (SELECT satir FROM #ays WHERE tip = 'TOPLAM'), @aysTop float = (SELECT toplam FROM #ays WHERE tip = 'TOPLAM');
  IF @aysVar = 0 OR ISNULL(@aysSatir, 0) = 0
    INSERT #sonuc VALUES ('K01c1', CASE WHEN @ver = N'03' THEN 'KALDI' ELSE 'UYARI' END,
      N'AYSONU: AYSONU_' + CAST(@nr AS nvarchar(10)) + CASE WHEN @aysVar = 0 THEN N' tablosu yok' ELSE N' bos' END + N' - sayim Exceli yuklenmemis');
  ELSE
    INSERT #sonuc VALUES ('K01c1', 'GECTI', N'AYSONU: AYSONU_' + CAST(@nr AS nvarchar(10)) + N' ' + CAST(@aysSatir AS nvarchar(12)) + N' satir, toplam sayim '
      + CAST(CAST(@aysTop AS decimal(18,0)) AS nvarchar(30)) + N' (yukleme ' + CONVERT(nvarchar(16), @tAY, 120) + N')');

  /* K01c2 ENUM aktarimi */
  SET @s = 'GECTI'; SET @m = N'';
  IF @enumSatir = 0
  BEGIN SET @s = 'KALDI'; SET @m = @m + N'; ENUM''da NR=' + CAST(@nr AS nvarchar(10)) + N' TYPE=2 satiri yok'; END
  ELSE IF @aysVar = 1
  BEGIN
    DECLARE @farkTip nvarchar(400) = N'', @satirTip nvarchar(400) = N'';
    SELECT @farkTip = @farkTip + N' ' + t.tip + N'(Excel ' + CAST(CAST(ISNULL(a.toplam, 0) AS decimal(18,0)) AS nvarchar(30)) + N' / ENUM '
                    + CAST(CAST(ISNULL(e.toplam, 0) AS decimal(18,0)) AS nvarchar(30)) + N')'
    FROM (VALUES ('SERA'),('ASI'),('CIM')) t(tip) LEFT JOIN #ays a ON a.tip = t.tip LEFT JOIN #enm e ON e.tip = t.tip
    WHERE ABS(ISNULL(a.toplam, 0) - ISNULL(e.toplam, 0)) > 0.5;
    SELECT @satirTip = @satirTip + N' ' + t.tip + N'(Excel ' + CAST(ISNULL(a.satir, 0) AS nvarchar(12)) + N' / ENUM ' + CAST(ISNULL(e.satir, 0) AS nvarchar(12)) + N')'
    FROM (VALUES ('SERA'),('ASI'),('CIM')) t(tip) LEFT JOIN #ays a ON a.tip = t.tip LEFT JOIN #enm e ON e.tip = t.tip
    WHERE ISNULL(a.satir, 0) <> ISNULL(e.satir, 0);
    IF @farkTip <> N'' BEGIN SET @s = 'KALDI'; SET @m = @m + N'; toplam farki:' + @farkTip; END
    IF @satirTip <> N'' BEGIN IF @s <> 'KALDI' SET @s = 'UYARI'; SET @m = @m + N'; satir sayisi farki:' + @satirTip; END
    IF EXISTS (SELECT 1 FROM #enm WHERE tip = 'DIGER')
    BEGIN IF @s <> 'KALDI' SET @s = 'UYARI'; SET @m = @m + N'; ENUM''da beklenmeyen TRCODE: ' + CAST((SELECT satir FROM #enm WHERE tip = 'DIGER') AS nvarchar(12)) + N' satir'; END
    IF @tENUM < DATEADD(minute, -1, @tAY)
    BEGIN SET @s = 'KALDI'; SET @m = @m + N'; ENUM aktarimi (' + CONVERT(nvarchar(16), @tENUM, 120) + N') AYSONU yuklemesinden (' + CONVERT(nvarchar(16), @tAY, 120)
          + N') ESKI -> Sayim Yukle proseduru yarim kalmis olabilir'; END
  END
  ELSE
  BEGIN IF @s <> 'KALDI' SET @s = 'UYARI'; SET @m = @m + N'; AYSONU tablosu yok, ENUM (' + CAST(@enumSatir AS nvarchar(12)) + N' satir) karsilastirilamadi'; END
  INSERT #sonuc VALUES ('K01c2', @s, CASE WHEN @m = N'' THEN N'ENUM_AKTARIM: ' + CAST(@enumSatir AS nvarchar(12)) + N' satir, tipler AYSONU ile esit (SERA/ASI/CIM), aktarim '
         + CONVERT(nvarchar(16), @tENUM, 120) ELSE N'ENUM_AKTARIM:' + STUFF(@m, 1, 1, N'') END);

  /* K01c3 eslesmeyen masa/isyeri */
  DECLARE @msz int = (SELECT ISNULL(SUM(masasiz), 0) FROM #enm), @mszTop float = (SELECT ISNULL(SUM(masasiz_top), 0) FROM #enm);
  IF @enumSatir = 0
    INSERT #sonuc VALUES ('K01c3', 'ATLA', N'ESLESMEYEN: ENUM bos');
  ELSE IF @msz = 0
    INSERT #sonuc VALUES ('K01c3', 'GECTI', N'ESLESMEYEN: tum ENUM satirlarinda masa ve isyeri dolu');
  ELSE
    INSERT #sonuc VALUES ('K01c3', 'UYARI', N'ESLESMEYEN: ' + CAST(@msz AS nvarchar(12)) + N' sayim satiri (toplam ' + CAST(CAST(@mszTop AS decimal(18,0)) AS nvarchar(30))
      + N' adet) masaya/isyerine eslesmedi (Excel sera/masa/oda adi Fitap''ta yok) -> bu sayim maliyete girmez');
END TRY
BEGIN CATCH
  INSERT #sonuc VALUES ('K01c', 'UYARI', N'bolum (c) calisma hatasi: ' + ERROR_MESSAGE());
END CATCH

/* =====================================================================
   (d) Adana asi yatagi masa eslemesi
   ===================================================================== */
BEGIN TRY
  PRINT '';
  PRINT '=== (d) Asi yatagi sayimi (ENUM TRCODE 11): ENUM isyeri x masa (GRAFTTABLE) isyeri ===';
  SELECT ISNULL(CAST(E.BRANCH AS varchar(6)), 'NULL') AS ENUM_Isyeri, ISNULL(CAST(GT.BRANCH AS varchar(6)), 'YOK') AS Masa_Isyeri,
         ISNULL(CAST(GT.GRAFTROOMREF AS varchar(10)), '-') AS OdaRef,
         CAST(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
              CAST(ISNULL(GR.NAME, N'-') AS nvarchar(200)) COLLATE Latin1_General_BIN,
              NCHAR(199),N'C'),NCHAR(231),N'c'),NCHAR(286),N'G'),NCHAR(287),N'g'),NCHAR(304),N'I'),NCHAR(305),N'i'),
              NCHAR(214),N'O'),NCHAR(246),N'o'),NCHAR(350),N'S'),NCHAR(351),N's'),NCHAR(220),N'U'),NCHAR(252),N'u') AS varchar(60)) AS Oda,
         COUNT(*) AS Satir, CAST(SUM(ISNULL(E.TOTAL, 0)) AS decimal(18,0)) AS Sayim,
         MIN(E.MASAREF) AS MasaRef_min, MAX(E.MASAREF) AS MasaRef_max,
         CASE WHEN E.BRANCH = 50 AND ISNULL(GT.BRANCH, -1) <> 50 THEN 'HATALI (Adana sayimi Adana disi masada)'
              WHEN E.BRANCH = 0 AND (GT.BRANCH = 50 OR GT.LOGICALREF IS NULL) THEN 'TERS/BULUNAMADI'
              WHEN E.BRANCH IS NULL THEN 'ESLESMEDI'
              ELSE 'OK' END AS Durum
  FROM FITAP_H.dbo.FT_005_ENUM E
  LEFT JOIN FITAP_H.dbo.FT_005_GRAFTTABLE GT ON GT.LOGICALREF = E.MASAREF
  LEFT JOIN FITAP_H.dbo.FT_005_GRAFTROOM GR ON GR.LOGICALREF = GT.GRAFTROOMREF
  WHERE E.TYPE = 2 AND E.NR = @nr AND E.TRCODE = 11
  GROUP BY E.BRANCH, GT.BRANCH, GT.GRAFTROOMREF, GR.NAME,
           CASE WHEN E.BRANCH = 50 AND ISNULL(GT.BRANCH, -1) <> 50 THEN 'HATALI (Adana sayimi Adana disi masada)'
                WHEN E.BRANCH = 0 AND (GT.BRANCH = 50 OR GT.LOGICALREF IS NULL) THEN 'TERS/BULUNAMADI'
                WHEN E.BRANCH IS NULL THEN 'ESLESMEDI' ELSE 'OK' END
  ORDER BY E.BRANCH, GT.BRANCH, GT.GRAFTROOMREF;

  DECLARE @d1n int, @d1t float, @d2n int, @d2t float, @d0n int;
  SELECT @d0n = COUNT(*),
         @d1n = SUM(CASE WHEN E.BRANCH = 50 AND ISNULL(GT.BRANCH, -1) <> 50 THEN 1 ELSE 0 END),
         @d1t = SUM(CASE WHEN E.BRANCH = 50 AND ISNULL(GT.BRANCH, -1) <> 50 THEN ISNULL(E.TOTAL, 0) ELSE 0 END),
         @d2n = SUM(CASE WHEN E.BRANCH = 0 AND (GT.BRANCH = 50 OR GT.LOGICALREF IS NULL) THEN 1 ELSE 0 END),
         @d2t = SUM(CASE WHEN E.BRANCH = 0 AND (GT.BRANCH = 50 OR GT.LOGICALREF IS NULL) THEN ISNULL(E.TOTAL, 0) ELSE 0 END)
  FROM FITAP_H.dbo.FT_005_ENUM E
  LEFT JOIN FITAP_H.dbo.FT_005_GRAFTTABLE GT ON GT.LOGICALREF = E.MASAREF
  WHERE E.TYPE = 2 AND E.NR = @nr AND E.TRCODE = 11;

  IF ISNULL(@d0n, 0) = 0
  BEGIN
    INSERT #sonuc VALUES ('K01d1', 'ATLA', N'ADANA_ASI: ENUM''da asi yatagi (TRCODE 11) sayimi yok');
    INSERT #sonuc VALUES ('K01d2', 'ATLA', N'TERS_ESLEME: ENUM''da asi yatagi (TRCODE 11) sayimi yok');
  END
  ELSE
  BEGIN
    INSERT #sonuc VALUES ('K01d1', CASE WHEN @d1n = 0 THEN 'GECTI' ELSE 'KALDI' END,
      CASE WHEN @d1n = 0 THEN N'ADANA_ASI: Adana (50) asi yatagi sayimlarinin hepsi Adana masalarinda'
           ELSE N'ADANA_ASI: ' + CAST(@d1n AS nvarchar(12)) + N' Adana asi yatagi sayim satiri (toplam ' + CAST(CAST(@d1t AS decimal(18,0)) AS nvarchar(30))
                + N') Adana olmayan/bulunamayan masada (MASAREF oda no yazilmis - eski Sayim Yukle kodu) -> Adana safha 4 sayimi Merkez''e duser' END);
    INSERT #sonuc VALUES ('K01d2', CASE WHEN @d2n = 0 THEN 'GECTI' ELSE 'UYARI' END,
      CASE WHEN @d2n = 0 THEN N'TERS_ESLEME: Merkez (0) asi yatagi sayimlarinin hepsi Merkez masalarinda'
           ELSE N'TERS_ESLEME: ' + CAST(@d2n AS nvarchar(12)) + N' Merkez asi yatagi sayim satiri (toplam ' + CAST(CAST(@d2t AS decimal(18,0)) AS nvarchar(30))
                + N') Adana masasinda veya masasi bulunamadi' END);
  END
END TRY
BEGIN CATCH
  INSERT #sonuc VALUES ('K01d', 'UYARI', N'bolum (d) calisma hatasi: ' + ERROR_MESSAGE());
END CATCH

/* =====================================================================
   (e) Unite veri Exceli ve ICMAL_PERIOD
   ===================================================================== */
BEGIN TRY
  PRINT '';
  PRINT '=== (e) Unite veri (hizmet) yukleme: UNITE_VERI_<donem> -> ML_005_ICMAL_PERIOD(_DETAY) ===';
  DECLARE @uvVar bit = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nUV), 'U') IS NULL THEN 0 ELSE 1 END;
  DECLARE @uvSatir int = 0, @uvDolu int = 0, @uvTop float = 0, @uvKaynak int = 0;
  IF @uvVar = 1
  BEGIN
    SET @sql = N'SELECT @n = COUNT(*), @d = SUM(CASE WHEN ISNULL([Hizmet Miktar], 0) <> 0 THEN 1 ELSE 0 END),
                        @t = SUM(ISNULL([Hizmet Miktar], 0)), @k = COUNT(DISTINCT ' + @cUnite + N')
                 FROM MALIYET.dbo.' + QUOTENAME(@nUV) + N';';
    EXEC sp_executesql @sql, N'@n int OUTPUT, @d int OUTPUT, @t float OUTPUT, @k int OUTPUT',
         @n = @uvSatir OUTPUT, @d = @uvDolu OUTPUT, @t = @uvTop OUTPUT, @k = @uvKaynak OUTPUT;
  END

  DECLARE @icN int, @icTop float, @icNull int, @dtN int, @dtTop float, @dtAutoN int, @dtAutoTop float, @dtEmN int, @dtEmTop float;
  SELECT @icN = COUNT(*), @icTop = SUM(ISNULL(TOPLAM_HIZMET_MIKTAR, 0)), @icNull = SUM(CASE WHEN ICMALREF IS NULL THEN 1 ELSE 0 END)
  FROM MALIYET.dbo.ML_005_ICMAL_PERIOD WHERE PERIODREF = @periodref;
  SELECT @dtN    = SUM(CASE WHEN ISNULL(D.AUTOINSERT, 0) = 0 THEN 1 ELSE 0 END),
         @dtTop  = SUM(CASE WHEN ISNULL(D.AUTOINSERT, 0) = 0 THEN ISNULL(D.HIZMET_MIKTAR, 0) ELSE 0 END),
         @dtAutoN   = SUM(CASE WHEN ISNULL(D.AUTOINSERT, 0) <> 0 THEN 1 ELSE 0 END),
         @dtAutoTop = SUM(CASE WHEN ISNULL(D.AUTOINSERT, 0) <> 0 THEN ISNULL(D.HIZMET_MIKTAR, 0) ELSE 0 END),
         @dtEmN   = SUM(CASE WHEN D.EMCENTERREF IS NULL THEN 1 ELSE 0 END),
         @dtEmTop = SUM(CASE WHEN D.EMCENTERREF IS NULL THEN ISNULL(D.HIZMET_MIKTAR, 0) ELSE 0 END)
  FROM MALIYET.dbo.ML_005_ICMAL_PERIOD_DETAY D
  JOIN MALIYET.dbo.ML_005_ICMAL_PERIOD P ON P.LOGICALREF = D.ICMALPERIODREF
  WHERE P.PERIODREF = @periodref;

  SELECT v.Kaynak, v.Satir, CAST(v.Toplam AS decimal(18,2)) AS Toplam_Hizmet, v.Bilgi
  FROM (VALUES
    ('UNITE_VERI_<donem> (tum satir)',                CASE WHEN @uvVar = 1 THEN @uvSatir END, CASE WHEN @uvVar = 1 THEN @uvTop END,
        CASE WHEN @uvVar = 1 THEN 'yukleme ' + CONVERT(varchar(16), @tUV, 120) + ', kaynak unite ' + CAST(@uvKaynak AS varchar(10)) ELSE 'TABLO YOK' END),
    ('UNITE_VERI_<donem> (Hizmet Miktar<>0)',         CASE WHEN @uvVar = 1 THEN @uvDolu END, CASE WHEN @uvVar = 1 THEN @uvTop END, ''),
    ('ICMAL_PERIOD (bu donem)',                       @icN, @icTop, 'ICMALREF bos: ' + CAST(ISNULL(@icNull, 0) AS varchar(10))),
    ('ICMAL_PERIOD_DETAY (Excel, AUTOINSERT bos/0)',  @dtN, @dtTop, ''),
    ('ICMAL_PERIOD_DETAY (AUTOINSERT)',               @dtAutoN, @dtAutoTop, 'sp_ML_005_ICMAL_AUTOINSERT'),
    ('ICMAL_PERIOD_DETAY EMCENTERREF bos',            @dtEmN, @dtEmTop, 'hedef unite Logo''da yok')
  ) v(Kaynak, Satir, Toplam, Bilgi);

  /* Logo'da olmayan hedef unite kodlari: bu ay ve onceki ay (yeni kod var mi?) */
  IF OBJECT_ID('tempdb..#hedef') IS NOT NULL DROP TABLE #hedef;
  CREATE TABLE #hedef (ay char(1), kod nvarchar(255), satir int, hizmet float);
  DECLARE @nUVo sysname = N'UNITE_VERI_' + ISNULL(@onceki, N'?'), @uvoVar bit, @yeniHedef nvarchar(400) = N'', @yeniHedefN int = 0, @bilinenHedef nvarchar(400) = N'';
  SET @uvoVar = CASE WHEN @onceki IS NULL OR OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nUVo), 'U') IS NULL THEN 0 ELSE 1 END;
  IF @uvVar = 1
  BEGIN
    SET @sql = N'SELECT ''B'', U.[Hedef ' + NCHAR(220) + N'nite Kodu], COUNT(*), SUM(ISNULL(U.[Hizmet Miktar], 0))
                 FROM MALIYET.dbo.' + QUOTENAME(@nUV) + N' U
                 WHERE ISNULL(U.[Hizmet Miktar], 0) <> 0
                   AND NOT EXISTS (SELECT 1 FROM GOLDSON.dbo.LG_005_EMCENTER EC WHERE EC.CODE = U.[Hedef ' + NCHAR(220) + N'nite Kodu])
                 GROUP BY U.[Hedef ' + NCHAR(220) + N'nite Kodu];';
    INSERT #hedef (ay, kod, satir, hizmet) EXEC sp_executesql @sql;
  END
  IF @uvoVar = 1
  BEGIN
    SET @sql = N'SELECT ''O'', U.[Hedef ' + NCHAR(220) + N'nite Kodu], COUNT(*), SUM(ISNULL(U.[Hizmet Miktar], 0))
                 FROM MALIYET.dbo.' + QUOTENAME(@nUVo) + N' U
                 WHERE ISNULL(U.[Hizmet Miktar], 0) <> 0
                   AND NOT EXISTS (SELECT 1 FROM GOLDSON.dbo.LG_005_EMCENTER EC WHERE EC.CODE = U.[Hedef ' + NCHAR(220) + N'nite Kodu])
                 GROUP BY U.[Hedef ' + NCHAR(220) + N'nite Kodu];';
    INSERT #hedef (ay, kod, satir, hizmet) EXEC sp_executesql @sql;
  END
  SELECT @yeniHedefN = COUNT(*) FROM #hedef b WHERE b.ay = 'B' AND NOT EXISTS (SELECT 1 FROM #hedef o WHERE o.ay = 'O' AND o.kod = b.kod);
  SELECT @yeniHedef = @yeniHedef + N' ' + CAST(b.kod AS nvarchar(40)) FROM #hedef b
  WHERE b.ay = 'B' AND NOT EXISTS (SELECT 1 FROM #hedef o WHERE o.ay = 'O' AND o.kod = b.kod) ORDER BY b.kod;
  SELECT @bilinenHedef = @bilinenHedef + N' ' + CAST(b.kod AS nvarchar(40)) FROM #hedef b
  WHERE b.ay = 'B' AND EXISTS (SELECT 1 FROM #hedef o WHERE o.ay = 'O' AND o.kod = b.kod) ORDER BY b.kod;
  IF EXISTS (SELECT 1 FROM #hedef)
  BEGIN
    PRINT '--- Logo EMCENTER''da bulunmayan hedef uniteler (UNITE_VERI; bu ay / onceki ay ' + @oncekiA + ') ---';
    SELECT CAST(ISNULL(b.kod, o.kod) AS varchar(60)) AS Hedef_Unite,
           b.satir AS Bu_Ay_Satir, CAST(b.hizmet AS decimal(18,2)) AS Bu_Ay_Hizmet,
           o.satir AS Onceki_Ay_Satir, CAST(o.hizmet AS decimal(18,2)) AS Onceki_Ay_Hizmet,
           CASE WHEN b.kod IS NULL THEN 'bu ay yok' WHEN o.kod IS NULL THEN 'YENI' ELSE 'bilinen' END AS Durum
    FROM (SELECT * FROM #hedef WHERE ay = 'B') b
    FULL JOIN (SELECT * FROM #hedef WHERE ay = 'O') o ON o.kod = b.kod
    ORDER BY CASE WHEN o.kod IS NULL THEN 0 ELSE 1 END, ISNULL(b.kod, o.kod);
  END

  /* K01e1 */
  IF @uvVar = 0
    INSERT #sonuc VALUES ('K01e1', 'KALDI', N'UNITE_VERI: UNITE_VERI_' + @donemA + N' tablosu yok - unite veri (hizmet) Exceli yuklenmemis');
  ELSE IF ISNULL(@uvDolu, 0) = 0
    INSERT #sonuc VALUES ('K01e1', 'KALDI', N'UNITE_VERI: tablo var ama Hizmet Miktar<>0 satiri yok');
  ELSE
    INSERT #sonuc VALUES ('K01e1', 'GECTI', N'UNITE_VERI: ' + CAST(@uvDolu AS nvarchar(12)) + N' dolu satir, toplam hizmet ' + CAST(CAST(@uvTop AS decimal(18,2)) AS nvarchar(30))
      + N', ' + CAST(@uvKaynak AS nvarchar(12)) + N' kaynak unite (yukleme ' + CONVERT(nvarchar(16), @tUV, 120) + N')');

  /* K01e2 */
  IF ISNULL(@icN, 0) = 0
    INSERT #sonuc VALUES ('K01e2', 'KALDI', N'ICMAL: ML_005_ICMAL_PERIOD bu donem (PERIODREF=' + CAST(@periodref AS nvarchar(12)) + N') icin bos - gider dagitimi hizmet oranlari yok');
  ELSE IF @uvVar = 1 AND ABS(ISNULL(@dtTop, 0) - ISNULL(@uvTop, 0)) > 0.01
    INSERT #sonuc VALUES ('K01e2', 'UYARI', N'ICMAL: ' + CAST(@icN AS nvarchar(12)) + N' satir; Excel kaynakli detay toplami ' + CAST(CAST(ISNULL(@dtTop, 0) AS decimal(18,2)) AS nvarchar(30))
      + N' <> UNITE_VERI toplami ' + CAST(CAST(@uvTop AS decimal(18,2)) AS nvarchar(30)) + N' (ICMAL elle degismis veya sp_UNITE_VERI eksik calismis)');
  ELSE
    INSERT #sonuc VALUES ('K01e2', 'GECTI', N'ICMAL: ' + CAST(@icN AS nvarchar(12)) + N' satir, toplam hizmet ' + CAST(CAST(@icTop AS decimal(18,2)) AS nvarchar(30))
      + N' (Excel ' + CAST(CAST(ISNULL(@dtTop, 0) AS decimal(18,2)) AS nvarchar(30)) + N' = UNITE_VERI, otomatik ' + CAST(CAST(ISNULL(@dtAutoTop, 0) AS decimal(18,2)) AS nvarchar(30)) + N')');

  /* K01e3 */
  IF ISNULL(@icN, 0) = 0
    INSERT #sonuc VALUES ('K01e3', 'ATLA', N'HEDEF_UNITE: ICMAL bos');
  ELSE IF ISNULL(@dtEmN, 0) = 0
    INSERT #sonuc VALUES ('K01e3', 'GECTI', N'HEDEF_UNITE: tum hedef uniteler Logo EMCENTER''da var');
  ELSE IF @uvoVar = 1 AND @yeniHedefN = 0
    INSERT #sonuc VALUES ('K01e3', 'GECTI', N'HEDEF_UNITE: ' + CAST(@dtEmN AS nvarchar(12)) + N' ICMAL detay satirinda hedef unite Logo''da yok (hizmet '
      + CAST(CAST(@dtEmTop AS decimal(18,2)) AS nvarchar(30)) + N' = %' + ISNULL(CAST(CAST(100.0 * @dtEmTop / NULLIF(@icTop, 0) AS decimal(9,2)) AS nvarchar(20)), N'?')
      + N' toplam hizmetin, dagitilamaz) ama kodlarin hepsi ' + @oncekiA + N' ayinda da vardi (bilinen):' + @bilinenHedef);
  ELSE
    INSERT #sonuc VALUES ('K01e3', 'UYARI', N'HEDEF_UNITE: ' + CAST(@dtEmN AS nvarchar(12)) + N' ICMAL detay satirinda hedef unite Logo''da yok (hizmet '
      + CAST(CAST(@dtEmTop AS decimal(18,2)) AS nvarchar(30)) + N' = %' + ISNULL(CAST(CAST(100.0 * @dtEmTop / NULLIF(@icTop, 0) AS decimal(9,2)) AS nvarchar(20)), N'?')
      + N' toplam hizmetin) -> bu pay dagitilamaz; '
      + CASE WHEN @uvoVar = 0 THEN N'onceki ay (' + @oncekiA + N') UNITE_VERI tablosu yok, karsilastirilamadi:' + @yeniHedef
             ELSE N'onceki ayda olmayan YENI kod(lar):' + @yeniHedef END);
END TRY
BEGIN CATCH
  INSERT #sonuc VALUES ('K01e', 'UYARI', N'bolum (e) calisma hatasi: ' + ERROR_MESSAGE());
END CATCH

/* =====================================================================
   (f) Maliyet tamamlandi mi: DS (15/515) ve ara safha (SAFHA 2/4, 11/511)
   ===================================================================== */
BEGIN TRY
  PRINT '';
  PRINT '=== (f) Maliyet tamamlanma: MALIYETHESAP TRCODE 11/511/15/515 (SAFHA x isyeri) ===';
  DECLARE @mhVar bit = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nMH), 'U') IS NULL THEN 0 ELSE 1 END;
  DECLARE @ymVar bit = CASE WHEN OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nYM), 'U') IS NULL THEN 0 ELSE 1 END;
  IF OBJECT_ID('tempdb..#mh') IS NOT NULL DROP TABLE #mh;
  CREATE TABLE #mh (TRCODE int, SAFHA nvarchar(50), BRANCH int, satir int, miktar float, tutar float);
  IF OBJECT_ID('tempdb..#ara') IS NOT NULL DROP TABLE #ara;
  CREATE TABLE #ara (safha int, gerekli int, cc float);

  IF @mhVar = 1
  BEGIN
    SET @sql = N'SELECT TRCODE, SAFHA, BRANCH, COUNT(*), SUM(ISNULL(MIKTAR, 0)), SUM(ISNULL(TUTAR, 0))
                 FROM MALIYET.dbo.' + QUOTENAME(@nMH) + N' WHERE TRCODE IN (11, 511, 15, 515)
                 GROUP BY TRCODE, SAFHA, BRANCH;';
    INSERT #mh (TRCODE, SAFHA, BRANCH, satir, miktar, tutar) EXEC sp_executesql @sql;
    SELECT TRCODE, ISNULL(SAFHA, 'NULL') AS SAFHA, ISNULL(CAST(BRANCH AS varchar(6)), 'NULL') AS Isyeri, satir AS Satir,
           CAST(miktar AS decimal(18,0)) AS Miktar, CAST(tutar AS decimal(18,2)) AS Tutar
    FROM #mh ORDER BY TRCODE, SAFHA, BRANCH;
  END
  ELSE PRINT 'MALIYETHESAP tablosu yok.';

  IF @ymVar = 1
  BEGIN
    /* YariMamulCikis(..., "11", F/A, "2"/"4") ile ayni gruplama: SUM([Cimlenme Cop]) <> 0 */
    SET @sql = N'SELECT GRUPKODU, COUNT(*), SUM(cc) FROM (
                   SELECT GRUPKODU, SUM(ISNULL(' + @cCC + N', 0)) AS cc
                   FROM MALIYET.dbo.' + QUOTENAME(@nYM) + N' WHERE GRUPKODU IN (2, 4)
                   GROUP BY [Ekim No], ACTLINE, ITEMREF, STGRPCODE, FIDETIP, GRUPKODU, BRANCH
                   HAVING SUM(ISNULL(' + @cCC + N', 0)) <> 0) x GROUP BY GRUPKODU;';
    INSERT #ara (safha, gerekli, cc) EXEC sp_executesql @sql;
  END

  PRINT '--- Ara safha sayim farki (YARIMAMUL_MIKTAR) -> maliyet cikisi (MALIYETHESAP) ---';
  SELECT s.safha AS Safha, ISNULL(a.gerekli, 0) AS Fark_Satiri, CAST(ISNULL(a.cc, 0) AS decimal(18,0)) AS Cimlenme_Cop_Toplam,
         ISNULL(m11.satir, 0) AS TR11_Satir, CAST(ISNULL(m11.miktar, 0) AS decimal(18,0)) AS TR11_Miktar,
         ISNULL(m511.satir, 0) AS TR511_Satir, CAST(ISNULL(m511.tutar, 0) AS decimal(18,2)) AS TR511_Tutar
  FROM (VALUES (2), (4)) s(safha)
  LEFT JOIN #ara a ON a.safha = s.safha
  OUTER APPLY (SELECT SUM(satir) AS satir, SUM(miktar) AS miktar FROM #mh WHERE TRCODE = 11 AND SAFHA = CAST(s.safha AS nvarchar(5))) m11
  OUTER APPLY (SELECT SUM(satir) AS satir, SUM(tutar) AS tutar FROM #mh WHERE TRCODE = 511 AND SAFHA = CAST(s.safha AS nvarchar(5))) m511
  ORDER BY s.safha;

  PRINT '--- Calisan / son 2 dk aktif maliyet oturumlari (SQLCMD, SSMS ve BACKUP haric) ---';
  SELECT session_id, host, program, durum, ISNULL(komut, '-') AS komut, bosta_sn,
         CAST(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
              REPLACE(ISNULL(son_sorgu, N''), @donem, N'<donem>') COLLATE Latin1_General_BIN,
              NCHAR(199),N'C'),NCHAR(231),N'c'),NCHAR(286),N'G'),NCHAR(287),N'g'),NCHAR(304),N'I'),NCHAR(305),N'i'),
              NCHAR(214),N'O'),NCHAR(246),N'o'),NCHAR(350),N'S'),NCHAR(351),N's'),NCHAR(220),N'U'),NCHAR(252),N'u') AS varchar(160)) AS son_sorgu
  FROM #aktif ORDER BY calisiyor DESC, bosta_sn;
  PRINT 'MALIYETHESAP son yazma (index_usage_stats, sunucu yeniden baslayinca sifirlanir): ' + ISNULL(CONVERT(varchar(19), @mhSonYazma, 120), '-');

  DECLARE @n15 int = ISNULL((SELECT SUM(satir) FROM #mh WHERE TRCODE = 15), 0),
          @n515 int = ISNULL((SELECT SUM(satir) FROM #mh WHERE TRCODE = 515), 0);
  DECLARE @dsTamam bit = CASE WHEN @n15 > 0 AND @n515 > 0 AND @tDS IS NOT NULL AND @tDS >= ISNULL(@tHazSon, @tDS) THEN 1 ELSE 0 END;

  /* K01f1 */
  IF @mhVar = 0
    INSERT #sonuc VALUES ('K01f1', CASE WHEN @calisan + @yakin > 0 THEN 'UYARI' ELSE 'KALDI' END, N'DS_SATIRLARI: MALIYETHESAP_' + @donemA + N' tablosu yok'
      + CASE WHEN @calisan + @yakin > 0 THEN N' (uygulama calisiyor: ' + @aktifMsg + N')' ELSE N'' END);
  ELSE IF @dsTamam = 1 AND @calisan = 0
    INSERT #sonuc VALUES ('K01f1', 'GECTI', N'DS_SATIRLARI: TRCODE 15=' + CAST(@n15 AS nvarchar(12)) + N', 515=' + CAST(@n515 AS nvarchar(12))
      + N' satir; donem sonu adimi ' + CONVERT(nvarchar(16), @tDS, 120) + N' (hazirliktan sonra)');
  ELSE IF @calisan > 0 OR (@dsTamam = 0 AND @yakin > 0)
    INSERT #sonuc VALUES ('K01f1', 'UYARI', N'DS_SATIRLARI: maliyet su an calisiyor olabilir (' + @aktifMsg + N'); TRCODE 15=' + CAST(@n15 AS nvarchar(12))
      + N', 515=' + CAST(@n515 AS nvarchar(12)) + N' - bitince bu dosyayi ve diger kontrolleri tekrar calistir');
  ELSE
    INSERT #sonuc VALUES ('K01f1', 'KALDI', N'DS_SATIRLARI: maliyet tamamlanmamis - TRCODE 15=' + CAST(@n15 AS nvarchar(12)) + N', 515=' + CAST(@n515 AS nvarchar(12))
      + N', donem sonu adimi ' + ISNULL(CONVERT(nvarchar(16), @tDS, 120), N'YOK') + N', hazirlik bitisi ' + ISNULL(CONVERT(nvarchar(16), @tHazSon, 120), N'YOK')
      + N' -> diger kontrollerin sonuclari gecersiz');

  /* K01f2 */
  DECLARE @eksik nvarchar(300) = N'', @araOzet nvarchar(300) = N'';
  SELECT @eksik = @eksik + N' safha ' + CAST(a.safha AS nvarchar(2)) + N'(fark satiri ' + CAST(a.gerekli AS nvarchar(12)) + N', TR11 '
                  + CAST(ISNULL((SELECT SUM(satir) FROM #mh WHERE TRCODE = 11 AND SAFHA = CAST(a.safha AS nvarchar(5))), 0) AS nvarchar(12)) + N', TR511 '
                  + CAST(ISNULL((SELECT SUM(satir) FROM #mh WHERE TRCODE = 511 AND SAFHA = CAST(a.safha AS nvarchar(5))), 0) AS nvarchar(12)) + N')'
  FROM #ara a
  WHERE a.gerekli > 0
    AND (ISNULL((SELECT SUM(satir) FROM #mh WHERE TRCODE = 11 AND SAFHA = CAST(a.safha AS nvarchar(5))), 0) = 0
      OR ISNULL((SELECT SUM(satir) FROM #mh WHERE TRCODE = 511 AND SAFHA = CAST(a.safha AS nvarchar(5))), 0) = 0);
  SELECT @araOzet = @araOzet + N' safha ' + CAST(s.safha AS nvarchar(2)) + N': fark satiri ' + CAST(ISNULL(a.gerekli, 0) AS nvarchar(12))
                    + N', TR11 ' + CAST(ISNULL((SELECT SUM(satir) FROM #mh WHERE TRCODE = 11 AND SAFHA = CAST(s.safha AS nvarchar(5))), 0) AS nvarchar(12))
                    + N', TR511 ' + CAST(ISNULL((SELECT SUM(satir) FROM #mh WHERE TRCODE = 511 AND SAFHA = CAST(s.safha AS nvarchar(5))), 0) AS nvarchar(12)) + N';'
  FROM (VALUES (2), (4)) s(safha) LEFT JOIN #ara a ON a.safha = s.safha;

  IF @ver <> N'03'
    INSERT #sonuc VALUES ('K01f2', 'ATLA', N'ARA_SAFHA: ara safha sayim esitlemesi yalniz VER=03''te');
  ELSE IF ISNULL(@kodSAY, 'YOK') <> 'YENI'
    INSERT #sonuc VALUES ('K01f2', 'ATLA', N'ARA_SAFHA: SAYIM proc ' + ISNULL(@kodSAY, 'YOK') + N' - eski kodda safha 2/4 sayim esitlemesi yok (ornek Agustos-2026);' + @araOzet);
  ELSE IF @mhVar = 0 OR @ymVar = 0
    INSERT #sonuc VALUES ('K01f2', CASE WHEN @calisan + @yakin > 0 THEN 'UYARI' ELSE 'KALDI' END, N'ARA_SAFHA: MALIYETHESAP veya YARIMAMUL_MIKTAR tablosu yok');
  ELSE IF NOT EXISTS (SELECT 1 FROM #ara WHERE gerekli > 0)
    INSERT #sonuc VALUES ('K01f2', 'GECTI', N'ARA_SAFHA: safha 2/4''te sayim farki yok, ara safha cikisi gerekmiyor');
  ELSE IF @eksik = N''
    INSERT #sonuc VALUES ('K01f2', 'GECTI', N'ARA_SAFHA: sayim farki olan safhalarda TRCODE 11/511 var;' + @araOzet
      + N' (fark satiri > TR11 olabilir: girisi olmayan ekimler atlanir)');
  ELSE IF @dsTamam = 0 OR @calisan + @yakin > 0
    INSERT #sonuc VALUES ('K01f2', 'UYARI', N'ARA_SAFHA: eksik ama maliyet bitmemis/calisiyor:' + @eksik);
  ELSE
    INSERT #sonuc VALUES ('K01f2', 'KALDI', N'ARA_SAFHA: sayim farki var ama ara safha cikisi yok:' + @eksik
      + N' -> maliyet_arasafha_sayim adimi calismamis (maliyet eski exe ile mi calisti?)');

  /* K01f3 */
  IF @aktifHata IS NOT NULL
    INSERT #sonuc VALUES ('K01f3', 'UYARI', N'CALISMA: ' + @aktifHata);
  ELSE IF @calisan + @yakin = 0
    INSERT #sonuc VALUES ('K01f3', 'GECTI', N'CALISMA: MALIYET''te calisan/son 2 dk aktif uygulama oturumu ve MALIYETHESAP yazmasi yok');
  ELSE
    INSERT #sonuc VALUES ('K01f3', 'UYARI', N'CALISMA: ' + @aktifMsg + N' - hesaplama devam ediyor olabilir; bittiginden emin olup tekrar calistir');
END TRY
BEGIN CATCH
  INSERT #sonuc VALUES ('K01f', 'UYARI', N'bolum (f) calisma hatasi: ' + ERROR_MESSAGE());
END CATCH

/* =====================================================================
   (g) SAYIM_LOG ve sayim hata tablosu
   ===================================================================== */
BEGIN TRY
  PRINT '';
  PRINT '=== (g) SAYIM_LOG ve YARIMAMUL_MIKTAR_ERROR (sayimda olup kitapta olmayan) ===';
  IF @ver <> N'03'
  BEGIN
    INSERT #sonuc VALUES ('K01g1', 'ATLA', N'SAYIM_LOG: yalniz VER=03');
    INSERT #sonuc VALUES ('K01g2', 'ATLA', N'SAYIM_ERROR: yalniz VER=03');
  END
  ELSE
  BEGIN
    DECLARE @logN int = NULL, @logOzet nvarchar(400) = N'';
    IF OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nLOG), 'U') IS NOT NULL
    BEGIN
      IF OBJECT_ID('tempdb..#log') IS NOT NULL DROP TABLE #log;
      CREATE TABLE #log (STATUS int, BRANCH int, satir int, ornek nvarchar(200));
      SET @sql = N'SELECT STATUS, BRANCH, COUNT(*), MIN(LEFT(EXPLANATION, 200)) FROM MALIYET.dbo.' + QUOTENAME(@nLOG) + N' GROUP BY STATUS, BRANCH;';
      INSERT #log (STATUS, BRANCH, satir, ornek) EXEC sp_executesql @sql;
      SELECT @logN = ISNULL(SUM(satir), 0) FROM #log;
      SELECT @logOzet = @logOzet + N' STATUS ' + ISNULL(CAST(STATUS AS nvarchar(6)), N'NULL') + N'/isyeri ' + ISNULL(CAST(BRANCH AS nvarchar(6)), N'NULL')
                      + N': ' + CAST(satir AS nvarchar(12)) + N';' FROM #log ORDER BY STATUS, BRANCH;
      SELECT 'SAYIM_LOG' AS Tablo, ISNULL(CAST(STATUS AS varchar(6)), 'NULL') AS STATUS, ISNULL(CAST(BRANCH AS varchar(6)), 'NULL') AS Isyeri, satir AS Satir,
             CAST(ISNULL(ornek, N'') AS varchar(200)) AS Ornek_Aciklama
      FROM #log ORDER BY STATUS, BRANCH;
      DECLARE @tLOG datetime = (SELECT create_date FROM sys.objects WHERE name = @nLOG AND type = 'U');
      PRINT 'SAYIM_LOG satir sayisi: ' + CAST(@logN AS varchar(12)) + ' (olusma ' + ISNULL(CONVERT(varchar(19), @tLOG, 120), '-') + ')';
    END
    IF @logN IS NULL
      INSERT #sonuc VALUES ('K01g1', 'UYARI', N'SAYIM_LOG: ML_005_' + @ver + N'_SAYIM_LOG_' + @donemA + N' tablosu yok (SAYIM proc calismamis olabilir)');
    ELSE IF @logN = 0
      INSERT #sonuc VALUES ('K01g1', 'GECTI', N'SAYIM_LOG: tablo var, 0 satir (mevcut kod bu tabloyu olusturur ama yazmaz)');
    ELSE
      INSERT #sonuc VALUES ('K01g1', 'UYARI', N'SAYIM_LOG: ' + CAST(@logN AS nvarchar(12)) + N' kayit var, incele:' + @logOzet);

    DECLARE @errN int = NULL, @errCC float, @errCop float, @errSatis float, @errSarf float, @errDetay nvarchar(600) = N'';
    IF OBJECT_ID(N'MALIYET.dbo.' + QUOTENAME(@nERR), 'U') IS NOT NULL
    BEGIN
      IF OBJECT_ID('tempdb..#err') IS NOT NULL DROP TABLE #err;
      CREATE TABLE #err (GRUPKODU int, BRANCH int, EKIMNO nvarchar(30), ITEMREF int, stok float, sarf float, cc float, cop float, satis float);
      SET @sql = N'SELECT GRUPKODU, BRANCH, CAST([Ekim No] AS nvarchar(30)), ITEMREF, ISNULL(Stok, 0), ISNULL(Sarf, 0), ISNULL(' + @cCC + N', 0), ISNULL(' + @cCop + N', 0), ISNULL(' + @cSatis + N', 0)
                   FROM MALIYET.dbo.' + QUOTENAME(@nERR) + N';';
      INSERT #err EXEC sp_executesql @sql;
      SELECT @errN = COUNT(*), @errCC = SUM(cc), @errCop = SUM(cop), @errSatis = SUM(satis), @errSarf = SUM(sarf) FROM #err;
      SELECT TOP 30 GRUPKODU AS Safha, BRANCH AS Isyeri, EKIMNO AS Ekim_No, ITEMREF, CAST(stok AS decimal(18,0)) AS Stok, CAST(sarf AS decimal(18,0)) AS Sarf,
             CAST(cc AS decimal(18,0)) AS Cimlenme_Cop_sifirlanan, CAST(cop AS decimal(18,0)) AS Cop_sifirlanan, CAST(satis AS decimal(18,0)) AS Satis_sifirlanan
      FROM #err ORDER BY ABS(cc) DESC;
      SELECT @errDetay = @errDetay + N' safha ' + CAST(GRUPKODU AS nvarchar(3)) + N'/isyeri ' + ISNULL(CAST(BRANCH AS nvarchar(6)), N'NULL') + N' ekim ' + ISNULL(EKIMNO, N'?')
                       + N' (cimlenme cop ' + CAST(CAST(cc AS decimal(18,0)) AS nvarchar(30)) + N');'
      FROM (SELECT TOP 5 * FROM #err ORDER BY ABS(cc) DESC) x;
    END
    IF @errN IS NULL
      INSERT #sonuc VALUES ('K01g2', 'UYARI', N'SAYIM_ERROR: YARIMAMUL_MIKTAR_ERROR_' + @donemA + N' tablosu yok (SAYIM proc calismamis olabilir)');
    ELSE IF @errN = 0
      INSERT #sonuc VALUES ('K01g2', 'GECTI', N'SAYIM_ERROR: stok/uretim/transferi olmayan (sifirlanan) satir yok');
    ELSE
      INSERT #sonuc VALUES ('K01g2', 'UYARI', N'SAYIM_ERROR: ' + CAST(@errN AS nvarchar(12)) + N' satirin stok/uretim/transferi yok, Satis/Cop/Cimlenme Cop sifirlandi (cimlenme cop '
        + CAST(CAST(@errCC AS decimal(18,0)) AS nvarchar(30)) + N', sarf ' + CAST(CAST(@errSarf AS decimal(18,0)) AS nvarchar(30))
        + N') -> sayimda olup kitapta karsiligi olmayan ekim; fark maliyete girmez:' + @errDetay);
  END
END TRY
BEGIN CATCH
  INSERT #sonuc VALUES ('K01g', 'UYARI', N'bolum (g) calisma hatasi: ' + ERROR_MESSAGE());
END CATCH

/* =====================================================================
   SONUC satirlari (makinece okunur)
   ===================================================================== */
SONUC_YAZ:
DECLARE @kaldi int = (SELECT COUNT(*) FROM #sonuc WHERE durum = 'KALDI'),
        @uyari int = (SELECT COUNT(*) FROM #sonuc WHERE durum = 'UYARI'),
        @gecti int = (SELECT COUNT(*) FROM #sonuc WHERE durum = 'GECTI'),
        @atla  int = (SELECT COUNT(*) FROM #sonuc WHERE durum = 'ATLA');
DECLARE @kaldiKod nvarchar(200) = N'', @uyariKod nvarchar(200) = N'';
SELECT @kaldiKod = @kaldiKod + N' ' + kod FROM #sonuc WHERE durum = 'KALDI' ORDER BY sira;
SELECT @uyariKod = @uyariKod + N' ' + kod FROM #sonuc WHERE durum = 'UYARI' ORDER BY sira;
INSERT #sonuc (kod, durum, aciklama)
VALUES ('K01', CASE WHEN @kaldi > 0 THEN 'KALDI' WHEN @uyari > 0 THEN 'UYARI' WHEN @gecti > 0 THEN 'GECTI' ELSE 'ATLA' END,
        N'OZET ' + ISNULL(@donemA, '?') + N' VER=' + ISNULL(@verTxt, '?') + N': ' + CAST(@kaldi AS nvarchar(5)) + N' KALDI, ' + CAST(@uyari AS nvarchar(5)) + N' UYARI, '
        + CAST(@gecti AS nvarchar(5)) + N' GECTI, ' + CAST(@atla AS nvarchar(5)) + N' ATLA'
        + CASE WHEN @kaldiKod <> N'' THEN N'; KALDI:' + @kaldiKod ELSE N'' END
        + CASE WHEN @uyariKod <> N'' THEN N'; UYARI:' + @uyariKod ELSE N'' END);

PRINT '';
PRINT '=== SONUC (makinece okunur) ===';
/* aciklama NULL kalirsa (bos tarih/deger birlestirmesi) satir 'NULL' basilip kaybolmasin */
SELECT CAST('SONUC|' + kod + '|' + durum + '|' + REPLACE(REPLACE(REPLACE(ISNULL(aciklama, N'(aciklama uretilemedi: bos deger - dosyayi kontrol et)'), '|', '/'), CHAR(13), ' '), CHAR(10), ' ') AS varchar(1100)) AS SONUC
FROM #sonuc ORDER BY sira;
