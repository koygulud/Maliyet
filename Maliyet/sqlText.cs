using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Maliyet
{
    public static class Sqltext
    {

        //public static string logodatabase = "GOLDSON_TEST";
        //public static string fitapdatabase = "FITAP_H_";
        public static string logodatabase = "GOLDSON";
        public static string fitapdatabase = "FITAP_H";
        public static string maliyetdatabase = "MALIYET";
        public static string firmno = "005";
        public static string PeriodTumListe(string sart)
        {
            string _select = " SELECT * from ML_" + firmno + "_PERIOD WHERE 1=1   " + sart;


            return _select;
        }
        public static string PeriodListe(string sart)
        {
            string _select = " SELECT *, RIGHT( CAST(YEAR(TARIH2) AS nvarchar(5) ),2) + RIGHT('0' + CAST(MONTH(TARIH2) AS nvarchar(5)),2)    AS SAYIM_NR,CONVERT(  nVarchar(10),TARIH1,120) AS STRTARIH1,CONVERT(  nVarchar(10),TARIH2,120) AS STRTARIH2 from ML_" + firmno + "_PERIOD WHERE 1=1 and AKTIF='1' " + sart;


            return _select;
        }
        public static string VersiyonListe(string sart)
        {
            string _select = " SELECT * from ML_" + firmno + "_VERSIYON WHERE 1=1 and AKTIF='1' " + sart;


            return _select;
        }
        public static string KontrolRaporTipListe(string sart)
        {
            // string _select = " SELECT   'Çöp' As KOD UNION ALL  SELECT 'Satış' As KOD UNION ALL SELECT 'Çimlenme Kaybı' As KOD  UNION ALL SELECT 'Satış & Çimlenme Kaybı' As KOD   UNION ALL SELECT 'Üretim' As KOD    ";

            string _select = " SELECT  'Tohum' As KOD   UNION ALL SELECT 'Yarımamül' As KOD   UNION ALL SELECT 'Tümü' As KOD   ";

            return _select;
        }
        public static string RaporTipListe(string sart)
        {
           // string _select = " SELECT   'Çöp' As KOD UNION ALL  SELECT 'Satış' As KOD UNION ALL SELECT 'Çimlenme Kaybı' As KOD  UNION ALL SELECT 'Satış & Çimlenme Kaybı' As KOD   UNION ALL SELECT 'Üretim' As KOD    ";

            string _select = " SELECT  'Satış' As KOD   UNION ALL SELECT 'Üretim' As KOD    ";

            return _select;
        }

        public static string RaporlamaTipListe(string sart)
        {
            string _select = " SELECT   'Dönemler birleşmeyecek' As KOD UNION ALL  SELECT 'Dönemlerin ortalaması alınacak' As KOD    ";


            return _select;
        }

        public static string DonemSonuRaporTipListe(string sart)
        {
            string _select = " SELECT 'Ürün Gruplu' As KOD UNION ALL SELECT 'Ürün ve Safha Gruplu' As KOD   ";


            return _select;
        }
        public static string KategoriListe(string period)
        {
            // string _select = "SELECT DISTINCT KATEGORI FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"]";

            string _select = "SELECT * FROM ML_" + firmno + "_KATEGORI ORDER BY [Kategori Kodu]";

            return _select;
        }

        public static string KategoriToplam(string period, string versiyon, string sart, string kategori, string fieldname)
        {
            string _select =
             "SELECT KATEGORI,ROUND( SUM(ISNULL(TUTAR,0)),2)  AS  TUTAR,SATIRTIPI FROM (SELECT KATEGORI ,sum(ISNULL(TUTAR,0)) as TUTAR,'" + fieldname + "' AS SATIRTIPI FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] WHERE KATEGORI ='" + kategori + "' AND  MALIYETHESAPREF IN \r\n" +
             "( \r\n" +
             "select LOGICAREF FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE 1=1 " + sart + " \r\n" +
             ") GROUP BY KATEGORI \r\n" +
             "UNION ALL  \r\n" +
             "SELECT '" + kategori + "' AS KATEGORI,0 AS TUTAR, '" + fieldname + "' as SATIRTIPI  ) v GROUP BY KATEGORI,SATIRTIPI \r\n";
            return _select;
        }

        public static string OperasyonKategoriToplam(string period, string sart, string kategori, string fieldname, string versiyon)
        {
            //+ ' - ' + SPECODES.DEFINITION_ ,SPECODES.DEFINITION_

            //[ML_"+firmno+"_MALIYETHESAP_OPERASYON_Kasım-2017]

            string _select = "SELECT [Kategori Kodu] AS KATEGORI,CAST(round( SUM([Tutar]),2) AS decimal(18,2)) as TUTAR, '" + fieldname + "' AS SATIRTIPI    \r\n" +
            "    \r\n" +
           "FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_OPERASYON_" + period + "]  LEFT   JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_SPECODES SPECODES ON SPECODES.SPECODETYPE = 35 AND SPECODES.SPECODE =[Kategori Kodu]     LEFT OUTER JOIN " + Sqltext.logodatabase + ".DBO.LG_" + firmno + "_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Ünite Kodu] WHERE      [Kategori Kodu] ='" + kategori + "' GROUP BY  [Kategori Kodu]  ";


            // string _select = "SELECT [Kategori Kodu] AS KATEGORI, SUM([Tutar]) as TUTAR, '" + fieldname + "' AS SATIRTIPI    \r\n" +
            // "    \r\n" +
            //"FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + period+ "]  LEFT   JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_SPECODES SPECODES ON SPECODES.SPECODETYPE = 35 AND SPECODES.SPECODE =[Kategori Kodu]     LEFT OUTER JOIN "+Sqltext.logodatabase+".DBO.LG_"+firmno+"_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE TUR =(SELECT MAX(TUR) FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + period + "])  AND [Kategori Kodu] ='" + kategori + "' GROUP BY  [Kategori Kodu]  ";

            return _select;
        }



        public static string IcmalRaporDistinct(string sart, string distinct, string period, string versiyon)
        {
            string _select = "select  DISTINCT " + distinct + "     from [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETHESAP  \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE =   MALIYETHESAP.SAFHA      \r\n" +
            "LEFT JOIN [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF  \r\n" +

            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "WHERE 1=1   " + sart + "   \r\n";

            return _select;
        }


        public static string IcmalRaporGrup(string sart, string satirtipi, string satirtipfiltre, string period, string versiyon)
        {
            string _select = "select *, TUTAR /NULLIF(MIKTAR,0)  as BIRIMMALIYET from ( select '" + satirtipi + "' as SATIRTIPI,MALIYETHESAP.ACTLINE,MALIYETHESAP.UNITEKODU,EMCENTER.DEFINITION_,SUM(ISNULL(  MALIYETHESAP.MIKTAR   ,0))  AS MIKTAR, ( SELECT  SUM( MALIYETHESAP_KATEGORI.TUTAR) FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN (MALIYETHESAP.LOGICAREF) )      AS TUTAR,CASE MALIYETHESAP.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE 'Yok' END AS BRANCH,MALIYETHESAP.BRANCH  as BRANCH2  from [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE =  MALIYETHESAP.SAFHA      \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "WHERE 1=1  " + sart + " " + satirtipfiltre + "  \r\n" +
            "GROUP BY  \r\n" +
            " MALIYETHESAP.UNITEKODU,MALIYETHESAP.EKIMNO,MALIYETHESAP.ACTLINE,EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF,MALIYETHESAP.LOGICAREF,MALIYETHESAP.IOCODE,MALIYETHESAP.BRANCH )V \r\n";

            return _select;
        }
        public static string IcmalRaporGrupYariMamul(string sart, string satirtipi, string satirtipfiltre, string period, string versiyon, string groupplanno)
        {
            string _select = "select *,  TUTAR /NULLIF(MIKTAR,0)  as BIRIMMALIYET from ( select '" + satirtipi + "' as SATIRTIPI,MALIYETHESAP.ACTLINE,MALIYETHESAP.UNITEKODU,EMCENTER.DEFINITION_,SUM(ISNULL(  MALIYETHESAP.MIKTAR   ,0))  AS MIKTAR, ( SELECT  SUM( MALIYETHESAP_KATEGORI.TUTAR) FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN (MALIYETHESAP.LOGICAREF) )     AS TUTAR ,CASE MALIYETHESAP.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE 'Yok' END AS BRANCH,MALIYETHESAP.BRANCH  as BRANCH2  from [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE =   MALIYETHESAP.SAFHA      \r\n" +
            //"LEFT JOIN  [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF  \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "WHERE 1=1  " + sart + " " + satirtipfiltre + "  \r\n" +
            "GROUP BY  \r\n" +
            " MALIYETHESAP.UNITEKODU," + groupplanno + " MALIYETHESAP.ACTLINE,EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF,MALIYETHESAP.LOGICAREF,MALIYETHESAP.IOCODE,MALIYETHESAP.BRANCH )V \r\n";

            return _select;
        }

        public static string IcmalRaporGrupYariMamulDetay(string sart, string satirtipi, string satirtipfiltre, string trcode, string iocode, string period, string versiyon, string groupplanno)
        {

            string _select = "select *,  MALIYETHESAPGRUP.TUTAR / NULLIF(MALIYETHESAPGRUP.MIKTAR, 0) as BIRIMMALIYET from  \r\n" +
                "(select ITEMS.NAME AS[Malzeme Adı], ITEMS.CODE  AS[Malzeme Kodu],ITEMS.STGRPCODE, MALIYETHESAP.EKIMNO, MALIYETHESAP.SAFHA, UNITEGRUP.DEFINITION_ AS[SAFHA ADI], TRCODE as TRCODE, TRCODETYPE.DEFINITION_ AS[Hareket Tipi], MALIYETHESAP.ACTLINE, SUM(ISNULL(MALIYETHESAP.MIKTAR, 0))  AS MIKTAR, (SELECT  SUM(MALIYETHESAP_KATEGORI.TUTAR) FROM[ML_005_03_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN((select LOGICAREF from[ML_005_03_MALIYETHESAP_" + period + "] ICHESAP WHERE ICHESAP.SAFHA = MALIYETHESAP.SAFHA AND  ICHESAP.EKIMNO = MALIYETHESAP.EKIMNO AND   ICHESAP.ACTLINE = MALIYETHESAP.ACTLINE AND  ICHESAP.BRANCH = MALIYETHESAP.BRANCH   AND ICHESAP.TRCODE IN(CASE WHEN MALIYETHESAP.TRCODE = -1 THEN -1 WHEN MALIYETHESAP.TRCODE<500 THEN 500+MALIYETHESAP.TRCODE ELSE -100 END)  AND ICHESAP.IOCODE = MALIYETHESAP.IOCODE)) )     AS TUTAR, CASE MALIYETHESAP.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' Else 'Yok' END as BRANCH,MALIYETHESAP.BRANCH as BRANCH2,MALIYETHESAP.UNITEKODU from[ML_005_03_MALIYETHESAP_" + period + "] MALIYETHESAP  \r\n" +
                "LEFT JOIN GOLDSON.[dbo].LG_005_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE  \r\n" +
                "LEFT JOIN ML_005_UNITE UNITE ON UNITE.[EMCENTERREF]   = EMCENTER.LOGICALREF  \r\n" +
                "LEFT JOIN ML_005_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE = MALIYETHESAP.SAFHA  \r\n" +
                "LEFT JOIN GOLDSON.[dbo].LG_005_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.EKIMNO  \r\n" +
                "LEFT JOIN GOLDSON.[dbo].LG_005_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF  \r\n" +
                "LEFT JOIN ML_TRCODETYPE TRCODETYPE ON TRCODETYPE.NR = MALIYETHESAP.TRCODE  \r\n" +
                "WHERE 1 = 1    and TRCODE<500 AND MALIYETHESAP.EKIMNO>0 \r\n" +
                "GROUP BY  \r\n" +
                "MALIYETHESAP.SAFHA,MALIYETHESAP.TRCODE,MALIYETHESAP.UNITEKODU,ITEMS.STGRPCODE,TRCODETYPE.DEFINITION_,MALIYETHESAP.UNITEKODU, MALIYETHESAP.EKIMNO,MALIYETHESAP.ACTLINE,EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF ,MALIYETHESAP.IOCODE ,MALIYETHESAP.BRANCH,ITEMS.CODE  \r\n" +
                ")MALIYETHESAPGRUP  \r\n" +
                "OUTER APPLY(  \r\n" +
                "SELECT SUM(MIKTAR) AS KATEGORIMIKTAR,KAYNAKEKIMNO, KAYNAKFIDEKODU,KAYNAKFIDEADI, SUM(TUTAR) AS KATEGORITUTAR, SUM(TUTAR) / NULLIF(SUM(MIKTAR), 0) AS KATEGORIBIRIMMALIYET, KALEM, KALEMKODU, KATEGORI FROM(select  ( case WHEN ISNULL(KAYNAKEKIMNO,0)> 0 THEN KAYNAKEKIMNO ELSE 0 END ) KAYNAKEKIMNO ,SOURCEITEMS.CODE AS KAYNAKFIDEKODU,SOURCEITEMS.NAME AS KAYNAKFIDEADI,CASE WHEN MALIYETHESAP_KATEGORI.KATEGORI = 'D010' THEN  ITEMS.NAME ELSE(SELECT  DEFINITION_  FROM GOLDSON.[dbo].LG_005_specodes where CODETYPE = 1 AND SPECODETYPE = 35 AND SPECODE = MALIYETHESAP_KATEGORI.KATEGORI)  END as KALEM, CASE WHEN MALIYETHESAP_KATEGORI.KATEGORI = 'D010' THEN  ITEMS.CODE ELSE(SELECT  DEFINITION_  FROM GOLDSON.[dbo].LG_005_specodes where CODETYPE = 1 AND SPECODETYPE = 35 AND SPECODE = MALIYETHESAP_KATEGORI.KATEGORI)  END as KALEMKODU, CASE WHEN MALIYETHESAP_KATEGORI.KATEGORI <> 'D010' THEN NULL ELSE MALIYETHESAPDETAY.MIKTAR    END as MIKTAR, MALIYETHESAP_KATEGORI.KATEGORI, (MALIYETHESAP_KATEGORI.TUTAR)AS TUTAR  from[ML_005_03_MALIYETHESAP_" + period + "] MALIYETHESAPDETAY  \r\n" +
                "LEFT JOIN GOLDSON.[dbo].LG_005_EMCENTER EMCENTER ON MALIYETHESAPDETAY.UNITEKODU = EMCENTER.CODE  \r\n" +
                "LEFT JOIN ML_005_UNITE UNITE ON  UNITE.[EMCENTERREF] = EMCENTER.LOGICALREF  \r\n" +
                "LEFT JOIN ML_005_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE = MALIYETHESAPDETAY.SAFHA  \r\n" +
                "INNER JOIN[ML_005_03_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF = MALIYETHESAPDETAY.LOGICAREF  \r\n" +
                "LEFT JOIN GOLDSON.[dbo].LG_005_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAPDETAY.LOTREF  \r\n" +
                "LEFT JOIN GOLDSON.[dbo].LG_005_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAPDETAY.ITEMREF  \r\n" +
                "LEFT JOIN GOLDSON.[dbo].LG_005_ITEMS SOURCEITEMS ON SOURCEITEMS.LOGICALREF = ( case WHEN ISNULL(KAYNAKEKIMNO,0)> 0 THEN KAYNAKEKIMNO ELSE 0 END )   \r\n" +
                "WHERE 1 = 1    AND MALIYETHESAPDETAY.BRANCH = MALIYETHESAPGRUP.BRANCH2  and  MALIYETHESAPDETAY.EKIMNO = MALIYETHESAPGRUP.EKIMNO AND MALIYETHESAPDETAY.ACTLINE = MALIYETHESAPGRUP.ACTLINE and MALIYETHESAPDETAY.SAFHA = MALIYETHESAPGRUP.SAFHA and TRCODE IN(CASE WHEN MALIYETHESAPGRUP.TRCODE = -1 THEN - 1 WHEN MALIYETHESAPGRUP.TRCODE < 500 THEN 500 + MALIYETHESAPGRUP.TRCODE ELSE - 100 END))v GROUP BY  KAYNAKFIDEKODU,KAYNAKFIDEADI, KALEM,KALEMKODU, KATEGORI,KAYNAKEKIMNO  \r\n" +
                ")VS";
            return _select;

        }

            public static string IcmalRaporGrupYariMamul(string sart, string satirtipi, string satirtipfiltre, string trcode, string iocode, string period, string versiyon, string groupplanno)
        {
            string _select = "";
            if (groupplanno == "")
            {
                _select = "select *,  TUTAR /NULLIF(MIKTAR,0)  as BIRIMMALIYET from ( select '" + satirtipi + "' as SATIRTIPI, MALIYETHESAP.UNITEKODU,EMCENTER.DEFINITION_,SUM(ISNULL(  MALIYETHESAP.MIKTAR   ,0))  AS MIKTAR, ( SELECT  SUM( MALIYETHESAP_KATEGORI.TUTAR) FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN (  (select LOGICAREF from  [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] ICHESAP WHERE ICHESAP.SAFHA  =  MALIYETHESAP.SAFHA AND  ICHESAP.EKIMNO IN ( SELECT ICHESAP2.EKIMNO FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] ICHESAP2  WHERE   1=1 " + satirtipfiltre + "    and ICHESAP2.ITEMREF = MALIYETHESAP.ITEMREF AND ICHESAP2.SAFHA =  MALIYETHESAP.SAFHA    ) AND ICHESAP.TRCODE IN (" + trcode + ")  AND ICHESAP.IOCODE =" + iocode + ")) )     AS TUTAR ,CASE MALIYETHESAP.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' ELSE 'Yok' END AS BRANCH ,MALIYETHESAP.BRANCH from [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
                             "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
                             "LEFT JOIN ML_" + firmno + "_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
                             "LEFT JOIN ML_" + firmno + "_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE =    MALIYETHESAP.SAFHA   \r\n" +
                             "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
                             "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
                             "WHERE 1=1  " + sart + " " + satirtipfiltre + "  \r\n" +
                             "GROUP BY  \r\n" +
                             "MALIYETHESAP.SAFHA,MALIYETHESAP.UNITEKODU, EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF ,MALIYETHESAP.IOCODE ,MALIYETHESAP.BRANCH)V \r\n";

            }
            else
            {
                //_select = "select *,  TUTAR /NULLIF(MIKTAR,0)  as BIRIMMALIYET from ( select '" + satirtipi + "' as SATIRTIPI,MALIYETHESAP.ACTLINE,MALIYETHESAP.UNITEKODU,EMCENTER.DEFINITION_,SUM(ISNULL(  MALIYETHESAP.MIKTAR   ,0))  AS MIKTAR, ( SELECT  SUM( MALIYETHESAP_KATEGORI.TUTAR) FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN (  (select LOGICAREF from  [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] ICHESAP WHERE ICHESAP.SAFHA  =  MALIYETHESAP.SAFHA AND  ICHESAP.EKIMNO =MALIYETHESAP.EKIMNO AND   ICHESAP.ACTLINE =MALIYETHESAP.ACTLINE  AND ICHESAP.TRCODE IN (" + trcode + ")  AND ICHESAP.IOCODE =" + iocode + ")) )     AS TUTAR  from [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
                //"LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
                //"LEFT JOIN ML_"+firmno+"_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
                //"LEFT JOIN ML_"+firmno+"_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE =    MALIYETHESAP.SAFHA   \r\n" +
                //"LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
                //"LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
                //"WHERE 1=1  " + sart + " " + satirtipfiltre + "  \r\n" +
                //"GROUP BY  \r\n" +
                //"MALIYETHESAP.SAFHA,MALIYETHESAP.UNITEKODU," + groupplanno + "MALIYETHESAP.ACTLINE,EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF ,MALIYETHESAP.IOCODE )V \r\n";

                string filtre = "";
                if (satirtipi == "Db Stok" || satirtipi == "Ds Stok")
                {
                    filtre = " AND ICHESAP.UNITEKODU = MALIYETHESAP.UNITEKODU";
                }

                _select = "select *,  TUTAR /NULLIF(MIKTAR,0)  as BIRIMMALIYET from ( select '" + satirtipi + "' as SATIRTIPI,MALIYETHESAP.ACTLINE,MALIYETHESAP.UNITEKODU,EMCENTER.DEFINITION_,SUM(ISNULL(  MALIYETHESAP.MIKTAR   ,0))  AS MIKTAR, ( SELECT  SUM( MALIYETHESAP_KATEGORI.TUTAR) FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN (  (select LOGICAREF from  [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] ICHESAP WHERE ICHESAP.SAFHA  =  MALIYETHESAP.SAFHA AND  ICHESAP.EKIMNO =MALIYETHESAP.EKIMNO AND   ICHESAP.ACTLINE =MALIYETHESAP.ACTLINE AND  ICHESAP.BRANCH=MALIYETHESAP.BRANCH  " + filtre + " AND ICHESAP.TRCODE IN (" + trcode + ")  AND ICHESAP.IOCODE =" + iocode + ")) )     AS TUTAR ,CASE MALIYETHESAP.BRANCH WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' Else 'Yok' END as BRANCH,MALIYETHESAP.BRANCH as BRANCH2 from [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
                "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
                "LEFT JOIN ML_" + firmno + "_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
                "LEFT JOIN ML_" + firmno + "_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE =    MALIYETHESAP.SAFHA   \r\n" +
                "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
                "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
                "WHERE 1=1  " + sart + " " + satirtipfiltre + "  \r\n" +
                "GROUP BY  \r\n" +
                "MALIYETHESAP.SAFHA,MALIYETHESAP.UNITEKODU," + groupplanno + "MALIYETHESAP.ACTLINE,EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF ,MALIYETHESAP.IOCODE ,MALIYETHESAP.BRANCH)V \r\n";

            }

            return _select;
        }

        public static string IcmalRaporGrupYariMamulSatisDenge(string sart, string satirtipi, string satirtipfiltre, string trcode, string iocode, string period, string versiyon)
        {
            string _select = "select *,  TUTAR /NULLIF(MIKTAR,0)  as BIRIMMALIYET from ( select '" + satirtipi + "' as SATIRTIPI,MALIYETHESAP.ACTLINE,MALIYETHESAP.UNITEKODU,EMCENTER.DEFINITION_,SUM(ISNULL(  MALIYETHESAP.MIKTAR   ,0))  AS MIKTAR, ( SELECT  SUM( MALIYETHESAP_KATEGORI.TUTAR) FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN (  (select LOGICAREF from  [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] ICHESAP WHERE ISNULL(ICHESAP.UNITEKODU,0) = ISNULL(MALIYETHESAP.UNITEKODU,0) AND  ICHESAP.EKIMNO =MALIYETHESAP.EKIMNO AND   ICHESAP.ACTLINE =MALIYETHESAP.ACTLINE  AND ICHESAP.TRCODE IN (" + trcode + ")  AND ICHESAP.IOCODE =" + iocode + ")) )     AS TUTAR  from [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE =   MALIYETHESAP.SAFHA     \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "WHERE 1=1  " + sart + " " + satirtipfiltre + "  \r\n" +
            "GROUP BY  \r\n" +
            "MALIYETHESAP.UNITEKODU,MALIYETHESAP.EKIMNO,MALIYETHESAP.ACTLINE,EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF ,MALIYETHESAP.IOCODE )V \r\n";

            return _select;
        }
        //public static string IcmalRaporGrupYariMamul(string sart, string satirtipi, string satirtipfiltre,string trcode ,string iocode)
        //{
        //    string _select = "select *,  TUTAR /NULLIF(MIKTAR,0)  as BIRIMMALIYET from ( select '" + satirtipi + "' as SATIRTIPI,MALIYETHESAP.UNITEKODU,EMCENTER.DEFINITION_,SUM(ISNULL(  MALIYETHESAP.MIKTAR *  CASE WHEN IOCODE = 1 THEN 1 ELSE -1 END ,0))  AS MIKTAR, ( SELECT  SUM( MALIYETHESAP_KATEGORI.TUTAR) FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN (  (select LOGICAREF from  [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] ICHESAP WHERE ISNULL(ICHESAP.UNITEKODU,0) = ISNULL(MALIYETHESAP.UNITEKODU,0) AND  ICHESAP.EKIMNO =MALIYETHESAP.EKIMNO AND ICHESAP.TRCODE IN (" + trcode + ") AND ITEMREF>-1 AND ICHESAP.IOCODE =" + iocode + ")) ) *  CASE WHEN IOCODE = 1 THEN 1 ELSE -1 END    AS TUTAR  from [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
        //    "LEFT JOIN LG_"+firmno+"_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
        //    "LEFT JOIN ML_"+firmno+"_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
        //    "LEFT JOIN ML_"+firmno+"_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF   \r\n" +
        //    "LEFT JOIN LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
        //    "LEFT JOIN LG_"+firmno+"_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
        //    "WHERE 1=1  " + sart + " " + satirtipfiltre + "  \r\n" +
        //    "GROUP BY  \r\n" +
        //    "MALIYETHESAP.UNITEKODU,MALIYETHESAP.EKIMNO,EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF,MALIYETHESAP.LOGICAREF,MALIYETHESAP.IOCODE )V \r\n";

        //    return _select;
        //}

        public static string IcmalRaporKategori(string sart, string satirtipfiltre, string period, string versiyon, string branch)
        {
            string _select = "select   (SELECT  DEFINITION_  FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_specodes where CODETYPE=1 AND SPECODETYPE =35 AND SPECODE= MALIYETHESAP_KATEGORI.KATEGORI)    as KALEM,MALIYETHESAP_KATEGORI.KATEGORI, SUM(MALIYETHESAP_KATEGORI.TUTAR)  AS TUTAR  from [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE =   MALIYETHESAP.SAFHA      \r\n" +
            "LEFT JOIN  [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF  \r\n" +
              "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "WHERE 1=1   " + sart + " " + satirtipfiltre + " " + branch + "     \r\n" +
            "GROUP BY  \r\n" +
            "  MALIYETHESAP_KATEGORI.KATEGORI ORDER BY MALIYETHESAP_KATEGORI.KATEGORI \r\n";

            return _select;
        }

        public static string IcmalRaporKategoriUretim(string sart, string satirtipfiltre, string period, string versiyon)
        {
            string _select = "SELECT SUM(MIKTAR) AS MIKTAR,SUM(TUTAR) AS TUTAR,SUM(TUTAR)/NULLIF(SUM(MIKTAR),0) AS BIRIMMALIYET,KALEM,KATEGORI FROM( select CASE WHEN MALIYETHESAP_KATEGORI.KATEGORI = 'D010' THEN  ITEMS.NAME ELSE (SELECT  DEFINITION_  FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_specodes where CODETYPE=1 AND SPECODETYPE =35 AND SPECODE= MALIYETHESAP_KATEGORI.KATEGORI)  END as KALEM, CASE WHEN MALIYETHESAP_KATEGORI.KATEGORI <> 'D010' THEN NULL ELSE MALIYETHESAP.MIKTAR    END as MIKTAR,MALIYETHESAP_KATEGORI.KATEGORI ,  (MALIYETHESAP_KATEGORI.TUTAR)    AS TUTAR  from [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE =   MALIYETHESAP.SAFHA      \r\n" +
            "INNER JOIN  [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF  \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "WHERE 1=1   " + sart + " " + satirtipfiltre + "   )v GROUP BY   KALEM,KATEGORI \r\n" +
            " ORDER BY  KATEGORI \r\n";

            return _select;
        }


        public static string DengeRaporKategori(string period, string versiyon, string kategori, string satirtipi, string sart)
        {
            string _select = "SELECT KATEGORI, SUM(TUTAR) AS TUTAR,'" + satirtipi + "' as SATIRTIPI  FROM( select CASE WHEN MALIYETHESAP_KATEGORI.KATEGORI = 'D010' THEN  ITEMS.NAME ELSE (SELECT  DEFINITION_  FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_specodes where CODETYPE=1 AND SPECODETYPE =35 AND SPECODE= MALIYETHESAP_KATEGORI.KATEGORI)  END as KALEM, CASE WHEN MALIYETHESAP_KATEGORI.KATEGORI <> 'D010' THEN NULL ELSE MALIYETHESAP.MIKTAR    END as MIKTAR,MALIYETHESAP_KATEGORI.KATEGORI ,  (MALIYETHESAP_KATEGORI.TUTAR)    AS TUTAR  from [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE =   MALIYETHESAP.SAFHA      \r\n" +
            "INNER JOIN  [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF  \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "WHERE 1=1  and MALIYETHESAP_KATEGORI.KATEGORI ='" + kategori + "'   " + sart + "    )v GROUP BY    KATEGORI \r\n" +
            " ORDER BY  KATEGORI \r\n";
            return _select;
        }
        public static string IcmalRaporBos(string satirtipi)
        {
            string _select = "select '" + satirtipi + "' as SATIRTIPI,NULL AS UNITEKODU,NULL AS  DEFINITION_, NULL AS MIKTAR,  NULL AS TUTAR ";


            return _select;
        }



        public static string UniteListeKalemDagilim(string sart)
        {
            string _select = " SELECT CODE from " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER WHERE 1=1 and  " + sart + " ORDER BY CODE";


            return _select;
        }
        public static string UrunListe(string sart)
        {
            string _select = " SELECT LOGICALREF,CODE,NAME," + fitapdatabase + ".DBO.T(ITEMS.CODE,'') AS FIDETIP from " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS WHERE 1=1   and (" + fitapdatabase + ".DBO.F(ITEMS.CODE) = 'F' or " + fitapdatabase + ".DBO.F(ITEMS.CODE) = 'A')   " + sart + "  ORDER BY ITEMS.NAME ";


            return _select;
        }
        public static string DuzAsiKontrol(int itemref)
        {
            string _select = " SELECT " + fitapdatabase + ".DBO.F(ITEMS.CODE) FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS WHERE ITEMS.LOGICALREF =" + itemref;


            return _select;
        }
        public static string UstAnacListe(int itemref, string versiyon, string period)
        {
            string _select = " SELECT STCREF,LINENO_ FROM MALIYET.dbo.[ML_" + firmno + "_" + versiyon + "_STCOMPLN_" + period + "] STCOMPLN WHERE STCOMPLN.MAINCREF =" + itemref + " order by LINENO_";


            return _select;
        }
        public static string IcmalPeriodListe(string sart)
        {
            string _select = " SELECT  * from ML_" + firmno + "_ICMAL_PERIOD WHERE 1=1 " + sart;


            return _select;
        }
        public static string PeriodDetayListe(string sart)
        {
            string _select = " SELECT  * from ML_" + firmno + "_ICMAL_PERIOD_DETAY WHERE 1=1 " + sart;


            return _select;
        }
        public static string OperasyonListe(string sart)
        {
            string _select = " SELECT * from ML_" + firmno + "_OPERASYON WHERE 1=1 " + sart;


            return _select;
        }
        public static string RotaListe(string sart)
        {
            string _select = " SELECT * from ML_" + firmno + "_ROTA WHERE 1=1 " + sart;


            return _select;
        }
        public static string RotaOperasyon(string sart)
        {
            string _select = " SELECT * from ML_" + firmno + "_ROTA_OPERASYON WHERE 1=1 " + sart;


            return _select;
        }
        public static string HedefKaynakUnite(string sart)
        {
            string _select = " SELECT * from ML_" + firmno + "_KAYNAK_HEDEF_UNITE WHERE 1=1 " + sart;


            return _select;
        }
        public static string ReceteDetay(string sart)
        {
            string _select = " SELECT * from ML_" + firmno + "_RECETE_DETAY_2019 RECETE_DETAY \r\n" +

            "WHERE 1=1 " + sart;


            return _select;
        }

        public static string UrunBirim(string itemref)
        {
            string _select = " SELECT CODE,LOGICALREF FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_UNITSETL WHERE UNITSETREF=(SELECT UNITSETREF FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS WHERE LOGICALREF=" + itemref + ") AND MAINUNIT=1";

            return _select;
        }
        public static string UniteListe(string sart)
        {
            string _select = "SELECT EMCENTER.LOGICALREF AS EMCENTERLOGICALREF, EMCENTER.CODE AS KOD, EMCENTER.DEFINITION_ AS AD, \r\n" +
            "UNITE.*, \r\n" +
            "[Depo Adı] = L_CAPIWHOUSE.NAME, \r\n" +
            "[Değişken Hesaplama Tipi] = DEGISKEN_HESAP_TIP.AD, \r\n" +
            "[Sabit Hesaplama Tipi] = SABIT_HESAP_TIP.AD, \r\n" +
            "[Birim] = BIRIM.AD, \r\n" +
            "[Ana Ünite Tip] = ANA_UNITE_TIP.AD, \r\n" +
            "[Depo] = L_CAPIWHOUSE.NAME \r\n" +
            "FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITE UNITE ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF  \r\n" +
            "LEFT JOIN  ML_" + firmno + "_DEGISKEN_HESAP_TIP DEGISKEN_HESAP_TIP ON DEGISKEN_HESAP_TIP.LOGICALREF=UNITE.DEGISKEN_HESAP_TIPREF \r\n" +
            "LEFT JOIN  ML_" + firmno + "_SABIT_HESAP_TIP  SABIT_HESAP_TIP ON SABIT_HESAP_TIP.LOGICALREF=UNITE.SABIT_HESAP_TIPREF \r\n" +
            "LEFT JOIN  ML_" + firmno + "_BIRIM  BIRIM ON UNITE.BIRIMREF=BIRIM.LOGICALREF \r\n" +
            "LEFT JOIN  ML_" + firmno + "_ANA_UNITE_TIP  ANA_UNITE_TIP ON ANA_UNITE_TIP.LOGICALREF= UNITE.ANA_UNITE_TIPREF \r\n" +

            "LEFT JOIN  " + Sqltext.logodatabase + ".DBO.L_CAPIWHOUSE  L_CAPIWHOUSE ON L_CAPIWHOUSE.LOGICALREF= UNITE.DEPOREF AND L_CAPIWHOUSE.FIRMNR= " + Convert.ToInt32( firmno) + " where EMCENTER.CYPHCODE='720-730'   " + sart + " \r\n";

            return _select;
        }
        public static string UniteKalemListe(string sart)
        {
            string _select = " SELECT * FROM ML_" + firmno + "_UNITE_KALEM WHERE 1=1" + sart;

            return _select;
        }
        public static string UniteDepoListe(string sart)
        {
            string _select = " SELECT * FROM ML_" + firmno + "_UNITE_DEPO WHERE 1=1" + sart;

            return _select;
        }
        public static string UniteKatsayiListe(string sart)
        {
            string _select = " SELECT * FROM ML_" + firmno + "_UNITE_KATSAYI WHERE 1=1" + sart;

            return _select;
        }

        public static string UniteVeriListe(string sart)
        {
            string _select = "SELECT ICMAL.*,EMCENTER.CODE AS KOD,EMCENTER.DEFINITION_ AS AD FROM ML_" + firmno + "_ICMAL ICMAL  \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = ICMAL.EMCENTERREF  \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITE UNITE ON UNITE.EMCENTERREF = EMCENTER.LOGICALREF   WHERE EMCENTER.CYPHCODE='720-730' and      EMCENTER.ACTIVE =0  \r\n";

            return _select;
        }

        public static string SorguListe(string sart, int periodref)
        {
            string _select = "SELECT \r\n" +
            "[Kalem Kodu]=ITEMS.CODE, \r\n" +
            "[Kalem Açıklaması]=ITEMS.NAME, \r\n" +
            "Lotno=SERILOTN.CODE, \r\n" +
            // ( CASE WHEN TRCODE IN (6)    THEN -1 ELSE 1 END )*
            "Miktar=SUM( (CASE  WHEN STLINE.IOCODE IN(1,2) THEN 1 ELSE -1 END) *CASE WHEN SLTRANS.LOGICALREF IS NULL THEN STLINE.AMOUNT ELSE SLTRANS.MAINAMOUNT END), \r\n" +
            "Birim=(select CODE FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_UNITSETL WHERE UNITSETREF=ITEMS.UNITSETREF AND MAINUNIT=1), \r\n" +
             "Ambar =LCAPIWHOUSE.NAME,[Ambar No] =LCAPIWHOUSE.NR, \r\n" +
            // "Tutar=SUM( ( CASE WHEN TRCODE IN (6)    THEN -1 ELSE 1 END ) * (CASE WHEN STLINE.IOCODE IN(1,2) THEN 1 ELSE -1 END)*(VATMATRAH+DIFFPRICE)), \r\n" +
            "Tutar=SUM(  (CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END)*CASE WHEN SLTRANS.LOGICALREF IS NULL THEN  (VATMATRAH+DIFFPRICE) else ((VATMATRAH+DIFFPRICE)/STLINE.AMOUNT*(STLINE.UINFO2/STLINE.UINFO1))*SLTRANS.MAINAMOUNT   END) , \r\n" +
            // ( CASE WHEN TRCODE IN (6)    THEN -1 ELSE 1 END ) *
            "[Tutar USD]=SUM( (CASE    WHEN STLINE.IOCODE IN(1,2) THEN 1 ELSE -1 END)*((VATMATRAH+DIFFPRICE)/NULLIF(REPORTRATE,0))), \r\n" +
            "Slref=SERILOTN.LOGICALREF, \r\n" +
            "Stockref=ITEMS.LOGICALREF \r\n" +
            "FROM " + Sqltext.logodatabase + "..LG_" + firmno + "_01_STLINE STLINE \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + "..LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + "..LG_" + firmno + "_01_SLTRANS SLTRANS ON SLTRANS.STTRANSREF =STLINE.LOGICALREF  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + "..LG_" + firmno + "_01_SERILOTN SERILOTN ON SLTRANS.SLREF =SERILOTN.LOGICALREF \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + "..L_CAPIWHOUSE LCAPIWHOUSE ON LCAPIWHOUSE.NR = STLINE.SOURCEINDEX \r\n" +
            "WHERE  LCAPIWHOUSE.FIRMNR= " + Convert.ToInt32( firmno) + " and  TRCODE IN (1,6) AND LINETYPE=0 AND STLINE.CANCELLED=0 AND BILLED=1  and STLINE.DATE_ BETWEEN (SELECT TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF = " + periodref + ")   AND \r\n" +
            "ITEMS.LOGICALREF=STLINE.STOCKREF " + sart + " GROUP  BY LCAPIWHOUSE.NAME,LCAPIWHOUSE.NR,ITEMS.LOGICALREF,ITEMS.CODE,ITEMS.NAME,ITEMS.UNITSETREF,SERILOTN.CODE,SERILOTN.LOGICALREF,ITEMS.LOGICALREF \r\n";

            return _select;
        }
        public static string BaglantisizUniteListe(string sart, int periodref)
        {

            //"SELECT CODE as KOD,DEFINITION_ AS AD FROM  LG_"+firmno+"_EMCENTER EMCENTER WHERE EMCENTER.LOGICALREF NOT IN (   \r\n" +
            //"SELECT  ICMAL.EMCENTERREF  FROM LG_"+firmno+"_EMCENTER EMCENTER  \r\n" +
            //"LEFT JOIN  ML_"+firmno+"_ICMAL ICMAL  ON EMCENTER.LOGICALREF  = ICMAL.EMCENTERREF  \r\n" +
            //"LEFT JOIN  ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIOD  ON ICMAL_PERIOD.ICMALREF  = ICMAL.LOGICALREF  \r\n" +
            //"WHERE  (CODE LIKE 'A1%' OR CODE LIKE 'A2%')   AND ICMAL_PERIOD.PERIODREF =" + periodref + "  \r\n" +
            //") AND (CODE LIKE 'A1%' OR CODE LIKE 'A2%')   \r\n";

            // string _select = "SELECT * FROM (SELECT CODE as KOD,DEFINITION_ AS AD,(select [UNITEKISI].KULLANICI from [UNITEKISI]  UNITEKISI where UNITEKISI.UNITE =CODE )  as KULLANICI  FROM  LG_"+firmno+"_EMCENTER EMCENTER WHERE EMCENTER.ACTIVE = 0 AND  EMCENTER.LOGICALREF NOT IN (    \r\n" +
            //"SELECT  ISNULL(ICMAL.EMCENTERREF,0)  FROM LG_"+firmno+"_EMCENTER EMCENTER   \r\n" +
            //"LEFT JOIN  ML_"+firmno+"_ICMAL ICMAL  ON EMCENTER.LOGICALREF  = ICMAL.EMCENTERREF   \r\n" +
            //"LEFT JOIN  ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIOD  ON ICMAL_PERIOD.ICMALREF  = ICMAL.LOGICALREF   \r\n" +
            //"LEFT JOIN  ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAY  ON ICMAL_PERIOD_DETAY.ICMALPERIODREF  = ICMAL_PERIOD.LOGICALREF   \r\n" +
            //"WHERE ( (CODE LIKE 'A1%' OR CODE LIKE 'A2%' OR CODE LIKE 'B1%' OR CODE LIKE 'B2%')   AND ICMAL_PERIOD.PERIODREF =" + periodref + "   \r\n" +
            //") AND (CODE LIKE 'A1%' OR CODE LIKE 'A2%' OR CODE LIKE 'B1%' OR CODE LIKE 'B2%')   OR ICMAL_PERIOD_DETAY.LOGICALREF IS NULL))V  WHERE KOD  LIKE 'A1%' OR KOD LIKE 'A2%' OR KOD  LIKE 'B1%' OR KOD LIKE 'B2%' \r\n";
            string _select = "SELECT KOD,AD,SORUMLU,LOGICALREF FROM (SELECT CODE as KOD,DEFINITION_ AS AD,(select [UNITEKISI].KULLANICI from [UNITEKISI]  UNITEKISI where UNITEKISI.UNITE =CODE )  as SORUMLU,EMCENTER.LOGICALREF AS EMCENTERREF,ICMAL.LOGICALREF FROM  " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER LEFT JOIN  ML_" + firmno + "_ICMAL ICMAL  ON EMCENTER.LOGICALREF  = ICMAL.EMCENTERREF   WHERE   EMCENTER.LOGICALREF NOT IN (   \r\n" +
            "SELECT  ISNULL(ICMAL.EMCENTERREF,0)  FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER   \r\n" +
            "LEFT JOIN  ML_" + firmno + "_ICMAL ICMAL  ON EMCENTER.LOGICALREF  = ICMAL.EMCENTERREF   \r\n" +
            "LEFT JOIN  ML_" + firmno + "_ICMAL_PERIOD ICMAL_PERIOD  ON ICMAL_PERIOD.ICMALREF  = ICMAL.LOGICALREF   \r\n" +
            "LEFT JOIN  ML_" + firmno + "_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAY  ON ICMAL_PERIOD_DETAY.ICMALPERIODREF  = ICMAL_PERIOD.LOGICALREF   \r\n" +
            "WHERE ( (CODE LIKE 'A1%' OR CODE LIKE 'A2%' OR CODE LIKE 'B1%' OR CODE LIKE 'B2%')   AND ICMAL_PERIOD.PERIODREF =" + periodref + " AND ICMAL_PERIOD_DETAY.LOGICALREF IS NOT NULL   \r\n" +
            ")  ))V  WHERE (KOD  LIKE 'A1%' OR KOD LIKE 'A2%' OR KOD  LIKE 'B1%' OR KOD LIKE 'B2%' ) \r\n" +
            "AND (ISNULL(KOD,'') IN ( \r\n" +
            "select  \r\n" +
            "ISNULL( EMCENTER.CODE ,'') \r\n" +
            "FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_EMFLINE EMFLINE  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=EMFLINE.ACCOUNTREF  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_ACCDISTDETLN ACCDISTDETLN ON ACCDISTDETLN.PREVLINEREF =EMFLINE.LOGICALREF  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON EMCENTER.LOGICALREF=ACCDISTDETLN.CENTERREF  \r\n" +
            "LEFT OUTER JOIN  " + Sqltext.logodatabase + ".dbo.LG_EXCHANGE_" + Sqltext.firmno + " EXCHANGE ON crtype = 1 and EDATE = EMFLINE.DOCDATE   \r\n" +
            "WHERE EMFLINE.CANCELLED=0   AND ( EMUHACC.CODE LIKE '720%' OR EMUHACC.CODE LIKE '730%' ) AND EMFLINE.DOCDATE BETWEEN  (SELECT TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =  " + periodref + " ) AND  (SELECT TARIH2 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =  " + periodref + " )   \r\n" +
           
            ") OR EMCENTERREF IN (SELECT EMCENTERREF FROM  ML_" + firmno + "_ICMAL_PERIOD_DETAY  WHERE      ICMALPERIODREF  IN (SELECT LOGICALREF FROM ML_" + firmno + "_ICMAL_PERIOD WHERE PERIODREF =  " + periodref + "))) \r\n";


            return _select;
        }

        public static string YarimamulDuzeltme(string sart, string periodkod, string versiyon)
        {
            string _select = "SELECT * FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_DUZELTME_" + periodkod + "] where 1=1 " + sart;


            return _select;
        }
        public static string YarimamulDuzeltmeCikis(string sart, string periodkod, string versiyon)
        {
            string _select = "SELECT SUM(Satış) as Satış,SUm(Çöp) as Çöp FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_DUZELTME_" + periodkod + "] where 1=1 " + sart;


            return _select;
        }

        public static string UniteKategoriToplam(string sart, int periodref)
        {
            string _select = "select * from  [" + logodatabase + "].[dbo].[vML_" + firmno + "_UNITEKATEGORITOPLAM] where 1=1 " + sart;
            return _select;
        }


        public static string MaliyetHesapGirisBirimMaliyet(string sart, string periodkod, string versiyon)
        {
            string _select = "SELECT   ISNULL( SUM(ISNULL(TUTAR,0))/ SUM(NULLIF(ISNULL(MIKTAR,0),0)),0) as BirimFiyat  FROM    [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + periodkod + "]  MALIYETHESAP WHERE  1=1    " + sart;

            return _select;

        }

        public static string MaliyetHesapRapor(string sart, string period, string versiyon)
        {
            string _select = "select   MALIYETHESAP.MIKTAR,MALIYETHESAP.UNITEKODU,MALIYETHESAP.EKIMNO,MALIYETHESAP.ACTLINE,EMCENTER.DEFINITION_,MALIYETHESAP_KATEGORI.KATEGORI,MALIYETHESAP_KATEGORI.TUTAR, CASE WHEN MALIYETHESAP.ITEMREF = -1 THEN 'Operasyon Maliyeti' ELSE ITEMS.NAME END AS ITEMNAME,UNITEGRUP.DEFINITION_ AS SAFHAADI  from [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
           "LEFT JOIN " + Sqltext.logodatabase + "..LG_" + firmno + "_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
           "LEFT JOIN " + Sqltext.maliyetdatabase + "..ML_" + firmno + "_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF \r\n" +
           "LEFT JOIN " + Sqltext.maliyetdatabase + "..ML_" + firmno + "_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE = MALIYETHESAP.SAFHA  \r\n" +
           "LEFT JOIN  " + Sqltext.maliyetdatabase + "..[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF \r\n" +
           "LEFT JOIN " + Sqltext.logodatabase + "..LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF  \r\n" +
           "WHERE MALIYETHESAP.EKIMNO>0  \r\n";
            return _select;
        }
        public static string DonemIciLotsuzHareketDokumu(string sart)
        {
            //Tutar=SUM(  (CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END)*  (VATMATRAH+DIFFPRICE)    
            string _select = "SELECT ITEMREF,TRCODE,SUM(MIKTAR) AS MIKTAR,SUM(TUTAR) AS TUTAR,BRANCH FROM (SELECT ITEMS.LOGICALREF AS ITEMREF,STLINE.TRCODE,SUM(AMOUNT  * ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) AS MIKTAR,SUM((CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END)*(VATMATRAH+DIFFPRICE))  AS TUTAR, WHOUSE.DIVISNR AS BRANCH  FROM    " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_01_STLINE] STLINE  INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_STFICHE STFICHE ON STFICHE.LOGICALREF = STLINE.STFICHEREF  INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = STLINE.STOCKREF  INNER JOIN  " + Sqltext.logodatabase + ".[dbo].L_CAPIWHOUSE WHOUSE ON WHOUSE.NR = STLINE.SOURCEINDEX AND WHOUSE.FIRMNR = " + Convert.ToInt32( firmno) + " WHERE ITEMS.ACTIVE=0  AND  ITEMS.CARDTYPE =10  AND ITEMS.TRACKTYPE =0  AND STLINE.LINETYPE =0 AND STLINE.CANCELLED = 0  " + sart + " GROUP BY STLINE.TRCODE,ITEMS.LOGICALREF , WHOUSE.DIVISNR)V GROUP BY ITEMREF,TRCODE, BRANCH      ";
            return _select;
        }

        public static string DonemIciLotsuzHareketCikisDokumu(string sart, string period, string versiyon)
        {
            //Tutar=SUM(  (CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END)*  (VATMATRAH+DIFFPRICE)    
            string _select = "SELECT ITEMREF,TRCODE,SUM(MIKTAR) AS MIKTAR,SUM(TUTAR) AS TUTAR,BRANCH,URETIM FROM (SELECT ITEMS.LOGICALREF AS ITEMREF,STLINE.TRCODE,SUM(AMOUNT  * ISNULL((UINFO2/NULLIF(UINFO1,0)),0) ) AS MIKTAR,SUM((CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END)*(VATMATRAH+DIFFPRICE))  AS TUTAR, case when   LEFT(EMUHACC.CODE,2) NOT IN ('15','71') THEN 0 ELSE 1 END AS URETIM, WHOUSE.DIVISNR AS BRANCH  FROM     " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_01_STLINE] STLINE INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_STFICHE STFICHE ON STFICHE.LOGICALREF = STLINE.STFICHEREF left JOIN  " + Sqltext.logodatabase + ".[dbo].L_CAPIWHOUSE WHOUSE ON WHOUSE.NR = STLINE.SOURCEINDEX AND WHOUSE.FIRMNR =" + Convert.ToInt32(firmno) + " LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=STLINE.ACCOUNTREF  INNER JOIN [" + logodatabase + "].[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = STLINE.STOCKREF    WHERE ITEMS.ACTIVE=0  AND  ITEMS.CARDTYPE =10  AND ITEMS.TRACKTYPE =0  AND STLINE.LINETYPE =0 AND STLINE.CANCELLED = 0 AND STLINE.STOCKREF IN (select  DISTINCT  ITEMREF FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE TRCODE IN (0,1) AND ISNULL(EKIMNO,0)=0 AND ISNULL(LOTREF,0) =0 AND ITEMREF IS NOT NULL) " + sart + " GROUP BY STLINE.TRCODE,ITEMS.LOGICALREF ,WHOUSE.DIVISNR,LEFT(EMUHACC.CODE,2)  )V GROUP BY ITEMREF,TRCODE, BRANCH,URETIM    ";
            return _select;
        }

        public static string DonemIciLotsuzHareketTransferDokumu(string sart, string period, string versiyon)
        {
            //Tutar=SUM(  (CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END)*  (VATMATRAH+DIFFPRICE)    
            string _select = "SELECT ITEMREF, TRCODE,SUM(MIKTAR) AS MIKTAR,SUM(TUTAR) AS TUTAR,BRANCH FROM (SELECT ITEMS.LOGICALREF AS ITEMREF,STLINE.TRCODE,SUM(AMOUNT  * ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) AS MIKTAR,SUM((CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END)*(VATMATRAH+DIFFPRICE))  AS TUTAR,WHOUSE.DIVISNR AS BRANCH  FROM     " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_01_STLINE] STLINE INNER JOIN   " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_01_STFICHE] STFICHE ON STFICHE.LOGICALREF = STLINE.STFICHEREF  INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = STLINE.STOCKREF  left JOIN " + Sqltext.logodatabase + ".[dbo].L_CAPIWHOUSE WHOUSE ON WHOUSE.NR = STLINE.SOURCEINDEX AND WHOUSE.FIRMNR =" + Convert.ToInt32( firmno) + " WHERE ITEMS.ACTIVE=0  AND  ITEMS.CARDTYPE =10  AND ITEMS.TRACKTYPE =0  AND STLINE.LINETYPE =0 AND STLINE.CANCELLED = 0 AND STLINE.STOCKREF IN (select  DISTINCT  ITEMREF FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE TRCODE IN (0,1) AND ISNULL(EKIMNO,0)=0 AND ISNULL(LOTREF,0) =0 AND ITEMREF IS NOT NULL) " + sart + " GROUP BY STLINE.TRCODE,ITEMS.LOGICALREF,WHOUSE.DIVISNR    )V GROUP BY ITEMREF,TRCODE, BRANCH    ";
            return _select;
        }
        public static string DonemIciLotluHareketDokumu(string sart)
        {
            //string _select = "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT)  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_STLINE] STLINE WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT), SLREF FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS WHERE   CANCELLED = 0  " + sart + " GROUP BY FICHETYPE ,SLREF    ";
            //return _select; 
            //
            //TRCODE 1 iken her zaman + tutar veren sorgu
            //string _select = "SELECT * FROM (SELECT ITEMREF,TRCODE,SUM(MIKTAR) AS MIKTAR,SLREF,SUM(TUTAR) AS TUTAR,INVENNO AS AMBAR,EMCENTER.CODE as UNITEKODU,CASE WHEN LEFT(EMCENTER.CODE,1) ='A' THEN 0 ELSE '50' END AS BRANCH  FROM (  \r\n" +
            //"SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT  *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) AS MIKTAR, TUTAR = CASE WHEN FICHETYPE =50 THEN 0 ELSE ( SELECT    SUM(VATMATRAH) / SUM( CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END * AMOUNT  * ISNULL((UINFO2/NULLIF(UINFO1,0)),0) )  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_STLINE] STLINE  \r\n" +
            //"WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT  *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) END, SLREF ,INVENNO,ITEMREF  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS  \r\n" +
            //"WHERE CANCELLED = 0     " + sart + "    GROUP BY ITEMREF,FICHETYPE ,SLREF,STTRANSREF ,INVENNO)V \r\n" +
            //"LEFT JOIN L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  V.INVENNO AND L_CAPIWHOUSE.FIRMNR = " + Convert.ToInt32( firmno) + " \r\n" +
            //"LEFT JOIN   [ML_"+firmno+"_UNITE_DEPO]  UNITE_DEPO ON UNITE_DEPO.DEPOREF =L_CAPIWHOUSE.LOGICALREF \r\n" +
            //"LEFT JOIN [ML_"+firmno+"_UNITE] UNITE ON UNITE.LOGICALREF = UNITE_DEPO.UNITEREF  \r\n" +
            //"LEFT JOIN [LG_"+firmno+"_EMCENTER] EMCENTER ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF \r\n" + 
            //"GROUP BY TRCODE ,SLREF,INVENNO ,EMCENTER.CODE,ITEMREF  )V WHERE UNITEKODU IS NOT NULL \r\n";

            string _select = "SELECT * FROM (SELECT ITEMREF,TRCODE,SUM(MIKTAR) AS MIKTAR,ITEMREF AS SLREF,SUM(ISNULL(NULLIF(TUTAR,0),0.01)) AS TUTAR,INVENNO AS AMBAR,EMCENTER.CODE as UNITEKODU,CASE WHEN LEFT(EMCENTER.CODE,1) ='A' THEN 0 ELSE '50' END AS BRANCH  FROM (  \r\n" +
           "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) AS MIKTAR, TUTAR = CASE WHEN FICHETYPE =50 THEN 0 ELSE ( SELECT    SUM(VATMATRAH) / SUM(AMOUNT  * ISNULL((UINFO2/NULLIF(UINFO1,0)),0) )  FROM     " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_01_STLINE] STLINE  \r\n" +
           "WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT  *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) END,  INVENNO,ITEMREF  FROM     " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_01_SLTRANS] SLTRANS   LEFT JOIN   " + Sqltext.logodatabase + ".[dbo].L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  SLTRANS.INVENNO   AND L_CAPIWHOUSE.FIRMNR = " + Convert.ToInt32( firmno) + "  \r\n" +
           "WHERE CANCELLED = 0    AND (SLTRANS.FICHETYPE <> 25  OR((SLTRANS.FICHETYPE = 25 AND SLTRANS.GUID IN(  \r\n" +
           "SELECT GUID FROM " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_01_SLTRANS] SLTRANS0  LEFT JOIN  " + Sqltext.logodatabase + ".[dbo].L_CAPIWHOUSE L_CAPIWHOUSE0 ON L_CAPIWHOUSE0.NR = SLTRANS0.INVENNO AND L_CAPIWHOUSE0.FIRMNR = " + Convert.ToInt32( firmno) + "  WHERE SLTRANS0.GUID = SLTRANS.GUID AND L_CAPIWHOUSE0.DIVISNR <> L_CAPIWHOUSE.DIVISNR AND SLTRANS.LOGICALREF <> SLTRANS0.LOGICALREF  \r\n" +
           "))))  \r\n" +
           "  " + sart + "    GROUP BY ITEMREF,FICHETYPE , STTRANSREF ,INVENNO)V \r\n" +
           "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  V.INVENNO AND L_CAPIWHOUSE.FIRMNR = " + Convert.ToInt32( firmno) + " \r\n" +
           "LEFT JOIN   " + Sqltext.maliyetdatabase + ".[dbo].[ML_" + firmno + "_UNITE_DEPO]  UNITE_DEPO ON UNITE_DEPO.DEPOREF =L_CAPIWHOUSE.LOGICALREF \r\n" +
           "LEFT JOIN " + Sqltext.maliyetdatabase + ".[dbo].[ML_" + firmno + "_UNITE] UNITE ON UNITE.LOGICALREF = UNITE_DEPO.UNITEREF  \r\n" +
           "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_EMCENTER] EMCENTER ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF \r\n" +
           "GROUP BY TRCODE , INVENNO ,EMCENTER.CODE,ITEMREF    )V WHERE UNITEKODU IS NOT NULL   \r\n";



            //   string _select = "SELECT * FROM (SELECT ITEMREF,TRCODE,SUM(MIKTAR) AS MIKTAR,ITEMREF AS SLREF,SUM(TUTAR) AS TUTAR,INVENNO AS AMBAR,EMCENTER.CODE as UNITEKODU,CASE WHEN LEFT(EMCENTER.CODE,1) ='A' THEN 0 ELSE '50' END AS BRANCH  FROM (  \r\n" +
            //"SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) AS MIKTAR, TUTAR = CASE WHEN FICHETYPE =50 THEN 0 ELSE ( SELECT    SUM(VATMATRAH) / SUM(AMOUNT  * ISNULL((UINFO2/NULLIF(UINFO1,0)),0) )  FROM     " + Sqltext.logodatabase + ".[dbo].[LG_"+firmno+"_01_STLINE] STLINE  \r\n" +
            //"WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT  *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) END,  INVENNO,ITEMREF  FROM     " + Sqltext.logodatabase + ".[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS   LEFT JOIN   " + Sqltext.logodatabase + ".[dbo].L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  SLTRANS.INVENNO   AND L_CAPIWHOUSE.FIRMNR = 4  \r\n" +
            //"WHERE CANCELLED = 0    AND (SLTRANS.FICHETYPE <> 25  OR((SLTRANS.FICHETYPE = 25 AND SLTRANS.GUID IN(  \r\n" +
            //"SELECT GUID FROM " + Sqltext.logodatabase + ".[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS0  LEFT JOIN  " + Sqltext.logodatabase + ".[dbo].L_CAPIWHOUSE L_CAPIWHOUSE0 ON L_CAPIWHOUSE0.NR = SLTRANS0.INVENNO AND L_CAPIWHOUSE0.FIRMNR = 4  WHERE SLTRANS0.GUID = SLTRANS.GUID AND L_CAPIWHOUSE0.DIVISNR <> L_CAPIWHOUSE.DIVISNR AND SLTRANS.LOGICALREF <> SLTRANS0.LOGICALREF  \r\n" +
            //"))))  \r\n" +
            //"  " + sart + "    GROUP BY ITEMREF,FICHETYPE , STTRANSREF ,INVENNO)V \r\n" +
            //"LEFT JOIN " + Sqltext.logodatabase + ".[dbo].L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  V.INVENNO AND L_CAPIWHOUSE.FIRMNR = 4 \r\n" +
            //"LEFT JOIN   " + Sqltext.maliyetdatabase + ".[dbo].[ML_"+firmno+"_UNITE_DEPO]  UNITE_DEPO ON UNITE_DEPO.DEPOREF =L_CAPIWHOUSE.LOGICALREF \r\n" +
            //"LEFT JOIN " + Sqltext.maliyetdatabase + ".[dbo].[ML_"+firmno+"_UNITE] UNITE ON UNITE.LOGICALREF = UNITE_DEPO.UNITEREF  \r\n" +
            //"LEFT JOIN " + Sqltext.logodatabase + ".[dbo].[LG_"+firmno+"_EMCENTER] EMCENTER ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF \r\n" +
            //"GROUP BY TRCODE , INVENNO ,EMCENTER.CODE,ITEMREF  )V WHERE UNITEKODU IS NOT NULL \r\n";

            //string _select = "SELECT * FROM (SELECT ITEMREF,TRCODE,SUM(MIKTAR) AS MIKTAR,SLREF,SUM(TUTAR) AS TUTAR,INVENNO AS AMBAR,EMCENTER.CODE as UNITEKODU,CASE WHEN LEFT(EMCENTER.CODE,1) ='A' THEN 0 ELSE '50' END AS BRANCH  FROM (  \r\n" +
            // "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) AS MIKTAR, TUTAR = CASE WHEN FICHETYPE =50 THEN 0 ELSE ( SELECT    SUM(VATMATRAH) / SUM(AMOUNT  * ISNULL((UINFO2/NULLIF(UINFO1,0)),0) )  FROM     " + Sqltext.logodatabase + ".[dbo].[LG_"+firmno+"_01_STLINE] STLINE  \r\n" +
            // "WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT  *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) END, SLREF ,INVENNO,ITEMREF  FROM     " + Sqltext.logodatabase + ".[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS   LEFT JOIN   "+ Sqltext.logodatabase+ ".[dbo].L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  SLTRANS.INVENNO   AND L_CAPIWHOUSE.FIRMNR = 4  \r\n" +
            // "WHERE CANCELLED = 0    AND (SLTRANS.FICHETYPE <> 25  OR((SLTRANS.FICHETYPE = 25 AND SLTRANS.GUID IN(  \r\n" +
            // "SELECT GUID FROM " + Sqltext.logodatabase + ".[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS0  LEFT JOIN  "+ Sqltext.logodatabase+ ".[dbo].L_CAPIWHOUSE L_CAPIWHOUSE0 ON L_CAPIWHOUSE0.NR = SLTRANS0.INVENNO AND L_CAPIWHOUSE0.FIRMNR = 4  WHERE SLTRANS0.GUID = SLTRANS.GUID AND L_CAPIWHOUSE0.DIVISNR <> L_CAPIWHOUSE.DIVISNR AND SLTRANS.LOGICALREF <> SLTRANS0.LOGICALREF  \r\n" +
            // "))))  \r\n" +
            // "  " + sart + "    GROUP BY ITEMREF,FICHETYPE ,SLREF,STTRANSREF ,INVENNO)V \r\n" +
            // "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  V.INVENNO AND L_CAPIWHOUSE.FIRMNR = 4 \r\n" +
            // "LEFT JOIN   " + Sqltext.maliyetdatabase + ".[dbo].[ML_"+firmno+"_UNITE_DEPO]  UNITE_DEPO ON UNITE_DEPO.DEPOREF =L_CAPIWHOUSE.LOGICALREF \r\n" +
            // "LEFT JOIN " + Sqltext.maliyetdatabase + ".[dbo].[ML_"+firmno+"_UNITE] UNITE ON UNITE.LOGICALREF = UNITE_DEPO.UNITEREF  \r\n" +
            // "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].[LG_"+firmno+"_EMCENTER] EMCENTER ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF \r\n" + 
            // "GROUP BY TRCODE ,SLREF,INVENNO ,EMCENTER.CODE,ITEMREF  )V WHERE UNITEKODU IS NOT NULL \r\n";
            return _select;
        }
        public static string DonemIciLotluTransferDokumu(string sart)
        {
            //string _select = "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT)  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_STLINE] STLINE WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT), SLREF FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS WHERE   CANCELLED = 0  " + sart + " GROUP BY FICHETYPE ,SLREF    ";

            //return _select;


            string _select = ";WITH Transfers AS(SELECT * FROM (SELECT ITEMREF,TRCODE,SUM(MIKTAR) AS MIKTAR, ITEMREF AS SLREF,SUM(ISNULL(NULLIF(TUTAR,0),0.01)) AS TUTAR,INVENNO AS AMBAR,EMCENTER.CODE as UNITEKODU,CASE WHEN LEFT(EMCENTER.CODE,1) ='A' THEN 0 ELSE '50' END AS BRANCH  FROM (  \r\n" +
            "SELECT FICHETYPE AS  TRCODE,SUM(  CASE WHEN  SLTRANS.IOCODE IN(1) THEN 1 ELSE -1 END * AMOUNT  *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) AS MIKTAR, TUTAR = CASE WHEN FICHETYPE =50 THEN 0 ELSE ( SELECT    SUM(VATMATRAH) / SUM( CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END * AMOUNT  * ISNULL((UINFO2/NULLIF(UINFO1,0)),0) )  FROM     [" + logodatabase + "].[dbo].[LG_" + firmno + "_01_STLINE] STLINE  \r\n" +
            "WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT  *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) END, ITEMREF AS SLREF ,INVENNO,ITEMREF  FROM     [" + logodatabase + "].[dbo].[LG_" + firmno + "_01_SLTRANS] SLTRANS  INNER JOIN " + logodatabase + "..LG_" + firmno + "_01_STFICHE STFICHE ON STFICHE.LOGICALREF = SLTRANS.STFICHEREF  LEFT JOIN [" + logodatabase + "].[dbo].L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  SLTRANS.INVENNO   AND L_CAPIWHOUSE.FIRMNR = " + Convert.ToInt32( firmno) + "  \r\n" +
            "WHERE SLTRANS.CANCELLED = 0    AND (SLTRANS.FICHETYPE <> 25  OR((SLTRANS.FICHETYPE = 25 AND SLTRANS.GUID IN(  \r\n" +
            "SELECT GUID FROM " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_01_SLTRANS] SLTRANS0  LEFT JOIN " + Sqltext.logodatabase + "..L_CAPIWHOUSE L_CAPIWHOUSE0 ON L_CAPIWHOUSE0.NR = SLTRANS0.INVENNO AND L_CAPIWHOUSE0.FIRMNR = " + Convert.ToInt32( firmno) + "  WHERE SLTRANS0.GUID = SLTRANS.GUID AND L_CAPIWHOUSE0.DIVISNR <> L_CAPIWHOUSE.DIVISNR AND SLTRANS.LOGICALREF <> SLTRANS0.LOGICALREF  \r\n" +
            "))))  \r\n" +
            "   " + sart + "    GROUP BY ITEMREF,FICHETYPE ,STTRANSREF ,INVENNO)V \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  V.INVENNO AND L_CAPIWHOUSE.FIRMNR = " + Convert.ToInt32( firmno) + " \r\n" +
            "LEFT JOIN " + Sqltext.maliyetdatabase + ".[dbo].[ML_" + firmno + "_UNITE_DEPO]  UNITE_DEPO ON UNITE_DEPO.DEPOREF =L_CAPIWHOUSE.LOGICALREF \r\n" +
            "LEFT JOIN " + Sqltext.maliyetdatabase + ".[dbo].[ML_" + firmno + "_UNITE] UNITE ON UNITE.LOGICALREF = UNITE_DEPO.UNITEREF  \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_EMCENTER] EMCENTER ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF \r\n" +
            "GROUP BY TRCODE ,INVENNO ,EMCENTER.CODE,ITEMREF  )V WHERE UNITEKODU IS NOT NULL)  " +
            "SELECT * FROM ( SELECT ITEMREF,SLREF,  TRCODE, CASE WHEN COUNT(*)> 1 THEN MIN(MIKTAR)-MAX(MIKTAR) ELSE MIN(MIKTAR) END AS MIKTAR,CASE WHEN COUNT(*) > 1 THEN MIN(TUTAR)-MAX(TUTAR) ELSE MIN(TUTAR) END AS TUTAR,UNITEKODU = (SELECT TOP 1 Transfers2.UNITEKODU FROM Transfers Transfers2 WHERE Transfers2.MIKTAR = MIN(Transfers.MIKTAR) and Transfers2.TUTAR = MIN(Transfers.TUTAR) and Transfers2.SLREF = Transfers.SLREF),BRANCH = (SELECT TOP 1 Transfers2.BRANCH FROM Transfers Transfers2 WHERE Transfers2.MIKTAR = MIN(Transfers.MIKTAR) and  Transfers2.TUTAR = MIN(Transfers.TUTAR) and Transfers2.SLREF = Transfers.SLREF) \r\n" +
            "FROM Transfers \r\n" +
            "GROUP BY ITEMREF,TRCODE ,SLREF)V WHERE  (MIKTAR) <>0 \r\n";


            //string _select = ";WITH Transfers AS(SELECT * FROM (SELECT ITEMREF,TRCODE,SUM(MIKTAR) AS MIKTAR,SLREF,SUM(TUTAR) AS TUTAR,INVENNO AS AMBAR,EMCENTER.CODE as UNITEKODU,CASE WHEN LEFT(EMCENTER.CODE,1) ='A' THEN 0 ELSE '50' END AS BRANCH  FROM (  \r\n" +
            // "SELECT FICHETYPE AS  TRCODE,SUM(  CASE WHEN  SLTRANS.IOCODE IN(1) THEN 1 ELSE -1 END * AMOUNT  *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) AS MIKTAR, TUTAR = CASE WHEN FICHETYPE =50 THEN 0 ELSE ( SELECT    SUM(VATMATRAH) / SUM( CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END * AMOUNT  * ISNULL((UINFO2/NULLIF(UINFO1,0)),0) )  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_STLINE] STLINE  \r\n" +
            // "WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT  *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) END, SLREF ,INVENNO,ITEMREF  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS  INNER JOIN "+Sqltext.logodatabase+"..LG_"+firmno+"_01_STFICHE STFICHE ON STFICHE.LOGICALREF = SLTRANS.STFICHEREF \r\n" +
            // "WHERE SLTRANS.CANCELLED = 0     " + sart + "    GROUP BY ITEMREF,FICHETYPE ,SLREF,STTRANSREF ,INVENNO)V \r\n" +
            // "LEFT JOIN L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  V.INVENNO AND L_CAPIWHOUSE.FIRMNR = 4 \r\n" +
            // "LEFT JOIN   [ML_"+firmno+"_UNITE_DEPO]  UNITE_DEPO ON UNITE_DEPO.DEPOREF =L_CAPIWHOUSE.LOGICALREF \r\n" +
            // "LEFT JOIN [ML_"+firmno+"_UNITE] UNITE ON UNITE.LOGICALREF = UNITE_DEPO.UNITEREF  \r\n" +
            // "LEFT JOIN [LG_"+firmno+"_EMCENTER] EMCENTER ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF \r\n" +
            // "GROUP BY TRCODE ,SLREF,INVENNO ,EMCENTER.CODE,ITEMREF  )V WHERE UNITEKODU IS NOT NULL)   SELECT ITEMREF, TRCODE, CASE WHEN COUNT(*)> 1 THEN MIN(MIKTAR)-MAX(MIKTAR) ELSE MIN(MIKTAR) END AS MIKTAR,SLREF,CASE WHEN COUNT(*) > 1 THEN MIN(TUTAR)-MAX(TUTAR) ELSE MIN(TUTAR) END AS TUTAR,UNITEKODU = (SELECT Transfers2.UNITEKODU FROM Transfers Transfers2 WHERE Transfers2.MIKTAR = MIN(Transfers.MIKTAR)  and Transfers2.SLREF = Transfers.SLREF),BRANCH = (SELECT Transfers2.BRANCH FROM Transfers Transfers2 WHERE Transfers2.MIKTAR = MIN(Transfers.MIKTAR)  and Transfers2.SLREF = Transfers.SLREF) \r\n" +
            // "FROM Transfers \r\n" +
            // "GROUP BY ITEMREF,TRCODE,SLREF \r\n";






            return _select;
        }


        public static string AylikGirisHammaddeListesi(string sart, string period, string versiyon)
        {
            string _select = "select  DISTINCT  ITEMREF FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE TRCODE IN (0,1) AND ISNULL(EKIMNO,0)=0  AND ITEMREF IS NOT NULL " + sart;
            return _select;
        }
        //public static string DonemIciLotluHareketDokumu(string sart)
        //{
        //    //string _select = "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT)  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_STLINE] STLINE WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT), SLREF FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS WHERE   CANCELLED = 0  " + sart + " GROUP BY FICHETYPE ,SLREF    ";

        //    //return _select;

        //    string _select = "SELECT TRCODE,SUM(MIKTAR) AS MIKTAR,SLREF,SUM(TUTAR) AS TUTAR,INVENNO AS AMBAR,EMCENTER.CODE as UNITEKODU FROM (  \r\n" +
        //    "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT  * (UINFO2/UINFO1)) AS MIKTAR, TUTAR = CASE WHEN FICHETYPE =50 THEN 0 ELSE (SELECT SUM(VATMATRAH) / SUM(AMOUNT  * (UINFO2/UINFO1))  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_STLINE] STLINE  \r\n" +
        //    "WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT  * (UINFO2/UINFO1)) END, SLREF ,INVENNO  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS  \r\n" +
        //    "WHERE CANCELLED = 0    " + sart + "    GROUP BY FICHETYPE ,SLREF,STTRANSREF ,INVENNO)V \r\n" +
        //    "LEFT JOIN L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  V.INVENNO AND L_CAPIWHOUSE.FIRMNR = 4 \r\n" +
        //    "LEFT JOIN   [ML_"+firmno+"_UNITE_DEPO]  UNITE_DEPO ON UNITE_DEPO.DEPOREF =L_CAPIWHOUSE.LOGICALREF \r\n" +
        //    "LEFT JOIN [ML_"+firmno+"_UNITE] UNITE ON UNITE.LOGICALREF = UNITE_DEPO.UNITEREF  \r\n" +
        //    "LEFT JOIN [LG_"+firmno+"_EMCENTER] EMCENTER ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF \r\n" +
        //    "GROUP BY TRCODE ,SLREF,INVENNO ,EMCENTER.CODE \r\n";
        //    return _select;
        //}
        public static string DonemIciLotluHareketDokumuSayi(string sart)
        {
            //string _select = "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT)  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_STLINE] STLINE WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT), SLREF FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS WHERE   CANCELLED = 0  " + sart + " GROUP BY FICHETYPE ,SLREF    ";

            //return _select;

            string _select = "  \r\n" +
            "SELECT  COUNT(*) FROM     " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_01_SLTRANS] SLTRANS  \r\n" +
            "WHERE CANCELLED = 0    " + sart + "     \r\n";

            return _select;
        }

        public static string DonemIciLotluAmbarliHareketDokumu(string sart, string period, string versiyon)
        {
            //string _select = "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT)  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_STLINE] STLINE WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT), SLREF FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS WHERE   CANCELLED = 0  " + sart + " GROUP BY FICHETYPE ,SLREF    ";

            //return _select;

            //string _select = "SELECT TRCODE,SUM(MIKTAR) AS MIKTAR,SLREF,SUM(TUTAR) AS TUTAR,INVENNO FROM (  \r\n" +
            //"SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT),INVENNO  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_STLINE] STLINE  \r\n" +
            //"WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT), SLREF,INVENNO FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS  \r\n" +
            //"WHERE CANCELLED = 0      " + sart + " GROUP BY FICHETYPE ,SLREF,STTRANSREF )V GROUP BY TRCODE ,SLREF,INVENNO \r\n";
            //return _select;

            //string _select = "SELECT  SUM(MIKTAR) AS MIKTAR,SLREF,SUM(TUTAR) AS TUTAR,INVENNO AS AMBAR,EMCENTER.CODE as UNITEKODU FROM (    \r\n" +
            //"SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT  * (UINFO2/UINFO1)) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT  * (UINFO2/UINFO1))  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_STLINE] STLINE   \r\n" +
            //"WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT  * (UINFO2/UINFO1)), SLREF ,INVENNO  FROM     ["+Sqltext.logodatabase+"].[dbo].[LG_"+firmno+"_01_SLTRANS] SLTRANS   \r\n" +
            //"WHERE CANCELLED = 0  " +sart + " GROUP BY FICHETYPE ,SLREF,STTRANSREF ,INVENNO)V  \r\n" +
            //"LEFT JOIN L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  V.INVENNO AND L_CAPIWHOUSE.FIRMNR = 4  \r\n" +
            //"LEFT JOIN [ML_"+firmno+"_UNITE_DEPO]  UNITE_DEPO ON UNITE_DEPO.DEPOREF =L_CAPIWHOUSE.LOGICALREF  \r\n" +
            //"LEFT JOIN [ML_"+firmno+"_UNITE] UNITE ON UNITE.LOGICALREF = UNITE_DEPO.UNITEREF  \r\n" +
            //"LEFT JOIN [LG_"+firmno+"_EMCENTER] EMCENTER ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF  \r\n" +
            //"GROUP BY  SLREF,INVENNO ,EMCENTER.CODE order by SLREF  \r\n";

            string _select = " SELECT ITEMREF,LOTREF,SUM(MIKTAR) AS MIKTAR, UNITEKODU,BRANCH FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE 1=1     " + sart + " GROUP BY UNITEKODU,LOTREF,ITEMREF,BRANCH ";
            return _select;


        }
        public static string DonemIciHareketDokumu(string sart, string period, string versiyon)
        {
            string _select = " SELECT LOGICAREF,ITEMREF,LOTREF, ISNULL(MIKTAR,0) AS MIKTAR, UNITEKODU,TRCODE FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE 1=1     " + sart + "  ";
            return _select;

        }

        //public static string DonemBasiHareketDokumu(string sart)
        //{


        //}



        public static string YariMamulDonemiciToplam(string firmno, string period, string versiyon, string periodref, string grupkodu, string sart = "")
        {

            string _select = "SELECT ITEMREF,STGRPCODE,FIDETIP,GRUPKODU,GRUPADI,[Kalem Adı],[Ekim No],ACTLINE,  SUM(Üretim) AS Üretim,Sum(Sarf) as Sarf,Sum(Bedelsiz) as Bedelsiz,Sum(Çöp) as Çöp,SUM([Çimlenme Çöp]) as [Çimlenme Çöp] ,Sum(Satış) as Satış,BRANCH \r\n" +
            "FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU=" + grupkodu + " " + sart + "\r\n" +
            "GROUP BY ITEMREF,STGRPCODE,FIDETIP,GRUPKODU,GRUPADI,[Kalem Adı],[Ekim No],ACTLINE ,BRANCH  \r\n";
            return _select;
        }

        public static string YariMamulDonemiciÜniteliToplam(string firmno, string period, string versiyon, string periodref, string grupkodu, string sart = "")
        {

            string _select = "SELECT ITEMREF,STGRPCODE,FIDETIP,GRUPKODU,GRUPADI,[Kalem Adı],[Ekim No],ACTLINE,MAX(SEEDITEMREF) as SEEDITEMREF, [Ünite Kodu], SUM(Üretim) AS Üretim,Sum(Sarf) as Sarf,Sum(Bedelsiz) as Bedelsiz,Sum(Çöp) as Çöp,Sum(Satış) as Satış,BRANCH \r\n" +
            "FROM    [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "'       " + sart + " \r\n" +
            "GROUP BY ITEMREF,STGRPCODE,FIDETIP,GRUPKODU,GRUPADI,[Kalem Adı],[Ekim No],ACTLINE ,[Ünite Kodu],BRANCH ORDER BY [Ekim No] ,ACTLINE,GRUPKODU \r\n";

            return _select;
        }

        public static string YariMamulOperasyon(string firmno, string period, string versiyon, string periodref, string grupkodu, string sart = "")
        {
            string _select = "select [Ekim No],ACTLINE,SUM(VIOLSAAT) as VIOLSAAT,(SELECT SUM(VIOLSAAT) FROM   [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "]   IC WHERE IC.[Ünite Kodu] =DIS.[Ünite Kodu] ) AS TOPLAMVIOLSAAT,SUM(ISNULL([İşçilik Katsayı],0)) AS [İşçilik Katsayı],(SELECT SUM(ISNULL([İşçilik Katsayı],0)) FROM   [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "]   IC WHERE IC.[Ünite Kodu] =DIS.[Ünite Kodu] ) AS [Toplam İşçilik Katsayı], SUM(ISNULL([Enerji Katsayı],0) * VIOLSAAT ) AS [Enerji Katsayı],(SELECT SUM(ISNULL([Enerji Katsayı],0) *  (VIOLSAAT)) FROM   [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "]   IC WHERE ISNULL(IC.[Ünite Kodu],'') = ISNULL(DIS.[Ünite Kodu],'') ) AS [Toplam Enerji Katsayı], [Ünite Kodu] FROM  [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "]    DIS where 1=1 and GRUPKODU=" + grupkodu + " " + sart + " GROUP BY [Ekim No],ACTLINE, [Ünite Kodu] \r\n";


            return _select;
        }


        public static string YariMamulCikis(string firmno, string period, string versiyon, string sutun, string FideTip, string grupkodu = "5")
        {

            //162977
            //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
            //string _select = "SELECT  * FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
            //return _select;

            //162084 son test edilen ekim no
            string _select = "select ITEMREF,STGRPCODE,FIDETIP,GRUPKODU,[Ekim No],ACTLINE,SUM([" + sutun + "]) as [" + sutun + "],BRANCH from [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU =" + grupkodu + " and FIDETIP='" + FideTip + "' group by   [Ekim No],ACTLINE,ITEMREF,STGRPCODE,FIDETIP,GRUPKODU,BRANCH HAVING SUM([" + sutun + "])<>0";
            return _select;
        }

        public static string YariMamulTransfer(string firmno, string period, string versiyon, string filtre, string sart)
        {
            //162977
            //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
            //string _select = "SELECT  * FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
            //return _select;

            //162084 son test edilen ekim no
            string _select = "select ITEMREF,STGRPCODE,FIDETIP,GRUPKODU,[Ekim No],ACTLINE,SUM(Transfer) as Transfer,BRANCH from [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU =5 " + filtre + " group by   [Ekim No],ACTLINE,ITEMREF,STGRPCODE,FIDETIP,GRUPKODU,BRANCH " + sart + "";
            return _select;
        }

        public static string YariMamulUniteler(string firmno, string period, string versiyon, string periodref)
        {
            string _select = "SELECT   [Ünite Kodu]     FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU IN(1,3)        GROUP BY  [Ünite Kodu] ";
            return _select;
        }

        public static string UretimKontrol(string period, string versiyon, string sart)
        {
            //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
            string _select = " SELECT  COUNT(*) FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE 1=1 " + sart;

            return _select;
        }
        public static string YariMamulUretimToplam(string firmno, string period, string versiyon, string grupkodu, string sart = "")
        {
            //162977
            //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
            //string _select = "SELECT  * FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
            //return _select;

            //162084 son test edilen ekim no
            string _select = "SELECT   SUm(Üretim) as Üretim  FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "'       " + sart + "   ";
            return _select;
        }
        public static string YariMamulDonemSonuToplam(string firmno, string period, string versiyon, string periodref, string grupkodu, string sart = "")
        {
            //162977
            //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
            //string _select = "SELECT  * FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
            //return _select;

            //162084 son test edilen ekim no
            string _select = "select * from ( SELECT  ITEMREF,FIDETIP,GRUPKODU,TRCODE,[Ünite Kodu],[Ekim No] ,ACTLINE,(Sum(Stok) + Sum(Üretim) + Sum(Transfer) + Sum(Sarf) +sum(Bedelsiz)  + sum(Çöp) + Sum(Satış))  as DsSonu  FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "'       " + sart + "  GROUP BY  ITEMREF,FIDETIP,GRUPKODU,TRCODE,[Ünite Kodu],[Ekim No], ACTLINE )v where DsSonu>0  ORDER BY [Ekim No] ,ACTLINE,GRUPKODU ";
            return _select;
        }
        public static string YariMamulDonemici(string firmno, string period, string versiyon, string periodref, string grupkodu, string sart = "")
        {
            //162977
            //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
            //string _select = "SELECT  * FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
            //return _select;

            //162084 son test edilen ekim no
            string _select = "SELECT  ITEMREF,FIDETIP,GRUPKODU,TRCODE,[Ünite Kodu],[Ekim No],Stok,Üretim,Transfer,Sarf,VIOLSAAT,ACTLINE,Bedelsiz,Çöp,Satış,BRANCH FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "'       " + sart + "  ORDER BY [Ekim No] ,ACTLINE,GRUPKODU,SIRA,BRANCH";
            return _select;
        }
        public static string YariMamulDonemiciMiktarlar(string firmno, string period, string versiyon, string periodref, string miktarsutun, string sart = "")
        {
            //162977
            //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
            //string _select = "SELECT  * FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
            //return _select;

            //162084 son test edilen ekim no
            string _select = "SELECT  " + miktarsutun + " FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE  1=1  " + sart + " ";
            return _select;
        }
        public static string YariMamulDonemiciGrup(string firmno, string period, string versiyon, string periodref, string fidetip)
        {
            string _select = "SELECT  DISTINCT GRUPKODU,GRUPADI FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] where  FIDETIP='" + fidetip + "'  aND GRUPKODU IS NOT NULL ORDER BY GRUPKODU  ";
            return _select;
        }
        //   public static string YariMamulReceteMalzeme(string firmno, string sart)
        //{
        //    string _select = "SELECT  ROTA_OPERASYON.SIRA,ROTA.AD,OPERASYON.AD,RECETE_DETAY.*,RECETE.* from ML_"+firmno+"_RECETE_DETAY RECETE_DETAY  \r\n" +
        //    "LEFT JOIN ML_"+firmno+"_RECETE RECETE ON RECETE.LOGICALREF = RECETE_DETAY.RECETEREF \r\n" +
        //    "LEFT JOIN ML_"+firmno+"_OPERASYON OPERASYON ON OPERASYON.LOGICALREF = RECETE_DETAY.OPERASYONREF \r\n" +
        //    "LEFT JOIN ML_"+firmno+"_ROTA ROTA ON ROTA.LOGICALREF = RECETE.ROTAREF \r\n" +
        //    "LEFT JOIN ML_"+firmno+"_ROTA_OPERASYON ROTA_OPERASYON ON ROTA_OPERASYON.OPERASYONREF= OPERASYON.LOGICALREF AND ROTA_OPERASYON.ROTAREF = ROTA.LOGICALREF \r\n" +
        //    "WHERE 1=1 "+sart+" \r\n";
        //    return _select;
        //}

        // public static string YariMamulKatsayi(string firmno, string itemref, string ürüngurubu, string unitekodu,string period,string versiyon)
        //{
        //        // "SELECT Üretim,URUNGRUBU,KATSAYI,Üretim*KATSAYI AS TOPLAM,GRUPKODU  \r\n" +
        //    string _select =  
        //    "SELECT  KATSAYI  \r\n" +
        //    "FROM ( \r\n" +
        //    "SELECT   KATSAYI = ISNULL( \r\n" +
        //    "( \r\n" +
        //    "SELECT   RECETE_DETAY.MIKTAR  from " + Sqltext.maliyetdatabase + ".[dbo].ML_"+firmno+"_RECETE_DETAY RECETE_DETAY   \r\n" +
        //    "LEFT JOIN " + Sqltext.maliyetdatabase + ".[dbo].ML_"+firmno+"_RECETE RECETE ON RECETE.LOGICALREF = RECETE_DETAY.RECETEREF  \r\n" +
        //    "LEFT JOIN " + Sqltext.maliyetdatabase + ".[dbo].ML_"+firmno+"_OPERASYON OPERASYON ON OPERASYON.LOGICALREF = RECETE_DETAY.OPERASYONREF  \r\n" +
        //    "LEFT JOIN " + Sqltext.maliyetdatabase + ".[dbo].ML_"+firmno+"_ROTA ROTA ON ROTA.LOGICALREF = RECETE.ROTAREF  \r\n" +
        //    "LEFT JOIN " + Sqltext.maliyetdatabase + ".[dbo].ML_"+firmno+"_ROTA_OPERASYON ROTA_OPERASYON ON ROTA_OPERASYON.OPERASYONREF= OPERASYON.LOGICALREF AND ROTA_OPERASYON.ROTAREF = ROTA.LOGICALREF  \r\n" +
        //    "WHERE 1=1  and ITEMREF IN ( SELECT LOGICALREF FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS WHERE LOGICALREF = " + itemref + ") )      AND RECETE.SPECODE IN (" + ürüngurubu + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2  \r\n" +
        //    ") ,1),GRUPKODU \r\n" +
        //    "FROM [ML_"+firmno+"_"+versiyon+"_YARIMAMUL_MIKTAR_" + period + "]  YARIMAMUL INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = YARIMAMUL.ITEMREF  where  ITEMS.STGRPCODE IN (" + ürüngurubu + ")  AND YARIMAMUL.[Ünite Kodu]IN (" + unitekodu + ") AND GRUPKODU IN (1,3) GROUP BY STGRPCODE,GRUPKODU  \r\n" +
        //    ")V ";

        //    return _select;
        //}

        //public static string YariMamulKatsayiToplam(string firmno, string itemref, string ürüngurubu,string unitekodu,string period,string versiyon)
        //{
        //    string _select ="SELECT sum(Üretim*KATSAYI) AS TOPLAM  \r\n" +
        //    "FROM ( \r\n" +
        //    "SELECT SUM(Üretim) AS Üretim,ITEMS.STGRPCODE as URUNGRUBU, KATSAYI = ISNULL( \r\n" +
        //    "( \r\n" +
        //    "SELECT   RECETE_DETAY.MIKTAR  from ML_"+firmno+"_RECETE_DETAY RECETE_DETAY   \r\n" +
        //    "LEFT JOIN ML_"+firmno+"_RECETE RECETE ON RECETE.LOGICALREF = RECETE_DETAY.RECETEREF  \r\n" +
        //    "LEFT JOIN ML_"+firmno+"_OPERASYON OPERASYON ON OPERASYON.LOGICALREF = RECETE_DETAY.OPERASYONREF  \r\n" +
        //    "LEFT JOIN ML_"+firmno+"_ROTA ROTA ON ROTA.LOGICALREF = RECETE.ROTAREF  \r\n" +
        //    "LEFT JOIN ML_"+firmno+"_ROTA_OPERASYON ROTA_OPERASYON ON ROTA_OPERASYON.OPERASYONREF= OPERASYON.LOGICALREF AND ROTA_OPERASYON.ROTAREF = ROTA.LOGICALREF  \r\n" +
        //    "WHERE 1=1  and ITEMREF IN( SELECT LOGICALREF FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS WHERE LOGICALREF = " + itemref + ") )   AND RECETE.SPECODE IN (" + ürüngurubu + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2  \r\n" +
        //    ") ,1),GRUPKODU \r\n" +
        //    "FROM [ML_"+firmno+"_"+versiyon+"_YARIMAMUL_MIKTAR_" + period + "]  YARIMAMUL INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = YARIMAMUL.ITEMREF  where YARIMAMUL.[Ünite Kodu]IN (" + unitekodu + ") and  GRUPKODU IN (1,3) GROUP BY STGRPCODE,GRUPKODU  \r\n" +
        //    ")V  \r\n";

        //    return _select;
        //}

        public static string UrunSarfToplam(string firmno, string sart, string period, string versiyon)
        {
            string _select = "SELECT SUM(MIKTAR)   FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "]  MALIYETHESAP   WHERE TRCODE = 12 AND IOCODE = 4  " + sart + " \r\n";
            return _select;
        }
        public static string SarfEdilenMalzeme(string firmno, string sart)
        {
            string _select = "SELECT STOCKREF,(AMOUNT * (UINFO2/UINFO1)) AS AMOUNT ,DATE_   FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_STLINE  STLINE   WHERE TRCODE = 20 " + sart + " \r\n";
            return _select;
        }
        public static string SarfEdilenMalzemeListeAylik(string firmno, string sart, string period, string versiyon)
        {
            string _select = "SELECT * FROM ( SELECT DISTINCT  STOCKREF ,SPECODE2,MIKTAR =ISNULL((SELECT SUM(MALIYETHESAP.MIKTAR) FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "]   MALIYETHESAP WHERE MALIYETHESAP.ITEMREF = STLINE.STOCKREF AND  MALIYETHESAP.TRCODE = 12 AND MALIYETHESAP.IOCODE = 4 ),0)   FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_STLINE  STLINE      WHERE STLINE.TRCODE = 20 " + sart + " GROUP BY  STOCKREF ,SPECODE2 )V WHERE MIKTAR<>0\r\n";

            return _select;
        }

        public static string YarimamulKatsayiToplam(string firmno, string sart, string period, string versiyon)
        {
            //KATSAYI,TOPLAM,MIKTAR
            string _select = "SELECT STOCKREF,ANAKATSAYI ,KATSAYIURETUM,Üretim  FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_" + period + "] where 1=1 " + sart;

            return _select;
        }
        public static string YarimamulKatsayiEkimNoluToplam(string firmno, string sart, string period, string versiyon)
        {
            //KATSAYI,TOPLAM,MIKTAR
            string _select = "SELECT STOCKREF,ANAKATSAYI    FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + period + "] where 1=1 " + sart;

            return _select;
        }
        public static string SarfEdilenMalzemeUniteListeAylik(string firmno, string sart)
        {
            string _select = "SELECT DISTINCT STLINE.SPECODE2 AS UNITE  FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_STLINE  STLINE   WHERE ISNULL(STLINE.SPECODE2,'')<>'' AND TRCODE = 20 " + sart + " \r\n";
            return _select;
        }
        public static string SarfEdilenMalzemeToplam(string firmno, string sart)
        {
            string _select = "SELECT STOCKREF,(SUM(ISNULL(AMOUNT,0)) * (UINFO2/UINFO1)) AS AMOUNT    FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_STLINE  STLINE   WHERE TRCODE = 20 " + sart + " group by STOCKREF,UINFO2,UINFO1 \r\n";
            return _select;
        }
        public static string SarfEdilenTohum(string firmno, string sart)
        {
            string _select = "SELECT SEEDITEMREF AS STOCKREF,SEEDACT.ACTAMOUNT AS AMOUNT,SEEDACT.ACTDATE AS DATE_   FROM " + fitapdatabase + ".DBO.FT_" + firmno + "_SEEDACT SEEDACT \r\n" +
            "LEFT JOIN ML_" + firmno + "_UNITE_FITAP UNITE_FITAP ON SEEDACT.MACHINEREF IN(  UNITE_FITAP.SOURCEREF ,UNITE_FITAP.ASISOURCEREF ) AND UNITE_FITAP.TRCODE =0 \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = UNITE_FITAP.[EMCENTERREF]    \r\n" +
            "WHERE 1=1   " + sart + "  \r\n";
            return _select;
        }


        public static string FitapUretimActdate(string firmno, string planno, string actline, string unite)
        {
            string _select = "SELECT * FROM   [dbo].[tFT_" + firmno + "_FITAPURETIM_ACTDATE] (  " + planno + " , " + actline + " , '" + unite + "') \r\n";
            return _select;
        }

        public static string FitapSarfAnacUstToplamActdate(string firmno, int fideref, string lineno_, string period, string versiyon, int branch)
        {
            //string _select = "SELECT * FROM [dbo].[tFT_" + firmno + "_FITAPSARF_ANACUST] (   " + fideref + "," + periodref + "," + lineno_ + ") \r\n";
            //return _select;
            // AND STCOMPLN.MAINCREF =" + fideref + "
            string _select = " select  SUM(SARF) as Sarf ,[Ekim No],ACTLINE,GRUPKODU FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "]    WHERE BRANCH =  " + branch + " AND GRUPKODU =5 AND ITEMREF =" + fideref + "  AND SARF<0 GROUP BY [Ekim No],ACTLINE,GRUPKODU   ";
            return _select;
        }
        public static string FitapSarfEdilecekAnacUst(string firmno, string period, string versiyon)
        {
            //string _select = "SELECT * FROM [dbo].[tFT_" + firmno + "_FITAPSARF_ANACUST] (   " + fideref + "," + periodref + "," + lineno_ + ") \r\n";
            //return _select;
            // AND STCOMPLN.MAINCREF =" + fideref + "
            string _select = " select  SUM(SARF) as Sarf,[Ekim No],ACTLINE,GRUPKODU,ITEMREF,BRANCH FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "]  YARIMAMUL   WHERE GRUPKODU =5  AND ITEMREF IN (SELECT STCREF FROM  MALIYET.dbo.[ML_" + firmno + "_" + versiyon + "_STCOMPLN_" + period + "] STCOMPLN WHERE MAINCREF IN (SELECT ITEMREF FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU=3  AND Üretim>0) AND STCOMPLN.LINENO_ IN (1,2)) AND SARF<0 GROUP BY [Ekim No],ACTLINE,GRUPKODU,ITEMREF ,BRANCH ";
            return _select;
        }

        public static string FitapUretimToplamActdate(string firmno, string unite, string datetime)
        {
            string _select = "SELECT * FROM   [dbo].[tFT_" + firmno + "_FITAPURETIMTOPLAM_ACTDATE] (  '" + unite + "',CONVERT(datetime,'" + datetime + "',104)) \r\n";
            return _select;
        }


        public static string FitapUretimToplamAylik(string firmno, string unite, string periodref)
        {
            string _select = "SELECT * FROM   [dbo].[tFT_" + firmno + "_FITAPURETIMTOPLAM_AYLIK] (  '" + unite + "',  " + periodref + ") \r\n";
            return _select;
        }

        public static string FitapUretimUrunToplamAylik(string firmno, string stcref, string period, string versiyon, int branch)
        {
            //string _select = "SELECT * FROM   [dbo].[tFT_" + firmno + "_FITAPURETIMURUNTOPLAM_AYLIK] (  '" + itemref + "','" + unite + "',  " + periodref + ") \r\n";
            //return _select;
            string _select = " select SUM(Üretim) as Üretim  FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] where BRANCH =" + branch + " AND GRUPKODU = 3 AND ITEMREF IN(SELECT MAINCREF FROM MALIYET.dbo.[ML_" + firmno + "_" + versiyon + "_STCOMPLN_" + period + "]  WHERE STCREF =" + stcref + " )";
            return _select;

        }
        public static string UretimSarfMiktar(string firmno, string sart, string period, string versiyon)
        {
            string _select = "SELECT ISNULL( SUM(ISNULL(MIKTAR,0)),0) as   MIKTAR FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE 1=1   " + sart + " \r\n";
            return _select;
        }

        public static string HammaddeKategoriTl(string firmno, string sart, string period, string versiyon)
        {
            string _select = "SELECT SUM(TUTAR) as TUTAR,KATEGORI FROM  [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "]  \r\n" +
            "WHERE MALIYETHESAPREF IN (SELECT LOGICAREF FROM  [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] where 1=1 " + sart + " )  group by KATEGORI";
            return _select;
        }



        public static string YariMamulCursor(string firmno, string period, string versiyon, string periodref)
        {
            string _select = "SELECT  [LOGICAREF]  \r\n" +
            ",[TRCODE]  \r\n" +
            ",[ITEMREF]  \r\n" +
            ",[MIKTAR]  \r\n" +

            ",[TUTAR]  \r\n" +
            ",[EKIMNO]  \r\n" +

            ",ACTLINE   \r\n" +
            ",[SAFHA]  \r\n" +
            ",[UNITEKODU]  \r\n" +

            "FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "_YARIMAMULTEMP]  \r\n" +
            "UNION ALL  \r\n" +
            "SELECT NULL AS LOGICALREF,NULL AS TRCODE,SEEDPLAN.ITEMREF,  SUM(SEEDACT.ACTAMOUNT) AS MIKTAR, NULL AS TUTAR , SEEDACT.PLANNO AS EKIMNO, SEEDACT.ACTLINE,CASE WHEN SEEDACT.TRCODE = 0 THEN 0 ELSE 10 END AS SAFHA,EMCENTER.CODE AS UNITEKODU  from " + fitapdatabase + ".DBO.FT_" + firmno + "_SEEDACT  SEEDACT  cross apply  \r\n" +
            "(   \r\n" +
            "SELECT MIN(SEEDPLAN.PLNNO )AS PLANNO ,MIN(SEEDPLAN.ITEMREF) AS ITEMREF  FROM  " + fitapdatabase + ".DBO.FT_" + firmno + "_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = SEEDACT.PLANNO     \r\n" +
            ")SEEDPLAN   \r\n" +

            "LEFT JOIN ML_" + firmno + "_UNITE_FITAP  UNITE_FITAP ON SEEDACT.MACHINEREF IN (UNITE_FITAP.SOURCEREF,UNITE_FITAP.ASISOURCEREF) OR (UNITE_FITAP.ASITRCODE = 11 AND SEEDACT.TRCODE = 11  AND  seedact.CIMLENMEODAREF IN (SELECT LOGICALREF FROM " + fitapdatabase + ".DBO.FT_" + firmno + "_GRAFTTABLE WHERE GRAFTROOMREF IN  \r\n" +
            "(UNITE_FITAP.ASISOURCEREF)))   \r\n" +
            "LEFT JOIN  " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = UNITE_FITAP.EMCENTERREF  \r\n" +
            "where seedact.actdate between (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ") AND (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ") AND seedact.TRCODE IN (0,11) AND seedact.IOCODE =1  \r\n" +
            "GROUP BY SEEDPLAN.ITEMREF,EMCENTER.CODE,SEEDACT.TRCODE,SEEDACT.PLANNO,SEEDACT.ACTLINE  \r\n";


            return _select;



        }

        public static string LotsuzStoklar(string sart)
        {
            string _select = "SELECT LOGICALREF ,CODE,NAME FROM     " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_ITEMS] WHERE ACTIVE=0    AND TRACKTYPE =0  " + sart;

            return _select;

        }

        public static string LotluStoklar(string sart)
        {
            string _select = "SELECT LOGICALREF ,CODE,NAME FROM     " + Sqltext.logodatabase + ".[dbo].[LG_" + firmno + "_ITEMS] WHERE ACTIVE=0    AND TRACKTYPE =1  " + sart;

            return _select;

        }

        public static string Test2(string sart, int periodref, string DONEM)
        {



            // string _select = "Select *,  Satis =CASE WHEN TRCODE IN (2,12) THEN "+fitapdatabase+".DBO.SATIS_BY_PLANNO_"+firmno+"(MALIYET.[Ekim No],'2014-01-31') / (SELECT COUNT(GRUPADI) FROM "+Sqltext.logodatabase+".DBO.[tFT_"+firmno+"_ACT_BY_DATE_MALIYET](GETDATE())  WHERE [Ekim No] =MALIYET.[Ekim No] )   ELSE 0 END from [tFT_"+firmno+"_ACT_BY_DATE_MALIYET](GETDATE())";

            // string _select = " SELECT Satıs1= CASE WHEN GRUPADI='5-SERALAR' THEN  (ISNULL ("+fitapdatabase+".DBO.SATIS_BY_PLANNO_"+firmno+"( MALIYET.[Ekim No] ,'2014-01-31') ,0) / (SELECT COUNT(*) FROM "+fitapdatabase+".DBO.MALIYETTEST  WHERE [Ekim No] =MALIYET.[Ekim No] AND GRUPADI='5-SERALAR')) ELSE 0 END ,* FROM  "+fitapdatabase+".DBO.MALIYETTEST MALIYET ";

            string _select = "SELECT *,Dsstok =Stok+Üretim+Transfer+Sarf+Satıs FROM ( SELECT *,Satıs =-CEILING(CAST ( case when Satıs1  > 0 then Satıs1 +248 else 0 END AS FLOAT)) FROM (   \r\n" +
           "SELECT Satıs1= CASE WHEN GRUPADI='5-SERALAR' THEN ISNULL (" + fitapdatabase + ".DBO.SATIS_BY_PLANNO_" + firmno + "( MALIYET.[Ekim No] ,'2014-01-31') ,0) / (SELECT COUNT(*) FROM " + fitapdatabase + ".DBO.MALIYETTEST  WHERE [Ekim No] =MALIYET.[Ekim No] AND GRUPADI='5-SERALAR') ELSE 0 END ,* FROM  " + fitapdatabase + ".DBO.MALIYETTEST MALIYET    \r\n" +
           ")V )V1    \r\n";
            return _select;
        }
        public static string GiderlerinKalemlereDagilimi(string firmno, string sart, int periodref, string DONEM)
        {
            string _select = "SELECT * from [" + logodatabase + "].[dbo].[tFT_" + firmno + "_AYLIK_HAMMADDEMIKTARBALANS]( (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + "), (select TARIH2 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ") ) where 1=1 " + sart + " \r\n";
            return _select;
        }

        public static string AylikEkimBalans(string firmno, string sart, int periodref, string period, string versiyon)
        {
            string _select = "SELECT ITEMS.SPECODE AS ITEMSPECODE,YARIMAMUL.*," + fitapdatabase + ".DBO.V(ITEMS.CODE,'') AS Viol,ITEMS.CODE  as [Kalem Kodu]  from [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] YARIMAMUL  \r\n" +
            " LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = YARIMAMUL.ITEMREF where 1=1 " + sart + " \r\n";


            return _select;
            //string _select = "SELECT * from ["+Sqltext.logodatabase+"].[dbo].[tFT_" + firmno + "_ACT_BY_DATE_MALIYET]( (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + "), (select TARIH2 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ") ) where 1=1 " + sart + " \r\n";
            //return _select; 
        }

        public static string AsiGiris_Hareket(string FitapDb, string DataBase, string LogoFirma, string planno)
        {
            //Palet sorgusu Hata veriyor o yüzden sorguya palet yazıdı
            // select PALET.PALETNO FROM " + FitapDb + ".dbo.FT_" + LogoFirma + "_FPALET PALET LEFT OUTER JOIN " + FitapDb + ".dbo.FT_" + LogoFirma + "_SEEDACT_PALET SEEDACT_PALET ON SEEDACT_PALET.PALETREF = PALET.LOGICALREF WHERE    SEEDACT_PALET.PLANNO = SEEDACT.PLANNO AND SEEDACT_PALET.ACTLINE = SEEDACT.ACTLINE
            string _select = "SELECT * FROM FITAP_H.DBO.FF_" + LogoFirma + "_GRAFTENTRY(" + planno + ")";
            return _select;
        }


        public static string Actline_Liste(string FitapDb, string DataBase, string LogoFirma, string sart)
        {
            //Palet sorgusu Hata veriyor o yüzden sorguya palet yazıdı
            // select PALET.PALETNO FROM " + FitapDb + ".dbo.FT_" + LogoFirma + "_FPALET PALET LEFT OUTER JOIN " + FitapDb + ".dbo.FT_" + LogoFirma + "_SEEDACT_PALET SEEDACT_PALET ON SEEDACT_PALET.PALETREF = PALET.LOGICALREF WHERE    SEEDACT_PALET.PLANNO = SEEDACT.PLANNO AND SEEDACT_PALET.ACTLINE = SEEDACT.ACTLINE
            string _select = " SELECT    DISTINCT ACTLINE   FROM FITAP_H.dbo.FT_" + LogoFirma + "_SEEDACT SEEDACT WHERE  1=1     " + sart + "   ORDER BY ACTLINE \r\n";
            return _select;
        }
        public static string Planno_Liste(string FitapDb, string DataBase, string LogoFirma, string sart)
        {
            //Palet sorgusu Hata veriyor o yüzden sorguya palet yazıdı
            // select PALET.PALETNO FROM " + FitapDb + ".dbo.FT_" + LogoFirma + "_FPALET PALET LEFT OUTER JOIN " + FitapDb + ".dbo.FT_" + LogoFirma + "_SEEDACT_PALET SEEDACT_PALET ON SEEDACT_PALET.PALETREF = PALET.LOGICALREF WHERE    SEEDACT_PALET.PLANNO = SEEDACT.PLANNO AND SEEDACT_PALET.ACTLINE = SEEDACT.ACTLINE
            string _select = " SELECT    DISTINCT PLANNO   FROM FITAP_H.dbo.FT_" + LogoFirma + "_SEEDACT SEEDACT WHERE  1=1     " + sart + "   ORDER BY PLANNO \r\n";
            return _select;
        }

        public static string AsiFide_Liste(string FitapDb, string DataBase, string LogoFirma, string period,int branch,string versiyon,string sart)
        {

            string _select = "SELECT * FROM (select ITEMS.LOGICALREF AS ITEMREF, ITEMS.CODE AS FIDEKODU, ITEMS.NAME AS FIDEADI, ISNULL((select sum(ISNULL(Üretim,0)) from [ML_005_"+ versiyon + "_YARIMAMUL_MIKTAR_" + period + "] YARIMAMUL_MIKTAR where YARIMAMUL_MIKTAR.BRANCH = "+ branch + " AND GRUPKODU = 3 AND YARIMAMUL_MIKTAR.ITEMREF = ITEMS.LOGICALREF),0) AS [URETIM] \r\n" +
            "from MALIYET.dbo.[ML_005_"+ versiyon + "_STCOMPLN_" + period + "] \r\n" +
            "LEFT JOIN GOLDSON.DBO.LG_005_ITEMS ITEMS ON ITEMS.LOGICALREF = MAINCREF WHERE 1 = 1  " + sart +")V WHERE 1=1 " ;

            return _select;
        }



        public static string Planno_Actline_Hareket(string FitapDb, string DataBase, string LogoFirma, string sart)
        {
            //Palet sorgusu Hata veriyor o yüzden sorguya palet yazıdı
            // select PALET.PALETNO FROM " + FitapDb + ".dbo.FT_" + LogoFirma + "_FPALET PALET LEFT OUTER JOIN " + FitapDb + ".dbo.FT_" + LogoFirma + "_SEEDACT_PALET SEEDACT_PALET ON SEEDACT_PALET.PALETREF = PALET.LOGICALREF WHERE    SEEDACT_PALET.PLANNO = SEEDACT.PLANNO AND SEEDACT_PALET.ACTLINE = SEEDACT.ACTLINE
            string _select = " SELECT ROW_NUMBER() OVER(ORDER BY SEEDACT.LOGICALREF  ) AS 'ROWNUM',SEEDACT.GUID, SEEDACT.LOGICALREF as SEEDACTREF,PLANNO,ACTLINE,CASE SEEDACT.BRANCH  WHEN 0 THEN 'Merkez' WHEN 50 THEN 'Adana' END AS ISYERI, \r\n" +
            "CASE WHEN TRCODE = 0 THEN 'EKİM GİRİŞİ' WHEN TRCODE = 10 THEN 'AŞI GİRİŞİ' when TRCODE = 1 THEN (SELECT CIMLENME.NAME FROM " + FitapDb + ".dbo.FT_" + LogoFirma + "_CIMLENMEODA CIMLENME WHERE CIMLENME.LOGICALREF = SEEDACT.CIMLENMEODAREF) when TRCODE = 11 THEN 'Aşı Yatağı -' + (SELECT ASIODA.NAME FROM " + FitapDb + ".dbo.FT_" + LogoFirma + "_GRAFTTABLE ASIODA WHERE ASIODA.LOGICALREF = SEEDACT.CIMLENMEODAREF)  \r\n" +
            "WHEN TRCODE IN(2,12) THEN  'SERA -' + (SELECT SERA.NAME +' - ' + ODA.NAME +' - ' + MASA.NAME FROM " + FitapDb + ".dbo.FT_" + LogoFirma + "_FMASA MASA JOIN " + FitapDb + ".dbo.FT_" + LogoFirma + "_FODA ODA ON ODA.LOGICALREF  = MASA.ODA JOIN " + FitapDb + ".dbo.FT_" + LogoFirma + "_FSERA SERA ON SERA.LOGICALREF = ODA.SERA  WHERE MASA.LOGICALREF = SEEDACT.MASAREF)  \r\n" +
            "WHEN TRCODE =3 THEN ('PALET') WHEN TRCODE =23 THEN ('DOLUM')  WHEN TRCODE =9 THEN ('AŞI HAVUZU')  WHEN TRCODE =24 THEN ('ÇÖP')   WHEN TRCODE =5 THEN ('SEVKİYAT') END AS KONUM,  \r\n" +
            "CASE WHEN IOCODE IN( 1 , 2) THEN  'GİRİŞ' WHEN IOCODE IN( 3 , 4) THEN 'ÇIKIŞ' END  AS HAREKET,  (VIOLMIKTAR) AS VIOLMIKTAR, ACTAMOUNT as MIKTAR,ACTDATE,ACTTIME,case when TRCODE =5 THEN (SELECT TOP 1 ORFICHE.FICHENO FROM FITAP_H.DBO.FT_" + LogoFirma + "_SHIPMENT SHIPMENT INNER JOIN " + DataBase + ".dbo.LG_" + LogoFirma + "_01_ORFLINE ORFLINE ON ORFLINE.LOGICALREF = SHIPMENT.ORFLINEREF INNER JOIN " + DataBase + ".dbo.LG_" + LogoFirma + "_01_ORFICHE ORFICHE ON ORFICHE.LOGICALREF = ORFLINE.ORDFICHEREF WHERE SHIPMENT.GUID = SEEDACT.GUID) + ' nolu sipariş -' +(SELECT TOP 1 STFICHE.FICHENO FROM FITAP_H.DBO.FT_" + LogoFirma + "_SHIPMENT SHIPMENT INNER JOIN " + DataBase + ".dbo.LG_" + LogoFirma + "_01_STLINE STLINE ON STLINE.LOGICALREF = SHIPMENT.STLINEREF INNER JOIN " + DataBase + ".dbo.LG_" + LogoFirma + "_01_STFICHE STFICHE ON STFICHE.LOGICALREF = STLINE.STFICHEREF WHERE SHIPMENT.GUID = SEEDACT.GUID) +  + ' nolu irsaliye çıkışı' else DESCRIPTION END as DESCRIPTION,SEEDACT.PALETREF,PALETNO = (SELECT PALETNO FROM " + FitapDb + ".dbo.FT_" + LogoFirma + "_FPALET FPALET WHERE FPALET.LOGICALREF = SEEDACT.PALETREF),USERNAME = (SELECT FUSER.AD + ' ' + FUSER.SOYAD  FROM FITAP_H.DBO.FUSER FUSER WHERE FUSER.LOGICALREF = SEEDACT.INSORTUSER) FROM " + FitapDb + ".dbo.FT_" + LogoFirma + "_SEEDACT SEEDACT WHERE  1=1     " + sart + " ORDER BY LOGICALREF  \r\n";

            return _select;
        }
        public static string AylikEkimBalansGruplu(string firmno, string sart, int periodref, string period,string versiyon,bool katsayidahil= true)
        {

            string katsayisutun = ",SUM([İşçilik Katsayı])  as [İşçilik Katsayı], SUM([Enerji Katsayı])  as [Enerji Katsayı]";
            if(!katsayidahil)
            {
                katsayisutun = "";
            }
            string _select = "select ITEMS.SPECODE AS ITEMSPECODE,ITEMS.LOGICALREF AS ITEMREF,"+fitapdatabase+ ".DBO.V(ITEMS.CODE, '') AS Viol, ITEMS.CODE AS[Kalem Kodu], YARIMAMUL.STGRPCODE,FIDETIP,GRUPKODU,GRUPADI,[Ünite Kodu],[Ünite Adı],[Kalem Adı],[Ekim No],Sum(Stok) as Stok,SUM(Üretim) AS Üretim, SUM(Transfer) AS Transfer, Sum(Sarf) as Sarf,SUM(VIOLSAAT) AS VIOLSAAT, ACTLINE, SUM(Bedelsiz) as  Bedelsiz,SUM(Çöp) as Çöp,SUM([Çimlenme Çöp]) as [Çimlenme Çöp],Sum(Satış) as Satış,BRANCH as İşyeri,Sum(DsStok) as DsStok,SUM(VIOLSAAT)  as VIOLSAAT "+katsayisutun + " from[ML_" + firmno+"_" + versiyon+"_YARIMAMUL_MIKTAR_" + period + "] \r\n" +
            "YARIMAMUL \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = YARIMAMUL.ITEMREF where 1=1  \r\n" +
            "GROUP BY  \r\n" +
            "ITEMS.SPECODE ,ITEMS.LOGICALREF ,ITEMS.CODE , YARIMAMUL.STGRPCODE, FIDETIP, GRUPKODU, GRUPADI, [Ünite Kodu], [Ünite Adı], [Kalem Adı], [Ekim No], ACTLINE, BRANCH \r\n";


            return _select;
            //string _select = "SELECT * from ["+Sqltext.logodatabase+"].[dbo].[tFT_" + firmno + "_ACT_BY_DATE_MALIYET]( (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + "), (select TARIH2 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ") ) where 1=1 " + sart + " \r\n";
            //return _select; 
        }
        public static string DonemBasiYariMamulMaliyet(string firmno, string sart, int periodref, string period,string versiyon)
        {

            string _select =
                "select DONEMBASIYARIMAMU.*, UNITEGRUP.DEFINITION_ as [Grup Adı],EMCENTER.DEFINITION_ as [Ünite Adı] from [ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_" + period + "] DONEMBASIYARIMAMU LEFT JOIN  \r\n" +
                " [ML_"+firmno+"_UNITEGRUP] UNITEGRUP ON UNITEGRUP.CODE = GRUPKODU  \r\n" +
                "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.CODE = [Ünite Kodu]";
            return _select;
        }

        public static string DonemBasiYariKatsayiMalzeme(string firmno, string sart, int periodref, string period,string versiyon)
        {

            string _select =
                "SELECT ITEMS.NAME AS [Ürün Adı],RECETESPECODE AS [Yarımamül Grubu],ITEMS.CODE AS [Ürün Kodu],[Ünite Kodu],RECETESPECODE as [Ürün Grubu], REPLACE(KATSAYI,'.',',') AS KATSAYI,REPLACE(MIKTAR,'.',',') AS [Muhasebe Sarf], \r\n" +
                "Üretim,BRANCH AS İşyeri,REPLACE(KATSAYIURETUM, '.', ',') AS KATSAYIURETUM, TOPLAM AS TOPLAM,REPLACE(ANAKATSAYI, '.', ',') AS ANAKATSAYI FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_" + period + "] KATSAYI INNER JOIN \r\n" +
                "" + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = KATSAYI.STOCKREF";
            return _select;
        }
        public static string DonemBasiYariKatsayiMalzemeOzet(string firmno, string sart, int periodref, string period, string versiyon)
        {

            string _select =
                "SELECT ITEMS.NAME AS [Ürün Adı], ITEMS.CODE AS [Ürün Kodu],REPLACE(MIN(MIKTAR),'.',',') AS [Muhasebe Sarf], \r\n" +
                "SUM(Üretim),BRANCH AS İşyeri,  MIN(TOPLAM) AS TOPLAM  FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_" + period + "] KATSAYI INNER JOIN \r\n" +
                "" + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = KATSAYI.STOCKREF GROUP BY ITEMS.NAME,ITEMS.CODE,BRANCH";
            return _select;
        }
        public static string DonemBasiYariKatsayiYarimamul(string firmno, string sart, int periodref, string period,string versiyon)
        {

            string _select =
                " select ITEMS.CODE AS [Malzeme Kodu],ITEMS.NAME AS [Malzeme Adı], ITEMSFIDE.LOGICALREF AS[ITEMREF],  \r\n" +
                "ITEMSFIDE.CODE AS[Fide Kodu], ITEMSFIDE.NAME as [Fide Adı], \r\n" +
                "EKIMNOLU.SPECODE2 as [Ünite Kodu],  \r\n" +
                "EKIMNOLU.SPECODE AS[Ekim No], replace(ROUND(URETIM,0), '.', ',') AS [Üretilen Fide],replace(CEILING((URETIM / FITAP_H.DBO.V(ITEMSFIDE.CODE,''))), '.', ',') AS[Viol Miktarı] ,SARF20 AS[Üretime Sarf],SARF20 - CEILING((URETIM / FITAP_H.DBO.V(ITEMSFIDE.CODE,''))) as [Viol Fark] ,replace(roUND(SARF, 0), '.', ',') as [Muhasebe Sarf],round(SARF20,0) - ROUND( ISNULL(SARF,0),0) AS [Muhasebe Fark],replace(ANASARF, '.', ',') as ANASARF, replace(ANAKATSAYI, '.', ',') AS ANAKATSAYI, BRANCH AS İşyeri \r\n" +
                "from[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + period + "] EKIMNOLU \r\n" +
                //"OUTER APPLY  \r\n" +
                //"(SELECT  MIN(ITEMREF) AS ITEMREF FROM "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDPLAN WHERE PLNNO = EKIMNOLU.SPECODE) SEEDPLAN \r\n" +
                "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMSFIDE ON ITEMSFIDE.LOGICALREF = EKIMNOLU.SPECODE  \r\n" +
                "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = STOCKREF;\r\n";
            return _select;
        }
        public static string DonemBasiYariKatsayiYarimamulOzet(string firmno, string sart, int periodref, string period, string versiyon)
        {

            string _select =
                " select ITEMS.CODE AS [Malzeme Kodu],ITEMS.NAME AS [Malzeme Adı],   \r\n" +
           
                "EKIMNOLU.SPECODE2 as [Ünite Kodu],  \r\n" +
                " replace(ROUND(SUM(URETIM),0), '.', ',') AS [Üretilen Fide],replace(CEILING(SUM((URETIM / FITAP_H.DBO.V(ITEMSFIDE.CODE,'')))), '.', ',') AS[Viol Miktarı] ,SUM(SARF20) AS[Üretime Sarf],SUM(SARF20) - CEILING(SUM((URETIM / FITAP_H.DBO.V(ITEMSFIDE.CODE,'')))) as [Viol Fark] ,replace(roUND(MIN(SARF), 0), '.', ',') as [Muhasebe Sarf],round(SUM(SARF20),0) + ROUND( ISNULL(MIN(SARF),0),0) AS [Muhasebe Fark]  ,BRANCH AS İşyeri \r\n" +
                "from [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + period + "] EKIMNOLU \r\n" +
                //"OUTER APPLY  \r\n" +
                //"(SELECT  MIN(ITEMREF) AS ITEMREF FROM "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDPLAN WHERE PLNNO = EKIMNOLU.SPECODE) SEEDPLAN \r\n" +
                "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMSFIDE ON ITEMSFIDE.LOGICALREF = EKIMNOLU.SPECODE  \r\n" +
                "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = STOCKREF GROUP BY ITEMS.CODE ,ITEMS.NAME,EKIMNOLU.SPECODE2,BRANCH;\r\n";
            return _select;
        }
        public static string MaliyetLogoTohumFark(string firmno, string sart, int periodref, string period, string versiyon)
        { 
            string _select = " ; WITH TEMPTOHUMKATSAYI AS(SELECT BRANCH AS ISYERI,  FITAP_H.DBO.T(SEEDITEMS.CODE,'') AS TOHUM,SEEDITEMS.CODE AS TOHUMKODU, SEEDITEMS.NAME AS TOHUMADI, SUM(Üretim) as FIDEURETIM, \r\n" +
            "ISNULL((select sum(ISNULL(MIKTAR, 0) * -1) FROM [ML_"+firmno+"_"+ versiyon + "_MALIYETHESAP_"+ period + "] MALIYETHESAP WHERE MALIYETHESAP.ITEMREF = SEEDITEMS.LOGICALREF and MALIYETHESAP.TRCODE = 12 and MALIYETHESAP.BRANCH = YARIMAMUL.BRANCH), 0) AS MUHASEBESARF \r\n" +
            "FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] YARIMAMUL \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".DBO.LG_"+firmno+"_ITEMS SEEDITEMS ON SEEDITEMS.LOGICALREF = YARIMAMUL.SEEDITEMREF \r\n" +
            "WHERE GRUPKODU IN(1) \r\n" +
            "GROUP BY BRANCH,SEEDITEMS.NAME,SEEDITEMS.CODE, SEEDITEMS.LOGICALREF \r\n" +
            ") SELECT *, (MUHASEBESARF - FIDEURETIM)  AS FARK, \r\n" +
            " round(((MUHASEBESARF - FIDEURETIM) *100 / NULLIF(MUHASEBESARF, 0)),2) AS FARKYUZDE \r\n" +
            "FROM TEMPTOHUMKATSAYI ORDER BY  TOHUMADI \r\n";
            return _select;
        }


        public static string MaliyetAsiSarfUretimFark(string firmno, string sart, int periodref, string period, string versiyon)
        {
            //string _select = 

            //    "SELECT YARIMAMUL.BRANCH AS ISYERI,ITEMS.CODE AS FIDEKODU, ITEMS.NAME AS FIDEADI, SUM(Sarf * -1) as FIDESARF \r\n" +
            //", SUM(ASIURETIM.[Aşı Üretim]) AS ASIURETIM, (SUM(Sarf * -1) - SUM(ASIURETIM.[Aşı Üretim]))  AS FARK, ROUND((((SUM(Sarf * -1) - SUM(ASIURETIM.[Aşı Üretim])) * 100) / SUM(ASIURETIM.[Aşı Üretim])), 2)  as FARKYUZDE \r\n" +
            //"FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] YARIMAMUL \r\n" +
            //"LEFT JOIN GOLDSON.DBO.LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = YARIMAMUL.ITEMREF \r\n" +
            //"OUTER APPLY \r\n" +
            //"( \r\n" +
            //"SELECT ITEMS.LOGICALREF AS FIDEREF, ITEMS.CODE AS FIDEKODU, ITEMS.NAME AS FIDEADI, [Kalem Adı] as [Aşı Adı], ITEMREF, Sum(Üretim) as [Aşı Üretim], BRANCH from[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "]  YARIMAMUL_MIKTAR \r\n" +
            //"LEFT JOIN MALIYET.dbo.[ML_"+firmno+"_" + versiyon + "_STCOMPLN_" + period + "] STCOMPLN  ON STCOMPLN.MAINCREF = YARIMAMUL_MIKTAR.ITEMREF \r\n" +
            //"LEFT JOIN  GOLDSON.DBO.LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = STCOMPLN.STCREF \r\n" +
            //"WHERE GRUPKODU IN(3) \r\n" +
            //"GROUP BY ITEMS.CODE,ITEMS.NAME,[Kalem Adı],ITEMREF,BRANCH  , ITEMS.LOGICALREF  \r\n" +
            //") ASIURETIM \r\n" +
            //"WHERE GRUPKODU IN(5) AND ASIURETIM.FIDEREF = ITEMS.LOGICALREF AND ASIURETIM.BRANCH = YARIMAMUL.BRANCH \r\n" +
            //"GROUP BY YARIMAMUL.BRANCH, ITEMS.NAME, ITEMS.CODE, ITEMS.LOGICALREF \r\n" +
            //"HAVING SUM(SARF) <>0 \r\n";




            //string _select = "SELECT YARIMAMUL.BRANCH AS ISYERI,ITEMS.CODE AS FIDEKODU, ITEMS.NAME AS FIDEADI, SUM(Sarf * -1) as FIDESARF \r\n" +
            //", SUM(ASIURETIM.[Aşı Üretim]) AS ASIURETIM, (SUM(Sarf * -1) - SUM(ASIURETIM.[Aşı Üretim]))  AS FARK, ROUND((((SUM(Sarf * -1) - SUM(ASIURETIM.[Aşı Üretim])) * 100) / SUM(ASIURETIM.[Aşı Üretim])), 2)  as FARKYUZDE \r\n" +
            //"FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] YARIMAMUL \r\n" +
            //"LEFT JOIN GOLDSON.DBO.LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = YARIMAMUL.ITEMREF \r\n" +


            //"OUTER APPLY \r\n" +
            //"( \r\n" +
            //"SELECT ITEMS.LOGICALREF AS FIDEREF, ITEMS.CODE AS FIDEKODU, ITEMS.NAME AS FIDEADI, Sum(Üretim) as [Aşı Üretim], BRANCH from[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "]  YARIMAMUL_MIKTAR \r\n" +
            //"OUTER APPLY \r\n" +
            //"( \r\n" +
            //"SELECT STCREF FROM MALIYET.dbo.[ML_"+firmno+"_" + versiyon + "_STCOMPLN_" + period + "] STCOMPLN  WHERE STCOMPLN.MAINCREF = YARIMAMUL_MIKTAR.ITEMREF GROUP BY STCREF \r\n" +
            //") STCOMPLN \r\n" +
            //"LEFT JOIN GOLDSON.DBO.LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = STCOMPLN.STCREF \r\n" +
            //"WHERE GRUPKODU IN(3) \r\n" +
            //"GROUP BY ITEMS.CODE,ITEMS.NAME,BRANCH  , ITEMS.LOGICALREF \r\n" +
            //") ASIURETIM \r\n" +
            //"WHERE   YARIMAMUL.GRUPKODU IN(5) AND ASIURETIM.FIDEREF = ITEMS.LOGICALREF AND ASIURETIM.BRANCH = YARIMAMUL.BRANCH \r\n" +
            //"GROUP BY YARIMAMUL.BRANCH, ITEMS.NAME, ITEMS.CODE, ITEMS.LOGICALREF \r\n" +
            //"HAVING SUM(SARF) <> 0 ORDER BY FARKYUZDE \r\n";

            string _select =


            "SELECT FIDEREF,BRANCH AS ISYERI, FIDEKODU, FIDEADI, SUM(Sarf * -1) as FIDESARF \r\n" +
            ", SUM([Aşı Üretim]) AS ASIURETIM, (SUM(Sarf * -1) - SUM([Aşı Üretim]))  AS FARK, ROUND((((SUM(Sarf * -1) - SUM([Aşı Üretim])) * 100) / NULLIF(SUM([Aşı Üretim]), 0)), 2)  as FARKYUZDE \r\n" +
            "FROM \r\n" +
            "( \r\n" +

            "SELECT ITEMS.LOGICALREF AS FIDEREF, ITEMS.CODE AS FIDEKODU, ITEMS.NAME AS FIDEADI, 0 AS Sarf, Sum(Üretim) as [Aşı Üretim], BRANCH from[ML_"+firmno+"_"+  versiyon + "_YARIMAMUL_MIKTAR_" + period + "]  YARIMAMUL_MIKTAR \r\n" +
            "OUTER APPLY \r\n" +
            "( \r\n" +
            "SELECT STCREF FROM MALIYET.dbo.[ML_" + firmno + "_" + versiyon + "_STCOMPLN_" + period + "] STCOMPLN  WHERE STCOMPLN.MAINCREF = YARIMAMUL_MIKTAR.ITEMREF GROUP BY STCREF \r\n" +
            ") STCOMPLN \r\n" +
            "LEFT JOIN GOLDSON.DBO.LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = STCOMPLN.STCREF \r\n" +
            "WHERE GRUPKODU IN(3) \r\n" +
            "GROUP BY ITEMS.CODE, ITEMS.NAME, BRANCH, ITEMS.LOGICALREF \r\n" + 
            "UNION ALL \r\n" +
            "SELECT ITEMS.LOGICALREF AS FIDEREF, ITEMS.CODE AS FIDEKODU, ITEMS.NAME AS FIDEADI, Sum(sarf) AS Sarf, Sum(0) as [Aşı Üretim], BRANCH from[ML_"+firmno+ "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "]  YARIMAMUL_MIKTAR \r\n" +
            "LEFT JOIN GOLDSON.DBO.LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = ITEMREF \r\n" +
            "WHERE GRUPKODU IN(5) \r\n" +
            "GROUP BY ITEMS.CODE, ITEMS.NAME, BRANCH, ITEMS.LOGICALREF \r\n" +
            ")V \r\n" +
            "GROUP BY FIDEREF,FIDEKODU, FIDEADI, BRANCH \r\n" +
            "HAVING(SUM(Sarf * -1) - SUM([Aşı Üretim]))<> 0 \r\n";




            return _select;
        }



        public static string UretimMaliyetiBirimAnalizi(string firmno, string sart, int periodref,  string period)
         { 
             string _select = "SELECT   * FROM ["+Sqltext.logodatabase+"].[dbo].[vML_"+firmno+"_URETIMMALIYETIBIRIMANALIZI-" + period + "] where 1=1 " + sart + " \r\n";
             return _select;
             //string _select = "SELECT * from ["+Sqltext.logodatabase+"].[dbo].[tFT_" + firmno + "_ACT_BY_DATE_MALIYET]( (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + "), (select TARIH2 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ") ) where 1=1 " + sart + " \r\n";
             //return _select; 
         }
         public static string AylikHammaddeMaliyet(string firmno, string sart, int periodref, string DONEM)
         {
             string _select = " SELECT PERIODCOST.*,ITEMS.NAME AS URUNADI,ITEMS.CODE as URUNKODU FROM ML_" + firmno + "_PERIODCOST PERIODCOST LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = PERIODCOST.STOCKREF where PERIOD = (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ")    \r\n";
             return _select;

         }

        public static string DONEMBASIYARIMAMUL(string firmno, string DONEM,string versiyon)
        {
            string _select =   
            "CREATE PROCEDURE [dbo].[ML_"+firmno+"_"+versiyon+"_DONEMBASIYARIMAMULINSERT_"+ DONEM + "] \r\n" +
            "AS \r\n" + 
            "DECLARE @TRCODE INT \r\n" +
            "DECLARE @IOCODE INT \r\n" +
            "DECLARE @ITEMREF INT \r\n" +
            "DECLARE @MIKTAR FLOAT \r\n" +
            "DECLARE @LOTREF INT \r\n" +
            "DECLARE @D012 FLOAT \r\n" +
            "DECLARE @D013 FLOAT \r\n" +
            "DECLARE @TUTAR FLOAT \r\n" +
            "DECLARE @SAFHA FLOAT \r\n" +
            "DECLARE @EKIMNO INT \r\n" +
            "DECLARE @ACTLINE INT \r\n" +
            "DECLARE @UNITEKODU NVARCHAR(20) \r\n" +
            "DECLARE @MALIYETHESAPREF INT \r\n" +
            "DECLARE @BRANCH INT \r\n" +
            "DECLARE CRS_YARIMAMUL CURSOR FOR \r\n" +
            "select TRCODE,[EkimNo],[ACTLINE], [Ünite Kodu],[STOK],[D012],[D013],[ITEMREF], BRANCH   FROM \r\n" +
            "[ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_" + DONEM + "] \r\n" + 
            "OPEN CRS_YARIMAMUL \r\n" +

            "FETCH NEXT FROM CRS_YARIMAMUL INTO @TRCODE, @EKIMNO, @ACTLINE, @UNITEKODU, @MIKTAR, @D012, @D013, @ITEMREF, @BRANCH \r\n" +

            "WHILE @@FETCH_STATUS = 0 \r\n" +

            "BEGIN \r\n" +
            "SET @SAFHA = 0 \r\n" +
              "SET @SAFHA = CASE WHEN @TRCODE = 0 THEN 1 WHEN @TRCODE = 1 THEN 2 WHEN @TRCODE IN(2, 12)  then 5 WHEN @TRCODE = 10 THEN 3 WHEN @TRCODE = 11 THEN 4 END \r\n" +
            "INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "](TRCODE, IOCODE, ITEMREF, MIKTAR, LOTREF, TUTAR, EKIMNO, ACTLINE, SAFHA, UNITEKODU, BRANCH) \r\n" +

            "VALUES(0, 1, @ITEMREF, @MIKTAR, 0, 0, @EKIMNO, @ACTLINE, @SAFHA, @UNITEKODU, @BRANCH)   \r\n" +


            //500 artık yarımamul için dönembaşını temsil ediyor
          
            "INSERT INTO[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + DONEM + "](TRCODE, IOCODE, ITEMREF, MIKTAR, LOTREF, TUTAR, EKIMNO, ACTLINE, SAFHA, UNITEKODU, BRANCH) \r\n" +

            "VALUES(500, 1, @ITEMREF, @MIKTAR, 0, @D012 + @D013, @EKIMNO, @ACTLINE, @SAFHA, @UNITEKODU, @BRANCH) SELECT @MALIYETHESAPREF = SCOPE_IDENTITY() \r\n" +



            "INSERT INTO[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + DONEM + "](MALIYETHESAPREF, TUTAR, KATEGORI) \r\n" +

            "(SELECT @MALIYETHESAPREF, @D012,'D012' )  \r\n" +

            "INSERT INTO[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + DONEM + "](MALIYETHESAPREF, TUTAR, KATEGORI) \r\n" +

            "(SELECT @MALIYETHESAPREF, @D013,'D013' )  \r\n" +


            "FETCH NEXT FROM CRS_YARIMAMUL  INTO @TRCODE, @EKIMNO, @ACTLINE, @UNITEKODU, @MIKTAR, @D012, @D013, @ITEMREF, @BRANCH \r\n" +


            "END \r\n" +

            "CLOSE CRS_YARIMAMUL \r\n" +

            "DEALLOCATE CRS_YARIMAMUL \r\n";
            return _select;

        }

        public static string DONEMBASIYARIMAMUL_MALIYETHESAP1(string firmno,string D012KATSAYI , string D013KATSAYI, string DONEM,string versiyon)
        {
            string _select =
            "CREATE PROCEDURE[dbo].[ML_"+firmno+"_"+ versiyon + "_YARIMAMULDONEMBASI_MALIYETHESAP1_" + DONEM + "](@BRANCHCODE NVARCHAR(20)) \r\n" +
            "AS \r\n" +
            "BEGIN \r\n" + 
            "DECLARE @D012KATSAYI FLOAT, @D013KATSAYI FLOAT \r\n" +
            "SET @D012KATSAYI = " + D012KATSAYI + "--(1571787.65) / 4084614.09--0.77--3219790.62 / 4536916.9--0.59-- Eylül 0.60-- 0.61--0.57--Reçetedeki sapmalardan kaynaklı olarak bir katsayı veriliyor. \r\n" +
            "SET @D013KATSAYI = "+ D013KATSAYI + "--0.25--(1571787.65) / 4084614.09--1846714.70 / 2366299.76-- 938432.38 / 1340178.65--785040.86 / 1340178.68-- Eylül 731903.91 / 1202430.21--(741093.40) / (1202430.21)--(686652.94) / (1202430.21)--Haziran ayı operasyon maliyetine bir katsayı ekliyoruz.Normalde buranın 1 olması gerekirdi. \r\n" +
            "DECLARE @OPERASYONMALIYETI FLOAT,@CIMLENMEKATSAYI FLOAT, @SERAKATSAYI FLOAT,@ASIYATAKKATSAYI FLOAT, @ASISERAKATSAYI FLOAT,@CIMLENMETOPLAM FLOAT, @SERATOPLAM FLOAT,@ASIYATAKTOPLAM FLOAT, @ASISERATOPLAM FLOAT \r\n" +
            "DECLARE @CIMLENMEMALIYETI FLOAT, @SERAMALIYETI FLOAT,@ASIYATAKMALIYETI FLOAT, @ASISERAMALIYETI FLOAT,@TOPLAMESDEGERMIKTAR FLOAT, @GECMISDONEM INT \r\n" +
            "SELECT @CIMLENMETOPLAM = ISNULL((SELECT   SUM(STOK) FROM [ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_" + DONEM + "] WHERE TRCODE IN(1) AND LEFT([Ünite Kodu], 1) = @BRANCHCODE),0) \r\n" +
            "SELECT @SERATOPLAM = ISNULL((SELECT SUM(STOK) FROM [ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_" + DONEM + "] WHERE TRCODE IN(2)  AND LEFT([Ünite Kodu], 1) = @BRANCHCODE),0) \r\n" +
            "SELECT @ASIYATAKTOPLAM = ISNULL((SELECT SUM(STOK) FROM[ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_" + DONEM + "] WHERE TRCODE IN(11) AND LEFT([Ünite Kodu], 1) = @BRANCHCODE),0) \r\n" +
            "SELECT @ASISERATOPLAM = ISNULL((SELECT SUM(STOK) FROM[ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_" + DONEM + "] WHERE TRCODE IN(12)  AND LEFT([Ünite Kodu], 1) = @BRANCHCODE),0) \r\n" +
            "SELECT @CIMLENMEKATSAYI = 1, @SERAKATSAYI = 1.1, @ASIYATAKKATSAYI = 1.2, @ASISERAKATSAYI = 1.3 \r\n" +


            "SELECT @GECMISDONEM = LOGICALREF   FROM ML_"+firmno+"_PERIOD WHERE TARIH1 = (SELECT DATEADD(MONTH, -1, IC.TARIH1) FROM ML_"+firmno+"_PERIOD IC WHERE DONEMBASI=1) \r\n" +

            "SELECT @OPERASYONMALIYETI =CASE @BRANCHCODE  WHEN 'A' THEN 0.7 ELSE 0.3 END *  SUM(Tutar)  FROM( \r\n" +
            "select \r\n" +
            "[Kaynak Ünite Kodu] = EMCENTER.CODE, \r\n" +
            "[Kategori Kodu] = EMUHACC.SPECODE, \r\n" +
            "Tutar = SUM(CASE WHEN ACCDISTDETLN.TSIGN = 0 THEN 1 ELSE - 1 END * CREDEBNET),\r\n" +
            "[Döviz Tutar] = SUM((CASE WHEN ACCDISTDETLN.TSIGN = 0 THEN 1 ELSE - 1 END * CREDEBNET) / NULLIF(EXCHANGE.RATES1,0)), \r\n" +
            "[Ünite Tipi]=EMCENTER.SPECODE,  \r\n" +
            "[Başlangıç Ünite Kodu]='',  \r\n" +
            "[Hedef Ünite Kodu]=''  \r\n" +
            "FROM " + logodatabase + "..LG_"+firmno+"_01_EMFLINE EMFLINE \r\n" +
            "LEFT OUTER JOIN " + logodatabase + "..LG_"+firmno+"_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=EMFLINE.ACCOUNTREF \r\n" +
            "LEFT OUTER JOIN " + logodatabase + "..LG_"+firmno+"_01_ACCDISTDETLN ACCDISTDETLN ON ACCDISTDETLN.PREVLINEREF = EMFLINE.LOGICALREF \r\n" +
            "LEFT OUTER JOIN " + logodatabase + "..LG_"+firmno+"_01_EMFICHE EMFICHE ON EMFICHE.LOGICALREF = EMFLINE.ACCFICHEREF \r\n" +
            "LEFT OUTER JOIN " + logodatabase + "..LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF= ACCDISTDETLN.CENTERREF \r\n" +
            "LEFT OUTER JOIN " + logodatabase + "..LG_EXCHANGE_" + Sqltext.firmno + " EXCHANGE ON crtype = 1 and EDATE = EMFLINE.DATE_ \r\n" +
            "WHERE EMFLINE.CANCELLED= 0   AND EMFLINE.STATUS= 0 AND (EMUHACC.CODE LIKE '720%' OR EMUHACC.CODE LIKE '730%' ) AND EMFICHE.DATE_ BETWEEN  (SELECT TARIH1 FROM " + maliyetdatabase + "..ML_"+firmno+"_PERIOD WHERE LOGICALREF = @GECMISDONEM) AND(SELECT TARIH2 FROM " + maliyetdatabase + "..ML_"+firmno+"_PERIOD WHERE LOGICALREF = @GECMISDONEM)   \r\n" + //left([EMCENTER].CODE,1)=@BRANCHCODE 08062020 DEĞİŞTİRİLDİ BİLAL
            "GROUP BY EMCENTER.LOGICALREF, EMUHACC.SPECODE, EMCENTER.CODE, EMCENTER.SPECODE)V \r\n" +

            "--OPERASYON MALİYETİ MANUEL VERİLECEK.SADECE HAZİRAN 2017 İÇİN.DİĞER AYLARDA ÜSTTEKİ SORGUYU DİKKATE AL \r\n" +
            "--SELECT @OPERASYONMALIYETI = *(936623.61 / 1439650.78) \r\n" +

            "SELECT @TOPLAMESDEGERMIKTAR = (@CIMLENMEKATSAYI * @CIMLENMETOPLAM) + (@SERAKATSAYI * @SERATOPLAM) + (@ASIYATAKKATSAYI * @ASIYATAKTOPLAM) + (@ASISERAKATSAYI * @ASISERATOPLAM) \r\n" +

            "SELECT @CIMLENMEMALIYETI = (@OPERASYONMALIYETI / @TOPLAMESDEGERMIKTAR * (@CIMLENMEKATSAYI * @CIMLENMETOPLAM)) / NULLIF(@CIMLENMETOPLAM, 0) \r\n" +

            "SELECT @SERAMALIYETI = (@OPERASYONMALIYETI / @TOPLAMESDEGERMIKTAR * (@SERAKATSAYI * @SERATOPLAM)) / NULLIF(@SERATOPLAM, 0) \r\n" +

            "SELECT @ASIYATAKMALIYETI = (@OPERASYONMALIYETI / @TOPLAMESDEGERMIKTAR * (@ASIYATAKKATSAYI * @ASIYATAKTOPLAM)) / NULLIF(@ASIYATAKTOPLAM, 0) \r\n" +

            "SELECT @ASISERAMALIYETI = (@OPERASYONMALIYETI / @TOPLAMESDEGERMIKTAR * (@ASISERAKATSAYI * @ASISERATOPLAM)) / NULLIF(@ASISERATOPLAM, 0) \r\n" +

            "UPDATE[ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_" + DONEM + "] SET D012= (Tohum_Maliyet + Yardimci_Maliyet) * @D012KATSAYI, D013 = (STOK * \r\n" +
            "CASE TRCODE WHEN   1 THEN \r\n" +
            "@CIMLENMEMALIYETI \r\n" +

            "WHEN 2 THEN @SERAMALIYETI WHEN 11 THEN @ASIYATAKMALIYETI WHEN 12 THEN @ASISERAMALIYETI END) * @D013KATSAYI where LEFT([Ünite Kodu],1)=@BRANCHCODE \r\n" +
            "END \r\n";



            return _select;

        }



        public static string DONEMBASIYARIMAMUL_MALIYETHESAP_ILK(string firmno, string DONEM,string versiyon)
        {
            string sayim = "";
            if(versiyon =="03")
            {
                sayim = "_SAYIM";
            }
            string _select =
             
            "CREATE PROCEDURE [dbo].[ML_" +firmno+"_"+versiyon+"_YARIMAMULDONEMBASI_MALIYETHESAP_" + DONEM + "]   \r\n" +
            "AS   \r\n" +
            "BEGIN   \r\n" +  
            "DECLARE @NR AS INT   \r\n" +
            "SELECT @NR = MAX(NR) FROM "+fitapdatabase+".DBO.FT_"+firmno+"_ENUMNR WHERE DATE =   \r\n" +
            "(SELECT  TARIH2 FROM "+maliyetdatabase+ "..ML_"+firmno+"_PERIOD WHERE TARIH1 = (SELECT DATEADD(MONTH, -1, IC.TARIH1) FROM " + maliyetdatabase + "..ML_"+firmno+"_PERIOD IC WHERE KOD = '" + DONEM + "')) AND TYPE = 2   \r\n" +
            "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_" + DONEM + "]   \r\n" +
            "SELECT[Malzeme Kodu]   \r\n" +
            ",[Malzeme Açıklaması]   \r\n" +
            ",  [ITEMREF] AS[EkimNo]   \r\n" +
            ",[Grup]   \r\n" +
            ",1 AS[ACTLINE]   \r\n" +
            ",SUM([TOPLAM]) AS STOK   \r\n" +
            ", SUM(ISNULL([Tohum_Maliyet], 0)) AS[Tohum_Maliyet]   \r\n" +
            ",SUM(ISNULL([Yardimci_Maliyet],0) ) AS[Yardimci_Maliyet]   \r\n" +
            ",[ITEMREF]   \r\n" +
            ",[Ünite Kodu]   \r\n" +
            ",[TRCODE]   \r\n" +
           " , CASE WHEN TRCODE = 0 THEN 1 WHEN TRCODE = 1 THEN 2 WHEN TRCODE IN(2, 12)  then 5 WHEN TRCODE = 10 THEN 3 WHEN TRCODE = 11 THEN 4 END AS GRUPKODU   \r\n" +
           " ,CASE LEFT([Ünite Kodu],1) WHEN 'A' THEN 0 ELSE 50 END AS BRANCH,cast(0 as float) as D012,cast(0 as float) as D013,SEEDITEMREF INTO[ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_" + DONEM + "] FROM [dbo].[tFT_"+firmno+"_AYSONUMALIYET"+sayim+"] (@NR,  (SELECT  TARIH1 FROM " + maliyetdatabase + "..ML_"+firmno+"_PERIOD WHERE  KOD = '" + DONEM + "')) GROUP BY   \r\n" +

            "[Malzeme Kodu],[Malzeme Açıklaması],[ITEMREF],[Grup],[ITEMREF],[Ünite Kodu],[TRCODE],SEEDITEMREF  \r\n" +

            "EXEC[ML_"+firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_MALIYETHESAP1_" + DONEM + "] 'A'   \r\n" +
            "EXEC[ML_"+firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_MALIYETHESAP1_" + DONEM + "] 'B'    \r\n" +
            "END  \r\n";
            return _select;

        }

     
        public static string DONEMBASIYARIMAMUL_MALIYETHESAP_DEVREDEN(string firmno, string DONEM,string eskiDonem,string versiyon)    //Kullanılmayacak 
        {
            string yil = DONEM.Split('-')[1].ToString();
            string _select =



            "CREATE PROCEDURE[dbo].[ML_"+firmno+"_"+versiyon+"_YARIMAMULDONEMBASI_MALIYETHESAP_"+DONEM+"]  \r\n" +
            "AS  \r\n" +
            "BEGIN  \r\n" +
            "DECLARE @NR AS INT  \r\n" +
            "SELECT @NR = MAX(NR) FROM "+fitapdatabase+".DBO.FT_"+firmno+"_ENUMNR WHERE DATE =  \r\n" +
            "(SELECT  TARIH2 FROM " + logodatabase + "..ML_"+firmno+"_PERIOD WHERE TARIH1 = (SELECT DATEADD(MONTH, -1, IC.TARIH1) FROM GOLDSON..ML_"+firmno+"_PERIOD IC WHERE KOD = '" + DONEM+"')) AND TYPE = 2  \r\n" +

            "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_"+DONEM+"', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_"+DONEM+"]  \r\n" +
            "SELECT[Malzeme Kodu]  \r\n" +
            ",[Malzeme Açıklaması]  \r\n" +
            ",[EkimNo]  \r\n" +
            ",[Grup]  \r\n" +
            ",[ACTLINE]  \r\n" +
            ",[TOPLAM]  \r\n" +
            "AS STOK  \r\n" +
            ",[Tohum_Maliyet]  \r\n" +
            ",[Yardimci_Maliyet]  \r\n" +
            ",[ITEMREF]  \r\n" +
            ",[Ünite Kodu]  \r\n" +
            ",[TRCODE]  \r\n" +
            ", CASE WHEN TRCODE = 0 THEN 1 WHEN TRCODE = 1 THEN 2 WHEN TRCODE IN(2, 12)  then 5 WHEN TRCODE = 10 THEN 3 WHEN TRCODE = 11 THEN 4 END AS GRUPKODU  \r\n" +
            ",CASE LEFT([Ünite Kodu],1) WHEN 'A' THEN 0 ELSE 50 END AS BRANCH,cast(0 as float) as D012,cast(0 as float) as D013 INTO[ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_"+DONEM+"]  \r\n" +
             
            "FROM [dbo].[tFT_"+firmno+"_AYSONUMALIYET] (@NR)  \r\n" +



            "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_" + DONEM + "', 'U') IS NOT NULL  \r\n" +
            "BEGIN  \r\n" +
            "DELETE FROM[ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_"+DONEM+"] WHERE GRUPKODU = 5  \r\n" +
            "INSERT INTO[ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_"+DONEM+"]  \r\n" +
            "(  \r\n" +
            "[Malzeme Kodu]  \r\n" +
            ",[Malzeme Açıklaması]  \r\n" +
            ",[EkimNo]  \r\n" +
            ",[Grup]  \r\n" +
            ",[ACTLINE]  \r\n" +
            ", STOK   \r\n" +
            ",[Tohum_Maliyet]  \r\n" +
            ",[Yardimci_Maliyet]  \r\n" +
            ",[ITEMREF]  \r\n" +
            ",[Ünite Kodu]  \r\n" +
            ",[TRCODE]  \r\n" +
            ", GRUPKODU  \r\n" +
            ", BRANCH  \r\n" +
            ", D012  \r\n" +
            ", D013  \r\n" +
            ")  \r\n" +
            "SELECT ITEMS.CODE AS[Malzeme Kodu], ITEMS.NAME as [Malzeme Açıklaması],ITEMREF AS[EkimNo], ITEMS.STGRPCODE AS Grup,1 as ACTLINE,[DsStok] as STOK,  \r\n" +
            "Tohum_Maliyet=ISNULL(dbo.FF_"+firmno+"_MALIYETLENDIRME_URUN(ISNULL(YARIMAMUL_MIKTAR.ITEMREF,0),[DsStok],1,0)*[DsStok],0),  \r\n" +
            "Yardimci_Maliyet=ISNULL((SELECT SUM(DBO.FF_"+firmno+"_SONALIS(ITEMREF) * MIKTAR) * [DsStok] FROM(SELECT LOGICALREF = MAX(LOGICALREF), SPECODE FROM ML_"+firmno+"_RECETE_" + yil + " R WHERE  \r\n" +
            "CAST(REPLACE((SELECT DATEADD(MONTH,-1, DATE) FROM "+fitapdatabase+".dbo.FT_"+firmno+"_ENUMNR WHERE NR = @NR AND BRANCH = 0 AND TYPE = 2),'-','') AS INT) > ((SELECT DATEPART(YEAR, DATE) FROM "+fitapdatabase+".dbo.FT_"+firmno+"_ENUMNR WHERE NR=@NR AND BRANCH =0 AND TYPE = 2) + YIL1) * 10000 + AY1* 100 + GUN1 AND  \r\n" +
            "CAST(REPLACE((SELECT DATE FROM "+fitapdatabase+".dbo.FT_"+firmno+"_ENUMNR WHERE NR= @NR AND BRANCH = 0 AND TYPE = 2),'-','') AS INT) <= ((SELECT DATEPART(YEAR, DATE) FROM "+fitapdatabase+".dbo.FT_"+firmno+"_ENUMNR WHERE NR=@NR AND BRANCH =0 AND TYPE = 2 ) + YIL2) * 10000 + AY2* 100 + GUN2  \r\n" +
  
            "GROUP BY SPECODE) R ,ML_"+firmno+"_RECETE_DETAY_"+ yil + " D, LG_"+firmno+"_ITEMS I WHERE I.LOGICALREF=D.ITEMREF AND  R.LOGICALREF =D.RECETEREF AND R.SPECODE=ITEMS.STGRPCODE),0),  \r\n" +
            "[ITEMREF],  \r\n" +
            "[Ünite Kodu],  \r\n" +
            "CASE WHEN "+fitapdatabase+".dbo.F(ITEMS.CODE)='F' THEN 2 ELSE 12 END AS TRCODE,  \r\n" +
            "5 AS GRUPKODU,  \r\n" +
            "BRANCH,  \r\n" +
            "0 AS D012,  \r\n" +
            "0 AS D013  \r\n" +



            "FROM  [ML_"+firmno+"_"+versiyon+"_YARIMAMUL_MIKTAR_"+ eskiDonem + "] YARIMAMUL_MIKTAR LEFT JOIN " + logodatabase + ".DBO.LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = ITEMREF  \r\n" +
            "WHERE YARIMAMUL_MIKTAR.[DsStok]>0  \r\n" +


            "END  \r\n" +



            "--EXEC[ML_"+firmno+"_YARIMAMULDONEMBASI_MALIYETHESAP1_"+DONEM+"] 'A'  \r\n" +
            "--EXEC[ML_"+firmno+"_YARIMAMULDONEMBASI_MALIYETHESAP1_"+DONEM+"] 'B'  \r\n" +

            "END  \r\n";

            return _select;

        }


        public static string DEVREDENDONEMBASINSERT(string firmno, string DONEM, string eskiDonem, string versiyon)     
        {
            string devredenversyion = versiyon;

            if(DONEM.Contains( "ANLIK"))
            {
                devredenversyion = "03";
            }

            string _select =

            "CREATE PROCEDURE[dbo].[ML_"+firmno+"_"+versiyon+"_DEVREDENDONEMBASINSERT_" + DONEM+"] \r\n" +
            "AS \r\n" +
            "DELETE FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM+"] \r\n" +
            "DELETE FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM+"] \r\n" + 
            "SET IDENTITY_INSERT[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM+"] ON \r\n" + 
            "INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM+"] \r\n" +
            "( \r\n" +
            "LOGICAREF, TRCODE, IOCODE, ITEMREF, EKIMNO, MIKTAR \r\n" +
            ", LOTREF, TUTAR, \r\n" +
            "ACTLINE, SAFHA, UNITEKODU, BRANCH \r\n" +
            ") \r\n" +


            "SELECT \r\n" +
            "LOGICAREF,500 AS TRCODE,1 AS IOCODE, ITEMREF, EKIMNO, MIKTAR \r\n" +
            ",LOTREF,TUTAR, \r\n" +
            "ACTLINE,SAFHA,UNITEKODU,BRANCH \r\n" +

            "FROM[ML_"+firmno+"_" + devredenversyion + "_MALIYETHESAP_" + eskiDonem+"]  MALIYETHESAPDIS WHERE TRCODE = 515 \r\n" +


            "INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM+"] \r\n" +
            "( \r\n" +
            "LOGICAREF, TRCODE, IOCODE, EKIMNO, ITEMREF, MIKTAR \r\n" +
            ", LOTREF, TUTAR, \r\n" +
            "ACTLINE, SAFHA, UNITEKODU, BRANCH \r\n" +
            ") \r\n" +

            "SELECT \r\n" +
            "LOGICAREF,0 AS TRCODE,1 AS IOCODE, EKIMNO, ITEMREF, MIKTAR, LOTREF, TUTAR, \r\n" +
            "ACTLINE, SAFHA, UNITEKODU, BRANCH \r\n" +
            "FROM[ML_"+firmno+"_" + devredenversyion + "_MALIYETHESAP_" + eskiDonem+ "]  MALIYETHESAPDIS WHERE TRCODE = 15  \r\n" + //AND EKIMNO<> ITEMREF  //and (ISNULL(MIKTAR,0)<>0 and ISNULL(TUTAR,0) <> 0 )
            "SET IDENTITY_INSERT[ML_" +firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM+"] OFF \r\n" +
            "INSERT INTO [ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "] \r\n" +
            "( \r\n" +
            "MALIYETHESAPREF, KATEGORI, TUTAR \r\n" +
            ") \r\n" +
            "SELECT MALIYETHESAPREF,KATEGORI,TUTAR FROM[ML_"+firmno+"_" + devredenversyion + "_MALIYETHESAP_KATEGORI_" + eskiDonem+"] WHERE MALIYETHESAPREF IN( \r\n" +
            "SELECT LOGICAREF FROM[ML_"+firmno+"_" + devredenversyion + "_MALIYETHESAP_" + eskiDonem+ "] WHERE TRCODE IN(15, 515)  \r\n" + //and (ISNULL(MIKTAR,0)<>0 and ISNULL(TUTAR,0) <> 0 )
            ") \r\n";
            return _select;

        }

            public static string İscilikSütunu(string firmno, string DONEM, string versiyon)
            {

                string _select = 
                 "IF NOT EXISTS(SELECT 1 FROM sys.columns   \r\n" +
                 "WHERE Name = N'İşçilik Katsayı'   \r\n" +
                 "AND Object_ID = Object_ID(N'dbo.ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "'))   \r\n" +
                 "BEGIN   \r\n" +
                 "ALTER TABLE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "]   \r\n" +
                 "ADD[İşçilik Katsayı] float   \r\n" +
                 "END   \r\n";
                return _select;
            }
            public static string EnerjiSütunu(string firmno, string DONEM, string versiyon)
            {

                string _select =
                 "IF NOT EXISTS(SELECT 1 FROM sys.columns   \r\n" +
                 "WHERE Name = N'Enerji Katsayı'   \r\n" +
                 "AND Object_ID = Object_ID(N'dbo.ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "'))   \r\n" +
                 "BEGIN   \r\n" +
                 "ALTER TABLE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "]   \r\n" +
                 "ADD [Enerji Katsayı] float   \r\n" +
                 "END   \r\n";
                return _select;
            }
        public static string OperasyonKatsayıOluştur(string firmno, string DONEM, string versiyon)
            {
            string yil = DONEM.Split('-')[1];
           string _select = "";
           string unitekodu = "[Ünite Kodu]";
            string filterUnitekodu= "IC.[Ünite Kodu]  = DIS.[Ünite Kodu] ";
            if (versiyon == "01")
            {
                unitekodu = " LEFT([Ünite Kodu],3) ";
                filterUnitekodu = "LEFT(IC.[Ünite Kodu],3) = LEFT(DIS.[Ünite Kodu],3) ";

            }
            else  if (versiyon == "02")
            {
                unitekodu = " LEFT([Ünite Kodu],3) ";
                filterUnitekodu = "LEFT(IC.[Ünite Kodu],3) = LEFT(DIS.[Ünite Kodu],3) ";

            }
            else if (versiyon == "03")
            {
                unitekodu = " LEFT([Ünite Kodu] ,3) ";
                filterUnitekodu =   "LEFT(IC.[Ünite Kodu],3) = LEFT(DIS.[Ünite Kodu],3) ";

            }
             

           _select = "CREATE PROCEDURE[ML_"+firmno+"_" + versiyon + "_OPERASYON_KATSAYI_" + DONEM + "]  \r\n" +
            "AS  \r\n" +
            "BEGIN  \r\n"+ 
           
            "UPDATE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET  [İşçilik Katsayı] = 0  \r\n" +
            "UPDATE YARIMAMUL_MIKTAR SET  \r\n" +
            "[İşçilik Katsayı] = (Üretim / FITAP_H.dbo.V(ITEMS.CODE, '')) *  \r\n" +
            "(SELECT Katsayı + (CASE WHEN ITEMS.SPECODE3 LIKE '%RW%' THEN RW ELSE 0 END  )  +(CASE WHEN ITEMS.SPECODE3 LIKE '%Ç%' THEN[Çift Gövde] ELSE 0 END  ) from[MALIYET].[dbo].[ML_"+firmno+"_İŞ_KATSAYI_"+ yil + "] İŞ_KATSAYI WHERE İŞ_KATSAYI.[Ürün Grubu] = YARIMAMUL_MIKTAR.STGRPCODE and İŞ_KATSAYI.[Grup Kodu]=YARIMAMUL_MIKTAR.GRUPKODU   ) +  \r\n" +
            "((Satış *-1) /   FITAP_H.dbo.V(ITEMS.CODE,'') ) *  \r\n" +
            "(SELECT Katsayı + (CASE WHEN ITEMS.SPECODE3 LIKE '%RW%' THEN RW ELSE 0 END  )  +(CASE WHEN ITEMS.SPECODE3 LIKE '%Ç%' THEN[Çift Gövde] ELSE 0 END  ) from[MALIYET].[dbo].[ML_"+firmno+"_İŞ_KATSAYI_" + yil + "] İŞ_KATSAYI WHERE İŞ_KATSAYI.[Ürün Grubu] =  YARIMAMUL_MIKTAR.STGRPCODE and İŞ_KATSAYI.[Grup Kodu]=6 )   \r\n" +

 
            "FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR LEFT JOIN GOLDSON.dbo.LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = ITEMREF  \r\n";
             
            if (versiyon=="01")
            {

                _select = _select + "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_VIOLGUN_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_" + versiyon + "_VIOLGUN_" + DONEM + "]  \r\n" +
                "select [Ekim No],ACTLINE,ITEMS.STGRPCODE,SUM(VIOLSAAT) as VIOLSAAT,(SELECT SUM(VIOLSAAT) FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] IC WHERE " + filterUnitekodu + " ) AS TOPLAMVIOLSAAT," + unitekodu + " AS [Ünite Kodu], BRANCH, GRUPKODU INTO[ML_"+firmno+"_" + versiyon + "_VIOLGUN_" + DONEM + "] FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] DIS LEFT JOIN GOLDSON.DBO.LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = DIS.[Ekim No] where 1 = 1    GROUP BY[Ekim No], ACTLINE, " + unitekodu + ", BRANCH, GRUPKODU ,ITEMS.STGRPCODE HAVING SUM(VIOLSAAT)>0 \r\n";
                //"select[Ekim No], ACTLINE, SUM(ISNULL((((Stok) + (Üretim) + (Transfer) + (Sarf) + (Çöp) + ([Çimlenme Çöp]) + (Satış)) / FITAP_H.dbo.V(ITEMS.CODE, '')), 0) * VIOLSAAT) as VIOLSAAT,(SELECT SUM(ISNULL((((Stok) + (Üretim) + (Transfer) + (Sarf) + (Çöp) + ([Çimlenme Çöp]) + (Satış)) / FITAP_H.dbo.V(ITEMSIC.CODE, '')), 0) * VIOLSAAT) FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] IC LEFT JOIN GOLDSON.dbo.LG_"+firmno+"_ITEMS ITEMSIC ON ITEMSIC.LOGICALREF = IC.ITEMREF  WHERE IC.[Ünite Kodu]  = DIS.[Ünite Kodu]   ) AS TOPLAMVIOLSAAT,[Ünite Kodu] AS[Ünite Kodu], BRANCH, GRUPKODU INTO[ML_"+firmno+"_01_VIOLGUN_" + DONEM + "] FROM[ML_"+firmno+"_01_YARIMAMUL_MIKTAR_" + DONEM + "] DIS LEFT JOIN GOLDSON.dbo.LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = ITEMREF where 1 = 1    GROUP BY[Ekim No], ACTLINE, [Ünite Kodu], BRANCH, GRUPKODU  , ITEMS.CODE HAVING SUM(VIOLSAAT)>0 \r\n" +
            ;
            }
            else //if (versiyon == "02")
            {

                _select = _select + "UPDATE [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET VIOLSAAT = 0  \r\n" +

                "UPDATE DIS SET VIOLSAAT = (SELECT SUM(IC.VIOLSAAT) FROM[MALIYET].[dbo].[ML_"+firmno+"_01_YARIMAMUL_MIKTAR_" + DONEM + "] IC WHERE LEFT(IC.[Ünite Kodu], 3) = DIS.[Ünite Kodu] AND IC.STGRPCODE = DIS.STGRPCODE)  /  \r\n" +
                "(SELECT COUNT(ITEMREF) FROM[MALIYET].[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] IC WHERE  IC.[Ünite Kodu] = DIS.[Ünite Kodu] AND IC.STGRPCODE = DIS.STGRPCODE  ) FROM [MALIYET].[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] DIS  \r\n" +

                "UPDATE DIS SET VIOLSAAT =   \r\n" +
                "(((ISNULL(Üretim, 0) + ISNULL(Stok, 0) + ISNULL(TRANSFER, 0)) * (SELECT  SUM(IC.VIOLSAAT) FROM[MALIYET].[dbo].[ML_"+firmno+"_01_YARIMAMUL_MIKTAR_" + DONEM + "] IC WHERE LEFT(IC.[Ünite Kodu], 3) = DIS.[Ünite Kodu] AND IC.STGRPCODE = DIS.STGRPCODE) )    \r\n" +
                "/ NULLIF((SELECT  SUM(ISNULL(Üretim, 0) + ISNULL(STOK, 0) + ISNULL(TRANSFER, 0)) FROM[MALIYET].[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] IC WHERE  IC.[Ünite Kodu] = DIS.[Ünite Kodu] AND IC.STGRPCODE = DIS.STGRPCODE),0))    \r\n" +
                "FROM [MALIYET].[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] DIS WHERE GRUPKODU = 5   \r\n" +

                "UPDATE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET VIOLSAAT = 0 WHERE VIOLSAAT IS NULL  \r\n";
                







            }

            _select = _select + "UPDATE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET  [Enerji Katsayı] = 0  \r\n"+

            "UPDATE YARIMAMUL_MIKTAR SET  [Enerji Katsayı] =  (select IC.[Enerji Katsayı] from ML_"+firmno+"_ENERJI_"+ yil + " IC WHERE IC.[Ürün Grubu] = YARIMAMUL_MIKTAR.STGRPCODE ) FROM  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR \r\n" +

             "END \r\n";


            return _select;
            }

            public static string MALIYETINSERT_EKIMHANE_HIZLI(string firmno, string DONEM, string versiyon)
            {

                string unitekodu = "[Kaynak Ünite Kodu]";
              
                if (versiyon == "01" || versiyon == "02" || versiyon == "03")
            {
                unitekodu = " LEFT([Kaynak Ünite Kodu],3) ";
            

                }

                string  _select= " CREATE PROCEDURE[dbo].[ML_"+firmno+"_" + versiyon + "_MALIYETINSERT_EKIMHANE_HIZLI_" + DONEM + "](@GRUPKODU INT) \r\n" +
                "AS    \r\n" +
                "DECLARE @TUR INT   \r\n" +

                "SELECT @TUR = MAX(TUR) FROM[ML_"+firmno+"_MALIYETDAGITIMGECICI_" + DONEM + "]   \r\n" +
                "--ÜRETİM   \r\n" +
                "INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "]   \r\n" +
                "(TRCODE   \r\n" +
                ", IOCODE   \r\n" +
                ", ITEMREF   \r\n" +
                ", MIKTAR   \r\n" +
                ", TUTAR   \r\n" +
                ", LOTREF   \r\n" +
                ", UNITEKODU   \r\n" +
                ", EKIMNO   \r\n" +
                ", ACTLINE   \r\n" +
                ", SAFHA, BRANCH, SOURCEREF   \r\n" +
                ")   \r\n" +
                "SELECT 13 AS TRCODE,1 AS IOCODE,[Ekim No] AS ITEMREF, SUM(Üretim) AS MIKTAR,0 AS TUTAR,0 AS LOTREF,[Ünite Kodu],[Ekim No] as [Ekim No],ACTLINE,GRUPKODU as SAFHA,BRANCH,NULL AS SOURCEREF FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE GRUPKODU = @GRUPKODU GROUP BY   \r\n" +
                "[Ekim No],[Ekim No], ACTLINE, GRUPKODU,[Ünite Kodu], BRANCH HAVING SUM(Üretim)> 0   \r\n" +

                "DECLARE @outputUretim TABLE(NEWREF int)   \r\n" +
                "INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "](TRCODE   \r\n" +
                ", IOCODE   \r\n" +
                ", ITEMREF   \r\n" +
                ", MIKTAR   \r\n" +
                ", TUTAR   \r\n" +
                ", LOTREF   \r\n" +
                ", UNITEKODU   \r\n" +
                ", EKIMNO   \r\n" +
                ", ACTLINE   \r\n" +
                ", SAFHA, BRANCH, SOURCEREF   \r\n" +
                ") \r\n" +
                "OUTPUT inserted.LOGICAREF INTO @outputUretim   \r\n" +
                "SELECT 513,1,STOCKREF,AMOUNT * -1,(TUTAR / NULLIF(SARF,0) * AMOUNT * -1)AS KATEGORITUTAR,0,[Ünite Kodu],[Ekim No],ACTLINE,1,BRANCH,NULL FROM(   \r\n" +
                "SELECT[Ekim No], ACTLINE, YARIMAMUL_MIKTAR.[Ünite Kodu], YARIMAMUL_KATSAYI.STOCKREF, (YARIMAMUL_KATSAYI.ANAKATSAYI* YARIMAMUL_KATSAYI.KATSAYIURETUM* YARIMAMUL_MIKTAR.Üretim) / NULLIF(YARIMAMUL_KATSAYI.Üretim,0) AS AMOUNT,YARIMAMUL_MIKTAR.BRANCH FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR   \r\n" +
                "LEFT JOIN[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_" + DONEM + "] YARIMAMUL_KATSAYI ON YARIMAMUL_MIKTAR.[Ünite Kodu]= YARIMAMUL_KATSAYI.[Ünite Kodu] AND YARIMAMUL_MIKTAR.STGRPCODE = YARIMAMUL_KATSAYI.RECETESPECODE   \r\n" +
                "WHERE GRUPKODU = @GRUPKODU AND ISNULL(YARIMAMUL_MIKTAR.Üretim,0) <> 0   \r\n" +
                "UNION ALL   \r\n" +
                "SELECT[Ekim No], ACTLINE, YARIMAMUL_MIKTAR.[Ünite Kodu], KATSAYI_EKIMNOLU.STOCKREF, KATSAYI_EKIMNOLU.ANAKATSAYI* YARIMAMUL_MIKTAR.Üretim AS AMOUNT , YARIMAMUL_MIKTAR.BRANCH FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR   \r\n" +
                "LEFT JOIN[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "] KATSAYI_EKIMNOLU ON KATSAYI_EKIMNOLU.SPECODE = YARIMAMUL_MIKTAR.[Ekim No] AND YARIMAMUL_MIKTAR.[Ünite Kodu] = KATSAYI_EKIMNOLU.SPECODE2   \r\n" +
                "WHERE GRUPKODU = @GRUPKODU   \r\n" +
                "UNION ALL   \r\n" +
                "SELECT[Ekim No], YARIMAMUL_MIKTAR.ACTLINE, YARIMAMUL_MIKTAR.[Ünite Kodu], YARIMAMUL_MIKTAR.SEEDITEMREF, YARIMAMUL_MIKTAR.Üretim* (SELECT SUM(MIKTAR) FROM [ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] MALIYETHESAP WHERE MALIYETHESAP.BRANCH = YARIMAMUL_MIKTAR.BRANCH AND MALIYETHESAP.TRCODE = 12 AND MALIYETHESAP.ITEMREF = YARIMAMUL_MIKTAR.SEEDITEMREF) /(SELECT SUM(YARIMAMUL_MIKTAR_IC.Üretim) FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR_IC where YARIMAMUL_MIKTAR_IC.SEEDITEMREF  = YARIMAMUL_MIKTAR.SEEDITEMREF AND YARIMAMUL_MIKTAR_IC.BRANCH = YARIMAMUL_MIKTAR.BRANCH ) AS AMOUNT, YARIMAMUL_MIKTAR.BRANCH FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR   \r\n" +
                "WHERE  GRUPKODU =@GRUPKODU   \r\n" +
                ")V CROSS APPLY   \r\n" +
                "(   \r\n" +
                "SELECT SUM(MIKTAR) AS  SARF, SUM(MALIYETHESAP_KATEGORI_IC.TUTAR) AS TUTAR, MALIYETHESAP_KATEGORI_IC.KATEGORI FROM [ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "]  MALIYETHESAPIC LEFT JOIN[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "] MALIYETHESAP_KATEGORI_IC ON MALIYETHESAP_KATEGORI_IC.MALIYETHESAPREF = MALIYETHESAPIC.LOGICAREF WHERE MALIYETHESAPIC.BRANCH = V.BRANCH AND MALIYETHESAPIC.ITEMREF = V.STOCKREF AND MALIYETHESAPIC.TRCODE = 12  GROUP BY MALIYETHESAP_KATEGORI_IC.KATEGORI   \r\n" +
                ") MALIYETHESAP   \r\n" +

                "INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "]   \r\n" +
                "(MALIYETHESAPREF, KATEGORI, TUTAR)   \r\n" +
                "SELECT LOGICAREF,'D010',TUTAR FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] WHERE LOGICAREF IN(   \r\n" +
                "SELECT NEWREF FROM @outputUretim   \r\n" +
                ")   \r\n" + 
                "--OPERASYON   \r\n" +
                "DECLARE @outputOperasyon TABLE(NEWREF int, EKIMNO INT, ACTLINE INT, SAFHA INT, UNITEKODU nvarchar(50),BRANCH INT)   \r\n" +
                "INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] (TRCODE \r\n" +
                ", IOCODE \r\n" +
                ", ITEMREF \r\n" +
                ", MIKTAR \r\n" +
                ", TUTAR \r\n" +
                ", LOTREF \r\n" +
                ", UNITEKODU \r\n" +
                ", EKIMNO \r\n" +
                ", ACTLINE \r\n" +
                ", SAFHA, BRANCH, SOURCEREF \r\n" +
                ") OUTPUT inserted.LOGICAREF,inserted.EKIMNO,inserted.ACTLINE,inserted.SAFHA,inserted.UNITEKODU ,inserted.BRANCH INTO @outputOperasyon \r\n" +
                "SELECT  -1 as Trcode,1 as IOCODE,-1 AS ITEMREF,0 AS MIKTAR, sum ([Tutar]) / [Toplam Üretim] * Üretim as Tutar,0 AS LOTREF,"+ unitekodu + " AS[Ünite Kodu],[Ekim No],ACTLINE,GRUPKODU as SAFHA,BRANCH,NULL AS SOURCEREF  \r\n" +
                "FROM[ML_"+firmno+"_MALIYETDAGITIMGECICI_" + DONEM + "] \r\n" +
                "CROSS APPLY \r\n" +

                "(SELECT [Ekim No], ACTLINE, SUM(Üretim) AS Üretim, (select sum(IC.Üretim) from [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] IC WHERE IC.[Ünite Kodu]  = YARIMAMUL_MIKTAR.[Ünite Kodu]) as [Toplam Üretim],GRUPKODU,BRANCH FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR \r\n" +
                "WHERE GRUPKODU = @GRUPKODU AND[Ünite Kodu] = " + unitekodu + "   GROUP BY[Ekim No], ACTLINE,[Ünite Kodu], GRUPKODU, BRANCH)  YARIMAMUL_MIKTAR \r\n" +
                "where \r\n" +
                "TUR =@TUR \r\n" +
                "group by Üretim,[Toplam Üretim]," + unitekodu + ",[Ekim No], YARIMAMUL_MIKTAR.ACTLINE,YARIMAMUL_MIKTAR.GRUPKODU,YARIMAMUL_MIKTAR.BRANCH \r\n" +


                "INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "] \r\n" +
                "(MALIYETHESAPREF, KATEGORI, TUTAR) \r\n" +
                "SELECT(SELECT NEWREF FROM @outputOperasyon operasyon WHERE  operasyon.EKIMNO = [Ekim No]  and operasyon.ACTLINE = [YARIMAMUL_MIKTAR].ACTLINE  AND operasyon.SAFHA   = YARIMAMUL_MIKTAR.GRUPKODU and operasyon.BRANCH = YARIMAMUL_MIKTAR.BRANCH  AND operasyon.UNITEKODU = " + unitekodu + "),  \r\n" +

                "[Kategori Kodu],sum([Tutar]) / [Toplam Üretim] * Üretim as Tutar \r\n" +

                "FROM[ML_"+firmno+"_MALIYETDAGITIMGECICI_" + DONEM + "]  MALIYETDAGITIMGECICI \r\n" +
                "CROSS APPLY \r\n" +

                "(SELECT[Ekim No], ACTLINE, SUM(Üretim) AS Üretim, (select sum(IC.Üretim) from [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] IC WHERE IC.[Ünite Kodu]  = YARIMAMUL_MIKTAR.[Ünite Kodu]) as [Toplam Üretim],GRUPKODU,BRANCH FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR \r\n" +
                "WHERE GRUPKODU = @GRUPKODU AND[Ünite Kodu] =" + unitekodu + "   GROUP BY[Ekim No], ACTLINE,[Ünite Kodu], GRUPKODU, BRANCH)  YARIMAMUL_MIKTAR \r\n" +
                "where \r\n" +
                "TUR =@TUR \r\n" +
                "group by[Kategori Kodu],Üretim,[Toplam Üretim]," + unitekodu + ",[Ekim No],YARIMAMUL_MIKTAR.ACTLINE,YARIMAMUL_MIKTAR.GRUPKODU,YARIMAMUL_MIKTAR.BRANCH \r\n" +


                "--SARF \r\n" +

                "INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] \r\n" +
                "(TRCODE \r\n" +
                ", IOCODE \r\n" +
                ", ITEMREF \r\n" +
                ", MIKTAR \r\n" +
                ", TUTAR \r\n" +
                ", LOTREF  \r\n" +
                ", UNITEKODU  \r\n" +
                ", EKIMNO  \r\n" +
                ", ACTLINE  \r\n" +
                ", SAFHA, BRANCH, SOURCEREF  \r\n" +
                ") 	  \r\n" +
                "--ünite kodu şimdilik kaldırıldı  \r\n" +
                "SELECT 12 AS TRCODE, 4 AS IOCODE,[Ekim No] AS ITEMREF, SUM(SARF) AS MIKTAR,0 AS TUTAR,0 AS LOTREF,null  AS UNITEKODU,[Ekim No] as [Ekim No],ACTLINE,GRUPKODU as SAFHA, BRANCH,NULL AS SOURCEREF FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE GRUPKODU = @GRUPKODU  GROUP BY  \r\n" +
                "[Ekim No],[Ekim No], ACTLINE, GRUPKODU, BRANCH HAVING SUM(Sarf)<0  \r\n" +

                "DECLARE @outputSarf TABLE(NEWREF int, OLDREF int)  \r\n" +
                "INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "](TRCODE  \r\n" +
                ", IOCODE  \r\n" +
                ", ITEMREF  \r\n" +
                ", MIKTAR  \r\n" +
                ", TUTAR  \r\n" +
                ", LOTREF  \r\n" +
                ", UNITEKODU  \r\n" +
                ", EKIMNO  \r\n" +
                ", ACTLINE  \r\n" +
                ", SAFHA, BRANCH, SOURCEREF  \r\n" +
                ")  \r\n" +
                "OUTPUT inserted.LOGICAREF,inserted.SOURCEREF INTO @outputSarf  \r\n" +
                "SELECT 512 AS TRCODE,4 AS IOCODE  \r\n" +
                ", ITEMREF  \r\n" +
                ", MIKTAR *    \r\n" +

                "(SELECT SUM(SARF.MIKTAR) / NULLIF((SELECT SUM(URETIM.MIKTAR) FROM [ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] URETIM WHERE URETIM.TRCODE = 13 AND URETIM.IOCODE = 1 AND URETIM.EKIMNO = SARF.EKIMNO AND URETIM.ITEMREF = SARF.ITEMREF AND URETIM.ACTLINE= SARF.ACTLINE AND URETIM.SAFHA = SARF.SAFHA AND URETIM.BRANCH = SARF.BRANCH),0) FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] SARF  WHERE SARF.TRCODE = 12 AND SARF.IOCODE = 4 AND SARF.EKIMNO  = MALIYETHESAP1.EKIMNO AND SARF.BRANCH = MALIYETHESAP1.BRANCH AND SARF.ACTLINE = MALIYETHESAP1.ACTLINE AND SARF.SAFHA = MALIYETHESAP1.SAFHA  \r\n" +
                "GROUP BY SARF.EKIMNO, SARF.ACTLINE, SARF.SAFHA, SARF.BRANCH, SARF.ITEMREF)  \r\n" +

                ",TUTAR*  \r\n" +
                "(SELECT SUM(SARF.MIKTAR) / NULLIF((SELECT SUM(URETIM.MIKTAR) FROM [ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] URETIM WHERE URETIM.TRCODE = 13 AND URETIM.IOCODE = 1 AND URETIM.EKIMNO = SARF.EKIMNO AND URETIM.ITEMREF = SARF.ITEMREF AND URETIM.ACTLINE= SARF.ACTLINE AND URETIM.SAFHA = SARF.SAFHA and URETIM.BRANCH = SARF.BRANCH),0) FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] SARF WHERE SARF.TRCODE = 12 AND SARF.IOCODE = 4 AND SARF.EKIMNO  = MALIYETHESAP1.EKIMNO AND SARF.BRANCH = MALIYETHESAP1.BRANCH AND SARF.ACTLINE = MALIYETHESAP1.ACTLINE AND SARF.SAFHA = MALIYETHESAP1.SAFHA  \r\n" +
                "GROUP BY SARF.EKIMNO, SARF.ACTLINE, SARF.SAFHA, SARF.BRANCH, SARF.ITEMREF)  \r\n" +
                ",LOTREF   \r\n" +
                ",UNITEKODU   \r\n" +
                ",EKIMNO   \r\n" +
                ",ACTLINE   \r\n" +
                ",SAFHA,BRANCH,LOGICAREF FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] MALIYETHESAP1 WHERE MALIYETHESAP1.LOGICAREF IN(select LOGICAREF FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] MALIYETHESAP WHERE 1 = 1   and MALIYETHESAP.ACTLINE = 1 and MALIYETHESAP.SAFHA = 1 and(IOCODE IN(1))   AND(TRCODE >=500 OR TRCODE = -1))    \r\n" +


                "INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "](MALIYETHESAPREF  \r\n" +
                ", KATEGORI  \r\n" +
                ", TUTAR  \r\n" +
                ")  \r\n" +
                "(SELECT (SELECT NEWREF FROM @outputSarf where OLDREF = MALIYETHESAP_KATEGORI.MALIYETHESAPREF),(KATEGORI ),TUTAR* (select TUTAR FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] WHERE LOGICAREF = (SELECT NEWREF FROM @outputSarf where OLDREF = MALIYETHESAP_KATEGORI.MALIYETHESAPREF)   ) / NULLIF((select TUTAR FROM [ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] WHERE LOGICAREF = MALIYETHESAPREF),0) FROM  \r\n" +
                "[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "] MALIYETHESAP_KATEGORI WHERE MALIYETHESAPREF  IN(SELECT OLDREF FROM @outputSarf))   \r\n";
                 return _select;
            }


            public static string YARIMAMULKATSAYIOLUSTUR(string firmno, string DONEM,string versiyon)
            {


                string yil = DONEM.Split('-')[1]; 
                string unitekodu = "SPECODE2";
                string stlineunitekodu = "STLINE.SPECODE2";

                if (versiyon == "01")
                {
                    unitekodu = " LEFT(SPECODE2,3) ";
                    stlineunitekodu = " LEFT(STLINE.SPECODE2,3) ";
                }
                else if (versiyon=="02")
                {
                    unitekodu = " LEFT(SPECODE2,3) ";
                    stlineunitekodu = " LEFT(STLINE.SPECODE2,3) ";
                }
                else if (versiyon == "03")
                {
                    unitekodu = " LEFT(SPECODE2,3) ";
                    stlineunitekodu = " LEFT(STLINE.SPECODE2,3) ";
                }

            string _select = "CREATE PROCEDURE[ML_" + firmno + "_" + versiyon + "_YARIMAMULKATSAYIOLUSTUR_" + DONEM + "]    \r\n" +
            "AS  \r\n" +
            "BEGIN  \r\n" +


            "SET NOCOUNT ON;  \r\n" +
            "DECLARE @TARIH1 DATETIME  \r\n" +
            "DECLARE @TARIH2 DATETIME  \r\n" +

             "IF OBJECT_ID('ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + DONEM + "', 'U') IS NULL  \r\n" +
            "BEGIN  \r\n" +
            "CREATE TABLE[dbo].[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + DONEM + "](  \r\n" +

            "[LOGICAREF][int] IDENTITY(1, 1) NOT NULL,  \r\n" +
            "[SOURCEREF][int]   NULL,  \r\n" +
            "[TRCODE] [int] NULL,  \r\n" +
            "[IOCODE]  \r\n" +
            "[int] NULL,  \r\n" +
            "[ITEMREF]  \r\n" +
            "[int] NULL,  \r\n" +
            "[MIKTAR]  \r\n" +
            "[decimal](20, 12) NULL,  \r\n" +
            "[LOTREF] \r\n" +
            "[int] NULL, \r\n" +
            "[TUTAR] \r\n" +
            "[decimal](20, 12) NULL, \r\n" +
            "[EKIMNO] \r\n" +
            "[int] NULL, \r\n" +
            "[ACTLINE] \r\n" +
            "[int] NULL, \r\n" +
            "[SAFHA] \r\n" +
            "[nvarchar](50) NULL, \r\n" +
            "[UNITEKODU] \r\n" +
            "[nvarchar](50) NULL, \r\n" +
            "[KAYNAKEKIMNO] \r\n" +
            "[int] NULL, \r\n" +
            "[BRANCH] \r\n" +
            "[int] NOT NULL, \r\n" +
            "CONSTRAINT[PK_ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + DONEM + "] PRIMARY KEY CLUSTERED \r\n" +
            "(  \r\n" +
            "[LOGICAREF] ASC \r\n" +
            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY] \r\n" +
            ") ON[PRIMARY] \r\n" +
            "END \r\n" +



            "IF OBJECT_ID('ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + DONEM + "', 'U') IS NULL \r\n" +
            "BEGIN \r\n" +
            "CREATE TABLE[dbo].[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "]( \r\n" +
            "[MALIYETHESAPREF] \r\n" +
            "[int] NULL, \r\n" +
            "[KATEGORI] \r\n" +
            "[nvarchar](50) NULL, \r\n" +
            "[TUTAR] \r\n" +
            "[decimal](20, 12) NULL \r\n" +
            ") ON[PRIMARY] \r\n" +
            "END \r\n" +

            "DELETE FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "] WHERE MALIYETHESAPREF IN \r\n" +
            "( \r\n" +
            "SELECT LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + DONEM + "] WHERE   TRCODE NOT IN (0,500 ) AND EKIMNO>0    \r\n" +
            ") \r\n" +

            "DELETE FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + DONEM + "] WHERE TRCODE NOT IN (0,500 ) AND EKIMNO>0    \r\n" +

            "DELETE FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "]  where MALIYETHESAPREF IN \r\n" +
            "( \r\n" +
            "SELECT LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + DONEM + "] where TRCODE IN(15,515) \r\n" +
            ") \r\n" +

            "DELETE FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + DONEM + "]  where TRCODE IN(15,515) \r\n" +


            "select @TARIH1 = TARIH1 FROM ML_" + firmno + "_PERIOD WHERE KOD = '" + DONEM + "'  \r\n" +
            "select @TARIH2 = TARIH2 FROM ML_" + firmno + "_PERIOD WHERE KOD = '" + DONEM + "'  \r\n" +
            "PRINT 'Reçete Katsayıları Hesaplanıyor...'  \r\n" +

            "IF EXISTS(SELECT * FROM sys.indexes WHERE object_id = object_id('dbo.ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "') AND NAME = 'ML_" + firmno + "_" + versiyon + "_YARIMAMULINDEX_PLNNO_1')  \r\n" +
            "DROP INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMULINDEX_PLNNO_1] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "];  \r\n" +
            "CREATE NONCLUSTERED INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMULINDEX_PLNNO_1] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "]  \r\n" +
            "( \r\n" +
            "[Ekim No] ASC, \r\n" +
            "[ACTLINE] \r\n" +
            "ASC, \r\n" +
            "[Ünite Kodu] \r\n" +
            "ASC, \r\n" +
            "[SIRA] \r\n" +
            "ASC, \r\n" +
            "[GRUPKODU] \r\n" +
            "ASC, \r\n" +
            "BRANCH ASC \r\n" +
            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY] \r\n" +
            "IF EXISTS(SELECT * FROM sys.indexes WHERE object_id = object_id('dbo.ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "') AND NAME = 'ML_" + firmno + "_" + versiyon + "_YARIMAMULINDEX_PLNNO')  \r\n" +
            "DROP INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMULINDEX_PLNNO] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "];  \r\n" +

            "CREATE NONCLUSTERED INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMULINDEX_PLNNO] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n" +
            "( \r\n" +
            "[Ekim No],[ACTLINE] \r\n" +
            "ASC \r\n" +
            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY] \r\n" +

            "IF EXISTS(SELECT * FROM sys.indexes WHERE object_id = object_id('dbo.ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "') AND NAME = 'ML_" + firmno + "_" + versiyon + "_YARIMAMULINDEX_GENEL_01')  \r\n" +
            "DROP INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMULINDEX_GENEL_01] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "];  \r\n" +

            "CREATE CLUSTERED INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMULINDEX_GENEL_01] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n" +
            "( \r\n" +
            "[GRUPKODU] \r\n" +
            "ASC, \r\n" +
            "[Ünite Kodu] \r\n" +
            "ASC, \r\n" +
            "[Ekim No] \r\n" +
            "ASC, \r\n" +
            "[ACTLINE] \r\n" +
            "ASC , \r\n" +
            "BRANCH ASC \r\n" +
            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY] \r\n" +

            "IF EXISTS(SELECT * FROM sys.indexes WHERE object_id = object_id('dbo.ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "') AND NAME = 'ML_" + firmno + "_" + versiyon + "_YARIMAMUL_DETAYINDEX_PLNNO_1')  \r\n" +
            "DROP INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_DETAYINDEX_PLNNO_1] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "];  \r\n" +

            "CREATE NONCLUSTERED INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_DETAYINDEX_PLNNO_1] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "] \r\n" +
            "( \r\n" +
            "[Ekim No] \r\n" +
            "ASC, \r\n" +
            "[ACTLINE] \r\n" +
            "ASC,\r\n" +
            "[Ünite Kodu] \r\n" +
            "ASC, \r\n" +
            "[SIRA] \r\n" +
            "ASC, \r\n" +
            "[GRUPKODU] \r\n" +
            "ASC, \r\n" +
            "BRANCH ASC \r\n" +
            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY]  \r\n" +



            "IF EXISTS(SELECT * FROM sys.indexes WHERE object_id = object_id('dbo.ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "') AND NAME = 'ML_" + firmno + "_" + versiyon + "_YARIMAMUL_DETAYINDEX_PLNNO')  \r\n" +
            "DROP INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_DETAYINDEX_PLNNO] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "];  \r\n" +


            "CREATE NONCLUSTERED INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_DETAYINDEX_PLNNO] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "] \r\n" +
            "( \r\n" +
            "[Ekim No],[ACTLINE] \r\n" +
            "ASC \r\n" +
            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY] \r\n" +


            "IF EXISTS(SELECT * FROM sys.indexes WHERE object_id = object_id('dbo.ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "') AND NAME = 'ML_" + firmno + "_" + versiyon + "_YARIMAMUL_DETAYINDEX_GENEL_01')  \r\n" +
            "DROP INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_DETAYINDEX_GENEL_01] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "];  \r\n" +


            "CREATE CLUSTERED INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_DETAYINDEX_GENEL_01] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "] \r\n" +
            "( \r\n" +
            "[GRUPKODU] \r\n" +
            "ASC, \r\n" +
            "[Ünite Kodu] \r\n" +
            "ASC, \r\n" +
            "[Ekim No] \r\n" +
            "ASC, \r\n" +
            "[ACTLINE] \r\n" +
            "ASC,  \r\n" +
            "BRANCH ASC \r\n" +
            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY] \r\n" +


            "IF EXISTS(SELECT * FROM sys.indexes WHERE object_id = object_id('dbo.ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "') AND NAME = 'ML_" + firmno + "_" + versiyon + "_YARIMAMUL_DETAYINDEX_GENEL_02')  \r\n" +
            "DROP INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_DETAYINDEX_GENEL_02] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "];  \r\n" +


            "CREATE NONCLUSTERED INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_DETAYINDEX_GENEL_02] \r\n" +

            "ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] ([Ünite Kodu]) \r\n" +

            "INCLUDE([ITEMREF], [GRUPKODU], [Üretim]) \r\n" +
            "IF OBJECT_ID('ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_" + DONEM + "] \r\n" +
            "SELECT*,(KATSAYI* Üretim) as KATSAYIURETUM,CAST(0 AS float) AS TOPLAM, ANAKATSAYI = CAST(0 AS decimal(24, 18))  INTO [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_" + DONEM + "] FROM(SELECT DISTINCT  ITEMSTLINE.NAME, STOCKREF , YARIMAMUL.[Ünite Kodu], YARIMAMUL.STGRPCODE AS RECETESPECODE, ITEMSTLINE.STGRPCODE, \r\n" +
            "KATSAYI= ( \r\n" +
            "SELECT MIKTAR FROM  ML_" + firmno + "_RECETE_DETAY_" + yil + " RECETE_DETAY \r\n" +

            "INNER JOIN  ML_" + firmno + "_RECETE_" + yil + " RECETE ON RECETE.LOGICALREF = RECETE_DETAY.RECETEREF \r\n" +

            "INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMSRECETE ON  RECETE_DETAY.ITEMREF = ITEMSRECETE.LOGICALREF \r\n" +
            //20140401 >= (2014 + YIL1) * 10000 + AY1 * 100 + GUN1 AND 20140430 <= (2014 + YIL2) * 10000 + AY2 * 100 + GUN2
            "WHERE  DATEPART(YEAR, @TARIH1) *10000 +  DATEPART(MONTH, @TARIH1) *100 +  DATEPART(DAY, @TARIH1) >= ((SELECT DATEPART(YEAR, @TARIH1)) + ( CASE WHEN AY1 > AY2 AND DATEPART(MONTH,  @TARIH1) < AY1 THEN -1 ELSE 0 END) + YIL1) *10000 + AY1 * 100 + GUN1 AND   DATEPART(YEAR, @TARIH2) *10000 +  DATEPART(MONTH, @TARIH2) *100 +  DATEPART(DAY, @TARIH2) <= ((SELECT DATEPART(YEAR, @TARIH2)) + ( CASE WHEN AY1 > AY2 AND DATEPART(MONTH,  @TARIH1) < AY1 THEN -1 ELSE 0 END) + YIL2) *10000 + AY2 * 100 + GUN2 and ITEMSRECETE.STGRPCODE = ITEMSTLINE.STGRPCODE AND RECETE.SPECODE = YARIMAMUL.STGRPCODE AND RECETE_DETAY.ITEMREF = STLINE.STOCKREF \r\n" +
            ") , " +
            "\r\n" +
            "MIKTAR =ISNULL((SELECT SUM(MALIYETHESAP.MIKTAR) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + DONEM + "] MALIYETHESAP WHERE \r\n" +
            "MALIYETHESAP.ITEMREF = STLINE.STOCKREF AND  MALIYETHESAP.TRCODE = 12 AND MALIYETHESAP.IOCODE = 4 and MALIYETHESAP.BRANCH =YARIMAMUL.BRANCH ),0), \r\n" +
            "Üretim=(SELECT SUM(Üretim) from [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR  where YARIMAMUL_MIKTAR.STGRPCODE =YARIMAMUL.STGRPCODE AND YARIMAMUL_MIKTAR.[Ünite Kodu] = YARIMAMUL.[Ünite Kodu]), YARIMAMUL.BRANCH AS BRANCH FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_STLINE  STLINE \r\n" +
            "INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMSTLINE ON ITEMSTLINE.LOGICALREF = STLINE.STOCKREF \r\n" +
            "INNER JOIN [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL ON YARIMAMUL.[Ünite Kodu] = " + stlineunitekodu + " \r\n" +

            "WHERE STLINE.TRCODE = 20  AND STLINE.DATE_ BETWEEN  @TARIH1 AND  @TARIH2 and ISNULL( STLINE.SPECODE,'')=''   GROUP BY  STOCKREF ,YARIMAMUL.[Ünite Kodu],ITEMSTLINE.STGRPCODE,YARIMAMUL.STGRPCODE,YARIMAMUL.BRANCH,ITEMSTLINE.NAME   )V WHERE MIKTAR<>0 ORDER BY[Ünite Kodu],STOCKREF,recetespecode \r\n" +

            "CREATE CLUSTERED INDEX[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYIINDEX_GENEL_01] ON[dbo].[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_" + DONEM + "] \r\n" +
            "( \r\n" +
            "[Ünite Kodu] \r\n" +
            "ASC, \r\n" +
            "RECETESPECODE ASC  \r\n" +

            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY] \r\n" +


            //EKIM NOLU KALKTI
            //"IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "] \r\n" +

            //"SELECT    STOCKREF, SPECODE2,SPECODE,SUM(SARF20) as SARF20 ,SARF = CAST( 0 AS decimal(22,8)) ,URETIM=CAST( 0 AS decimal(22,8)) ,ANASARF= CAST(0  AS decimal(24,18) ),ANAKATSAYI= CAST(0  AS decimal(24,18) )  ,  CASE LEFT(SPECODE2,1) WHEN 'A' THEN 0 WHEN 'B' THEN 50 ELSE -1 END AS BRANCH  \r\n" +
            //"INTO[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "]  \r\n" +
            //"FROM(  \r\n" +
            //"SELECT STOCKREF, SPECODE2,  STLINE.SPECODE AS SPECODE, SUM(STLINE.AMOUNT)AS SARF20  \r\n" +


            //"FROM LG_"+firmno+"_01_STLINE  STLINE  \r\n" +

            //"WHERE STLINE.TRCODE = 20  AND STLINE.DATE_  BETWEEN(@TARIH1) AND(@TARIH2) and(  STLINE.SPECODE)  \r\n" +

            //"IN(SELECT CAST( [Ekim No] AS nvarchar(50))  \r\n" +

            //"FROM[ML_"+firmno+"_"+versiyon+"_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE GRUPKODU IN(1, 3) AND Üretim > 0 AND SPECODE2 = [Ünite Kodu]) GROUP BY STLINE.SPECODE, STLINE.STOCKREF,STLINE.SPECODE2 )v wherE  STOCKREF IN(SELECT LOGICALREF FROM ML_"+firmno+"_HAMMADDE) AND STOCKREF IN(SELECT STOCKREF FROM LG_"+firmno+"_01_STLINE WHERE TRCODE = 12 AND IOCODE = 4  AND DATE_  BETWEEN  (@TARIH1) AND(@TARIH2)) GROUP BY  STOCKREF, SPECODE2,SPECODE  \r\n" +


            "IF OBJECT_ID('ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "] \r\n" +

            "SELECT    STOCKREF, " + unitekodu + " AS SPECODE2,SPECODE,SUM(SARF20) as SARF20 ,SARF = CAST( 0 AS decimal(22,8)) ,URETIM=CAST( 0 AS decimal(22,8)) ,ANASARF= CAST(0  AS decimal(24,18) ),ANAKATSAYI= CAST(0  AS decimal(24,18) )  ,  CASE LEFT(SPECODE2,1) WHEN 'A' THEN 0 WHEN 'B' THEN 50 ELSE -1 END AS BRANCH  \r\n" +
            "INTO [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "]  \r\n" +
            "FROM(  \r\n" +
            "SELECT STOCKREF," + unitekodu + " AS SPECODE2,SEEDPLAN.ITEMREF AS SPECODE,SUM(STLINE.AMOUNT)AS SARF20  \r\n" +


            "FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_STLINE  STLINE  \r\n" +
            "CROSS APPLY \r\n" +
            "( \r\n" +
             "SELECT MIN(ITEMREF)  AS ITEMREF FROM " + Sqltext.fitapdatabase + ".dbo.FT_" + firmno + "_SEEDPLAN WHERE PLNNO = STLINE.SPECODE \r\n" +
             ")SEEDPLAN \r\n" +
            "WHERE STLINE.TRCODE = 20  AND STLINE.DATE_  BETWEEN(@TARIH1) AND(@TARIH2)  AND ISNULL(STLINE.SPECODE ,'') <>'' and   SEEDPLAN.ITEMREF \r\n" +

            "IN(SELECT ITEMREF  \r\n" +

            "FROM[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE GRUPKODU IN(1, 3) AND Üretim > 0 AND " + unitekodu + " = [Ünite Kodu]) GROUP BY  STLINE.STOCKREF," + stlineunitekodu + ",SEEDPLAN.ITEMREF )v wherE  SPECODE IS NOT NULL AND  STOCKREF IN(SELECT LOGICALREF FROM ML_" + firmno + "_HAMMADDE)  GROUP BY  STOCKREF,SPECODE2,SPECODE  \r\n" + //AND STOCKREF IN(SELECT STOCKREF FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_STLINE WHERE TRCODE = 12 AND IOCODE = 4  AND DATE_  BETWEEN  (@TARIH1) AND(@TARIH2))

            "DELETE FROM[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_" + DONEM + "] WHERE STOCKREF IN(SELECT STOCKREF FROM[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "])  \r\n";

                //if(!DONEM.Contains("ANLIK"))
                //{
                    _select = _select + "DELETE KATSAYI FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_" + DONEM + "] KATSAYI \r\n" +
                    "INNER JOIN[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_" + DONEM + "] KATSAYI2 ON KATSAYI.[Ünite Kodu] = KATSAYI2.[Ünite Kodu] AND ISNULL(KATSAYI2.KATSAYI,0)> 0 AND KATSAYI.STOCKREF = KATSAYI2.STOCKREF \r\n" +
                    "WHERE KATSAYI.KATSAYI IS NULL \r\n" + 
                    "UPDATE KATSAYI SET KATSAYI.KATSAYI = 1,KATSAYIURETUM =(1 * KATSAYI.Üretim) FROM [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_KATSAYI_" + DONEM + "]  KATSAYI WHERE KATSAYI.KATSAYI IS NULL \r\n";
 
               // }

                _select = _select + "UPDATE YARIMAMUL_KATSAYI  SET TOPLAM = (SELECT SUM(ISNULL(KATSAYIURETUM,0)) FROM [ML_" +firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_" + DONEM + "] KATSAYIIC WHERE KATSAYIIC.STOCKREF =YARIMAMUL_KATSAYI.STOCKREF  AND KATSAYIIC.BRANCH =YARIMAMUL_KATSAYI.BRANCH)  FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_" + DONEM + "] YARIMAMUL_KATSAYI  \r\n" +


                "UPDATE YARIMAMUL_KATSAYI  SET ANAKATSAYI = CAST(CAST(MIKTAR AS float) / CAST(TOPLAM AS float) AS  decimal(24, 18)) FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_" + DONEM + "] YARIMAMUL_KATSAYI  \r\n" +

             

                "UPDATE KATSAYI_EKIMNOLU  SET SARF = ((SELECT SUM(MIKTAR) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + DONEM + "] MALIYETHESAP  WHERE TRCODE =12 AND IOCODE = 4 ANd ITEMREF = KATSAYI_EKIMNOLU.STOCKREF  AND MALIYETHESAP.BRANCH= KATSAYI_EKIMNOLU.BRANCH)  ) FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "] KATSAYI_EKIMNOLU  \r\n" +


                "UPDATE KATSAYI_EKIMNOLU  SET URETIM = (  \r\n" +
                "SELECT SUM(YARIMAMUL_MIKTAR.Üretim) FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR WHERE GRUPKODU IN(1,3 )  AND  [Ekim No] IN(KATSAYI_EKIMNOLU.SPECODE)  and YARIMAMUL_MIKTAR.[Ünite Kodu] = KATSAYI_EKIMNOLU.SPECODE2  \r\n" +

                ") FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "] KATSAYI_EKIMNOLU  \r\n" +




                "UPDATE KATSAYI_EKIMNOLUDIS  SET ANASARF = SARF20 * (KATSAYI_EKIMNOLUDIS.SARF / (SELECT SUM(SARF20) FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "] KATSAYI_EKIMNOLUIC WHERE KATSAYI_EKIMNOLUIC.STOCKREF =KATSAYI_EKIMNOLUDIS.STOCKREF  AND KATSAYI_EKIMNOLUIC.BRANCH =  KATSAYI_EKIMNOLUDIS.BRANCH)) FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "] KATSAYI_EKIMNOLUDIS  \r\n" +


                "UPDATE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "] SET ANAKATSAYI  =CAST(CAST (ANASARF AS float)   / CAST(URETIM AS float) AS decimal(24,18 ))  \r\n" +


                "PRINT 'Reçete Katsayıları Hasaplama İşlemi Tamamlandı.'  \r\n" +



                "DELETE FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_CURSOR_" + DONEM + "] WHERE STOK = 0 AND Üretim = 0 AND Transfer = 0 AND sarf = 0 and Bedelsiz = 0 AND çÖP = 0 AND[Çimlenme Çöp] =0 and Satış = 0  \r\n" +


                //07 05 2020 Yorumlandı. Sarf fişi olmayanları silmek için kullanılıyor
                //"delete KATSAYI from[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_KATSAYI_EKIMNOLU_" + DONEM + "]  KATSAYI  \r\n" +
                //"LEFT JOIN[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] HESAP ON HESAP.ITEMREF = KATSAYI.STOCKREF AND HESAP.BRANCH = KATSAYI.BRANCH and HESAP.TRCODE = 12 AND HESAP.IOCODE = 4 and ISNULL(LOTREF,0) = 0  \r\n" +


                //"LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = KATSAYI.STOCKREF  \r\n" +
                //"WHERE HESAP.MIKTAR IS NULL  \r\n" +
                                 
                "PRINT 'Yarımamul Miktar Balans Tablosu Başarıyla Oluşturuldu.'  \r\n" +
                "END  \r\n";
        
                return _select;

            }
            public static string ACT_BY_DATE_MALIYET_OLUSTUR(string firmno, string DONEM, string ESKIDONEM, string versiyon)
            {
                string select = "";
                string transfer = "transfer";
                transfer = "0";
                string transfer2= "SUM(CASE WHEN IOCODE IN(2, 3) THEN  FITAPURETIM.ACTAMOUNT ELSE 0 END),";
                transfer2 = "0,";
            
                if (versiyon == "01" || versiyon == "03")
                {
                string strunite  = "";
                string strunite2 = "";
                string joinunite = " INNER JOIN[GOLDSON].[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.CODE = DONEMBASIYARIMAMUL_.[Ünite Kodu]  \r\n";
                if(versiyon == "03" || versiyon == "01" )
                {
                    joinunite = "";
                    strunite  = " [Ünite Kodu] as [Ünite Adı] ,";
                    strunite2 = " EMCENTER.CODE as [Ünite Adı] ,";
                }
               
                string dsstok = "DSSTOK";
                string seeditemref = ", ISNULL(SEEDITEMREF, 0) AS SEEDITEMREF ";
                string seeditemref2 = " MAX(ISNULL(SEEDITEMREF, 0)) AS SEEDITEMREF ";

                string oncekiDonemVerisi = "[dbo].[ML_"+firmno+"_"+versiyon+"_YARIMAMUL_MIKTAR_" + ESKIDONEM + "]   ";
                if (versiyon == "01" || versiyon == "03")
                {
                      oncekiDonemVerisi = "[dbo].[ML_" + firmno + "_03_YARIMAMUL_MIKTAR_" + ESKIDONEM + "]   ";
                }

                    if (ESKIDONEM=="" || ESKIDONEM.Contains("ANLIK"))
                { 
                    oncekiDonemVerisi = "[dbo].[ML_"+firmno+"_" + versiyon + "_DONEMBASIYARIMAMUL_" + DONEM + "]   ";
                    dsstok = "STOK"; 
                }
                 
                select = "CREATE FUNCTION[dbo].[tFT_"+firmno+"_" + versiyon + "_ACT_BY_DATE_MALIYET_" + DONEM + "](@ACTDATE1 DATETIME, @ACTDATE2 DATETIME)  \r\n" +
                "RETURNS TABLE  \r\n" +
                "AS  \r\n" +
                "RETURN  \r\n" +
                "(  \r\n" +
                "SELECT  V3.ITEMREF, FIDETIP, GRUPKODU, GRUPADI, AMBAR,  [Ünite Kodu],  [Ünite Adı], [Kalem Adı],  [Ekim No], sum(STOK) AS Stok,  \r\n" +
                "Sum(Üretim) as Üretim,  \r\n" +
                "Sum("+ transfer + ") as Transfer,  \r\n" +
                "Sum(Sarf) as Sarf,  \r\n" +
                "SUM(CASE WHEN GRUPKODU IN(1, 3) THEN 0 ELSE VIOLGUN END) AS VIOLSAAT,  \r\n" +
                "ACTLINE,  \r\n" +
                "SUm(Bedelsiz) as Bedelsiz,  \r\n" +
                "Sum(Çöp) as Çöp, Sum([Çimlenme Çöp]) as [Çimlenme Çöp],Sum(Satış) AS Satış,  \r\n" +
                "MAX(SIRA) as SIRA,  \r\n" +
                ""+ seeditemref2 + ", sum(Dsstok) as DsStok,  \r\n" +
                "case when LEFT([Ünite Kodu],1) = 'A' THEN '0' ELSE '50' END AS  BRANCH  \r\n" +
                "from(  \r\n" +
                "SELECT * , Dsstok = Stok + Üretim + Transfer + Sarf + 0 + Çöp + Bedelsiz + Satış,  \r\n" +
                "ISNULL((((Stok) + (Üretim) + (Transfer) + (Sarf) + (Çöp) + ([Çimlenme Çöp]) + (Satış)) / FITAP_H.dbo.V((SELECT ITEMS.CODE FROM GOLDSON.dbo.LG_"+firmno+"_ITEMS ITEMS WHERE ITEMS.LOGICALREF = ITEMREF), '')) * (DATEDIFF(day, ACTDATE, @ACTDATE2)), 0) AS VIOLGUN  \r\n" +
                
                "FROM(  \r\n" +
                "SELECT  ITEMREF, FIDETIP, GRUPKODU, GRUPADI, TRCODE, AMBAR,  [Ünite Kodu],  [Ünite Adı], [Kalem Adı],  [Ekim No],  \r\n" +
                "STOK   AS STOK,  \r\n" +
                "Üretim = 0,  \r\n" +
                "Transfer = 0,  \r\n" +
                "Sarf = 0,  \r\n" +
                "case when VIOLSAAT < 0 then 0    ELSE VIOLSAAT END AS VIOLSAAT,  \r\n" +
                "ACTLINE,  \r\n" +
                "Bedelsiz,  \r\n" +
                "Çöp, Satış,  \r\n" +
                "0 AS SIRA,  \r\n" +
                "ACTDATE,  \r\n" +
                "[Çimlenme Çöp] " + seeditemref + " \r\n" +
                "FROM(  \r\n" +
                "SELECT  ITEMREF, FITAP_H.DBO.F(ITEMS.CODE) AS FIDETIP, GRUPKODU, UNITEGRUP.DEFINITION_ AS GRUPADI, NULL AS TRCODE, NULL AS AMBAR,[Ünite Kodu],  \r\n" +
                ""+ strunite+" ITEMS.NAME as [Kalem Adı], ITEMREF AS[Ekim No], CAST("+ dsstok + " AS float) AS Stok, 0 AS[Üretim], 0 as Transfer, 0 as Sarf, 0 as VIOLSAAT, ACTLINE, 0 as Bedelsiz, 0 AS Çöp, 0 as Satış, 1 as SIRA, DATEADD(HOUR, -12, @ACTDATE1)   AS ACTDATE, BRANCH,  \r\n" +
                "(SELECT MIN(LINENO_) FROM FITAP_H..FT_"+firmno+"_SEEDPLAN WHERE ITEMREF = ITEMREF) as LINENO_, 0 AS[Çimlenme Çöp] "+ seeditemref+" \r\n" +
                "FROM "+ oncekiDonemVerisi + " DONEMBASIYARIMAMUL_ \r\n" +
                "LEFT JOIN[GOLDSON].[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = ITEMREF  \r\n" +
                "LEFT JOIN ML_"+firmno+"_UNITEGRUP UNITEGRUP   ON UNITEGRUP.CODE = DONEMBASIYARIMAMUL_.GRUPKODU  \r\n" +
                joinunite +

                ")V  \r\n" +


                "UNION ALL  \r\n" +
                "SELECT *  \r\n" +
                "FROM(  \r\n" + 
                "select  ITEMS.LOGICALREF AS ITEMREF, FITAP_H.DBO.F(ITEMS.CODE) AS FIDETIP, UNITEGRUP.CODE AS GRUPKODU, UNITEGRUP.DEFINITION_ AS GRUPADI, CASE WHEN FITAPURETIM.TRCODE = 9 THEN 2 ELSE FITAPURETIM.TRCODE END AS TRCODE, NULL AS AMBAR, EMCENTER.CODE as [Ünite Kodu],"+strunite2+" ITEMS.NAME as [Kalem Adı], SEEDPLAN.ITEMREF as [Ekim No],  \r\n" +
                "Stok = 0,  \r\n" +
                "Üretim = SUM(CASE WHEN IOCODE = 1 AND FITAPURETIM.TRCODE  IN(0, 10, 1, 11, 2, 12) THEN  FITAPURETIM.ACTAMOUNT ELSE 0 END),  \r\n" +
                "Transfer ="+transfer2+"  \r\n" +
                "Sarf = SUM(CASE when TRCODE = 9 THEN FITAPURETIM.ACTAMOUNT * -1 WHEN  FITAPURETIM.TRCODE IN(2, 12)  AND IOCODE = 4  THEN  0 WHEN IOCODE = 4  THEN FITAPURETIM.ACTAMOUNT  ELSE 0  END),  \r\n" +
                "VIOLSAAT = 1,  \r\n" +
                "1 AS  ACTLINE,  \r\n" +
                "Bedelsiz = SUM(CASE WHEN FITAPURETIM.TRCODE = 27 AND FITAPURETIM.CIMLENMEODAREF = 0  THEN  FITAPURETIM.ACTAMOUNT  ELSE 0 END),  \r\n" +
                "Çöp = 0, Satış = 0,  \r\n" +
                "FITAPURETIM.LOGICALREF AS SIRA, CASE WHEN IOCODE = 1 AND TRCODE NOT IN(9) THEN  DATEADD(HOUR, -12, ACTDATE) ELSE ACTDATE END AS ACTDATE, [Çimlenme Çöp] = 0, ISNULL(FITAPURETIM.SEEDITEMREF, 0) AS SEEDITEMREF  \r\n" +
                "from FITAP_H..FT_"+firmno+"_SEEDACT FITAPURETIM  \r\n" + 
                "CROSS APPLY(  \r\n" +
                "SELECT MIN(SEEDPLAN.PLNNO)AS PLANNO, MIN(SEEDPLAN.ITEMREF) AS ITEMREF, MIN(LINENO_) AS LINENO_  FROM  FITAP_H.DBO.FT_"+firmno+"_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = FITAPURETIM.PLANNO  \r\n" +
                ")SEEDPLAN  \r\n" + 
                "INNER JOIN[GOLDSON].[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = SEEDPLAN.ITEMREF  \r\n" +
                "LEFT JOIN[GOLDSON].[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = FITAPURETIM.EMCENTERREF  \r\n" +
                "LEFT JOIN ML_"+firmno+"_UNITE UNITE ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF  \r\n" +
                "LEFT JOIN ML_"+firmno+"_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF  \r\n" +
                "WHERE  FITAPURETIM.ACTDATE BETWEEN @ACTDATE1  AND @ACTDATE2 AND FITAPURETIM.TRCODE NOT IN(3)  GROUP BY   IOCODE, FITAPURETIM.ACTDATE, FITAPURETIM.LOGICALREF, ITEMS.LOGICALREF, UNITEGRUP.CODE, ITEMS.CODE, UNITEGRUP.DEFINITION_, FITAPURETIM.TRCODE, EMCENTER.CODE,  ITEMS.NAME, SEEDPLAN.ITEMREF, ISNULL(FITAPURETIM.SEEDITEMREF, 0)  \r\n" +
                ")V  \r\n" +
                "UNION ALL  \r\n" +
                "SELECT*  \r\n" +
                "FROM(  \r\n" +

                "SELECT   ITEMS.LOGICALREF AS ITEMREF, FITAP_H.DBO.F(ITEMS.CODE) AS FIDETIP, 5 AS GRUPKODU,'5-SERALAR' AS GRUPADI, 24 TRCODE, NULL AS AMBAR,case ENUM.BRANCH  WHEN   0 THEN 'A3K' WHEN 50  then 'B3K' ELSE NULL END as [Ünite Kodu],case ENUM.BRANCH  WHEN   0 THEN 'A3K' WHEN 50 then  'B3K' ELSE NULL END as [Ünite Adı] , ITEMS.NAME as [Kalem Adı], SEEDPLAN.ITEMREF as [Ekim No],   \r\n" +
                "Stok = 0,    \r\n" +
                "Üretim = 0,    \r\n" +
                "Transfer = 0,    \r\n" +
                "Sarf = 0,    \r\n" +
                "VIOLSAAT = 0,    \r\n" +
                "1 AS ACTLINE,    \r\n" +
                "Bedelsiz = 0,    \r\n" +
                "Çöp = SUM(ENUM.TOTAL) * -1,0 AS Satış,   \r\n" +
                "9999999 AS SIRA, ENUM.INSERTDATE AS ACTDATE, [Çimlenme Çöp] = 0, ISNULL(SEEDPLAN.SEEDITEMREF, 0) AS SEEDITEMREF   \r\n" +

                "FROM FITAP_H..FT_" + firmno + "_ENUM ENUM   \r\n" +
                "CROSS APPLY(   \r\n" +
                "SELECT MIN(SEEDPLAN.PLNNO)AS PLANNO, MIN(SEEDPLAN.ITEMREF) AS ITEMREF, MIN(SEEDPLAN.SEEDITEMREF) AS SEEDITEMREF, MIN(LINENO_) AS LINENO_  FROM  FITAP_H.DBO.FT_" + firmno + "_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = ENUM.PLANNO   \r\n" +
                ")SEEDPLAN   \r\n" +
                "INNER JOIN [GOLDSON].[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = SEEDPLAN.ITEMREF   \r\n" +
                "WHERE ENUM.TYPE = 4 AND ENUM.INSERTDATE BETWEEN   DATEADD(DAY,1, DATEADD(MONTH,-1,@ACTDATE2))  AND @ACTDATE2  \r\n" +
                "GROUP BY   \r\n" +
                    "ITEMS.LOGICALREF , FITAP_H.DBO.F(ITEMS.CODE) ,    ITEMS.NAME  , SEEDPLAN.ITEMREF ,ENUM.INSERTDATE ,SEEDPLAN.SEEDITEMREF  ,ENUM.BRANCH \r\n" +


                //"select  ITEMS.LOGICALREF AS ITEMREF, FITAP_H.DBO.F(ITEMS.CODE) AS FIDETIP, UNITEGRUP.CODE AS GRUPKODU, UNITEGRUP.DEFINITION_ AS GRUPADI, FITAPURETIM.TRCODE, NULL AS AMBAR, EMCENTER.CODE as [Ünite Kodu],"+ strunite2 + " ITEMS.NAME as [Kalem Adı], SEEDPLAN.ITEMREF as [Ekim No],  \r\n" +
                //"Stok = 0,  \r\n" +
                //"Üretim = 0,  \r\n" +
                //"Transfer = 0,  \r\n" +
                //"Sarf = 0,  \r\n" +
                //"VIOLSAAT = 0,  \r\n" +
                //"1 AS ACTLINE, --FITAPURETIM.ACTLINE,  \r\n" +
                //"Bedelsiz = 0,  \r\n" +
                //"Çöp = SUM( case wheN TRCODE = 24 THEN  FITAPURETIM.ACTAMOUNT * -1 ELSE 0 END), Satış = SUM( case wheN TRCODE = 5 THEN  FITAPURETIM.ACTAMOUNT * -1 ELSE 0 END),  \r\n" +
                //"FITAPURETIM.LOGICALREF AS SIRA, CASE WHEN IOCODE = 1 AND TRCODE NOT IN(9) THEN  DATEADD(HOUR, -12, ACTDATE) ELSE ACTDATE END AS ACTDATE, [Çimlenme Çöp] = SUM( case wheN TRCODE = 23 THEN  FITAPURETIM.ACTAMOUNT * -1 ELSE 0 END), ISNULL(FITAPURETIM.SEEDITEMREF, 0) AS SEEDITEMREF  \r\n" +
                //"from FITAP_H..FT_"+firmno+"_SEEDACT FITAPURETIM  \r\n" +
                //"CROSS APPLY(  \r\n" +
                //"SELECT MIN(SEEDPLAN.PLNNO)AS PLANNO, MIN(SEEDPLAN.ITEMREF) AS ITEMREF, MIN(LINENO_) AS LINENO_  FROM  FITAP_H.DBO.FT_"+firmno+"_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = FITAPURETIM.PLANNO  \r\n" +
                //")SEEDPLAN  \r\n" +
                //"INNER JOIN[GOLDSON].[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = SEEDPLAN.ITEMREF  \r\n" +
                //"LEFT JOIN[GOLDSON].[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = FITAPURETIM.EMCENTERREF  \r\n" +
                //"LEFT JOIN ML_"+firmno+"_UNITE UNITE ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF  \r\n" +
                //"LEFT JOIN ML_"+firmno+"_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF  \r\n" +
                //"WHERE  FITAPURETIM.ACTDATE BETWEEN  @ACTDATE1  AND @ACTDATE2  AND FITAPURETIM.TRCODE   IN(5, 23, 24)  GROUP BY   IOCODE, FITAPURETIM.ACTDATE, FITAPURETIM.LOGICALREF, ITEMS.LOGICALREF, UNITEGRUP.CODE, ITEMS.CODE, UNITEGRUP.DEFINITION_, FITAPURETIM.TRCODE, EMCENTER.CODE,   ITEMS.NAME, SEEDPLAN.ITEMREF, ISNULL(FITAPURETIM.SEEDITEMREF, 0)  \r\n" +
                //"HAVING SUM(FITAPURETIM.ACTAMOUNT) > 0  \r\n" +

                ")V  \r\n" +


                ")V1  \r\n" +


                ")V3 LEFT JOIN FITAP_H.dbo.FT_"+firmno+"_STOK STOK ON STOK.ITEMREF = V3.ITEMREF and STOK.BRANCH = V3.AMBAR  \r\n" +
                "LEFT JOIN GOLDSON.dbo.LG_"+firmno+ "_ITEMS ITEMS ON ITEMS.LOGICALREF = V3.ITEMREF  where [Ünite Kodu] IS NOT NULL \r\n" +
                "Group bY  \r\n" +

                "V3.ITEMREF,  FIDETIP,    GRUPKODU,  GRUPADI,   AMBAR,  [Ünite Kodu],  [Ünite Adı], [Kalem Adı],  [Ekim No],   \r\n" +
                "ACTLINE,  \r\n" +
                " ITEMS.CODE  \r\n" +

                ")  \r\n";

                }
                else if (versiyon == "02")
                {

                select = "CREATE FUNCTION[dbo].[tFT_"+firmno+"_02_ACT_BY_DATE_MALIYET_" + DONEM + "](@ACTDATE1 DATETIME, @ACTDATE2 DATETIME) \r\n" +
                "RETURNS TABLE \r\n" +
                "AS \r\n" +
                "RETURN \r\n" +
                "( \r\n" +
                "SELECT  V3.ITEMREF, FIDETIP, GRUPKODU, GRUPADI, AMBAR,  [Ünite Kodu],  [Ünite Adı], [Kalem Adı],  [Ekim No], sum(STOK) AS Stok, \r\n" +
                "Sum(Üretim) as Üretim, \r\n" +
                "Sum(Transfer) as Transfer, \r\n" +
                "Sum(Sarf) as Sarf, \r\n" +
                "Sum(VIOLSAAT) as VIOLSAAT, \r\n" + 
                "ACTLINE, \r\n" +
                "SUm(Bedelsiz) as Bedelsiz, \r\n" +
                "Sum(Çöp) as Çöp, Sum([Çimlenme Çöp]) as [Çimlenme Çöp],Sum(Satış) AS Satış, \r\n" +
                "MAX(SIRA) as SIRA, \r\n" + 
                "MAX(ISNULL(SEEDITEMREF, 0)) AS SEEDITEMREF, sum(Dsstok) as DsStok,  \r\n" +
                "case when LEFT([Ünite Kodu],1) = 'A' THEN '0' ELSE '50' END AS  BRANCH  \r\n" +
                "from(  \r\n" +
                "SELECT * , Dsstok = Stok + Üretim + Transfer + Sarf + 0 + Çöp + Bedelsiz + Satış  \r\n" +
                "FROM(  \r\n" +
                "SELECT *  \r\n" +
                "FROM(  \r\n" +
                "select  ITEMS.LOGICALREF AS ITEMREF, FITAP_H.DBO.F(ITEMS.CODE) AS FIDETIP, UNITEGRUP.CODE AS GRUPKODU, UNITEGRUP.DEFINITION_ AS GRUPADI, CASE WHEN FITAPURETIM.TRCODE = 9 THEN 2 ELSE FITAPURETIM.TRCODE END AS TRCODE, NULL AS AMBAR, EMCENTER.CODE as [Ünite Kodu], EMCENTER.DEFINITION_ as [Ünite Adı], ITEMS.NAME as [Kalem Adı], SEEDPLAN.ITEMREF as [Ekim No],  \r\n" +
                "Stok = 0,  \r\n" +
                "Üretim = SUM(CASE WHEN IOCODE = 1 AND FITAPURETIM.TRCODE  IN(0, 10, 1, 11, 2, 12) THEN  FITAPURETIM.ACTAMOUNT ELSE 0 END),  \r\n" +
                "Transfer = SUM(CASE WHEN IOCODE IN(2, 3) THEN  FITAPURETIM.ACTAMOUNT ELSE 0 END),  \r\n" +
                "Sarf = SUM(CASE when TRCODE = 9 THEN FITAPURETIM.ACTAMOUNT * -1 WHEN  FITAPURETIM.TRCODE IN(2, 12)  AND IOCODE = 4  THEN  0 WHEN IOCODE = 4  THEN FITAPURETIM.ACTAMOUNT  ELSE 0  END),  \r\n" +
                "VIOLSAAT = 1,  \r\n" +
                "1 AS  ACTLINE,  \r\n" +
                "Bedelsiz = SUM(CASE WHEN FITAPURETIM.TRCODE = 27 AND FITAPURETIM.CIMLENMEODAREF = 0  THEN  FITAPURETIM.ACTAMOUNT  ELSE 0 END),  \r\n" +
                "Çöp = 0, Satış = 0,  \r\n" +
                "FITAPURETIM.LOGICALREF AS SIRA, ACTDATE, [Çimlenme Çöp] = 0, ISNULL(FITAPURETIM.SEEDITEMREF, 0) AS SEEDITEMREF  \r\n" +
                "from FITAP_H..FT_"+firmno+"_SEEDACT FITAPURETIM  \r\n" + 
                "CROSS APPLY( \r\n" +
                "SELECT MIN(SEEDPLAN.PLNNO)AS PLANNO, MIN(SEEDPLAN.ITEMREF) AS ITEMREF, MIN(LINENO_) AS LINENO_  FROM  FITAP_H.DBO.FT_"+firmno+"_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = FITAPURETIM.PLANNO \r\n" +
                ")SEEDPLAN \r\n" + 
                "INNER JOIN[GOLDSON].[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = SEEDPLAN.ITEMREF \r\n" +
                "LEFT JOIN[GOLDSON].[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = FITAPURETIM.EMCENTERREF \r\n" +
                "LEFT JOIN ML_"+firmno+"_UNITE UNITE ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF \r\n" +
                "LEFT JOIN ML_"+firmno+"_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF \r\n" +
                "WHERE  FITAPURETIM.ACTDATE BETWEEN @ACTDATE1  AND @ACTDATE2 AND FITAPURETIM.TRCODE NOT IN(3)  GROUP BY   FITAPURETIM.ACTDATE, FITAPURETIM.LOGICALREF, ITEMS.LOGICALREF, UNITEGRUP.CODE, ITEMS.CODE, UNITEGRUP.DEFINITION_, FITAPURETIM.TRCODE, EMCENTER.CODE, EMCENTER.DEFINITION_, ITEMS.NAME, SEEDPLAN.ITEMREF, ISNULL(FITAPURETIM.SEEDITEMREF, 0) \r\n" +
                ")V \r\n" +
                "UNION ALL \r\n" +
                "SELECT * \r\n" +
                "FROM( \r\n" +
                "select  ITEMS.LOGICALREF AS ITEMREF, FITAP_H.DBO.F(ITEMS.CODE) AS FIDETIP, UNITEGRUP.CODE AS GRUPKODU, UNITEGRUP.DEFINITION_ AS GRUPADI, FITAPURETIM.TRCODE, NULL AS AMBAR, EMCENTER.CODE as [Ünite Kodu], EMCENTER.DEFINITION_ as [Ünite Adı], ITEMS.NAME as [Kalem Adı], SEEDPLAN.ITEMREF as [Ekim No], \r\n" +
                "Stok = 0, \r\n" +
                "Üretim = 0, \r\n" +
                "Transfer = 0, \r\n" +
                "Sarf = 0, \r\n" +
                "VIOLSAAT = 0, \r\n" +
                "1 AS ACTLINE, --FITAPURETIM.ACTLINE, \r\n" +
                "Bedelsiz = 0, \r\n" +
                "Çöp = SUM( case wheN TRCODE = 24 THEN  FITAPURETIM.ACTAMOUNT * -1 ELSE 0 END), Satış = CASE WHEN FITAP_H.DBO.F(ITEMS.CODE) = 'A' THEN 0 ELSE SUM( case wheN TRCODE = 5 THEN  FITAPURETIM.ACTAMOUNT * -1 ELSE 0 END) END,  \r\n" +
                "FITAPURETIM.LOGICALREF AS SIRA, ACTDATE, [Çimlenme Çöp] = SUM( case wheN TRCODE = 23 THEN  FITAPURETIM.ACTAMOUNT * -1 ELSE 0 END), ISNULL(FITAPURETIM.SEEDITEMREF, 0) AS SEEDITEMREF  \r\n" +
                "from FITAP_H..FT_"+firmno+"_SEEDACT FITAPURETIM  \r\n" + 
                "CROSS APPLY(  \r\n" +
                "SELECT MIN(SEEDPLAN.PLNNO)AS PLANNO, MIN(SEEDPLAN.ITEMREF) AS ITEMREF, MIN(LINENO_) AS LINENO_  FROM  FITAP_H.DBO.FT_"+firmno+"_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = FITAPURETIM.PLANNO  \r\n" +
                ")SEEDPLAN  \r\n" + 
                "INNER JOIN[GOLDSON].[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = SEEDPLAN.ITEMREF  \r\n" +
                "LEFT JOIN[GOLDSON].[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = FITAPURETIM.EMCENTERREF  \r\n" +
                "LEFT JOIN ML_"+firmno+"_UNITE UNITE ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF  \r\n" +
                "LEFT JOIN ML_"+firmno+"_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF  \r\n" +
                "WHERE  FITAPURETIM.ACTDATE BETWEEN  @ACTDATE1  AND @ACTDATE2  AND FITAPURETIM.TRCODE   IN(5, 23, 24)  GROUP BY   FITAPURETIM.ACTDATE, FITAPURETIM.LOGICALREF, ITEMS.LOGICALREF, UNITEGRUP.CODE, ITEMS.CODE, UNITEGRUP.DEFINITION_, FITAPURETIM.TRCODE, EMCENTER.CODE, EMCENTER.DEFINITION_, ITEMS.NAME, SEEDPLAN.ITEMREF, ISNULL(FITAPURETIM.SEEDITEMREF, 0)  \r\n" +
                "HAVING SUM(FITAPURETIM.ACTAMOUNT) > 0  \r\n" + 
                ")V  \r\n" + 
                ")V1  \r\n" + 
                ")V3 LEFT JOIN FITAP_H.dbo.FT_"+firmno+"_STOK STOK ON STOK.ITEMREF = V3.ITEMREF and STOK.BRANCH = V3.AMBAR Group bY  \r\n" + 
                "V3.ITEMREF,  FIDETIP,    GRUPKODU,  GRUPADI,   AMBAR,  [Ünite Kodu],  [Ünite Adı], [Kalem Adı],  [Ekim No],   \r\n" +
                "ACTLINE  \r\n" + 
                ") \r\n";




                }
                else if (versiyon == "03")
                {

                    select = "CREATE FUNCTION[dbo].[tFT_"+firmno+"_03_ACT_BY_DATE_MALIYET_" + DONEM + "](@ACTDATE1 DATETIME, @ACTDATE2 DATETIME) \r\n" + 
                    "RETURNS TABLE \r\n" +
                    "AS \r\n" +
                    "RETURN \r\n" +
                    "( \r\n" +
                    "SELECT  V3.ITEMREF, FIDETIP, GRUPKODU, GRUPADI, AMBAR,  [Ünite Kodu],  [Ünite Adı], [Kalem Adı],  [Ekim No], sum(STOK) AS Stok, \r\n" +
                    "Sum(Üretim) as Üretim, \r\n" +
                    "Sum(Transfer) as Transfer, \r\n" +
                    "Sum(Sarf) as Sarf, \r\n" +
                    "Sum(VIOLSAAT) as VIOLSAAT, \r\n" + 
                    "ACTLINE, \r\n" +
                    "SUm(Bedelsiz) as Bedelsiz, \r\n" +
                    "Sum(Çöp) as Çöp, Sum([Çimlenme Çöp]) as [Çimlenme Çöp],Sum(Satış) AS Satış, \r\n" +
                    "MAX(SIRA) as SIRA, \r\n" +
                    "ACTDATE  , \r\n" +
                    "MAX(ISNULL(SEEDITEMREF, 0)) AS SEEDITEMREF, sum(Dsstok) as DsStok, \r\n" +
                    "case when LEFT([Ünite Kodu],1) = 'A' THEN '0' ELSE '50' END AS  BRANCH \r\n" +
                    "from( \r\n" +
                    "SELECT * , Dsstok = Stok + Üretim + Transfer + Sarf + 0 + Çöp + Bedelsiz + Satış \r\n" +
                    "FROM( \r\n" + 
                    "SELECT * \r\n" +
                    "FROM( \r\n" + 
                    "select  ITEMS.LOGICALREF AS ITEMREF, FITAP_H.DBO.F(ITEMS.CODE) AS FIDETIP, UNITEGRUP.CODE AS GRUPKODU, UNITEGRUP.DEFINITION_ AS GRUPADI, CASE WHEN FITAPURETIM.TRCODE = 9 THEN 2 ELSE FITAPURETIM.TRCODE END AS TRCODE, NULL AS AMBAR, EMCENTER.CODE as [Ünite Kodu], EMCENTER.DEFINITION_ as [Ünite Adı], ITEMS.NAME as [Kalem Adı], SEEDPLAN.ITEMREF as [Ekim No], \r\n" +
                    "Stok = 0, \r\n" +
                    "Üretim = SUM(CASE WHEN IOCODE = 1 AND FITAPURETIM.TRCODE  IN(0, 10, 1, 11, 2, 12) THEN  FITAPURETIM.ACTAMOUNT ELSE 0 END), \r\n" +
                    "Transfer = SUM(CASE WHEN IOCODE IN(2, 3) THEN  FITAPURETIM.ACTAMOUNT ELSE 0 END), \r\n" +
                    "Sarf = SUM(CASE when TRCODE = 9 THEN FITAPURETIM.ACTAMOUNT * -1 WHEN  FITAPURETIM.TRCODE IN(2, 12)  AND IOCODE = 4  THEN  0 WHEN IOCODE = 4  THEN FITAPURETIM.ACTAMOUNT  ELSE 0  END),\r\n" +
                    "VIOLSAAT = 1, \r\n" +
                    "1 AS  ACTLINE, \r\n" +
                    "Bedelsiz = SUM(CASE WHEN FITAPURETIM.TRCODE = 27 AND FITAPURETIM.CIMLENMEODAREF = 0  THEN  FITAPURETIM.ACTAMOUNT  ELSE 0 END), \r\n" +
                    "Çöp = 0, Satış = 0, \r\n" +
                    "FITAPURETIM.LOGICALREF AS SIRA, ACTDATE, [Çimlenme Çöp] = 0, ISNULL(FITAPURETIM.SEEDITEMREF, 0) AS SEEDITEMREF \r\n" +
                    "from FITAP_H..FT_"+firmno+"_SEEDACT FITAPURETIM \r\n" +



                    "CROSS APPLY( \r\n" +
                    "SELECT MIN(SEEDPLAN.PLNNO)AS PLANNO, MIN(SEEDPLAN.ITEMREF) AS ITEMREF, MIN(LINENO_) AS LINENO_  FROM  FITAP_H.DBO.FT_"+firmno+"_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = FITAPURETIM.PLANNO \r\n" +
                    ")SEEDPLAN \r\n" +


                    "INNER JOIN[GOLDSON].[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = SEEDPLAN.ITEMREF \r\n" +
                    "LEFT JOIN[GOLDSON].[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = FITAPURETIM.EMCENTERREF \r\n" +
                    "LEFT JOIN ML_"+firmno+"_UNITE UNITE ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF \r\n" +
                    "LEFT JOIN ML_"+firmno+"_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF \r\n" +
                    "WHERE  FITAPURETIM.ACTDATE BETWEEN @ACTDATE1  AND @ACTDATE2 AND FITAPURETIM.TRCODE NOT IN(3)  GROUP BY   FITAPURETIM.ACTDATE, FITAPURETIM.LOGICALREF, ITEMS.LOGICALREF, UNITEGRUP.CODE, ITEMS.CODE, UNITEGRUP.DEFINITION_, FITAPURETIM.TRCODE, EMCENTER.CODE, EMCENTER.DEFINITION_, ITEMS.NAME, SEEDPLAN.ITEMREF, ISNULL(FITAPURETIM.SEEDITEMREF, 0) \r\n" +

                    ")V \r\n" +
                    "UNION ALL \r\n" +
                    "SELECT * \r\n" +
                    "FROM( \r\n" +



                    "selecT   ITEMS.LOGICALREF AS ITEMREF, FITAP_H.DBO.F(ITEMS.CODE) AS FIDETIP, 5 AS GRUPKODU,'5-SERALAR' AS GRUPADI, 24 TRCODE, NULL AS AMBAR, 'A3K' as [Ünite Kodu], 'A3K' as [Ünite Adı] , ITEMS.NAME as [Kalem Adı], SEEDPLAN.ITEMREF as [Ekim No],   \r\n" +
                    "Stok = 0,    \r\n" +
                    "Üretim = 0,    \r\n" +
                    "Transfer = 0,    \r\n" +
                    "Sarf = 0,    \r\n" +
                    "VIOLSAAT = 0,    \r\n" +
                    "1 AS ACTLINE,    \r\n" +
                    "Bedelsiz = 0,    \r\n" +
                    "Çöp = SUM(ENUM.TOTAL) * -1,   \r\n" +
                    "9999999 AS SIRA, ENUM.INSERTDATE AS ACTDATE, [Çimlenme Çöp] = 0, ISNULL(SEEDPLAN.SEEDITEMREF, 0) AS SEEDITEMREF   \r\n" +

                    "FROM FITAP_H..FT_" + firmno + "_ENUM ENUM   \r\n" +
                    "CROSS APPLY(   \r\n" +
                    "SELECT MIN(SEEDPLAN.PLNNO)AS PLANNO, MIN(SEEDPLAN.ITEMREF) AS ITEMREF, MIN(SEEDPLAN.SEEDITEMREF) AS SEEDITEMREF, MIN(LINENO_) AS LINENO_  FROM  FITAP_H.DBO.FT_" + firmno + "_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = ENUM.PLANNO   \r\n" +
                    ")SEEDPLAN   \r\n" +
                    "INNER JOIN [GOLDSON].[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = SEEDPLAN.ITEMREF   \r\n" +
                    "WHERE ENUM.TYPE = 4 AND ENUM.INSERTDATE BETWEEN   @ACTDATE1  AND @ACTDATE2  \r\n" +
                    "GROUP BY   \r\n" +
                      "ITEMS.LOGICALREF , FITAP_H.DBO.F(ITEMS.CODE) ,    ITEMS.NAME  , SEEDPLAN.ITEMREF ,ENUM.INSERTDATE ,SEEDPLAN.SEEDITEMREF   \r\n" +

                //"select  ITEMS.LOGICALREF AS ITEMREF, FITAP_H.DBO.F(ITEMS.CODE) AS FIDETIP, UNITEGRUP.CODE AS GRUPKODU, UNITEGRUP.DEFINITION_ AS GRUPADI, FITAPURETIM.TRCODE, NULL AS AMBAR, EMCENTER.CODE as [Ünite Kodu], EMCENTER.DEFINITION_ as [Ünite Adı], ITEMS.NAME as [Kalem Adı], SEEDPLAN.ITEMREF as [Ekim No], \r\n" +
                //"Stok = 0, \r\n" +
                //"Üretim = 0, \r\n" +
                //"Transfer = 0, \r\n" +
                //"Sarf = 0, \r\n" +
                //"VIOLSAAT = 0, \r\n" +
                //"1 AS ACTLINE, --FITAPURETIM.ACTLINE, \r\n" +
                //"Bedelsiz = 0, \r\n" +
                //"Çöp = SUM( case wheN TRCODE = 24 THEN  FITAPURETIM.ACTAMOUNT * -1 ELSE 0 END), Satış = CASE WHEN FITAP_H.DBO.F(ITEMS.CODE) = 'A' THEN 0 ELSE SUM( case wheN TRCODE = 5 THEN  FITAPURETIM.ACTAMOUNT * -1 ELSE 0 END) END, \r\n" +
                //"FITAPURETIM.LOGICALREF AS SIRA, ACTDATE, [Çimlenme Çöp] = SUM( case wheN TRCODE = 23 THEN  FITAPURETIM.ACTAMOUNT * -1 ELSE 0 END), ISNULL(FITAPURETIM.SEEDITEMREF, 0) AS SEEDITEMREF \r\n" +
                //"from FITAP_H..FT_"+firmno+"_SEEDACT FITAPURETIM \r\n" + 
                //"CROSS APPLY( \r\n" +
                //"SELECT MIN(SEEDPLAN.PLNNO)AS PLANNO, MIN(SEEDPLAN.ITEMREF) AS ITEMREF, MIN(LINENO_) AS LINENO_  FROM  FITAP_H.DBO.FT_"+firmno+"_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = FITAPURETIM.PLANNO \r\n" +
                //")SEEDPLAN \r\n" + 
                //"INNER JOIN[GOLDSON].[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = SEEDPLAN.ITEMREF \r\n" +
                //"LEFT JOIN[GOLDSON].[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = FITAPURETIM.EMCENTERREF \r\n" +
                //"LEFT JOIN ML_"+firmno+"_UNITE UNITE ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF \r\n" +
                //"LEFT JOIN ML_"+firmno+"_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF \r\n" +
                //"WHERE  FITAPURETIM.ACTDATE BETWEEN  @ACTDATE1  AND @ACTDATE2  AND FITAPURETIM.TRCODE   IN(5, 23, 24)  GROUP BY   FITAPURETIM.ACTDATE, FITAPURETIM.LOGICALREF, ITEMS.LOGICALREF, UNITEGRUP.CODE, ITEMS.CODE, UNITEGRUP.DEFINITION_, FITAPURETIM.TRCODE, EMCENTER.CODE, EMCENTER.DEFINITION_, ITEMS.NAME, SEEDPLAN.ITEMREF, ISNULL(FITAPURETIM.SEEDITEMREF, 0)  \r\n" +
                //"HAVING SUM(FITAPURETIM.ACTAMOUNT) > 0 \r\n" + 
                    ")V \r\n" + 
                    ")V1 \r\n" + 
                    ")V3 LEFT JOIN FITAP_H.dbo.FT_"+firmno+"_STOK STOK ON STOK.ITEMREF = V3.ITEMREF and STOK.BRANCH = V3.AMBAR WHERE [Ünite Kodu] IS NOT NULL Group bY \r\n" + 
                    "V3.ITEMREF,  FIDETIP,    GRUPKODU,  GRUPADI,   AMBAR,  [Ünite Kodu],  [Ünite Adı], [Kalem Adı],  [Ekim No],  \r\n" +
                    "ACTLINE, \r\n" +
                    "ACTDATE  \r\n" + 
                    ") \r\n";




                }





                return select;

            }
            public static string YariMamulDonemBasi(string firmno,  string DONEM,string versiyon)
             {


            string _select =
            "CREATE PROCEDURE [dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_" + DONEM + "] \r\n" +
            "AS  \r\n" +
            "DECLARE @SIRA INT  \r\n" +
            "DECLARE @UNITEKODU VARCHAR(50)  \r\n" +
            "DECLARE @EKIMNO INT  \r\n" +
            "DECLARE @ACTLINE INT  \r\n" +
            "DECLARE @URETIM decimal(22, 10)  \r\n" +
            "DECLARE @TRANSFER decimal(22, 10)  \r\n" +
            "DECLARE @SARF decimal(22, 10)  \r\n" +
            "DECLARE @GRUPKODU decimal(22, 10)  \r\n" +
            "DECLARE @DSSTOK INT,@STOK INT  \r\n" +
            "DECLARE @CIKISGRUPKODU  INT  \r\n" +
            "DECLARE @GIRISGRUPKODU INT  \r\n" +
            "DECLARE @FIDETIP  VARCHAR(1)  \r\n" +
            "DECLARE @BRANCH  INT  \r\n" +

            "DECLARE @TARIH1 DATETIME  \r\n" +
            "DECLARE @TARIH2 DATETIME  \r\n" +

            "select @TARIH1 = TARIH1 FROM ML_"+firmno+"_PERIOD WHERE KOD = '" + DONEM + "'  \r\n" +
            "select @TARIH2 = TARIH2 FROM ML_"+firmno+"_PERIOD WHERE KOD = '" + DONEM + "'  \r\n" +
             
            "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "', 'U') IS NULL  \r\n" +
            "BEGIN  \r\n" +
            "CREATE TABLE[dbo].[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "](  \r\n" +

            "[LOGICAREF][int] IDENTITY(1, 1) NOT NULL,  \r\n" +
            "[SOURCEREF][int]   NULL,  \r\n" +
            "[TRCODE] [int] NULL,  \r\n" +
            "[IOCODE]  \r\n" +
            "[int] NULL,  \r\n" +
            "[ITEMREF]  \r\n" +
            "[int] NULL,  \r\n" +
            "[MIKTAR]  \r\n" +
            "[decimal](20, 12) NULL,  \r\n" +
            "[LOTREF] \r\n" +
            "[int] NULL, \r\n" +
            "[TUTAR] \r\n" +
            "[decimal](20, 12) NULL, \r\n" +
            "[EKIMNO] \r\n" +
            "[int] NULL, \r\n" +
            "[ACTLINE] \r\n" +
            "[int] NULL, \r\n" +
            "[SAFHA] \r\n" +
            "[nvarchar](50) NULL, \r\n" +
            "[UNITEKODU] \r\n" +
            "[nvarchar](50) NULL, \r\n" +
            "[KAYNAKEKIMNO] \r\n" +
            "[int] NULL, \r\n" +
            "[BRANCH] \r\n" +
            "[int] NOT NULL, \r\n" +
            "CONSTRAINT[PK_ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] PRIMARY KEY CLUSTERED \r\n" +
            "(  \r\n" +
            "[LOGICAREF] ASC \r\n" +
            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY] \r\n" +
            ") ON[PRIMARY] \r\n" +
            "END \r\n" +



            "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "', 'U') IS NULL \r\n" +
            "BEGIN \r\n" +
            "CREATE TABLE[dbo].[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "]( \r\n" +
            "[MALIYETHESAPREF] \r\n" +
            "[int] NULL, \r\n" +
            "[KATEGORI] \r\n" +
            "[nvarchar](50) NULL, \r\n" +
            "[TUTAR] \r\n" +
            "[decimal](20, 12) NULL \r\n" +
            ") ON[PRIMARY] \r\n" +
            "END \r\n" +

            "DELETE FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "] WHERE MALIYETHESAPREF IN \r\n" +
            "( \r\n" +
            "SELECT LOGICAREF FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] WHERE   TRCODE NOT IN (0,500 ) AND EKIMNO>0    \r\n" +
            ") \r\n" +

            "DELETE FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] WHERE TRCODE NOT IN(0,500 )  AND EKIMNO>0    \r\n" +

            "DELETE FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "]  where MALIYETHESAPREF IN \r\n" +
            "( \r\n" +
            "SELECT LOGICAREF FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] where TRCODE IN(15,515) \r\n" +
            ") \r\n" +

            "DELETE FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "]  where TRCODE IN(15,515) \r\n" +


            "IF OBJECT_ID('KALAN_SATIŞ_" + DONEM + "', 'U') IS NOT NULL DROP TABLE [KALAN_SATIŞ_" + DONEM + "] \r\n" +
            "CREATE TABLE[dbo].[KALAN_SATIŞ_" + DONEM + "]( \r\n" +
            "[ITEMREF] \r\n" +
            "[int] NULL, \r\n" +
            "[SATIŞ]  \r\n" +
            "[float] NULL, \r\n" +
            "[BRANCH] \r\n" +
            "[int] NULL \r\n" +
            ") ON[PRIMARY] \r\n" +


            "IF OBJECT_ID('KALAN_TRANSFER_" + DONEM + "', 'U') IS NOT NULL DROP TABLE [KALAN_TRANSFER_" + DONEM + "]  \r\n" +
            "CREATE TABLE[dbo].[KALAN_TRANSFER_" + DONEM + "](  \r\n" +
            "[ITEMREF]  \r\n" +
            "[int] NULL, \r\n" +
            "[TRANSFER]  \r\n" +
            "[float] NULL,  \r\n" +
            "[BRANCH]  \r\n" +
            "[int] NULL  \r\n" +
            ") ON[PRIMARY]  \r\n" +

            "IF OBJECT_ID('KALAN_ÇÖP_" + DONEM + "', 'U') IS NOT NULL DROP TABLE [KALAN_ÇÖP_" + DONEM + "]  \r\n" +

            "CREATE TABLE[dbo].[KALAN_ÇÖP_" + DONEM + "](  \r\n" +
            "[ITEMREF]  \r\n" +
            "[int] NULL, \r\n" +
            "[ÇÖP] \r\n" +
            "[float] NULL, \r\n" +
            "[BRANCH] \r\n" +
            "[int] NULL \r\n" +
            ") ON[PRIMARY] \r\n" +


            "IF OBJECT_ID('KALAN_STOK_" + DONEM + "', 'U') IS NOT NULL DROP TABLE [KALAN_STOK_" + DONEM + "]  \r\n" +

            "CREATE TABLE[dbo].[KALAN_STOK_" + DONEM + "](  \r\n" +
            "[ITEMREF]  \r\n" +
            "[int] NULL,  \r\n" +
            "[STOK] \r\n" +
            "[float] NULL,  \r\n" +
            "[BRANCH] \r\n" +
            "[int] NULL \r\n" +
            ") ON[PRIMARY] \r\n" +


            "IF OBJECT_ID('DB_EKLENEN_" + DONEM + "', 'U') IS NOT NULL DROP TABLE [DB_EKLENEN_" + DONEM + "] \r\n" +
            "CREATE TABLE[dbo].[DB_EKLENEN_" + DONEM + "]( \r\n" +
            "[ITEMREF] \r\n" +
            "[int] NULL, \r\n" +
            "[STOK] \r\n" +
            "[float] NULL, \r\n" +
            "[BRANCH] \r\n" +
            "[int] NULL, \r\n" +
            "[GRUPKODU] \r\n" +
            "[int] NULL \r\n" +
            ") ON[PRIMARY] \r\n" +



            "UPDATE[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] SET TRCODE = 14 WHERE TRCODE = 12 AND ISNULL(LOTREF,0)  <=0 AND ITEMREF NOT IN( \r\n" +
            "SELECT LOGICALREF FROM ML_"+firmno+"_HAMMADDE \r\n" +
            ") \r\n" +
            "--MANUEL \r\n" +
            "--DELETE[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] WHERE TRCODE =14 \r\n" +
            "--DELETE FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "] WHERE MALIYETHESAPREF IN \r\n" +
            "--( \r\n" +
            "-- SELECT LOGICAREF FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] WHERE   TRCODE NOT IN(0 ) AND EKIMNO IN( \r\n" +
            "-- SELECT[Ekim No] from [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE FIDETIP = 'A') \r\n" +
            "--) \r\n" +




            "-- DELETE FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] WHERE TRCODE NOT IN(0 ) AND EKIMNO IN( \r\n" +
            "-- SELECT[Ekim No] from [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE FIDETIP = 'A') \r\n" +




            "--DELETE FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + DONEM + "]  where MALIYETHESAPREF IN \r\n" +
            "--( \r\n" +
            "--SELECT LOGICAREF FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "] where TRCODE IN(12,512)  AND SAFHA = 5 \r\n" +
            "--) \r\n" +
            "--DELETE FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + DONEM + "]  where TRCODE IN(12,512)   AND SAFHA = 5 \r\n" +

            "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n" +

            "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "] \r\n" +

            "IF OBJECT_ID('[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_CURSOR_" + DONEM + "]', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_CURSOR_" + DONEM + "] \r\n" +


            "--MANUEL \r\n" +
            //05.11.2021 BİLAL. SADECE TEMMUZ-EKİM İÇİN YAPILAN BİR DÜZELTME. ITEM_FIX_210_171 SONRA KALDIRILACAK
            "SELECT CASE WHEN ISNULL(REF_171,0)=0 THEN  ACT_BY_DATE.ITEMREF ELSE FIX.REF_171 END AS ITEMREF,FIDETIP,GRUPKODU,GRUPADI,[Ünite Kodu],[Ünite Adı], CASE WHEN ISNULL(REF_171,0)=0 THEN  ACT_BY_DATE.[Kalem Adı] ELSE FIXITEMS.NAME END AS [Kalem Adı],CASE WHEN ISNULL(REF_171,0)=0 THEN  ACT_BY_DATE.ITEMREF ELSE FIX.REF_171 END  AS[Ekim No], sum(stok)AS STOK, sUM(Üretim) AS Üretim, SUM(TRANSFER) as Transfer,  \r\n" +
            "sum(sarf) as Sarf, CAST( SUM(VIOLSAAT) AS FLOAT) AS VIOLSAAT, 1 as ACTLINE, SUM(Bedelsiz) AS Bedelsiz, Sum(Çöp) as Çöp, Sum([Çimlenme Çöp]) as [Çimlenme Çöp],Sum(Satış) as Satış,SEEDITEMREF AS SEEDITEMREF ,BRANCH AS BRANCH,1 AS SIRA  \r\n" +

            "INTO[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_CURSOR_" + DONEM + "]  \r\n" +
            "FROM[dbo].[tFT_"+firmno+"_" + versiyon + "_ACT_BY_DATE_MALIYET_" + DONEM + "] (@TARIH1,@TARIH2) ACT_BY_DATE  LEFT JOIN  MALIYET.DBO.ITEM_FIX_210_171 FIX ON FIX.REF_210=ACT_BY_DATE.ITEMREF LEFT JOIN GOLDSON.DBO.LG_005_ITEMS FIXITEMS ON FIXITEMS.LOGICALREF = FIX.REF_171   GROUP BY FIXITEMS.NAME,FIX.REF_171,FIX.REF_210,ITEMREF,FIDETIP,GRUPKODU,GRUPADI,[Ünite Kodu],[Ünite Adı],[Kalem Adı],SEEDITEMREF,BRANCH  \r\n" +



            //"UPDATE [dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_CURSOR_" + DONEM + "]  \r\n" +
            //"SET VIOLSAAT = 1  \r\n" +





            "CREATE NONCLUSTERED INDEX[ML_"+firmno+"_CURSORINDEX_PLNNO_1] ON[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_CURSOR_" + DONEM + "]  \r\n" +
            "( \r\n" +
            "[Ekim No] \r\n" +
            "ASC, \r\n" +
            "[ACTLINE] \r\n" +
            "ASC, \r\n" +
            "[Ünite Kodu] \r\n" +
            "ASC, \r\n" +
            "[SIRA] \r\n" +
            "ASC, \r\n" +
            "[GRUPKODU] \r\n" +
            "ASC, \r\n" +
            "[BRANCH] \r\n" +
            "ASC \r\n" +
            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY] \r\n" +


            "CREATE NONCLUSTERED INDEX[ML_"+firmno+"_CURSORINDEX_PLNNO] ON[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_CURSOR_" + DONEM + "] \r\n" +
            "( \r\n" +
            "[Ekim No] \r\n" +
            "ASC \r\n" +
            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY] \r\n" +


            "CREATE NONCLUSTERED INDEX[ML_"+firmno+"_CURSORINDEX_SIRA] ON[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_CURSOR_" + DONEM + "] \r\n" +
            "( \r\n" +
            "SIRA ASC \r\n" +
            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON[PRIMARY] \r\n" +


            "DELETE FROM [dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_CURSOR_" + DONEM + "] WHERE ISNULL(Stok,0)=0 AND ISNULL([Üretim], 0)=0 AND ISNULL([Transfer],0)=0 AND ISNULL([Sarf],0)=0 AND ISNULL([Çöp],0) =0 AND ISNULL([Çimlenme Çöp],0) =0  AND ISNULL([Satış],0) =0 \r\n" +

            "UPDATE [dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_CURSOR_" + DONEM + "]  \r\n" +
            "SET SEEDITEMREF = 0 WHERE GRUPKODU>1  \r\n" +
            "SELECT[ITEMREF] \r\n" +
            ",STGRPCODE \r\n" +
            ",[FIDETIP] \r\n" +
            ",[GRUPKODU] \r\n" +
            ",[GRUPADI] \r\n" + 
            ",[Ünite Kodu] \r\n" +
            ",[Ünite Adı] \r\n" +
            ",[Kalem Adı] \r\n" +
            ",[Ekim No] \r\n" +
            ",SUM(ISNULL(Stok,0))  AS Stok \r\n" +
            ", SUM(ISNULL([Üretim], 0))   AS[Üretim] \r\n" +
            ",SUM(ISNULL([Transfer],0))   AS[Transfer] \r\n" +
            ",SUM(ISNULL([Sarf],0))   AS[Sarf] \r\n" +
            ",CAST(SUM(ISNULL([VIOLSAAT],0)) AS FLOAT)  AS[VIOLSAAT] \r\n" +
            ",[ACTLINE] \r\n" +
            ",SUM(ISNULL([Bedelsiz],0)) AS[Bedelsiz] \r\n" +
            ",SUM(ISNULL([Çöp],0)) AS[Çöp] \r\n" +
            ",SUM(ISNULL([Çimlenme Çöp],0)) AS[Çimlenme Çöp] \r\n" +
            ",SUM(ISNULL([Satış],0)) AS [Satış]  \r\n" +
            ",MIN(SIRA) AS SIRA \r\n" +
            ", SEEDITEMREF \r\n" +
            ", BRANCH \r\n" +

            "INTO [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n" +
            "FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_CURSOR_" + DONEM + "] \r\n" +
            "INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = ITEMREF GROUP BY[ITEMREF]   , [FIDETIP], [GRUPKODU], [GRUPADI] ,  [Ünite Kodu] , [Ünite Adı] , [Kalem Adı] , [Ekim No], [ACTLINE], SEEDITEMREF, STGRPCODE, BRANCH \r\n" +
        

            "ALTER TABLE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n" +
            "ADD DsStok as (ISNULL(Stok,0))  +(ISNULL(Üretim,0))  +(ISNULL(Sarf,0))  +(ISNULL(Bedelsiz,0)) + (ISNULL([Çimlenme Çöp],0))  +(ISNULL(Çöp,0))  +(ISNULL(Satış,0))  + (ISNULL(Transfer,0))  \r\n" +
            "DELETE FROM  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE [Üretim] =0 and [Sarf]=0 and [Çöp]=0 and [Çimlenme Çöp] =0 and [Satış] =0 and [Transfer] =0 and  DsStok =0 \r\n" +
            "SELECT[ITEMREF] \r\n" +
            ",STGRPCODE \r\n" +
            ",[FIDETIP] \r\n" +
            ",[GRUPKODU] \r\n" +
            ",[GRUPADI] \r\n" +

            ",[Ünite Kodu] \r\n" +
            ",[Ünite Adı] \r\n" +
            ",[Kalem Adı] \r\n" +
            ",[Ekim No] \r\n" +
            ",SUM(ISNULL(Stok,0))  AS Stok \r\n" +
            ", SUM(ISNULL([Üretim], 0))   AS[Üretim] \r\n" +
            ",SUM(ISNULL([Transfer],0))   AS[Transfer] \r\n" +
            ",SUM(ISNULL([Sarf],0))   AS[Sarf] \r\n" +
            ",SUM(ISNULL([VIOLSAAT],0))  AS[VIOLSAAT] \r\n" +
            ",[ACTLINE] \r\n" +
            ",SUM(ISNULL([Bedelsiz],0)) AS[Bedelsiz] \r\n" +
            ",SUM(ISNULL([Çöp],0)) AS[Çöp] \r\n" +
            ",SUM(ISNULL([Çimlenme Çöp],0)) AS[Çimlenme Çöp] \r\n" +
            ",SUM(ISNULL([Satış],0)) AS[Satış]  \r\n" +
            ",MIN(SIRA) AS SIRA \r\n" +
            ", SEEDITEMREF \r\n" +
            ", BRANCH \r\n" +

            "INTO[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "] \r\n" +
            "FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_CURSOR_" + DONEM + "] \r\n" +
            "INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = ITEMREF GROUP BY[ITEMREF]   , [FIDETIP], [GRUPKODU], [GRUPADI] ,  [Ünite Kodu] , [Ünite Adı] , [Kalem Adı] , [Ekim No], [ACTLINE] , SEEDITEMREF, STGRPCODE, BRANCH \r\n" +
            

            "ALTER TABLE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "] \r\n" +
            "ADD DsStok as (ISNULL(Stok,0))  +(ISNULL(Üretim,0))  +(ISNULL(Sarf,0))  +(ISNULL(Bedelsiz,0)) + (ISNULL([Çimlenme Çöp],0))  +(ISNULL(Çöp,0))  +(ISNULL(Satış,0))  + (ISNULL(Transfer,0))  \r\n" +
            "DELETE FROM  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_DETAY_" + DONEM + "] WHERE [Üretim] =0 and [Sarf]=0 and [Çöp]=0 and [Çimlenme Çöp] =0 and [Satış] =0 and [Transfer] =0 and  DsStok =0 \r\n" +
            "ALTER Table[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n" +
            "Add LOGICALREF Int Identity(1, 1) \r\n";

             
           
            return _select;




        }
        public static string YARIMAMULDONEMBASI_SAYIM(string firmno, string DONEM, string ESKIDONEM, string versiyon,string sayimno)
        {
            string sart = "";
            // "where LINENO_ = 1 AND ITEMREF NOT IN \r\n" +
            // "where LINENO_ = 1 AND ITEMREF NOT IN \r\n" +
            //"( \r\n" +
            //"SELECT STCREF FROM MALIYET.dbo.[ML_"+firmno+"_" + versiyon + "_STCOMPLN_" + DONEM + "] \r\n" +

            //")" ;
            string sart2 = "";
            //AND ITEMREF IN \r\n" +
            //"( \r\n" +
            //"SELECT SEEDPLAN.ITEMREF FROM FITAP_H.dbo.FT_"+firmno+"_SEEDPLAN SEEDPLAN WHERE LINENO_ = 1 \r\n" +

            //") 

            string _select = "CREATE PROCEDURE[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_SAYIM_" + DONEM + "] \r\n" +
            "AS \r\n" +
            "DECLARE @PLANNO INT, @ORFLINEREF INT, @ITEMREF INT, @FARK FLOAT,@SAYIM FLOAT, @SAYIMMEVCUT INT,@IRSMIKTARI FLOAT, @BRANCH INT, @FICHEDATE DATETIME, @EMCENTERCODE NVARCHAR(20),@ACTDATE DATETIME, @ACTLINE INT,@SEEDACTAMOUNT FLOAT, @SEEDACTACTDATE DATETIME,@COUNT INT, @COUNTEMCENTER INT,@PREPAREDATE DATETIME, @FICHENO NVARCHAR(50),@SEEDPLANPLNNO INT, @DSSTOK FLOAT, @GRUPKODU INT \r\n" +
            "DECLARE @PERIODSTART DATE, @PERIODEND DATE \r\n" +
            "SELECT \r\n" +
            "@PERIODSTART = [TARIH1] , @PERIODEND =[TARIH2] \r\n" +
            "FROM[MALIYET].[dbo].[ML_"+firmno+"_PERIOD] \r\n" +
            "WHERE KOD = '" + DONEM + "' \r\n" +
            "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_SAYIM_LOG_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_" + versiyon + "_SAYIM_LOG_" + DONEM + "] \r\n" +
            "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_ERROR_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_ERROR_" + DONEM + "] \r\n" +
           // "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + DONEM + "] \r\n" +
            "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "] \r\n" +
           
            "CREATE TABLE[dbo].[ML_"+firmno+"_" + versiyon + "_SAYIM_LOG_" + DONEM + "] \r\n" +
            "( \r\n" +
            "[ORFLINEREF][int] NULL, \r\n" +
            "[PLANNO][int] NULL, \r\n" +
            "[EMCENTERCODE][nvarchar](50) NULL,  \r\n" +
            "[STATUS] [int] NULL,  \r\n" +
            "[EXPLANATION] [nvarchar] (300) NULL,  \r\n" +
            "[ITEMREF] [int] NULL,  \r\n" +
            "[ACTLINE] [int] NULL,  \r\n" +
            "[BRANCH] [int] NULL,  \r\n" +
            "[IRSNO] [nvarchar] (50) NULL,  \r\n" +
            "[IRSMIKTAR] [float] NULL  \r\n" +
            ") ON[PRIMARY] \r\n" +
            //"UPDATE OPERASYON SET[Ünite Kodu] = LEFT([Ünite Kodu],3) from[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + DONEM + "] OPERASYON WHERE \r\n" +
            //"LEFT([Ünite Kodu],3) IN \r\n" +
            //"( \r\n" +
            //"SELECT LEFT(IC.[Ünite Kodu],3) FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] IC   \r\n" +
            //")  \r\n" +
            //"SELECT* INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + DONEM + "] FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + DONEM + "] \r\n" +
            //"DELETE FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + DONEM + "] \r\n" +
            //"INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + DONEM + "] \r\n" +
            //"( \r\n" +
            //"[Ünite Kodu],[Kategori Kodu], Tutar,[Döviz Tutar] \r\n" +
            //") \r\n" +
            //"SELECT[Ünite Kodu],[Kategori Kodu],SUM(Tutar),SUM([Döviz Tutar]) FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + DONEM + "] GROUP BY[Ünite Kodu],[Kategori Kodu] \r\n" +
           
            "SELECT[ITEMREF]  \r\n" +
            ",[STGRPCODE]  \r\n" +
            ",[FIDETIP]  \r\n" +
            ",[GRUPKODU]  \r\n" +
            ",[GRUPADI]  \r\n" +
            ",[Ünite Kodu]  \r\n" +
            ",[Ünite Adı]  \r\n" +
            ",[Kalem Adı]  \r\n" +
            ",[Ekim No]  \r\n" +
            ",[Stok]  \r\n" +
            ",[Üretim]  \r\n" +
            ",[Transfer]  \r\n" +
            ",[Sarf]  \r\n" +
            ",[VIOLSAAT]  \r\n" +
            ",[ACTLINE]  \r\n" +
            ",[Bedelsiz]  \r\n" +
            ",[Çöp]  \r\n" +
            ",[Çimlenme Çöp]  \r\n" +
            ",[Satış]  \r\n" +
            ",[SIRA]  \r\n" +
            ",[SEEDITEMREF]  \r\n" +
            ",[BRANCH]  \r\n" +
            ",[DsStok]  \r\n" +
            ",[LOGICALREF] \r\n" +
            "INTO[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "] \r\n" +
            "FROM[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n" +
            "DELETE FROM[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n" +
             
            "INSERT INTO[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n" +
            "([ITEMREF] \r\n" +
            ",[STGRPCODE] \r\n" +
            ",[FIDETIP] \r\n" +
            ",[GRUPKODU] \r\n" +
            ",[GRUPADI] \r\n" +
            ",[Ünite Kodu] \r\n" +
            ",[Ünite Adı] \r\n" +
            ",[Kalem Adı] \r\n" +
            ",[Ekim No] \r\n" +
            ",[Stok] \r\n" +
            ",[Üretim] \r\n" +
            ",[Transfer] \r\n" +
            ",[Sarf] \r\n" +
            ",[VIOLSAAT] \r\n" +
            ",[ACTLINE] \r\n" +
            ",[Bedelsiz] \r\n" +
            ",[Çöp] \r\n" +
            ",[Çimlenme Çöp] \r\n" +
            ",[Satış] \r\n" +
            ",[SIRA] \r\n" +
            ",[SEEDITEMREF] \r\n" +
            ",[BRANCH] \r\n" +
            ") \r\n" +
            "SELECT \r\n" +
            "[ITEMREF] \r\n" +
            ",[STGRPCODE] \r\n" +
            ",[FIDETIP] \r\n" +
            ",[GRUPKODU] \r\n" +
            ",[GRUPADI] \r\n" +
            ",LEFT([Ünite Kodu],3) AS[Ünite Kodu]  \r\n" +
            ",LEFT([Ünite Kodu],3) AS[Ünite Adı]  \r\n" +
            ",[Kalem Adı]  \r\n" +
            ",[Ekim No]  \r\n" +
            ",SUM([Stok]) AS[Stok]  \r\n" +
            ",SUM([Üretim]) AS[Üretim]  \r\n" +
            ",SUM([Transfer]) AS[Transfer]  \r\n" +
            ",SUM([Sarf]) AS[Sarf]  \r\n" +
            ",MIN([VIOLSAAT]) \r\n" +
            ",[ACTLINE]  \r\n" +
            ",SUM([Bedelsiz]) AS[Bedelsiz]  \r\n" +
            ",SUM([Çöp] ) AS[Çöp]  \r\n" +
            ",SUM([Çimlenme Çöp]) AS[Çimlenme Çöp]  \r\n" +
            ",SUM([Satış])AS[Satış]  \r\n" +
            ",1 as [SIRA]  \r\n" +
            ",[SEEDITEMREF]  \r\n" +
            ",[BRANCH] \r\n" +
            "FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "] GROUP BY[ITEMREF],[STGRPCODE] ,[FIDETIP],[GRUPKODU],[GRUPADI],[Kalem Adı],[Ekim No],[ACTLINE],[SEEDITEMREF],[BRANCH] ,LEFT([Ünite Kodu],3) \r\n" +
           
            //Transfer eklendi 06.01.2021
            "update[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET Satış = 0,[Çimlenme Çöp]=0,Transfer=0  \r\n" +

            //"DECLARE CRS_PERSONEL_1 CURSOR FOR \r\n" +
            //"SELECT BRANCH, ITEMREF  FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE GRUPKODU = 5  \r\n" +
            //"OPEN CRS_PERSONEL_1 \r\n" +
            //"FETCH NEXT FROM CRS_PERSONEL_1 INTO @BRANCH, @ITEMREF \r\n" +
            //"WHILE @@FETCH_STATUS =0   \r\n" +
            //"BEGIN \r\n" +
            //"SELECT @DSSTOK = SUM(DSSTOK) FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE BRANCH = @BRANCH AND GRUPKODU = 5 AND ITEMREF = @ITEMREF \r\n" +
            //"IF(@DSSTOK<0) \r\n" +
            //"BEGIN \r\n" +
            //"UPDATE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] set[Çimlenme Çöp] = [Çimlenme Çöp] - @DSSTOK WHERE BRANCH = @BRANCH AND GRUPKODU = 5 AND ITEMREF = @ITEMREF \r\n" +
            //"END \r\n" +
            //"FETCH NEXT FROM CRS_PERSONEL_1 INTO  @BRANCH, @ITEMREF \r\n" +
            //"END \r\n" +
            //"CLOSE CRS_PERSONEL_1 \r\n" +
            //"DEALLOCATE CRS_PERSONEL_1 \r\n" +

            "DECLARE CRS_PERSONEL CURSOR FOR \r\n" +
            "SELECT ITEMREF, SUM(IrsMiktarı) as IrsMiktarı,Branch from \r\n" +
            "( \r\n" +
            "SELECT \r\n" +
            "ITEMREF = CASE WHEN (SELECT COUNT(*) FROM FITAP_H.DBO.FT_"+firmno+"_SHIPMENT WHERE STLINEREF = STLINE.LOGICALREF)>0 THEN(SELECT TOP 1 (SELECT TOP 1 ITEMREF FROM FITAP_H..FT_"+firmno+"_SEEDPLAN WHERE PLNNO = PLANNO)  FROM FITAP_H.DBO.FT_"+firmno+"_SHIPMENT WHERE STLINEREF = STLINE.LOGICALREF) ELSE ITEMS.LOGICALREF END  , \r\n" +
            "IrsMiktarı= (STLINE.AMOUNT), \r\n" +
            "STFICHE.BRANCH AS BRANCH \r\n" +
            "FROM GOLDSON.DBO.LG_"+firmno+"_01_STLINE STLINE \r\n" +
            "LEFT OUTER JOIN GOLDSON.DBO.LG_"+firmno+"_01_STFICHE STFICHE ON STFICHE.LOGICALREF= STLINE.STFICHEREF \r\n" +
            "LEFT OUTER JOIN GOLDSON.DBO.LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF= STLINE.STOCKREF \r\n" +
            "LEFT OUTER JOIN GOLDSON.DBO.LG_"+firmno+"_01_ORFLINE ORFLINE ON ORFLINE.LOGICALREF= STLINE.ORDTRANSREF \r\n" +
            "LEFT OUTER JOIN GOLDSON.DBO.LG_"+firmno+"_01_ORFICHE ORFICHE ON ORFICHE.LOGICALREF= ORFLINE.ORDFICHEREF \r\n" +
            "left JOIN FITAP_H.dbo.FT_"+firmno+"_SEEDPLAN SEEDPLAN ON SEEDPLAN.ORFLINEREF  = ORFLINE.LOGICALREF AND SEEDPLAN.LINENO_ = 1 \r\n" +
            "WHERE (ITEMS.CODE LIKE '01%' OR ITEMS.CODE LIKE '02%') AND STLINE.TRCODE IN(8,7) AND STLINE.CANCELLED=0   AND STLINE.LINETYPE= 0  AND STLINE.DATE_ BETWEEN   @PERIODSTART AND @PERIODEND \r\n" +
            ")v GROUP BY ITEMREF, BRANCH \r\n" +
            "OPEN CRS_PERSONEL \r\n" +
            "FETCH NEXT FROM CRS_PERSONEL INTO @ITEMREF, @IRSMIKTARI, @BRANCH \r\n" +
            "WHILE @@FETCH_STATUS =0   \r\n" +
            "BEGIN \r\n" +
            "UPDATE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET Satış = @IRSMIKTARI * -1 where GRUPKODU = 5 and BRANCH = @BRANCH and ITEMREF = @ITEMREF \r\n" +


            "FETCH NEXT FROM CRS_PERSONEL INTO @ITEMREF, @IRSMIKTARI, @BRANCH \r\n" +
            "END \r\n" +
            "CLOSE CRS_PERSONEL \r\n" +
            "DEALLOCATE CRS_PERSONEL \r\n" +



            // --- SAYIM ESITLEME ------------------------------------------------
            // Sayim safha bazinda okunur: TRCODE 2,12 -> safha 5 (seralar)
            //                             TRCODE 1    -> safha 2 (cimlendirme)
            //                             TRCODE 11   -> safha 4 (asi yataklari)
            // KORUMA: bir safha/isyeri hic sayilmamissa (#SAYIMKAPSAM'da yoksa)
            // o safhaya fark YAZILMAZ - mevcut stok sessizce silinmesin diye.
            "IF OBJECT_ID('tempdb..#SAYIMDETAY') IS NOT NULL DROP TABLE #SAYIMDETAY \r\n" +
            "SELECT GRUPKODU, ITEMREF, BRANCH, SUM(TOPLAM) AS TOPLAM \r\n" +
            "INTO #SAYIMDETAY FROM ( \r\n" +
            "SELECT 5 AS GRUPKODU, ITEMREF, BRANCH, TOPLAM FROM FITAP_H.[dbo].[tFT_"+firmno+"_AYSONU2] ("+sayimno+",0 ,2) "+sart+" \r\n" +
            "UNION ALL SELECT 5, ITEMREF, BRANCH, TOPLAM FROM FITAP_H.[dbo].[tFT_"+firmno+"_AYSONU2] ("+sayimno+",0 ,12) "+sart+" \r\n" +
            "UNION ALL SELECT 5, ITEMREF, BRANCH, TOPLAM FROM FITAP_H.[dbo].[tFT_"+firmno+"_AYSONU2] ("+sayimno+",50 ,2) "+sart+" \r\n" +
            "UNION ALL SELECT 5, ITEMREF, BRANCH, TOPLAM FROM FITAP_H.[dbo].[tFT_"+firmno+"_AYSONU2] ("+sayimno+",50 ,12) "+sart+" \r\n" +
            "UNION ALL SELECT 2, ITEMREF, BRANCH, TOPLAM FROM FITAP_H.[dbo].[tFT_"+firmno+"_AYSONU2] ("+sayimno+",0 ,1) "+sart+" \r\n" +
            "UNION ALL SELECT 2, ITEMREF, BRANCH, TOPLAM FROM FITAP_H.[dbo].[tFT_"+firmno+"_AYSONU2] ("+sayimno+",50 ,1) "+sart+" \r\n" +
            "UNION ALL SELECT 4, ITEMREF, BRANCH, TOPLAM FROM FITAP_H.[dbo].[tFT_"+firmno+"_AYSONU2] ("+sayimno+",0 ,11) "+sart+" \r\n" +
            "UNION ALL SELECT 4, ITEMREF, BRANCH, TOPLAM FROM FITAP_H.[dbo].[tFT_"+firmno+"_AYSONU2] ("+sayimno+",50 ,11) "+sart+" \r\n" +
            ") S GROUP BY GRUPKODU, ITEMREF, BRANCH \r\n" +

            "IF OBJECT_ID('tempdb..#SAYIMKAPSAM') IS NOT NULL DROP TABLE #SAYIMKAPSAM \r\n" +
            "SELECT GRUPKODU, BRANCH INTO #SAYIMKAPSAM FROM #SAYIMDETAY GROUP BY GRUPKODU, BRANCH \r\n" +

            "DECLARE CRS_SAYIM CURSOR FOR \r\n" +
            "SELECT V.GRUPKODU, V.ITEMREF, V.BRANCH, SUM(V.STOK) AS FARK FROM ( \r\n" +
            "SELECT GRUPKODU, ITEMREF, BRANCH, SUM(DSSTOK) AS STOK FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE GRUPKODU IN (2,4,5) "+sart2+" GROUP BY GRUPKODU, ITEMREF, BRANCH \r\n" +
            "UNION ALL \r\n" +
            "SELECT GRUPKODU, ITEMREF, BRANCH, SUM(TOPLAM) * -1 AS STOK FROM #SAYIMDETAY GROUP BY GRUPKODU, ITEMREF, BRANCH \r\n" +
            ")V \r\n" +
            "INNER JOIN #SAYIMKAPSAM K ON K.GRUPKODU = V.GRUPKODU AND K.BRANCH = V.BRANCH \r\n" +
            "GROUP BY V.GRUPKODU, V.ITEMREF, V.BRANCH HAVING SUM(V.STOK)<>0 \r\n" +

            "OPEN CRS_SAYIM \r\n" +
            "FETCH NEXT FROM CRS_SAYIM INTO @GRUPKODU, @ITEMREF, @BRANCH, @FARK \r\n" +
            "WHILE @@FETCH_STATUS =0  \r\n" +
            "BEGIN \r\n" +
            "UPDATE [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] set [Çimlenme Çöp] = ISNULL([Çimlenme Çöp],0) - @FARK WHERE BRANCH = @BRANCH AND GRUPKODU = @GRUPKODU AND ITEMREF = @ITEMREF \r\n" +
            "FETCH NEXT FROM CRS_SAYIM INTO @GRUPKODU, @ITEMREF, @BRANCH, @FARK \r\n" +
            "END \r\n" +
            "CLOSE CRS_SAYIM \r\n" +
            "DEALLOCATE CRS_SAYIM \r\n" +
            "DROP TABLE #SAYIMDETAY \r\n" +
            "DROP TABLE #SAYIMKAPSAM \r\n" +


            "SELECT * INTO  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_ERROR_" + DONEM + "] FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE  Stok = 0 and [Üretim] =0  AND  TRANSFER=0 \r\n" +

            "UPDATE  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET Satış = 0,[Çimlenme Çöp]=0,[Çöp]=0 WHERE  Stok = 0 and [Üretim] =0  AND  TRANSFER=0 \r\n" +
            // D3 (2026-10): Satis=-1 yamasi yalniz safha 5. TRCODE 7/507 yalniz safha 5 icin uretilir;
            // safha 2/4'te yama 11 cikisina +1 ekleyip 15'siz miktar ve 1 adet maliyeti kadar askida tutar birakiyordu.
            "UPDATE  [ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET Satış = -1,[Çimlenme Çöp] = [Çimlenme Çöp] +1  WHERE  GRUPKODU = 5 AND ([Çöp]<>0 or  [Çimlenme Çöp]<>0) and (Satış =0 and DsStok=0) \r\n" +

            "UPDATE YARIMAMUL_MIKTAR set Sarf = Sarf + [Çimlenme Çöp],[Çimlenme Çöp]=0 FROM[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR WHERE Sarf<0 AND GRUPKODU = 5 \r\n" +

            "DELETE FROM [ML_" + firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE Stok = 0 AND Üretim = 0 AND Sarf = 0  AND[Çimlenme Çöp]= 0 AND Çöp = 0 AND Transfer = 0 AND Satış = 0 AND DsStok = 0 \r\n";

            return _select;

        }

        public static string YARIMAMULDONEMBASI_GERCEKLESEN(string firmno, string DONEM, string ESKIDONEM, string versiyon)
        {
            string _select =

            "CREATE PROCEDURE[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_GERCEKLESEN_" + DONEM + "] \r\n" +
            "AS \r\n" +
            "IF OBJECT_ID('ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "] \r\n" +

        
            
            
            "SELECT[ITEMREF]  \r\n" +
            ",[STGRPCODE]  \r\n" +
            ",[FIDETIP]  \r\n" +
            ",[GRUPKODU]  \r\n" +
            ",[GRUPADI]  \r\n" +
            ",[Ünite Kodu]  \r\n" +
            ",[Ünite Adı]  \r\n" +
            ",[Kalem Adı]  \r\n" +
            ",[Ekim No]  \r\n" +
            ",[Stok]  \r\n" +
            ",[Üretim]  \r\n" +
            ",[Transfer]  \r\n" +
            ",[Sarf]  \r\n" +
            ",[VIOLSAAT]  \r\n" +
            ",[ACTLINE]  \r\n" +
            ",[Bedelsiz]  \r\n" +
            ",[Çöp]  \r\n" +
            ",[Çimlenme Çöp]  \r\n" +
            ",[Satış]  \r\n" +
            ",[SIRA]  \r\n" +
            ",[SEEDITEMREF]  \r\n" +
            ",[BRANCH]  \r\n" +
            ",[DsStok]  \r\n" +
            ",[LOGICALREF] \r\n" +
            "INTO[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "] \r\n" +
            "FROM[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n" +
            "DELETE FROM[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n" +



            "INSERT INTO[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n" +
            "([ITEMREF] \r\n" +
            ",[STGRPCODE] \r\n" +
            ",[FIDETIP] \r\n" +
            ",[GRUPKODU] \r\n" +
            ",[GRUPADI] \r\n" +
            ",[Ünite Kodu] \r\n" +
            ",[Ünite Adı] \r\n" +
            ",[Kalem Adı] \r\n" +
            ",[Ekim No] \r\n" +
            ",[Stok] \r\n" +
            ",[Üretim] \r\n" +
            ",[Transfer] \r\n" +
            ",[Sarf] \r\n" +
            ",[VIOLSAAT] \r\n" +
            ",[ACTLINE] \r\n" +
            ",[Bedelsiz] \r\n" +
            ",[Çöp] \r\n" +
            ",[Çimlenme Çöp] \r\n" +
            ",[Satış] \r\n" +
            ",[SIRA] \r\n" +
            ",[SEEDITEMREF] \r\n" +
            ",[BRANCH] \r\n" +
            ") \r\n" +
            "SELECT \r\n" +
            "[ITEMREF] \r\n" +
            ",[STGRPCODE] \r\n" +
            ",[FIDETIP] \r\n" +
            ",[GRUPKODU] \r\n" +
            ",[GRUPADI] \r\n" +
            ",LEFT([Ünite Kodu],3) AS[Ünite Kodu]  \r\n" +
            ",LEFT([Ünite Kodu],3) AS[Ünite Adı]  \r\n" +
            ",[Kalem Adı]  \r\n" +
            ",[Ekim No]  \r\n" +
            ",SUM([Stok]) AS[Stok]  \r\n" +
            ",SUM([Üretim]) AS[Üretim]  \r\n" +
            ",SUM([Transfer]) AS[Transfer]  \r\n" +
            ",SUM([Sarf]) AS[Sarf]  \r\n" +
            ",SUM([VIOLSAAT]) \r\n" +
            ",[ACTLINE]  \r\n" +
            ",SUM([Bedelsiz]) AS[Bedelsiz]  \r\n" +
            ",SUM([Çöp] ) AS[Çöp]  \r\n" +
            ",SUM([Çimlenme Çöp]) AS[Çimlenme Çöp]  \r\n" +
            ",SUM([Satış])AS[Satış]  \r\n" +
            ",1 as [SIRA]  \r\n" +
            ",[SEEDITEMREF]  \r\n" +
            ",[BRANCH] \r\n" +
            "FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "] GROUP BY[ITEMREF],[STGRPCODE] ,[FIDETIP],[GRUPKODU],[GRUPADI],[Kalem Adı],[Ekim No],[ACTLINE],[SEEDITEMREF],[BRANCH] ,LEFT([Ünite Kodu],3) \r\n" ;

             return _select; 
        }

        public static string YARIMAMULDONEMBASI_PLANLANAN(string firmno, string DONEM,string ESKIDONEM, string versiyon)
        {
            string _select =

            "CREATE PROCEDURE[dbo].[ML_"+firmno+"_"+ versiyon + "_YARIMAMULDONEMBASI_PLANLANAN_" + DONEM + "] \r\n" +
            "AS \r\n" +
              
            "DECLARE @PLANNO INT,@ORFLINEREF INT, @ITEMREF INT,@IRSMIKTARI FLOAT, @BRANCH INT, @FICHEDATE DATETIME, @EMCENTERCODE NVARCHAR(20),@ACTDATE DATETIME, @ACTLINE INT,@SEEDACTAMOUNT FLOAT, @SEEDACTACTDATE DATETIME,@COUNT INT, @COUNTEMCENTER INT,@PREPAREDATE DATETIME, @FICHENO NVARCHAR(50),@SEEDPLANPLNNO INT, @DSSTOK FLOAT \r\n" +
            "DECLARE @PERIODSTART DATE, @PERIODEND DATE \r\n";
             
            _select = _select + "SELECT \r\n" +
            "@PERIODSTART = [TARIH1] \r\n" +
            ", @PERIODEND =[TARIH2] \r\n" +
             
            "FROM[MALIYET].[dbo].[ML_"+firmno+"_PERIOD] WHERE KOD = '" + DONEM + "' \r\n" +
             
            "IF OBJECT_ID('ML_"+firmno+"_"+ versiyon + "_PLANLANAN_LOG_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_"+ versiyon + "_PLANLANAN_LOG_" + DONEM + "] \r\n" +
             
            "IF OBJECT_ID('ML_"+firmno+"_"+ versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_"+ versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + DONEM + "] \r\n" +

            "IF OBJECT_ID('ML_"+firmno+"_"+ versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "', 'U') IS NOT NULL DROP TABLE[ML_"+firmno+"_"+ versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "] \r\n" +

            "CREATE TABLE[dbo].[ML_"+firmno+"_"+ versiyon + "_PLANLANAN_LOG_" + DONEM + "] \r\n" +
            "( \r\n" + 
            "[ORFLINEREF][int] NULL, \r\n" + 
            "[PLANNO][int] NULL, \r\n" + 
            "[EMCENTERCODE][nvarchar](50) NULL, \r\n" +
            "[STATUS] [int] NULL, \r\n" +
            "[EXPLANATION] [nvarchar] (300) NULL, \r\n" +
            "[ITEMREF] [int] NULL, \r\n" +
            "[ACTLINE] [int] NULL, \r\n" +
            "[BRANCH] [int] NULL, \r\n" +
            "[IRSNO] [nvarchar] (50) NULL, \r\n" +
            "[IRSMIKTAR] [float] NULL \r\n" +
            ") ON[PRIMARY] \r\n" +
             
          
            "SELECT[ITEMREF] \r\n" +
            ",[STGRPCODE] \r\n" +
            ",[FIDETIP] \r\n" +
            ",[GRUPKODU] \r\n" +
            ",[GRUPADI] \r\n" +
            ",[Ünite Kodu] \r\n" +
            ",[Ünite Adı] \r\n" +
            ",[Kalem Adı] \r\n" +
            ",[Ekim No] \r\n" +
            ",[Stok] \r\n" +
            ",[Üretim] \r\n" +
            ",[Transfer] \r\n" +
            ",[Sarf] \r\n" +
            ",CAST([VIOLSAAT] AS FLOAT) AS VIOLSAAT \r\n" +
            ",[ACTLINE] \r\n" +
            ",[Bedelsiz] \r\n" +
            ",[Çöp] \r\n" +
            ",[Çimlenme Çöp] \r\n" +
            ",[Satış] \r\n" +
            ",[SIRA] \r\n" +
            ",[SEEDITEMREF] \r\n" +
            ",[BRANCH] \r\n" +
            ",[DsStok] \r\n" +
            ",[LOGICALREF] \r\n" +
            "INTO[ML_"+firmno+"_"+ versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "] \r\n" +
            "FROM[dbo].[ML_"+firmno+"_"+ versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] \r\n";
            
              if (ESKIDONEM != "")
            {
                _select = _select + "INSERT INTO[ML_"+firmno+"_"+ versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "]   \r\n" +
           "([ITEMREF]  \r\n" +
           ",[STGRPCODE]  \r\n" +
           ",[FIDETIP]  \r\n" +
           ",[GRUPKODU] \r\n" +
           ",[GRUPADI] \r\n" +
           ",[Ünite Kodu] \r\n" +
           ",[Ünite Adı] \r\n" +
           ",[Kalem Adı] \r\n" +
           ",[Ekim No] \r\n" +
           ",[Stok] \r\n" +
           ",[Üretim] \r\n" +
           ",[Transfer] \r\n" +
           ",[Sarf] \r\n" +
           ",[VIOLSAAT] \r\n" +
           ",[ACTLINE] \r\n" +
           ",[Bedelsiz] \r\n" +
           ",[Çöp] \r\n" +
           ",[Çimlenme Çöp]  \r\n" +
           ",[Satış]  \r\n" +
           ",[SIRA]  \r\n" +
           ",[DSStok]  \r\n" +
           ",[SEEDITEMREF]  \r\n" +
           ",[BRANCH]  \r\n" +
           ")  \r\n" +
           "SELECT[ITEMREF]  \r\n" +
           ",[STGRPCODE]  \r\n" +
           ",[FIDETIP]  \r\n" +
           ",[GRUPKODU]  \r\n" +
           ",[GRUPADI]  \r\n" +
           ",[Ünite Kodu]  \r\n" +
           ",[Ünite Adı]  \r\n" +
           ",[Kalem Adı]  \r\n" +
           ",[Ekim No]  \r\n" +
           ",sum(DSSTOK) AS[Stok]  \r\n" +
           ",0 as [Üretim]  \r\n" +
           ",0 as [Transfer]  \r\n" +
           ",0 as [Sarf]  \r\n" +
           ",CAST(1 AS FLOAT) as [VIOLSAAT]  \r\n" +
           ",[ACTLINE]  \r\n" +
           ",0 as [Bedelsiz]  \r\n" +
           ",0 as [Çöp]  \r\n" +
           ",0 as [Çimlenme Çöp]  \r\n" +
           ",0 as [Satış]  \r\n" +
           ",0 AS[DSStok]  \r\n" +
           ",1 AS[SIRA]  \r\n" +
           ",[SEEDITEMREF]  \r\n" +
           ",[BRANCH] FROM[ML_"+firmno+"_"+ versiyon + "_YARIMAMUL_MIKTAR_" + ESKIDONEM + "] group by[ITEMREF],[STGRPCODE] ,[FIDETIP],[GRUPKODU] ,[GRUPADI],[Ünite Kodu] ,[Ünite Adı],[Kalem Adı],[Ekim No] ,[ACTLINE]  ,[SEEDITEMREF],[BRANCH]  \r\n";
                 
            }
              else
            { 
                _select = _select + "INSERT INTO [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "] \r\n" +
                "(ITEMREF, STGRPCODE, FIDETIP, GRUPKODU, GRUPADI,[Ünite Kodu],[Ünite Adı],[Kalem Adı],[Ekim No], Stok, Üretim, Transfer, Sarf, VIOLSAAT, ACTLINE, Bedelsiz, Çöp,[Çimlenme Çöp], Satış, SIRA, SEEDITEMREF, BRANCH,DsStok) \r\n" +
                "SELECT ITEMREF \r\n" +
                ", ITEMS.STGRPCODE \r\n" +
                ",FITAP_H.DBO.F(ITEMS.CODE) AS FIDETIP \r\n" +
                ", UNITEGRUP.CODE AS GRUPKODU \r\n" +
                ",UNITEGRUP.DEFINITION_ AS GRUPADI \r\n" +
                ",EMCENTER.CODE AS[Ünite Kodu] \r\n" +
                ", EMCENTER.DEFINITION_ AS[Ünite Adı] \r\n" +
                ", ITEMS.NAME AS[Kalem Adı] \r\n" +
                ",[ITEMREF] AS[Ekim No] \r\n" +
                ",STOK AS Stok \r\n" +
                ", 0 AS Üretim,0 AS Transfer,0 AS Sarf,0 AS VIOLSAAT,1 AS ACTLINE,0 AS Bedelsiz,0 AS Çöp,0 AS[Çimlenme Çöp],0 AS Satış,1 AS SIRA,0 AS SEEDITEMREF, BRANCH,Stok as DsStok \r\n" +
                "FROM [MALIYET].[dbo].[ML_"+firmno+"_"+ versiyon + "_DONEMBASIYARIMAMUL_" + DONEM + "] \r\n" +
                "LEFT JOIN GOLDSON.DBO.LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = ITEMREF \r\n" +
                "LEFT JOIN[ML_"+firmno+"_UNITEGRUP] UNITEGRUP ON UNITEGRUP.CODE = GRUPKODU \r\n" +
                "LEFT JOIN GOLDSON.DBO.LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.CODE = [Ünite Kodu] \r\n";  
            }


            _select = _select + "DELETE FROM[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "]  \r\n" +


            "INSERT INTO[dbo].[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "]  \r\n" +
            "([ITEMREF]  \r\n" +
            ",[STGRPCODE]  \r\n" +
            ",[FIDETIP]  \r\n" +
            ",[GRUPKODU]  \r\n" +
            ",[GRUPADI]  \r\n" +
            ",[Ünite Kodu]  \r\n" +
            ",[Ünite Adı]  \r\n" +
            ",[Kalem Adı]  \r\n" +
            ",[Ekim No]  \r\n" +
            ",[Stok]  \r\n" +
            ",[Üretim]  \r\n" +
            ",[Transfer]  \r\n" +
            ",[Sarf]  \r\n" +
            ",[VIOLSAAT]  \r\n" +
            ",[ACTLINE]  \r\n" +
            ",[Bedelsiz] \r\n" +
            ",[Çöp]  \r\n" +
            ",[Çimlenme Çöp] \r\n" +
            ",[Satış] \r\n" +
            ",[SIRA] \r\n" +
            ",[SEEDITEMREF] \r\n" +
            ",[BRANCH] \r\n" +

            ") \r\n" +
            "SELECT \r\n" +
            "[ITEMREF] \r\n" +
            ",[STGRPCODE] \r\n" +
            ",[FIDETIP] \r\n" +
            ",[GRUPKODU] \r\n" +
            ",[GRUPADI] \r\n" +
            ",LEFT([Ünite Kodu],3) AS[Ünite Kodu] \r\n" +
            ",LEFT([Ünite Kodu],3) AS[Ünite Adı] \r\n" +
            ",[Kalem Adı] \r\n" +
            ",[Ekim No] \r\n" +
            ",SUM([Stok]) AS[Stok] \r\n" +
            ",SUM([Üretim]) AS[Üretim] \r\n" +
            ",SUM([Transfer]) AS[Transfer] \r\n" +
            ",SUM([Sarf]) AS[Sarf] \r\n" +
            ", 1 as [VIOLSAAT] \r\n" +
            ",[ACTLINE] \r\n" +
            ",SUM([Bedelsiz]) AS[Bedelsiz] \r\n" +
            ",SUM([Çöp] ) AS[Çöp] \r\n" +
            ",SUM([Çimlenme Çöp]) AS[Çimlenme Çöp] \r\n" +
            ",SUM([Satış])AS[Satış] \r\n" +
            ",1 as [SIRA] \r\n" +
            ",[SEEDITEMREF] \r\n" +
            ",[BRANCH] \r\n" +
            "FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_TEMP_" + DONEM + "] GROUP BY[ITEMREF],[STGRPCODE] ,[FIDETIP],[GRUPKODU],[GRUPADI],[Kalem Adı],[Ekim No],[ACTLINE],[SEEDITEMREF],[BRANCH] ,LEFT([Ünite Kodu],3) \r\n" +
            
            "update[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET Satış = 0,[Çimlenme Çöp]=0 where FIDETIP = 'A' \r\n" +
            
            "DECLARE CRS_PERSONEL_1 CURSOR FOR  \r\n" +
            "SELECT BRANCH, ITEMREF FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE GRUPKODU = 5 AND FIDETIP = 'A'  \r\n" +
            "OPEN CRS_PERSONEL_1  \r\n" +
            "FETCH NEXT FROM CRS_PERSONEL_1 INTO @BRANCH, @ITEMREF  \r\n" +
            "WHILE @@FETCH_STATUS = 0  \r\n"  +
            "BEGIN  \r\n" +
            "SELECT @DSSTOK = SUM(DSSTOK) FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE BRANCH = @BRANCH AND GRUPKODU = 5 AND ITEMREF = @ITEMREF  \r\n" +
            "IF(@DSSTOK < 0)  \r\n" +
            "BEGIN  \r\n" +
            "UPDATE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] set Çöp = Çöp - @DSSTOK  WHERE BRANCH = @BRANCH AND GRUPKODU = 5 AND ITEMREF = @ITEMREF  \r\n" +
            "END  \r\n" +
            "FETCH NEXT FROM CRS_PERSONEL_1 INTO  @BRANCH, @ITEMREF  \r\n" +
            "END  \r\n" +
            "CLOSE CRS_PERSONEL_1  \r\n" +
            "DEALLOCATE CRS_PERSONEL_1  \r\n" +
             

            "DECLARE CRS_PERSONEL CURSOR FOR \r\n" +

            "SELECT ITEMREF, SUM(IrsMiktarı) as IrsMiktarı,Branch from \r\n" +
            "( \r\n" +
            "SELECT \r\n" +

            "ITEMREF = CASE WHEN (SELECT COUNT(*) FROM FITAP_H.DBO.FT_"+firmno+"_SHIPMENT WHERE STLINEREF = STLINE.LOGICALREF)>0 THEN(SELECT TOP 1 (SELECT TOP 1 ITEMREF FROM FITAP_H..FT_"+firmno+"_SEEDPLAN WHERE PLNNO = PLANNO)  FROM FITAP_H.DBO.FT_"+firmno+"_SHIPMENT WHERE STLINEREF = STLINE.LOGICALREF) ELSE ITEMS.LOGICALREF END  , \r\n" +

            "IrsMiktarı= (STLINE.AMOUNT), \r\n" +
            "STFICHE.BRANCH AS BRANCH \r\n" +

            "FROM GOLDSON.DBO.LG_"+firmno+"_01_STLINE STLINE \r\n" +
            "LEFT OUTER JOIN GOLDSON.DBO.LG_"+firmno+"_01_STFICHE STFICHE ON STFICHE.LOGICALREF= STLINE.STFICHEREF \r\n" +
            "LEFT OUTER JOIN GOLDSON.DBO.LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF= STLINE.STOCKREF \r\n" +
            "LEFT OUTER JOIN GOLDSON.DBO.LG_"+firmno+"_01_ORFLINE ORFLINE ON ORFLINE.LOGICALREF= STLINE.ORDTRANSREF \r\n" +
            "LEFT OUTER JOIN GOLDSON.DBO.LG_"+firmno+"_01_ORFICHE ORFICHE ON ORFICHE.LOGICALREF= ORFLINE.ORDFICHEREF \r\n" +
            "LEFT JOIN FITAP_H.dbo.FT_"+firmno+"_SEEDPLAN SEEDPLAN ON SEEDPLAN.ORFLINEREF  = ORFLINE.LOGICALREF AND SEEDPLAN.LINENO_ = 1 \r\n" +
            "WHERE FITAP_H.DBO.F(ITEMS.CODE ) COLLATE  Turkish_CI_AS= 'A' AND  (ITEMS.CODE LIKE '01%' OR ITEMS.CODE LIKE '02%') AND STLINE.TRCODE IN(8,7) AND STLINE.CANCELLED=0   AND STLINE.LINETYPE= 0  AND STLINE.DATE_ BETWEEN   @PERIODSTART AND @PERIODEND  \r\n" +
            ")v GROUP BY ITEMREF, BRANCH \r\n" +


            "OPEN CRS_PERSONEL \r\n" +
            "FETCH NEXT FROM CRS_PERSONEL INTO @ITEMREF, @IRSMIKTARI, @BRANCH \r\n" +
            "WHILE @@FETCH_STATUS =0  \r\n" +
            "BEGIN \r\n" +

            "UPDATE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET Satış = @IRSMIKTARI * -1 where GRUPKODU = 5 and BRANCH = @BRANCH and ITEMREF = @ITEMREF \r\n" +



            "UPDATE YARIMAMUL_MIKTAR set[Çimlenme Çöp]=CEILING(Satış / ((select FIRE  FROM FITAP_H.DBO.FT_"+firmno+"_STOK STOK WHERE STOK.ITEMREF= YARIMAMUL_MIKTAR.ITEMREF AND VARIANTREF = 0 and BRANCH = YARIMAMUL_MIKTAR.BRANCH)/100 )) - Satış FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR WHERE    FIDETIP='A' AND GRUPKODU = 5 AND Satış<0  and BRANCH = @BRANCH AND GRUPKODU = 5 AND ITEMREF = @ITEMREF \r\n" +



            "SELECT @DSSTOK = SUM(DSSTOK) FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE BRANCH = @BRANCH AND GRUPKODU = 5 AND ITEMREF = @ITEMREF \r\n" +
            "IF(@DSSTOK<0) \r\n" +
            "BEGIN \r\n" +
            "UPDATE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] set [Çimlenme Çöp]=[Çimlenme Çöp] - @DSSTOK  WHERE BRANCH = @BRANCH AND GRUPKODU = 5 AND ITEMREF = @ITEMREF \r\n" +
            "END \r\n" +



            "FETCH NEXT FROM CRS_PERSONEL INTO  @ITEMREF, @IRSMIKTARI, @BRANCH \r\n" +
            "END \r\n" +



            "CLOSE CRS_PERSONEL \r\n" +
            "DEALLOCATE CRS_PERSONEL   \r\n" +


            "--UPDATE YARIMAMUL_MIKTAR set Satış = Satış - DSSTOK   FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR WHERE   (FIDETIP= 'A' AND GRUPKODU = 5 and DSSTOK<0 and Satış<0) \r\n" +


            "UPDATE YARIMAMUL_MIKTAR set [Çimlenme Çöp] = Sarf - CEILING(Sarf* ((select FIRE  FROM FITAP_H.DBO.FT_"+firmno+"_STOK STOK WHERE STOK.ITEMREF= YARIMAMUL_MIKTAR.ITEMREF AND VARIANTREF = 0 and BRANCH = YARIMAMUL_MIKTAR.BRANCH)/100 )) FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR WHERE Sarf<0 AND GRUPKODU = 5 \r\n" +


            "UPDATE YARIMAMUL_MIKTAR set Sarf = Sarf - [Çimlenme Çöp] FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR WHERE Sarf<0 AND GRUPKODU = 5 \r\n" +


            "UPDATE YARIMAMUL_MIKTAR set [Çimlenme Çöp]= [Çimlenme Çöp] - DSSTOK   FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] YARIMAMUL_MIKTAR WHERE  (Sarf<0 AND GRUPKODU=5 and DSSTOK<0  ) \r\n" +


            //"UPDATE  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET Üretim = 0,SARF = 0 WHERE GRUPKODU IN(5) and FIDETIP ='A' AND BRANCH =0  \r\n" +
            //"UPDATE  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET SARF = 0 WHERE GRUPKODU IN(4) AND BRANCH=0  \r\n" + 
            //"UPDATE  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET SARF = 0 WHERE GRUPKODU IN(5) AND BRANCH=0 AND  ITEMREF IN(14731,1"+firmno+"66) \r\n" + 
            //"DELETE FROM  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "]  where GRUPKODU   IN (3,4) and BRANCH=0  and STGRPCODE LIKE '%ANAÇ%' AND FIDETIP='A' \r\n" +
            // " UPDATE[ML_"+firmno+"_02_YARIMAMUL_MIKTAR_" + DONEM + "] SET SARF = 0 where GRUPKODU = 3  and BRANCH = 0 AND ITEMREF   IN \r\n" +
            //  "( \r\n" +
            //  "SELECT IC.ITEMREF FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] IC where GRUPKODU = 4  and BRANCH = 0 AND Stok = 0 \r\n" +
            //  ")" + 
            //  "update[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] set Sarf = 0,Üretim=0 where GRUPKODU = 4  and BRANCH = 0 AND Stok = 0 \r\n" +   
            //  "UPDATE[ML_"+firmno+"_02_YARIMAMUL_MIKTAR_" + DONEM + "] SET SARF = 0 where GRUPKODU = 3  and BRANCH = 0 AND ITEMREF   IN \r\n" +
            //  "( \r\n" +
            //  "SELECT IC.ITEMREF FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] IC where GRUPKODU = 4  and BRANCH = 0 AND [Ekim No] = 114067 \r\n" +
            //  ")" + 
            //  "update[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] set Sarf = 0,Üretim=0 where GRUPKODU = 4  and BRANCH = 0 AND [Ekim No] =114067  \r\n" + 
            //  //100911 
            //  "DELETE FROM  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "]  where GRUPKODU   IN (3,4) and BRANCH=0  and STGRPCODE LIKE '%ANAÇ%' AND FIDETIP='A' \r\n" +
            //
            //"UPDATE  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET Üretim = 0,SARF = 0 WHERE GRUPKODU IN(5,4) and FIDETIP ='A' and (BRANCH = 50  OR (BRANCH =0 AND (ITEMREF IN (148700,40941) )))   \r\n" +

            // "UPDATE  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET SARF = 0 WHERE GRUPKODU IN(3)  and (BRANCH = 50  OR (BRANCH =0 AND (ITEMREF IN (148700,40941) ) ))  \r\n" +


            //"UPDATE[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET SARF = 0 where GRUPKODU = 3  and BRANCH = 0 AND ITEMREF   IN \r\n" +
            //"( \r\n" +
            //"SELECT IC.ITEMREF FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] IC where GRUPKODU = 4  and BRANCH = 0 AND Stok = 0 \r\n" +
            //")" +

            // "UPDATE  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] SET [Çimlenme Çöp]=0,Satış=0,Çöp=0 \r\n" +

            "UPDATE       [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "]   SET Satış = 0 WHERE Stok =0 and [Üretim] =0  AND  [Çimlenme Çöp]>0  \r\n" +

            "DELETE FROM  [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] WHERE Stok= 0 AND Üretim = 0 AND Sarf = 0  AND [Çimlenme Çöp]= 0 AND Çöp = 0 AND Transfer = 0 AND Satış = 0 AND DsStok = 0  \r\n";
           
          //  "UPDATE OPERASYON SET[Ünite Kodu] = LEFT([Ünite Kodu],3) from [ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + DONEM + "] OPERASYON WHERE \r\n" +
          //"LEFT([Ünite Kodu],3) IN \r\n" +
          //"( \r\n" +
          //"SELECT LEFT(IC.[Ünite Kodu],3) FROM[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + DONEM + "] IC  \r\n" +
          //") \r\n" +
          //"SELECT* INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + DONEM + "] FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + DONEM + "] \r\n" +
          //"DELETE FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + DONEM + "] \r\n" +
          //"INSERT INTO[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + DONEM + "] \r\n" +
          //"( \r\n" +
          //"[Ünite Kodu],[Kategori Kodu], Tutar,[Döviz Tutar] \r\n" +
          //") \r\n" +
          //"SELECT[Ünite Kodu],[Kategori Kodu],SUM(Tutar),SUM([Döviz Tutar]) FROM[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + DONEM + "] GROUP BY[Ünite Kodu],[Kategori Kodu] \r\n";




            return _select;
        }


            public static string AylikFideMaliyet(string sart, int periodref, string DONEM)
         {
             string _select = "SELECT * from ["+Sqltext.logodatabase+"].[dbo].[tFT_"+firmno+"_AYLIKFIDEMALIYET](GETDATE()) where 1=1 " + sart + " \r\n";
             return _select;
         }

         public static string MaliyetHesapKontrol(string sart, int periodref, string period,string versiyon)
         {
             string _select =
            "SELECT SUM(MIKTAR) AS MIKTAR,TRCODE,SUM(TUTAR) AS TUTAR,ITEMS.CODE as URUNKODU,ITEMS.NAME as URUNADI ,case   TRCODE when  -1 then 'Operasyon Maliyet' when 0 then 'Dönem Başı' when 7 THEN  'Satış' when 50 then 'Envanter Giriş' when 12 then 'Üretime Sarf' else 'Diğer' END As [Satır Tipi],SERILOTN.CODE AS LOTNO  \r\n" +
            "FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] Nisan   \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS on ITEMS.LOGICALREF = Nisan.ITEMREF   \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_SERILOTN SERILOTN on SERILOTN.LOGICALREF = Nisan.LOTREF   \r\n" +
            "GROUP BY TRCODE,ITEMS.CODE,ITEMS.NAME ,SERILOTN.CODE \r\n";

             return _select;
         }

         public static string HammaddeUretimeSarf(string sart, string period,string versiyon)
         {
             
             string _select =
             "select [Kalem Kodu],[Kalem Adı],REPLACE( (SUM(ISNULL(Miktar,0))),'.',',') as Miktar,Lot,REPLACE( (SUM(ISNULL(Tutar,0))),'.',',') as Tutar from ( \r\n" +
             "select ITEMS.CODE AS [Kalem Kodu],ITEMS.NAME AS [Kalem Adı] , MIKTAR  as Miktar,Lot =(SELECT NAME FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_SERILOTN SERILOTN WHERE LOGICALREF = LOTREF), \r\n" +
             "Tutar =(SELECT SUM(ISNULL(TUTAR,0)) FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI='D010' and MALIYETHESAPREF=MALIYET.LOGICAREF) \r\n" +
             "FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "]  MALIYET \r\n" +
             "left JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYET.ITEMREF	 \r\n" +

             "WHERE TRCODE =12 AND ISNULL( EKIMNO,0)=0)v \r\n" +
             "GROUP BY  [Kalem Kodu],[Kalem Adı],Lot \r\n";
             return _select;
         
         }

        public static string DurusRaporu(string sart, string period,string versiyon)
        {
            //"SELECT EMCENTER.CODE,EMCENTER.DEFINITION_ FROM LG_"+firmno+"_EMCENTER  EMCENTER WHERE ACTIVE = 0 AND ( ( CODE LIKE '%A3%') AND CODE NOT IN \r\n" +
            //"( \r\n" +
            //"SELECT UNITEKODU FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] WHERE  UNITEKODU IS NOT NULL \r\n" +
            //") ) OR ( ( CODE LIKE '%B3%') AND CODE NOT IN \r\n" +
            //"( \r\n" +
            //"SELECT UNITEKODU FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] WHERE  UNITEKODU IS NOT NULL \r\n" +
            //") ) \r\n";

            string _select =

            //"SELECT CASE  ACTIVE WHEN 0 THEN 'Aktif' WHEN 1 THEN 'Devre Dışı' END as ACTIVE, EMCENTER.CODE,EMCENTER.DEFINITION_,(select SUM(TUTAR) from [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + period + "] WHERE [Kaynak Ünite Kodu]  = EMCENTER.CODE AND TUR =( SELECT MAX(TUR) FROM[ML_"+firmno+"_MALIYETDAGITIMGECICI_" + period + "]   ))  AS TUTAR FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER \r\n" +
            //"EMCENTER WHERE(((CODE LIKE '%A3%') AND CODE NOT IN \r\n" +
            //"( \r\n" +
            //"SELECT UNITEKODU FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] WHERE  UNITEKODU IS NOT NULL \r\n" +
            //") ) OR((CODE LIKE '%B3%') AND CODE NOT IN  ( \r\n" +
            //"SELECT UNITEKODU FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] WHERE  UNITEKODU IS NOT NULL \r\n" +
            //") ) ) \r\n" +
            //"and CODE IN( \r\n" +
            //"select[Ünite Kodu] from [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_OPERASYON_" + period + "]  \r\n" +
            //") \r\n";
             
            _select = "SELECT EMCENTER.CODE,EMCENTER.DEFINITION_,  CASE  ACTIVE WHEN 0 THEN 'Aktif' WHEN 1 THEN 'Devre Dışı' END as ACTIVE,  SUM([Tutar]) *-1 as TUTAR \r\n" +
            "FROM [ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + period + "]   LEFT JOIN   GOLDSON.DBO.LG_"+firmno+"_EMCENTER  EMCENTER ON EMCENTER.CODE =[Ünite Kodu]  WHERE [Ünite Kodu] NOT IN(SELECT DISTINCT UNITEKODU FROM [dbo].[ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE TRCODE = -1 )   AND [Ünite Kodu] NOT LIKE '%A4%' AND [Ünite Kodu] NOT LIKE '%B4%'  AND [Ünite Kodu] NOT LIKE '%A5%'   AND [Ünite Kodu] NOT LIKE '%B5%' \r\n" +
            "GROUP BY[Ünite Kodu],EMCENTER.CODE,EMCENTER.DEFINITION_,EMCENTER.ACTIVE HAVING SUM([Tutar])>1 \r\n";
             
            return _select;
        }


        public static string DonemSonuRaporu(string sart, string period,string versiyon,string dinamiksutun,string dinamikfiltre, string dinamikgrup)
        {
            //MALIYETIC.SAFHA = MALIYET.SAFHA
            string _select = "SELECT  '" + period + "' AS[DÖNEM],REPLACE(REPLACE([ÜRÜN ADI], char(10), ''),char(13), '') AS[ÜRÜN ADI],[ÜRÜN KODU],FITAP_H.DBO.F([ÜRÜN KODU]) AS TOHUM,[ÜRÜN GRUBU]," + dinamiksutun+ "LOTNO,EKIMNO,CASE WHEN BRANCH =0 THEN 'Merkez' ELSE 'Adana' END AS İŞYERİ, ROUND( Sum(DONEMSONUMIKTAR) ,2)  AS DONEMSONUMIKTAR, ROUND( Sum(DONEMSONUTUTAR),2) AS DONEMSONUTUTAR,ROUND( Sum(DONEMSONUTUTAR / NULLIF( DONEMSONUMIKTAR ,0)),2) AS BIRIMMALIYET, Sum(D010)     AS D010,      SUM([D010 Tohum]) AS[D010 Tohum],ROUND( Sum([D010 Tohum] / NULLIF( DONEMSONUMIKTAR ,0)),2) AS [Tohum Birim Maliyet], \r\n" +
            "Sum(D012)     AS [D012] , \r\n" +
            "Sum(D013)     AS [D013], \r\n" +
            "Sum(D100)     AS [D100 - değişken işçilik], \r\n" +
            "Sum(D200)     AS [D200 - değişken elektrik], \r\n" +
            "Sum(D300)     AS [D300 - değişken yakıt], \r\n" +
            "Sum(D610)     AS [D610 - değişken personel diğer], \r\n" +
            "Sum(D640)     AS [D640 - değişken endirekt malz.], \r\n" +
            "Sum(S100)     AS [S100 - sabit işçilik], \r\n" +
            "Sum(S200)     AS [S200 - sabit elektrik], \r\n" +
            "Sum(S300)     AS [S300 - sabit yakıt], \r\n" +
            "Sum(S400)     AS [S400 - sabit diğer], \r\n" +
            "Sum(S500)     AS [S500 - sabit bakım - onarım], \r\n" +
            "Sum(S600)     AS [S600 - sabit amortisman], \r\n" +
            "Sum(S610)     AS [S610 - sabit personel diğer], \r\n" +
            "Sum(S620)     AS [S620 - sabit sigortalar] \r\n" +
            "FROM \r\n" +
            "( \r\n" +
            "SELECT [ÜRÜN ADI], [ÜRÜN KODU], [ÜRÜN GRUBU], LOTNO, EKIMNO, "+dinamiksutun+" BRANCH, SUM(ISNULL(DONEMSONUMIKTAR,0)) AS DONEMSONUMIKTAR, SUM(D010) + SUM(D012) + SUM(D013) \r\n" +
            "+ SUM(D100) \r\n" +
           
            "+ SUM(D200) \r\n" +
            "+ SUM(D300) \r\n" +
            "+ SUM(D610) \r\n" +
            "+ SUM(D640) \r\n" +
            "+ SUM(S100) \r\n" +
            "+ SUM(S200) \r\n" +
            "+ SUM(S300) \r\n" +
            "+ SUM(S400) \r\n" +
            "+ SUM(S500) \r\n" +
            "+ SUM(S600) \r\n" +
            "+ SUM(S610) \r\n" +
            "+ SUM(S620) AS DONEMSONUTUTAR, \r\n" +
            "SUM(D010) AS D010 \r\n" +
             ", SUM([D010 Tohum]) AS [D010 Tohum] \r\n" +
            ", SUM(D012) AS D012 \r\n" +
            ", SUM(D013) AS D013 \r\n" +
            ", SUM(D100) AS D100 \r\n" +
            ", SUM(D200) AS D200 \r\n" +
            ", SUM(D300) AS D300 \r\n" +
            ", SUM(D610) AS D610 \r\n" +
            ", SUM(D640) AS D640 \r\n" +
            ", SUM(S100) AS S100 \r\n" +
            ", SUM(S200) AS S200 \r\n" +
            ", SUM(S300) AS S300 \r\n" +
            ", SUM(S400) AS S400 \r\n" +
            ", SUM(S500) AS S500 \r\n" +
            ", SUM(S600) AS S600 \r\n" +
            ", SUM(S610) AS S610 \r\n" +
            ", SUM(S620) AS S620 \r\n" +
            " FROM( \r\n" +
            "SELECT ITEMREF, ITEMS.NAME   AS[ÜRÜN ADI], (SELECT  UNITEGRUP.DEFINITION_ FROM ML_" + Sqltext.firmno + "_UNITEGRUP  UNITEGRUP WHERE  UNITEGRUP.CODE = SAFHA) as SAFHA, ITEMS.CODE   AS[ÜRÜN KODU], UNITEKODU,BRANCH, ITEMS.SPECODE   AS[ÜRÜN GRUBU], LOTNO = (SELECT NAME FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_SERILOTN SERILOTN WHERE LOGICALREF = LOTREF), EKIMNO, MIKTAR AS DONEMSONUMIKTAR, CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(TUTAR) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period+ "] MALIYETIC WHERE 1=1 " + dinamikfiltre + "  AND   MALIYETIC.[UNITEKODU] = MALIYET.[UNITEKODU] AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE = 515) ELSE TUTAR END  AS DONEMSONUTUTAR \r\n" +
            ", D010 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D010' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ "   AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D010' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
           ", [D010 Tohum] = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D010' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC LEFT JOIN GOLDSON.DBO.LG_" + firmno + "_ITEMS ITEMSIC ON ITEMSIC.LOGICALREF = MALIYETIC.ITEMREF  WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]   AND  MALIYETIC.ACTLINE = MALIYET.ACTLINE AND      FITAP_H.DBO.F(ITEMSIC.CODE)='T'  AND MALIYETIC.TRCODE IN( " + 515 + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D010' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +

            ", D012 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D012' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ "   AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND  MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D012' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", D013 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D013' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND  MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D013' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", D100 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D100' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND  MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D100' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", D200 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D200' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND  MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D200' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", D300 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D300' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND  MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D300' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", D610 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D610' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND  MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D610' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", D640 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D640' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND  MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'D640' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", S100 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S100' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND  MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S100' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", S200 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S200' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND  MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S200' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", S300 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S300' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND  MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S300' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", S400 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S400' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND  MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S400' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", S500 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S500' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S500' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", S600 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S600' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S600' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", S610 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S610' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S610' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            ", S620 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S620' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETIC WHERE 1=1 "+dinamikfiltre+ " AND MALIYETIC.BRANCH = MALIYET.BRANCH AND MALIYETIC.EKIMNO =   MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE  AND MALIYETIC.SAFHA = MALIYET.SAFHA AND MALIYETIC.TRCODE = 515)) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_"+firmno+"_" + versiyon+"_MALIYETHESAP_KATEGORI_" + period+"] KATEGORI WHERE KATEGORI.KATEGORI = 'S620' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
            "FROM[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYET \r\n" +
            "left JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYET.ITEMREF \r\n" +
            "WHERE TRCODE IN(15) \r\n" +
            ")V GROUP BY[ÜRÜN ADI],[ÜRÜN KODU],LOTNO,EKIMNO,[ÜRÜN GRUBU]," + dinamikgrup + " BRANCH  \r\n" +
            ")A   where[ÜRÜN GRUBU] IS NOT NULL GROUP BY[ÜRÜN ADI],[ÜRÜN KODU],LOTNO,EKIMNO,[ÜRÜN GRUBU]," + dinamikgrup + " BRANCH";
            return _select;
        }

        public static string SatisMaliyetiRaporu(string sart, string period,string versiyon,string raportiphammadde, string raportipyarimamul)
        {
            //"SELECT  ITEMREF,'" + period + "' AS[DÖNEM],[ÜRÜN ADI],[ÜRÜN KODU],[ÜRÜN GRUBU],LOTNO,EKIMNO,CASE WHEN BRANCH=0 THEN 'Merkez' when BRANCH = 50 then 'Adana' end as İŞYERİ,ROUND( Sum(SATISMIKTAR) ,2)  AS SATISMIKTAR,ROUND(  Sum(SATISTUTAR),2)      AS SATISTUTAR,ROUND( Sum(SATISTUTAR) /NULLIF( Sum(SATISMIKTAR),0) ,2) AS SATISBIRIMMALIYET  ,  Sum(D010)     AS D010, \r\n" +
            //"Sum([D010 Tohum])     AS  [D010 Tohum] , \r\n" +
            //"Sum(D012)     AS [D012] , \r\n" +
            //"Sum(D013)     AS [D013], \r\n" +
            //"Sum(D100)     AS [D100 - değişken işçilik], \r\n" +
            //"Sum(D200)     AS [D200 - değişken elektrik], \r\n" +
            //"Sum(D300)     AS [D300 - değişken yakıt], \r\n" +
            //"Sum(D610)     AS [D610 - değişken personel diğer], \r\n" +
            //"Sum(D640)     AS [D640 - değişken endirekt malz.], \r\n" +
            //"Sum(S100)     AS [S100 - sabit işçilik], \r\n" +
            //"Sum(S200)     AS [S200 - sabit elektrik], \r\n" +
            //"Sum(S300)     AS [S300 - sabit yakıt], \r\n" +
            //"Sum(S400)     AS [S400 - sabit diğer], \r\n" +
            //"Sum(S500)     AS [S500 - sabit bakım - onarım], \r\n" +
            //"Sum(S600)     AS [S600 - sabit amortisman], \r\n" +
            //"Sum(S610)     AS [S610 - sabit personel diğer], \r\n" +
            //"Sum(S620)     AS [S620 - sabit sigortalar] \r\n" +
            //"FROM \r\n" +
            //"( \r\n" +
            string _select =
            "SELECT [ÜRÜN ADI], [ÜRÜN KODU], [ÜRÜN GRUBU], LOTNO, EKIMNO, SUM(ISNULL(SATISMIKTAR,0)) AS SATISMIKTAR, CASE WHEN BRANCH=0 THEN 'Merkez' when BRANCH = 50 then 'Adana' end as İŞYERİ, SUM(ISNULL(SATISTUTAR, 0)) AS SATISTUTAR \r\n" +
                ", SUM(D010) AS D010 \r\n" +
                ", SUM([D010 Tohum]) AS [D010 Tohum] \r\n" +
                ", SUM(D012) AS D012 \r\n" +
                ", SUM(D013) AS D013 \r\n" +
                ", SUM(D100) AS D100 \r\n" +
                ", SUM(D200) AS D200 \r\n" +
                ", SUM(D300) AS D300 \r\n" +
                ", SUM(D610) AS D610 \r\n" +
                ", SUM(D640) AS D640 \r\n" +
                ", SUM(S100) AS S100 \r\n" +
                ", SUM(S200) AS S200 \r\n" +
                ", SUM(S300) AS S300 \r\n" +
                ", SUM(S400) AS S400 \r\n" +
                ", SUM(S500) AS S500 \r\n" +
                ", SUM(S600) AS S600 \r\n" +
                ", SUM(S610) AS S610 \r\n" +
                ", SUM(S620) AS S620 \r\n" +
                "FROM( \r\n" +
                "SELECT  ITEMS.NAME  AS[ÜRÜN ADI], BRANCH, ITEMS.CODE   AS[ÜRÜN KODU], ITEMS.SPECODE   AS[ÜRÜN GRUBU], LOTNO = (SELECT NAME FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_SERILOTN SERILOTN WHERE LOGICALREF = LOTREF), EKIMNO, MIKTAR AS SATISMIKTAR, CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(TUTAR) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.BRANCH = MALIYET.BRANCH  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA] AND  MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + ")) ELSE TUTAR END  AS SATISTUTAR  \r\n" +
                ", D010 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D010' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND  MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D010' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", [D010 Tohum] = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D010' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC LEFT JOIN GOLDSON.DBO.LG_" + firmno + "_ITEMS ITEMSIC ON ITEMSIC.LOGICALREF = MALIYETIC.ITEMREF  WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]   AND  MALIYETIC.ACTLINE = MALIYET.ACTLINE AND      FITAP_H.DBO.F(ITEMSIC.CODE)='T'  AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D010' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +

                ", D012 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D012' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]   AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM [ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D012' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", D013 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D013' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D013' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", D100 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D100' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D100' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", D200 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D200' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D200' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", D300 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D300' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D300' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", D610 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D610' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D610' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", D640 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D640' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D640' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S100 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S100' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S100' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S200 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S200' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S200' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S300 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S300' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S300' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S400 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S400' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S400' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S500 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S500' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S500' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S600 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S600' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S600' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S610 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S610' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S610' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S620 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S620' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S620' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +

                "FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYET \r\n" +
                "left JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYET.ITEMREF \r\n" +
                "WHERE TRCODE IN(" + raportiphammadde + ") AND EKIMNO >0 \r\n" +
                ")V GROUP BY[ÜRÜN ADI],[ÜRÜN KODU],LOTNO,EKIMNO,[ÜRÜN GRUBU],BRANCH \r\n";
             //   ")A GROUP BY[ÜRÜN ADI],[ÜRÜN KODU],LOTNO,EKIMNO,[ÜRÜN GRUBU],BRANCH,ITEMREF";

               return _select;
        }

        public static string UretimMaliyetiRaporu(string sart, string period, string versiyon, string raportiphammadde, string raportipyarimamul)
        {
            string _select = "SELECT  ITEMREF,'" + period + "' AS[DÖNEM],[ÜRÜN ADI],[ÜRÜN KODU],[ÜRÜN GRUBU],LOTNO,EKIMNO,CASE WHEN BRANCH=0 THEN 'Merkez' when BRANCH = 50 then 'Adana' end as İŞYERİ,ROUND( Sum(SATISMIKTAR) ,2)  AS SATISMIKTAR,ROUND(  Sum(SATISTUTAR),2)      AS SATISTUTAR,ROUND( Sum(SATISTUTAR) /NULLIF( Sum(SATISMIKTAR),0) ,2) AS SATISBIRIMMALIYET  ,  Sum(D010)     AS D010, \r\n" +
            "Sum([D010 Tohum])     AS  [D010 Tohum] , \r\n" +
            "Sum(D012)     AS [D012] , \r\n" +
            "Sum(D013)     AS [D013], \r\n" +
            "Sum(D100)     AS [D100 - değişken işçilik], \r\n" +
            "Sum(D200)     AS [D200 - değişken elektrik], \r\n" +
            "Sum(D300)     AS [D300 - değişken yakıt], \r\n" +
            "Sum(D610)     AS [D610 - değişken personel diğer], \r\n" +
            "Sum(D640)     AS [D640 - değişken endirekt malz.], \r\n" +
            "Sum(S100)     AS [S100 - sabit işçilik], \r\n" +
            "Sum(S200)     AS [S200 - sabit elektrik], \r\n" +
            "Sum(S300)     AS [S300 - sabit yakıt], \r\n" +
            "Sum(S400)     AS [S400 - sabit diğer], \r\n" +
            "Sum(S500)     AS [S500 - sabit bakım - onarım], \r\n" +
            "Sum(S600)     AS [S600 - sabit amortisman], \r\n" +
            "Sum(S610)     AS [S610 - sabit personel diğer], \r\n" +
            "Sum(S620)     AS [S620 - sabit sigortalar] \r\n" +
            "FROM \r\n" +
            "( \r\n" +
            "SELECT ITEMREF,[ÜRÜN ADI], [ÜRÜN KODU], [ÜRÜN GRUBU], LOTNO, EKIMNO, SUM(ISNULL(SATISMIKTAR,0)) AS SATISMIKTAR, BRANCH, SUM(ISNULL(SATISTUTAR, 0)) AS SATISTUTAR \r\n" +
                ", SUM(D010) AS D010 \r\n" +
                ", SUM([D010 Tohum]) AS [D010 Tohum] \r\n" +
                ", SUM(D012) AS D012 \r\n" +
                ", SUM(D013) AS D013 \r\n" +
                ", SUM(D100) AS D100 \r\n" +
                ", SUM(D200) AS D200 \r\n" +
                ", SUM(D300) AS D300 \r\n" +
                ", SUM(D610) AS D610 \r\n" +
                ", SUM(D640) AS D640 \r\n" +
                ", SUM(S100) AS S100 \r\n" +
                ", SUM(S200) AS S200 \r\n" +
                ", SUM(S300) AS S300 \r\n" +
                ", SUM(S400) AS S400 \r\n" +
                ", SUM(S500) AS S500 \r\n" +
                ", SUM(S600) AS S600 \r\n" +
                ", SUM(S610) AS S610 \r\n" +
                ", SUM(S620) AS S620 \r\n" +
                "FROM( \r\n" +
                "SELECT ITEMREF, ITEMS.NAME  AS[ÜRÜN ADI], BRANCH, ITEMS.CODE   AS[ÜRÜN KODU], ITEMS.SPECODE   AS[ÜRÜN GRUBU], LOTNO = (SELECT NAME FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_01_SERILOTN SERILOTN WHERE LOGICALREF = LOTREF), EKIMNO, MIKTAR AS SATISMIKTAR, CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(TUTAR) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.BRANCH = MALIYET.BRANCH AND  MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + ")) ELSE TUTAR END  AS SATISTUTAR  \r\n" +
                ", D010 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D010' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND  MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D010' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", [D010 Tohum] = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D010' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC LEFT JOIN GOLDSON.DBO.LG_" + firmno + "_ITEMS ITEMSIC ON ITEMSIC.LOGICALREF = MALIYETIC.ITEMREF  WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]   AND  MALIYETIC.ACTLINE = MALIYET.ACTLINE AND      FITAP_H.DBO.F(ITEMSIC.CODE)='T'  AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D010' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +

                ", D012 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D012' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]   AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D012' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", D013 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D013' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D013' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", D100 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D100' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D100' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", D200 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D200' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D200' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", D300 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D300' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D300' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", D610 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D610' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D610' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", D640 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D640' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'D640' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S100 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S100' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S100' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S200 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S200' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S200' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S300 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S300' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S300' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S400 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S400' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S400' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S500 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S500' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S500' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S600 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S600' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S600' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S610 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S610' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S610' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +
                ", S620 = ISNULL(CASE WHEN ISNULL(EKIMNO, 0) > 0 THEN(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S620' AND MALIYETHESAPREF IN(SELECT MALIYETIC.LOGICAREF FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYETIC WHERE MALIYETIC.EKIMNO = MALIYET.EKIMNO AND MALIYETIC.[BRANCH] = MALIYET.[BRANCH]  AND MALIYETIC.[SAFHA] = MALIYET.[SAFHA]    AND MALIYETIC.ACTLINE = MALIYET.ACTLINE AND MALIYETIC.TRCODE IN( " + raportipyarimamul + "))) ELSE(SELECT SUM(ISNULL(TUTAR, 0)) FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] KATEGORI WHERE KATEGORI.KATEGORI = 'S620' AND  MALIYETHESAPREF IN(MALIYET.LOGICAREF)) END, 0) \r\n" +

                "FROM[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "] MALIYET \r\n" +
                "left JOIN " + Sqltext.logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYET.ITEMREF \r\n" +
                "WHERE TRCODE IN(" + raportiphammadde + ") \r\n" +
                ")V GROUP BY[ÜRÜN ADI],[ÜRÜN KODU],LOTNO,EKIMNO,[ÜRÜN GRUBU],BRANCH,ITEMREF \r\n" +
                ")A GROUP BY[ÜRÜN ADI],[ÜRÜN KODU],LOTNO,EKIMNO,[ÜRÜN GRUBU],BRANCH,ITEMREF";

            return _select;
        }
        public static string EnvanterGirisCikis(string sart, string period,string versiyon)
        {
            string _select =
            "select[Kalem Kodu],[Kalem Adı],REPLACE(Sum(Miktar),'.',',') as Miktar,EKIMNO as [Ekim No],REPLACE(Sum(Tutar),'.',',') as Tutar from( \r\n" +
            "SELECT EKIMNO, CASE WHEN  [Kalem Kodu] IS NULL THEN 'Operasyon Maliyeti' ELSE[Kalem Kodu] END AS[Kalem Kodu] , CASE WHEN  [Kalem Adı] IS NULL THEN 'Operasyon Maliyeti' ELSE[Kalem Adı] END AS[Kalem Adı], Miktar AS Miktar, Tutar AS Tutar from( \r\n" +
            "select EKIMNO, CASE WHEN ITEMREF = -1 THEN (SELECT CODE FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS WHERE ITEMS.LOGICALREF IN (SELECT MIN(ITEMREF) FROM "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = EKIMNO)) ELSE ITEMS.CODE END AS [Kalem Kodu], \r\n" +
            "CASE WHEN ITEMREF = -1 THEN (SELECT name FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS WHERE ITEMS.LOGICALREF IN (SELECT MIN(ITEMREF) FROM "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = EKIMNO)) ELSE ITEMS.name END AS [Kalem Adı] \r\n" +
            ", (  (SUM( CASE WHEN ITEMREF = 1 THEN 0 WHEN TRCODE = 514 THEN 0  ELSE MIKTAR END )  ))  AS Miktar, ((SUM(TUTAR)))  AS Tutar from[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+ period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF \r\n" +
            "WHERE TRCODE IN(50, 14, 514, 36)     AND ITEMREF <> 0 \r\n" +
            "GROUP BY ITEMS.CODE, ITEMS.NAME, EKIMNO, ITEMREF)v  \r\n" +
            ")v GROUP BY EKIMNO,[Kalem Kodu],[Kalem Adı] \r\n";

            return _select;

        }
           
         public static string DonemIciSarflar(string sart, int periodref)
         {
            
            //"SELECT  \r\n" +
            //"Tarih=STLINE.DATE_,  \r\n" +
            //"[Malzeme Kodu]=ITEMS.CODE,  \r\n" +
            //"[Malzeme Adı]=ITEMS.NAME,  \r\n" +
            //"Birim=UNITSETL.CODE,  \r\n" +
            //"Miktar=STLINE.AMOUNT*(UINFO2/UINFO1),  \r\n" +
            //"Tutar=STLINE.VATMATRAH,  \r\n" +
            //"Ünite=(SELECT CODE FROM LG_"+firmno+"_EMCENTER WHERE LOGICALREF=STLINE.CENTERREF),  \r\n" +
            //"Kebir=(SELECT CODE FROM LG_"+firmno+"_EMUHACC WHERE LOGICALREF=STLINE.ACCOUNTREF),  \r\n" +
            //"Usd=CASE WHEN STLINE.REPORTRATE=0  THEN 0 ELSE STLINE.VATMATRAH/STLINE.REPORTRATE END  \r\n" +


            //"FROM LG_"+firmno+"_01_STLINE STLINE   \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF  \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_UNITSETL UNITSETL ON UNITSETL.UNITSETREF=ITEMS.UNITSETREF AND LINENR=1  \r\n" +
            //"WHERE STLINE.TRCODE IN(12) AND STLINE.STFICHEREF<>0 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0  and STLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n";


            // string _select = " SELECT * , CEILING((TOTALACTAMOUNT *100)/ Miktar) AS ORAN FROM(SELECT  \r\n" +
            //"Tarih=STLINE.DATE_,  \r\n" +
            //"[Malzeme Kodu]=ITEMS.CODE,  \r\n" +
            //"[Malzeme Adı]=ITEMS.NAME,  \r\n" +
            //"Birim=UNITSETL.CODE,  \r\n" +
            //"Miktar=STLINE.AMOUNT*(STLINE.UINFO2/STLINE.UINFO1),  \r\n" +
            //"SEEDACT.ACTAMOUNT,  \r\n" +
            //"TOTALACTAMOUNT =(SELECT SUM(ISNULL(ACTAMOUNT,0))  "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDACT SEEDACT ON   SEEDACT.LOTREF = SERILOTN.LOGICALREF AND SEEDACT.ACTDATE BETWEEN (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ") AND SEEDACT.TRCODE =0 AND SEEDACT.IOCODE = 1 ),  \r\n" +
            //"Tutar=STLINE.VATMATRAH,  \r\n" +
            //"Ünite=(SELECT CODE FROM LG_"+firmno+"_EMCENTER WHERE LOGICALREF=STLINE.CENTERREF),  \r\n" +
            //"Kebir=(SELECT CODE FROM LG_"+firmno+"_EMUHACC WHERE LOGICALREF=STLINE.ACCOUNTREF),  \r\n" +
            //"Usd=CASE WHEN STLINE.REPORTRATE=0  THEN 0 ELSE STLINE.VATMATRAH/STLINE.REPORTRATE END,  \r\n" +
            //"SERILOTN.NAME AS LOT,  \r\n" +
            //"SEEDACT.PLANNO,   \r\n" +
            //""+fitapdatabase+".DBO.T( ITEMS.CODE,'') AS TOHUMTIPI  \r\n" +
            //"FROM LG_"+firmno+"_01_STLINE STLINE   \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF  \r\n" +
 
            //"LEFT JOIN LG_"+firmno+"_01_SERILOTN SERILOTN ON SERILOTN.ITEMREF =ITEMS.LOGICALREF  \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_UNITSETL UNITSETL ON UNITSETL.UNITSETREF=ITEMS.UNITSETREF AND UNITSETL.LINENR=1  \r\n" +
            //"LEFT JOIN "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDACT SEEDACT ON   SEEDACT.LOTREF = SERILOTN.LOGICALREF AND SEEDACT.ACTDATE BETWEEN (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ") AND SEEDACT.TRCODE =0 AND SEEDACT.IOCODE = 1       \r\n" +
           
            //"WHERE STLINE.TRCODE IN(12) AND STLINE.STFICHEREF<>0 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0   AND  STLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + "))    \r\n" +
            //" ORDER BY [Malzeme Adı]  \r\n";



            
            //"SELECT * , CEILING((TOTALACTAMOUNT *100)/ Miktar) AS ORAN FROM   \r\n" +
            //"(SELECT     \r\n" +
            //"Tarih=STLINE.DATE_,     \r\n" +
            //"[Malzeme Kodu]=ITEMS.CODE,     \r\n" +
            //"[Malzeme Adı]=ITEMS.NAME,     \r\n" +
            //"Birim=UNITSETL.CODE,     \r\n" +
            //"Miktar=STLINE.AMOUNT*(STLINE.UINFO2/STLINE.UINFO1),     \r\n" +
            //"SEEDACT.ACTAMOUNT,     \r\n" +
            //"TOTALACTAMOUNT =(SELECT SUM(ISNULL(ACTAMOUNT,0))  from "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDACT SEEDACT where    SEEDACT.LOTREF = SERILOTN.LOGICALREF AND SEEDACT.ACTDATE BETWEEN (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND SEEDACT.TRCODE =0 AND SEEDACT.IOCODE = 1 ),    \r\n" +
            //"Tutar=STLINE.VATMATRAH,     \r\n" +
            //"Ünite=(SELECT CODE FROM LG_"+firmno+"_EMCENTER WHERE LOGICALREF=STLINE.CENTERREF),     \r\n" +
            //"Kebir=(SELECT CODE FROM LG_"+firmno+"_EMUHACC WHERE LOGICALREF=STLINE.ACCOUNTREF),     \r\n" +
            //"Usd=CASE WHEN STLINE.REPORTRATE=0  THEN 0 ELSE STLINE.VATMATRAH/STLINE.REPORTRATE END,     \r\n" +
            //"SERILOTN.NAME AS LOT,     \r\n" +
            //"SEEDACT.PLANNO,      \r\n" +
            //""+fitapdatabase+".DBO.T( ITEMS.CODE,'') AS TOHUMTIPI    \r\n" +
            //"FROM LG_"+firmno+"_01_STLINE STLINE     \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF    \r\n" +
            //"LEFT JOIN LG_"+firmno+"_01_SERILOTN SERILOTN ON SERILOTN.ITEMREF =ITEMS.LOGICALREF     \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_UNITSETL UNITSETL ON UNITSETL.UNITSETREF=ITEMS.UNITSETREF AND UNITSETL.LINENR=1    \r\n" +
            //"LEFT JOIN "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDACT SEEDACT ON   SEEDACT.LOTREF = SERILOTN.LOGICALREF AND SEEDACT.ACTDATE BETWEEN (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND SEEDACT.TRCODE =0 AND SEEDACT.IOCODE = 1         \r\n" +
            //"WHERE STLINE.TRCODE IN(12) AND STLINE.STFICHEREF<>0 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0   AND  STLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1))    v order by [MALZEME ADI]   \r\n";
            //"   SELECT  \r\n" +
            //"ITEMS.LOGICALREF AS ITEMREF,     \r\n" +
            //"Tarih=STLINE.DATE_,      \r\n" +
            //"[Malzeme Kodu]=ITEMS.CODE,     \r\n" +
            //"[Malzeme Adı]=ITEMS.NAME,      \r\n" +
            //"Birim=UNITSETL.CODE,  \r\n" +
            //"STLINEAMOUNT =STLINE.AMOUNT*(STLINE.UINFO2/STLINE.UINFO1),    \r\n" +
            //"Miktar=0,       \r\n" +
 
            //"Tutar=STLINE.VATMATRAH,  \r\n" +
            //"Ünite=(SELECT CODE FROM LG_"+firmno+"_EMCENTER WHERE LOGICALREF=STLINE.CENTERREF),      \r\n" +
            //"Kebir=(SELECT CODE FROM LG_"+firmno+"_EMUHACC WHERE LOGICALREF=STLINE.ACCOUNTREF),     \r\n" +
            //"Usd=CASE WHEN STLINE.REPORTRATE=0  THEN 0 ELSE STLINE.VATMATRAH/STLINE.REPORTRATE END,    \r\n" +
            //"   LOTNO='',  \r\n" +
            //"TohumToplam =0, \r\n" +
            //"    TohumEkimNo=0, \r\n" + 
            //"'' AS TOHUMTIPI,  \r\n" +
            //"SEEDITEMREF=0,PLANNO=0,LOTNO='',ACTAMOUNT=0,  \r\n" +
            // "ORAN=0    \r\n" +
            //"FROM LG_"+firmno+"_01_STLINE STLINE       \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF      \r\n" +

            //"LEFT OUTER JOIN LG_"+firmno+"_UNITSETL UNITSETL ON UNITSETL.UNITSETREF=ITEMS.UNITSETREF AND UNITSETL.LINENR=1     \r\n" +

            //"WHERE STLINE.TRCODE IN(12) AND STLINE.STFICHEREF<>0 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0   AND  STLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND "+fitapdatabase+".DBO.F( ITEMS.CODE ) <>'T'  \r\n" +
            //"UNION ALL   \r\n" +

            //"    SELECT *,ORAN =(TohumToplam*100)/STLINEAMOUNT FROM (  \r\n" +
            //"    SELECT     \r\n" +
            //"    ITEMREF,  \r\n" +
            //"    Tarih,    \r\n" +

            //"    [Malzeme Kodu],      \r\n" +
            //"    [Malzeme Adı],      \r\n" +
            //"    Birim,    \r\n" +
            //"    STLINEAMOUNT,   \r\n" +
            //"    SUM(Miktar) AS Miktar, \r\n" +
            //"    MAX(Tutar) as Tutar,      \r\n" +
            //"    Ünite,      \r\n" +
            //"    Kebir,      \r\n" +
            //"    MAX(Usd) as  Usd, \r\n" +
            //"    LOTNO, \r\n" +
            //"    TOHUMTIPI    \r\n" +
            //"     from ( \r\n" +
            //"    SELECT      \r\n" +
            //"    ITEMREF= ITEMS.LOGICALREF,  \r\n" +
            //"    Tarih=STLINE.DATE_,  \r\n" +

            //"    [Malzeme Kodu]=ITEMS.CODE,   \r\n" +
            //"    [Malzeme Adı]=ITEMS.NAME,      \r\n" +
            //"    Birim=UNITSETL.CODE,     \r\n" +
            //"     STLINEAMOUNT = STLINE.AMOUNT*(STLINE.UINFO2/STLINE.UINFO1),  \r\n" +
            //"    Miktar=SLTRANS.AMOUNT*(SLTRANS.UINFO2/SLTRANS.UINFO1),  \r\n" +
            //"    Tutar=STLINE.VATMATRAH,      \r\n" +
            //"    Ünite=(SELECT CODE FROM LG_"+firmno+"_EMCENTER WHERE LOGICALREF=STLINE.CENTERREF),      \r\n" +
            //"    Kebir=(SELECT CODE FROM LG_"+firmno+"_EMUHACC WHERE LOGICALREF=STLINE.ACCOUNTREF),      \r\n" +
            //"    Usd=CASE WHEN STLINE.REPORTRATE=0  THEN 0 ELSE STLINE.VATMATRAH/STLINE.REPORTRATE END,  \r\n" +
            //"    SERILOTN.NAME AS LOTNO,  \r\n" +
            //"    TohumToplam =FITAPVTOHUM.ACTAMOUNT, \r\n" +
            //"    TohumEkimNo =FITAPVTOHUM.PLANNO, \r\n" +
            //"    "+fitapdatabase+".DBO.T( ITEMS.CODE,'' ) AS TOHUMTIPI     \r\n" +
            //"    FROM LG_"+firmno+"_01_STLINE STLINE      \r\n" +
            //"    LEFT OUTER JOIN LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF   \r\n" +
            //"    LEFT JOIN LG_"+firmno+"_01_SLTRANS SLTRANS ON SLTRANS.STTRANSREF = STLINE.LOGICALREF   \r\n" +
            //"    LEFT JOIN LG_"+firmno+"_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = SLTRANS.SLREF  \r\n" +
            //"    LEFT OUTER JOIN LG_"+firmno+"_UNITSETL UNITSETL ON UNITSETL.UNITSETREF=ITEMS.UNITSETREF AND UNITSETL.LINENR=1     \r\n" +
            //"    WHERE STLINE.TRCODE IN(12) AND STLINE.STFICHEREF<>0 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0   AND  STLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND "+fitapdatabase+".DBO.F( ITEMS.CODE ) ='T'  \r\n" +
            //"    )V0 group  by Tarih, [Malzeme Kodu],[Malzeme Adı],Birim, Tutar,Ünite, Kebir,Usd,LOTNO,TOHUMTIPI ,STLINEAMOUNT,ITEMREF  \r\n" +
            //"    )V1 LEFT JOIN   \r\n" +
            //"    (SELECT SEEDITEMREF,PLANNO,LOTNO = (SELECT NAME FROM LG_"+firmno+"_01_SERILOTN WHERE LOGICALREF = LOTREF),SUM(ACTAMOUNT) AS ACTAMOUNT FROM "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDACT WHERE TRCODE =0 AND IOCODE = 1 AND   \r\n" +
            //"    ACTDATE BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1)  \r\n" +
            //"    GROUP BY PLANNO,LOTREF,SEEDITEMREF ) FITAPV ON FITAPV.LOTNO = V1.LOTNO AND FITAPV.SEEDITEMREF = V1.ITEMREF    \r\n" +
            //"    (SELECT SEEDITEMREF,PLANNO,LOTNO = (SELECT NAME FROM LG_"+firmno+"_01_SERILOTN WHERE LOGICALREF = LOTREF),SUM(ACTAMOUNT) AS ACTAMOUNT FROM "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDACT WHERE TRCODE =0 AND IOCODE = 1 AND   \r\n" +
            //"    ACTDATE BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1)  \r\n" +
            //"    GROUP BY PLANNO,LOTREF,SEEDITEMREF ) FITAPVTOHUM ON FITAPVTOHUM.SEEDITEMREF = V1.ITEMREF       ORDER BY [Malzeme Adı]  \r\n";


             string _select =
            "    Select    \r\n" +
            "Tarih,      \r\n" +
            "[Malzeme Kodu],    \r\n" +
            "[Malzeme Adı],     \r\n" +
            "Birim,   \r\n" +
            "LotNo = LOTNO,   \r\n" +
            "EkimNo = PLANNO ,  \r\n" +
            "Miktar,     \r\n" +
            "ToplamEkilenTohum = TOPLAMTOHUM,  \r\n" +
            "Oran,  \r\n" +
            "LotSarfMiktar,   \r\n" +
            "EkilenLot = ACTAMOUNT,  \r\n" +
            "LotOran =TOHUMORAN,  \r\n" +
            "Tutar,      \r\n" +
            "Ünite,        \r\n" +
            "Kebir,        \r\n" +
            "Usd as  Usd,   \r\n" +

            "TOHUMTIPI  \r\n" +



            "from(  \r\n" +
            "SELECT *,ORAN =(TOPLAMTOHUM*100)/Miktar,TOHUMORAN = (TOTALACTAMOUNT*100)/Miktar FROM (     \r\n" +
            "SELECT       \r\n" +
            "ITEMREF,   \r\n" +
            "Tarih,     \r\n" +
            "[Malzeme Kodu],   \r\n" +
            "[Malzeme Adı],       \r\n" +
            "Birim,     \r\n" +
            "Miktar AS Miktar,    \r\n" +
            "SUM(LotSarfMiktar) AS LotSarfMiktar,  \r\n" +
            "MAX(Tutar) as Tutar,       \r\n" +
            "Ünite,       \r\n" +
            "Kebir,       \r\n" +
            "MAX(Usd) as  Usd,  \r\n" +
            "LOTNO,  \r\n" +
            "TOHUMTIPI, \r\n" +
            "MAX(TOPLAMTOHUM) AS TOPLAMTOHUM  \r\n" +
            "from (  \r\n" +
            "SELECT       \r\n" +
            "ITEMREF= ITEMS.LOGICALREF,   \r\n" +
            "Tarih=STLINE.DATE_,   \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE,   \r\n" +
            "[Malzeme Adı]=ITEMS.NAME,       \r\n" +
            "Birim=UNITSETL.CODE,      \r\n" +
            "Miktar = STLINE.AMOUNT*(STLINE.UINFO2/STLINE.UINFO1),    \r\n" +
            "LotSarfMiktar=SLTRANS.AMOUNT*(SLTRANS.UINFO2/SLTRANS.UINFO1),   \r\n" +
            "Tutar=STLINE.VATMATRAH,       \r\n" +
            "Ünite=(SELECT CODE FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER WHERE LOGICALREF=STLINE.CENTERREF),     \r\n" +
            "Kebir=(SELECT CODE FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMUHACC WHERE LOGICALREF=STLINE.ACCOUNTREF),      \r\n" +
            "Usd=CASE WHEN STLINE.REPORTRATE=0  THEN 0 ELSE STLINE.VATMATRAH/STLINE.REPORTRATE END,   \r\n" +
            "SERILOTN.NAME AS LOTNO,   \r\n" +
            ""+fitapdatabase+".DBO.T( ITEMS.CODE,'' ) AS TOHUMTIPI  ,  \r\n" +
            "TOPLAMTOHUM =(SELECT SUM(ACTAMOUNT) AS ACTAMOUNT FROM "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDACT WHERE TRCODE =0 AND IOCODE = 1 AND    \r\n" +
            "ACTDATE BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND SEEDITEMREF = ITEMS.LOGICALREF )      \r\n" +
            "FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_STLINE STLINE       \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF     \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_SLTRANS SLTRANS ON SLTRANS.STTRANSREF = STLINE.LOGICALREF     \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = SLTRANS.SLREF    \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_UNITSETL UNITSETL ON UNITSETL.UNITSETREF=ITEMS.UNITSETREF AND UNITSETL.LINENR=1      \r\n" +
            "WHERE STLINE.TRCODE IN(12) AND STLINE.STFICHEREF<>0 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0   AND  STLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND "+fitapdatabase+".DBO.F( ITEMS.CODE ) ='T'    \r\n" +
            ")V0 group  by Tarih, [Malzeme Kodu],[Malzeme Adı],Birim, Tutar,Ünite, Kebir,Usd,LOTNO,TOHUMTIPI ,Miktar,ITEMREF    \r\n" +
            ")V1 LEFT JOIN     \r\n" +
            "(SELECT SEEDITEMREF AS SEEDITEMREF2,PLANNO,LOTNO2 = (SELECT NAME FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_SERILOTN WHERE LOGICALREF = LOTREF),SUM(ACTAMOUNT) AS ACTAMOUNT FROM "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDACT WHERE TRCODE =0 AND IOCODE = 1 AND     \r\n" +
            "ACTDATE BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1)    \r\n" +
            "GROUP BY PLANNO,LOTREF,SEEDITEMREF ) FITAPV ON FITAPV.LOTNO2 = V1.LOTNO AND FITAPV.SEEDITEMREF2 = V1.ITEMREF   \r\n" +
            "LEFT JOIN    \r\n" +
            "(select LOTNO1,SUM(TOTALACTAMOUNT) AS TOTALACTAMOUNT,SEEDITEMREF  from ( (SELECT LOTNO1 = (SELECT NAME FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_SERILOTN WHERE LOGICALREF = LOTREF),SEEDITEMREF, ACTAMOUNT AS TOTALACTAMOUNT FROM "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDACT WHERE TRCODE =0 AND IOCODE = 1 AND    \r\n" +
            "ACTDATE BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = 1)    \r\n" +
            ") )vtoplam0  GROUP BY  SEEDITEMREF,LOTNO1 )FITAPVTOPLAM ON FITAPVTOPLAM.LOTNO1 = V1.LOTNO AND FITAPVTOPLAM.SEEDITEMREF = V1.ITEMREF  \r\n" +

            ")v3  ORDER BY [Malzeme Adı]    \r\n";





             return _select;
         }
         public static string FideMaliyetListe(string sart, int itemref, DateTime tarih,decimal miktar)
         {
            string yil = tarih.Year.ToString();

            // string _select = "  \r\n" +
            //"SELECT  \r\n" +
            //"[Malzeme Kodu]=ITEMS.CODE,  \r\n" +
            //"[Malzeme Açıklaması]=ITEMS.NAME,  \r\n" +
            //"Grup=ITEMS.STGRPCODE,  \r\n" +
            //"SEEDITEM.NAME AS [Ürün Adı],  \r\n" +
            //"[Birim Fiyat]= dbo.FF_"+firmno+"_SONALIS(ISNULL(STCOMPLN.STCREF,0)) ,  \r\n" +
            //"[Birim]='Adet',   \r\n" +
            //"[Miktar] = 1, \r\n" +
            //"[Toplam] = " + miktar.ToString() + "  *  dbo.FF_"+firmno+"_SONALIS(ISNULL(STCOMPLN.STCREF,0))    \r\n" +
            //"FROM LG_"+firmno+"_ITEMS ITEMS     \r\n" +
            //"LEFT JOIN  "+fitapdatabase+".DBO.FT_"+firmno+"_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF  \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_ITEMS SEEDITEM ON SEEDITEM.LOGICALREF=STCOMPLN.STCREF  \r\n" +
            //"where ITEMS.LOGICALREF =" + itemref + "   \r\n" +
            //"UNION ALL \r\n" +

            // "SELECT \r\n" +
            // "[Malzeme Kodu]=ITEMS.CODE, \r\n" +
            // "[Malzeme Açıklaması]=ITEMS.NAME, \r\n" +
            // "Grup=ITEMS.STGRPCODE, \r\n" +
            // "ITEMURUN.NAME AS [Ürün Adı], \r\n" +
            // "[Birim Fiyat]=  MIKTAR*DBO.FF_"+firmno+"_SONALIS (RECETE_DETAY.ITEMREF)  , \r\n" +
            // "[Birim]=UNITSETL.CODE,   \r\n" +
            // "[Miktar] =MIKTAR, \r\n" +
            // "[Toplam] = " + miktar.ToString() + "  * MIKTAR* DBO.FF_"+firmno+"_SONALIS (RECETE_DETAY.ITEMREF)   \r\n" +
            // "FROM LG_"+firmno+"_ITEMS ITEMS    \r\n" +
            // "LEFT OUTER JOIN ML_"+firmno+"_RECETE RECETE ON RECETE.SPECODE=ITEMS.STGRPCODE AND " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " > (" + tarih.Year + "+YIL1)*10000+AY1*100+GUN1 AND  " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " <(" + tarih.Year + "+YIL2)*10000+AY2*100+GUN2 \r\n" +
            // "LEFT JOIN ML_"+firmno+"_RECETE_DETAY RECETE_DETAY ON RECETE_DETAY.RECETEREF = RECETE.LOGICALREF  \r\n" +
            // "LEFT OUTER JOIN LG_"+firmno+"_ITEMS ITEMURUN ON ITEMURUN.LOGICALREF=RECETE_DETAY.ITEMREF \r\n" +
            // "LEFT OUTER JOIN LG_"+firmno+"_UNITSETL UNITSETL on UNITSETL.LOGICALREF = RECETE_DETAY.BIRIMREF \r\n" +
            // "LEFT JOIN  "+fitapdatabase+".DBO.FT_"+firmno+"_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF \r\n" +
            // "where ITEMS.LOGICALREF =" + itemref + " \r\n";
            string _select = "SELECT \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE, \r\n" +
            "[Malzeme Açıklaması]=ITEMS.NAME, \r\n" +
            "EkimNo=AYSONU.EKIMNO, \r\n" +
            "AYSONU.ROTA ,AYSONU.OPERASYON , \r\n" +
            "Grup=ITEMS.STGRPCODE, \r\n" +
            "SEEDITEMS.NAME AS [Ürün Adı], \r\n" +
            "YardımcıMadde=  MIKTAR*DBO.FF_"+firmno+"_SONALIS (STCOMPLN.STCREF) *TOPLAM ,\r\n" +
            "Tohum=dbo.FF_"+firmno+"_MALIYETLENDIRME_URUN(ISNULL(STCOMPLN.STCREF,0),TOPLAM,1)*TOPLAM,\r\n" +
            "AYSONU.TOPLAM \r\n" +
            "FROM AYSONU AYSONU \r\n" +
            "LEFT OUTER JOIN (SELECT ITEMREF,DOCODE FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_DISPLINE GROUP BY DOCODE,ITEMREF) TMP ON TMP.DOCODE=AYSONU.EKIMNO  \r\n" +

            "LEFT JOIN "+fitapdatabase+".DBO.FT_"+firmno+"_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = TMP.ITEMREF \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = TMP.ITEMREF \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS SEEDITEMS ON SEEDITEMS.LOGICALREF = STCOMPLN.STCREF \r\n" +
            "LEFT OUTER JOIN ML_"+firmno+"_RECETE_" + yil + " RECETE ON RECETE.SPECODE=ITEMS.STGRPCODE AND 20131015 > (2013+YIL1)*10000+AY1*100+GUN1 AND 20131015 <(2013+YIL2)*10000+AY2*100+GUN2 \r\n" +
            "LEFT JOIN ML_"+firmno+"_RECETE_DETAY_" + yil + " RECETE_DETAY ON RECETE_DETAY.RECETEREF = RECETE.LOGICALREF  \r\n" +
            "WHERE "+fitapdatabase+".DBO.F(ITEMS.CODE)='F' AND ITEMS.LOGICALREF =" + itemref + " \r\n" +


            "UNION ALL \r\n" +

            "SELECT \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE, \r\n" +
            "[Malzeme Açıklaması]=ITEMS.NAME, \r\n" +
            "EkimNo=AYSONU.EKIMNO, \r\n" +
            "AYSONU.ROTA ,AYSONU.OPERASYON , \r\n" +
            "Grup=ITEMS.STGRPCODE, \r\n" +
            "ITEMURUN.NAME AS [Ürün Adı], \r\n" +
            "YardımcıMadde=  MIKTAR*DBO.FF_"+firmno+"_SONALIS (RECETE_DETAY.ITEMREF) *TOPLAM , \r\n" +
            "Tohum=dbo.FF_"+firmno+"_MALIYETLENDIRME_URUN(ISNULL(RECETE_DETAY.ITEMREF,0),TOPLAM,1)*TOPLAM, \r\n" +
            "AYSONU.TOPLAM \r\n" +
            "FROM AYSONU AYSONU \r\n" +
            "LEFT OUTER JOIN (SELECT ITEMREF,DOCODE FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_DISPLINE GROUP BY DOCODE,ITEMREF) TMP ON TMP.DOCODE=AYSONU.EKIMNO  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF=TMP.ITEMREF \r\n" +
            "LEFT OUTER JOIN ML_"+firmno+"_RECETE_" + yil + " RECETE ON RECETE.SPECODE=ITEMS.STGRPCODE and " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " > (" + tarih.Year + "+YIL1)*10000+AY1*100+GUN1 AND  " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " <(" + tarih.Year + "+YIL2)*10000+AY2*100+GUN2 \r\n" +
            "LEFT JOIN ML_"+firmno+"_RECETE_DETAY_" + yil + " RECETE_DETAY ON RECETE_DETAY.RECETEREF = RECETE.LOGICALREF  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMURUN ON ITEMURUN.LOGICALREF=RECETE_DETAY.ITEMREF \r\n" +
            "where  ITEMS.LOGICALREF =" + itemref + " ";

            return _select;
         }
         public static string FideMaliyetListeAsili(string sart, int itemref,int ustitemref,int anacitemref, DateTime tarih, decimal miktar)
         {
            // Üst
            // Anaç
            //Aşı
            string yil = tarih.Year.ToString();
            string _select = "  \r\n" +
            "SELECT  \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE,  \r\n" +
            "[Malzeme Açıklaması]=ITEMS.NAME,  \r\n" +
            "Grup=ITEMS.STGRPCODE,  \r\n" +
            "SEEDITEM.NAME AS [Ürün Adı],  \r\n" +
            "[Birim Fiyat]= dbo.FF_"+firmno+"_SONALIS(ISNULL(STCOMPLN.STCREF,0)) ,  \r\n" +
            "[Miktar] = " + miktar + ", \r\n" +
            "[Toplam] = " + miktar.ToString() + "  *  dbo.FF_"+firmno+"_SONALIS(ISNULL(STCOMPLN.STCREF,0))    \r\n" +
            "FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS     \r\n" +
            "LEFT JOIN  "+fitapdatabase+".DBO.FT_"+firmno+"_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS SEEDITEM ON SEEDITEM.LOGICALREF=STCOMPLN.STCREF  \r\n" +
            "where ITEMS.LOGICALREF =" + ustitemref + "   \r\n" +
            "UNION ALL \r\n" +

            "SELECT \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE, \r\n" +
            "[Malzeme Açıklaması]=ITEMS.NAME, \r\n" +
            "Grup=ITEMS.STGRPCODE, \r\n" +
            "ITEMURUN.NAME AS [Ürün Adı], \r\n" +
            "[Birim Fiyat]=  MIKTAR*DBO.FF_"+firmno+"_SONALIS (RECETE_DETAY.ITEMREF) , \r\n" +
            "[Miktar] =MIKTAR, \r\n" +
            "[Toplam] = " + miktar.ToString() + "  * MIKTAR*DBO.FF_"+firmno+"_SONALIS (RECETE_DETAY.ITEMREF)  \r\n" +
            "FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS    \r\n" +
            "LEFT OUTER JOIN ML_"+firmno+"_RECETE_" + yil + " RECETE ON RECETE.SPECODE=ITEMS.STGRPCODE AND " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " > (" + tarih.Year + "+YIL1)*10000+AY1*100+GUN1 AND  " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " <(" + tarih.Year + "+YIL2)*10000+AY2*100+GUN2 \r\n" +
            "LEFT JOIN ML_"+firmno+"_RECETE_DETAY_" + yil + " RECETE_DETAY ON RECETE_DETAY.RECETEREF = RECETE.LOGICALREF  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMURUN ON ITEMURUN.LOGICALREF=RECETE_DETAY.ITEMREF \r\n" +
            "LEFT JOIN  "+fitapdatabase+".DBO.FT_"+firmno+"_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF \r\n" +
            "where ITEMS.LOGICALREF =" + ustitemref + " \r\n" +
            //anaç
            "UNION ALL \r\n" +
            "SELECT  \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE,  \r\n" +
            "[Malzeme Açıklaması]=ITEMS.NAME,  \r\n" +
            "Grup=ITEMS.STGRPCODE,  \r\n" +
            "SEEDITEM.NAME AS [Ürün Adı],  \r\n" +
            "[Birim Fiyat]= dbo.FF_"+firmno+"_SONALIS(ISNULL(STCOMPLN.STCREF,0)) ,  \r\n" +
            "[Miktar] = " + miktar + ", \r\n" +
            "[Toplam] = " + miktar.ToString() + "  *  dbo.FF_"+firmno+"_SONALIS(ISNULL(STCOMPLN.STCREF,0))    \r\n" +
            "FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS     \r\n" +
            "LEFT JOIN  "+fitapdatabase+".DBO.FT_"+firmno+"_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS SEEDITEM ON SEEDITEM.LOGICALREF=STCOMPLN.STCREF  \r\n" +
            "where ITEMS.LOGICALREF =" + anacitemref + "   \r\n" +
            "UNION ALL \r\n" +
            //anaç
            "SELECT \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE, \r\n" +
            "[Malzeme Açıklaması]=ITEMS.NAME, \r\n" +
            "Grup=ITEMS.STGRPCODE, \r\n" +
            "ITEMURUN.NAME AS [Ürün Adı], \r\n" +
            "[Birim Fiyat]=  MIKTAR*DBO.FF_"+firmno+"_SONALIS (RECETE_DETAY.ITEMREF)   , \r\n" +
            "[Miktar] = MIKTAR, \r\n" +
            "[Toplam] = " + miktar.ToString() + "  * MIKTAR*DBO.FF_"+firmno+"_SONALIS (RECETE_DETAY.ITEMREF)  \r\n" +
            "FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS    \r\n" +
            "LEFT OUTER JOIN ML_"+firmno+"_RECETE_" + yil + " RECETE ON RECETE.SPECODE=ITEMS.STGRPCODE AND " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " > (" + tarih.Year + "+YIL1)*10000+AY1*100+GUN1 AND  " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " <(" + tarih.Year + "+YIL2)*10000+AY2*100+GUN2 \r\n" +
            "LEFT JOIN ML_"+firmno+"_RECETE_DETAY_" + yil + " RECETE_DETAY ON RECETE_DETAY.RECETEREF = RECETE.LOGICALREF  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMURUN ON ITEMURUN.LOGICALREF=RECETE_DETAY.ITEMREF \r\n" +
            "LEFT JOIN  "+fitapdatabase+".DBO.FT_"+firmno+"_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF \r\n" +
            "where ITEMS.LOGICALREF =" + anacitemref + " \r\n" +
            "UNION ALL \r\n" +
            //Aşı Fide
            "SELECT  \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE,  \r\n" +
            "[Malzeme Açıklaması]=ITEMS.NAME,  \r\n" +
            "Grup=ITEMS.STGRPCODE,  \r\n" +
            "SEEDITEM.NAME AS [Ürün Adı],  \r\n" +
            "[Birim Fiyat]= NULL ,  \r\n" +
            "[Miktar] =NULL, \r\n" +
            "[Toplam] = NULL    \r\n" +
            "FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS     \r\n" +
            "LEFT JOIN  "+fitapdatabase+".DBO.FT_"+firmno+"_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS SEEDITEM ON SEEDITEM.LOGICALREF=STCOMPLN.STCREF  \r\n" +
            "where ITEMS.LOGICALREF =" + itemref + "   \r\n" +
            "UNION ALL \r\n" +

            "SELECT \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE, \r\n" +
            "[Malzeme Açıklaması]=ITEMS.NAME, \r\n" +
            "Grup=ITEMS.STGRPCODE, \r\n" +
            "ITEMURUN.NAME AS [Ürün Adı], \r\n" +
            "[Birim Fiyat]=  MIKTAR*DBO.FF_"+firmno+"_SONALIS (RECETE_DETAY.ITEMREF) , \r\n" +
            "[Miktar] = MIKTAR, \r\n" +
            "[Toplam] = " + miktar.ToString() + "  * MIKTAR*DBO.FF_"+firmno+"_SONALIS (RECETE_DETAY.ITEMREF)   \r\n" +
            "FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS    \r\n" +
            "LEFT OUTER JOIN ML_"+firmno+"_RECETE_" + yil + " RECETE ON RECETE.SPECODE=ITEMS.STGRPCODE AND " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " > (" + tarih.Year + "+YIL1)*10000+AY1*100+GUN1 AND  " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " <(" + tarih.Year + "+YIL2)*10000+AY2*100+GUN2 \r\n" +
            "LEFT JOIN ML_"+firmno+"_RECETE_DETAY_" + yil + " RECETE_DETAY ON RECETE_DETAY.RECETEREF = RECETE.LOGICALREF  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMURUN ON ITEMURUN.LOGICALREF=RECETE_DETAY.ITEMREF \r\n" +
  
            "where ITEMS.LOGICALREF =" + itemref + " \r\n";

             return _select;
         }
        public static string RecetesizGruplar(string sart )
        {
            string select = "";

            select = "SELECT STGRPCODE as GROUPNAME FROM   " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS WHERE STGRPCODE NOT IN  \r\n" +
            "(  \r\n" +
            "SELECT SPECODE FROM ML_"+firmno+"_RECETE_2019  \r\n" +

            ") AND "+fitapdatabase+".DBO.F(CODE) IN('F', 'A')  and ACTIVE =0 GROUP BY STGRPCODE  \r\n";
            return select;
        }

            public static string LookUpSorgu(string sart, string lookupAd)
         {
             string _select ="";
             switch (lookupAd)
            {
                case "Unite": _select = "SELECT LOGICALREF AS LOGICALREF,CODE AS KOD,DEFINITION_ AS AD FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER  where 1=1  AND  EMCENTER.ACTIVE =0 " + sart + " ORDER BY CODE"; break;
                case "Birim": _select = "SELECT LOGICALREF as LOGICALREF,KOD,AD FROM ML_"+firmno+"_BIRIM"; break;
                case "Period": _select = "SELECT LOGICALREF as LOGICALREF,KOD FROM ML_"+firmno+"_PERIOD WHERE AKTIF='1'"; break;
                case "Period2": _select = "SELECT LOGICALREF as LOGICALREF,KOD FROM ML_"+firmno+"_PERIOD WHERE AKTIF='1'"; break;
                case "AnaUniteTip": _select = "SELECT LOGICALREF as LOGICALREF,KOD,AD FROM ML_"+firmno+"_ANA_UNITE_TIP"; break;
                case "UniteTip": _select = "SELECT LOGICALREF as LOGICALREF,KOD,AD FROM ML_"+firmno+"_UNITE_TIP"; break;
                case "Depo": _select = " select LOGICALREF , KOD=CASE WHEN LEN(NR)=2 THEN  '0' + CAST(NR AS VARCHAR(3)) ELSE '00' + CAST(NR AS VARCHAR(3)) END , NAME AS AD  from [" + logodatabase + "].[dbo].L_CAPIWHOUSE WHERE FIRMNR =4 ORDER BY NR"; break;
                case "Katsayı": _select = " select LOGICALREF , KOD ,   AD  from ML_"+firmno+"_KATSAYI ORDER BY AD"; break;
                case "SabitHesTip": _select = "SELECT LOGICALREF,KOD,AD from  ML_"+firmno+"_SABIT_HESAP_TIP \r\n"; break;
                case "DegiskenHesTip": _select = "SELECT LOGICALREF ,KOD,AD from ML_"+firmno+"_DEGISKEN_HESAP_TIP \r\n"; break;
                case "RotaOperasyon": _select = "SELECT LOGICALREF,AD,KOD from ML_"+firmno+"_OPERASYON ORDER BY KOD \r\n"; break;
                case "Operasyon": _select = "SELECT LOGICALREF,AD from ML_"+firmno+"_OPERASYON ORDER BY AD \r\n"; break;
                case "Urun": _select = "SELECT LOGICALREF,NAME AS AD,CODE AS KOD from " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS   \r\n"; break;
                case "Urun2": _select = "SELECT LOGICALREF,NAME AS AD,CODE AS KOD from " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS WHERE CARDTYPE = 10 order by name \r\n"; break;
                case "Rota": _select = "SELECT LOGICALREF,AD from ML_"+firmno+"_ROTA  ORDER BY   AD \r\n"; break;
                case "UrunGrup": _select = " SELECT specodes.SPECODE as LOGICALREF, specodes.SPECODE as KOD,specodes.DEFINITION_  as AD FROM " + Sqltext.logodatabase + ".[dbo].LG_" + firmno+"_specodes specodes where CODETYPE=4 AND SPECODETYPE =0 ORDER BY   specodes.SPECODE \r\n"; break;
                case "Birim2": _select = " SELECT LOGICALREF, CODE AS KOD,CODE AS AD,UNITSETREF  FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_UNITSETL  \r\n"; break;
                case "HedefUnite": _select = " SELECT LOGICALREF, CODE AS KOD,DEFINITION_ AS AD  FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER   WHERE EMCENTER.ACTIVE =0 \r\n"; break;
                case "Unite2": _select = " SELECT LOGICALREF, CODE AS KOD,DEFINITION_ AS AD      FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER   WHERE EMCENTER.ACTIVE =0 \r\n"; break;
                case "Unite3": _select = " SELECT LOGICALREF, CODE AS KOD,DEFINITION_ AS AD      FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER   WHERE EMCENTER.ACTIVE =0 \r\n"; break;
                case "Unite5": _select = " SELECT LOGICALREF, CODE AS KOD,DEFINITION_ AS AD      FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER   WHERE EMCENTER.ACTIVE =0 AND EMCENTER.LOGICALREF NOT IN ( SELECT ISNULL(ICMAL.EMCENTERREF,0) FROM ML_"+firmno+"_ICMAL ICMAL \r\n" +
                "INNER JOIN ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIOD ON ICMAL_PERIOD.ICMALREF = ICMAL.LOGICALREF \r\n" +
                "INNER JOIN ML_"+firmno+"_ICMAL_PERIOD_DETAY PERIOD_DETAY ON ICMAL_PERIOD.LOGICALREF = PERIOD_DETAY.ICMALPERIODREF)\r\n"; break;

                case "GrupAd": _select = " SELECT LOGICALREF, CODE AS KOD,DEFINITION_ AS AD      FROM ML_"+firmno+"_UNITEGRUP UNITEGRUP \r\n"; break;
             }

             
             return _select;
         }
         public static string ReceteListe(string sart )
         {

             string _select = "SELECT  RECETE.LOGICALREF,specodes.SPECODE,specodes.DEFINITION_ ,ROTA.AD AS ROTAAD ,RECETE.AY1,RECETE.GUN1,RECETE.AY2,RECETE.GUN2,RECETE.CARPAN   FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_specodes specodes   \r\n" +
             "INNER JOIN ML_"+firmno+"_RECETE_2019 RECETE ON RECETE.SPECODE =specodes.SPECODE  \r\n"+
             "INNER JOIN ML_"+firmno+"_ROTA ROTA ON RECETE.ROTAREF =ROTA.LOGICALREF  \r\n" +
             "where CODETYPE=4 AND SPECODETYPE =0  ORDER BY specodes.SPECODE ";
         
             return _select;
         }
        public static string ReceteRaporu(string sart)
        { 
            string _select = "SELECT   specodes.SPECODE,specodes.DEFINITION_ ,ROTA.AD AS ROTA ,RECETE.AY1,RECETE.GUN1,RECETE.AY2,RECETE.GUN2,ITEMS.CODE AS URUNKODU,ITEMS.NAME AS URUNADI,BIRIM.CODE AS BIRIM,DETAY.MIKTAR,[dbo].[FF_"+firmno+"_SONALIS](ITEMS.LOGICALREF,DEFAULT) AS [SONALIS], [dbo].[FF_"+firmno+"_SON_ALIS_HAREKET_TARIHI](ITEMS.LOGICALREF)  AS SONALIS_TARIH  FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_specodes specodes   \r\n" +
            "INNER JOIN ML_"+firmno+"_RECETE_2019 RECETE ON RECETE.SPECODE =specodes.SPECODE  \r\n" +
            "INNER JOIN ML_"+firmno+"_ROTA ROTA ON RECETE.ROTAREF =ROTA.LOGICALREF  \r\n" +
            "INNER JOIN ML_"+firmno+"_RECETE_DETAY_2019 DETAY ON RECETE.LOGICALREF =DETAY.RECETEREF  \r\n" +
            "INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = DETAY.ITEMREF \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_UNITSETL BIRIM ON BIRIM.LOGICALREF = DETAY.BIRIMREF \r\n" +
            "where CODETYPE=4 AND SPECODETYPE =0  ORDER BY specodes.SPECODE "; 
            return _select;
        }
        public static string UniteGiderListe(string sart, int periodref)
         { 
            //  string _select = "select \r\n" +
            //"[Kaynak Ünite Kodu]=EMCENTER.CODE, \r\n" +
            //"[Kaynak Ünite Açıklaması]=EMCENTER.DEFINITION_ , \r\n" +
            //"[Kategori Kodu]=EMUHACC.SPECODE,\r\n" +
            //"[Kategori Adı]=(SELECT  DEFINITION_  FROM LG_"+firmno+"_specodes where CODETYPE=1 AND SPECODETYPE =35 AND SPECODE=EMUHACC.SPECODE),\r\n" +
            //"Tutar=SUM(ACCDISTDETLN.CREDEBNET ),\r\n" +
            //"[Tutar USD]=SUM(ACCDISTDETLN.REPORTNET),\r\n" +
            //"EMCENTERREF=EMCENTER.LOGICALREF,\r\n" +
            //"EMUHACCREF=EMUHACC.LOGICALREF, \r\n" +
            //"[Ünite Tipi]=EMCENTER.SPECODE,  \r\n" +
            //"[Başlangıç Ünite Kodu]=''  \r\n" +

            //"FROM LG_"+firmno+"_01_EMFLINE EMFLINE \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=EMFLINE.ACCOUNTREF \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_01_ACCDISTDETLN ACCDISTDETLN ON ACCDISTDETLN.PREVLINEREF =EMFLINE.LOGICALREF \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF=ACCDISTDETLN.CENTERREF \r\n" +

            //"WHERE EMFLINE.CANCELLED=0  and (EMCENTER.CODE ='A1A001'  )  AND ( EMUHACC.CODE LIKE '720%' OR EMUHACC.CODE LIKE '730%' ) AND EMFLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n" +


            //"GROUP BY EMCENTER.LOGICALREF,EMUHACC.SPECODE,EMUHACC.CODE,EMCENTER.CODE,EMCENTER.DEFINITION_,EMUHACC.LOGICALREF,EMCENTER.SPECODE   \r\n";

            //  return _select;


            // string _select = "select \r\n" +
            //"[Kaynak Ünite Kodu]=EMCENTER.CODE, \r\n" +
            //"[Kaynak Ünite Açıklaması]=EMCENTER.DEFINITION_ , \r\n" +
            //"[Kategori Kodu]=EMUHACC.SPECODE,\r\n" +
            //"[Kategori Adı]=(SELECT  DEFINITION_  FROM LG_"+firmno+"_specodes where CODETYPE=1 AND SPECODETYPE =35 AND SPECODE=EMUHACC.SPECODE),\r\n" +
            //"Tutar=SUM(ACCDISTDETLN.CREDEBNET ),\r\n" +
            //"[Tutar USD]=SUM(ACCDISTDETLN.REPORTNET),\r\n" +
            //"EMCENTERREF=EMCENTER.LOGICALREF,\r\n" +

            //"[Ünite Tipi]=EMCENTER.SPECODE,  \r\n" +
            //"[Başlangıç Ünite Kodu]=''  \r\n" +

            //"FROM LG_"+firmno+"_01_EMFLINE EMFLINE \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=EMFLINE.ACCOUNTREF \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_01_ACCDISTDETLN ACCDISTDETLN ON ACCDISTDETLN.PREVLINEREF =EMFLINE.LOGICALREF \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF=ACCDISTDETLN.CENTERREF \r\n" +

            //"WHERE EMFLINE.CANCELLED=0  and (EMCENTER.CODE ='A1A001'  )  AND ( EMUHACC.CODE LIKE '720%' OR EMUHACC.CODE LIKE '730%' ) AND EMFLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n" +


            //"GROUP BY EMCENTER.LOGICALREF,EMUHACC.SPECODE, EMCENTER.CODE,EMCENTER.DEFINITION_, EMCENTER.SPECODE   \r\n";


            //string _select = "select \r\n" +
            //"[Kaynak Ünite Kodu]=EMCENTER.CODE, \r\n" +
            //"[Kategori Kodu]=EMUHACC.SPECODE,\r\n" +
            //"Tutar=SUM(CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET),\r\n" +
            //"[Döviz Tutar]=SUM((CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET) / NULLIF(ACCDISTDETLN.REPORTRATE,0)),\r\n" +
            //"[Ünite Tipi]=EMCENTER.SPECODE,  \r\n" +
            //"[Başlangıç Ünite Kodu]='',  \r\n" +
            //"[Hedef Ünite Kodu]=''  \r\n" +
            //"FROM LG_"+firmno+"_01_EMFLINE EMFLINE \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=EMFLINE.ACCOUNTREF \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_01_ACCDISTDETLN ACCDISTDETLN ON ACCDISTDETLN.PREVLINEREF =EMFLINE.LOGICALREF \r\n" +
            //"LEFT OUTER JOIN LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF=ACCDISTDETLN.CENTERREF \r\n" +
            //"LEFT OUTER JOIN  LG_EXCHANGE_" + Sqltext.firmno + " EXCHANGE ON crtype = 1 and EDATE = EMFLINE.DOCDATE  \r\n" +
            //"WHERE EMFLINE.CANCELLED=0   AND ( EMUHACC.CODE LIKE '720%' OR EMUHACC.CODE LIKE '730%' ) AND EMFLINE.DOCDATE BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n" +


            //"GROUP BY EMCENTER.LOGICALREF,EMUHACC.SPECODE, EMCENTER.CODE,EMCENTER.DEFINITION_, EMCENTER.SPECODE   \r\n";
            //+'-'+ EMCENTER.DEFINITION_ 
            //EMCENTER.DEFINITION_,
            string _select = "select \r\n" +
             "[Kaynak Ünite Kodu]=EMCENTER.CODE , \r\n" +
             "[Kategori Kodu]=EMUHACC.SPECODE,\r\n" +
             "Tutar=SUM(CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET),\r\n" +
             "[Döviz Tutar]=SUM((CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET) / NULLIF(EXCHANGE.RATES1,0)),\r\n" +
             "[Ünite Tipi]=EMCENTER.SPECODE,  \r\n" +
 
             "[Hedef Ünite Kodu]=''  \r\n" +
             "FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_EMFLINE EMFLINE \r\n" +
             "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=EMFLINE.ACCOUNTREF \r\n" +
             "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_ACCDISTDETLN ACCDISTDETLN ON ACCDISTDETLN.PREVLINEREF =EMFLINE.LOGICALREF \r\n" +
             "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_EMFICHE EMFICHE ON EMFICHE.LOGICALREF = EMFLINE.ACCFICHEREF \r\n" +
             "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF=ACCDISTDETLN.CENTERREF \r\n" +
             "LEFT OUTER JOIN  " + Sqltext.logodatabase + ".dbo.LG_EXCHANGE_" + Sqltext.firmno + " EXCHANGE ON crtype = 1 and EDATE = EMFLINE.DOCDATE  \r\n" +
             "WHERE EMFLINE.CANCELLED=0   AND EMFLINE.STATUS=0 AND ( EMUHACC.CODE LIKE '720%' OR EMUHACC.CODE LIKE '730%' ) AND EMFICHE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n" +
             "GROUP BY EMCENTER.LOGICALREF,EMUHACC.SPECODE, EMCENTER.CODE, EMCENTER.SPECODE HAVING SUM(ABS(CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET))>0.0001  \r\n";
             return _select;
         }

        public static string UniteGiderListeDagitim(string sart, int periodref)
        { 
            string _select = "select \r\n" +
             "[Kaynak Ünite Kodu]=EMCENTER.CODE , \r\n" +
             "[Kategori Kodu]=EMUHACC.SPECODE,\r\n" +
             "Tutar=ROUND(SUM(CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET),2),\r\n" +
             "[Döviz Tutar]=ROUND(SUM((CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET) / NULLIF(EXCHANGE.RATES1,0)),2),\r\n" +
             "[Ünite Tipi]=EMCENTER.SPECODE,  \r\n" +

             "[Hedef Ünite Kodu]=''  \r\n" +
             "FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_EMFLINE EMFLINE \r\n" +
             "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=EMFLINE.ACCOUNTREF \r\n" +
             "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_ACCDISTDETLN ACCDISTDETLN ON ACCDISTDETLN.PREVLINEREF =EMFLINE.LOGICALREF \r\n" +
             "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_EMFICHE EMFICHE ON EMFICHE.LOGICALREF = EMFLINE.ACCFICHEREF \r\n" +
             "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF=ACCDISTDETLN.CENTERREF \r\n" +
             "LEFT OUTER JOIN  " + Sqltext.logodatabase + ".dbo.LG_EXCHANGE_" + Sqltext.firmno + " EXCHANGE ON crtype = 1 and EDATE = EMFLINE.DOCDATE  \r\n" +
             "WHERE ISNULL(EMCENTER.SPECODE,'') <>'03'  and EMFLINE.CANCELLED=0   AND EMFLINE.STATUS=0 AND ( EMUHACC.CODE LIKE '720%' OR EMUHACC.CODE LIKE '730%' ) AND EMFICHE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n" +
             "GROUP BY EMCENTER.LOGICALREF,EMUHACC.SPECODE, EMCENTER.CODE, EMCENTER.SPECODE HAVING SUM(ABS(CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET))>0.0001  \r\n";
            return _select;
        }
        public static string CimlenmeDagitimProsedurOlustur(string period, string versiyon)
        {
            string sql = "";
            sql= "CREATE PROCEDURE [dbo].[ML_005_" + versiyon + "_CIMLENMETUTARDAGITIM_" + period + "] \r\n" +
            "AS \r\n" +
            "DECLARE  @MALIYETHESAPREF INT \r\n" +
            "DECLARE @CIMLENMETUTAR FLOAT \r\n" +
            "DECLARE @SATISMIKTAR FLOAT \r\n" +
            "DECLARE @DONEMSONUMIKTAR FLOAT \r\n" +
            "DECLARE @EKIMNO INT,@ACTLINE INT,@SAFHA INT,@BRANCH INT,@NEWMALIYETHESAPREF INT \r\n" +
            "DELETE FROM [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_TEMP_" + period + "]  \r\n" +
            "DELETE FROM [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_KATEGORI_TEMP_" + period + "]  \r\n" +
            " \r\n" +
            "SET IDENTITY_INSERT [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_TEMP_" + period + "] ON \r\n" +
            "DECLARE CURSOR_CIMLENME CURSOR \r\n" +
            "FOR SELECT   LOGICAREF,EKIMNO,ACTLINE,SAFHA,BRANCH, (TUTAR) FROM [ML_005_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE TRCODE In( 511,514)   AND ISNULL(TUTAR,0)<0   ORDER BY LOGICAREF \r\n" +
            " \r\n" +
            "OPEN CURSOR_CIMLENME; \r\n" +
            " \r\n" +
            "FETCH NEXT FROM CURSOR_CIMLENME INTO  \r\n" +
            "@MALIYETHESAPREF, @EKIMNO,@ACTLINE,@SAFHA,@BRANCH,@CIMLENMETUTAR; \r\n" +
            " \r\n" +
            "WHILE @@FETCH_STATUS = 0 \r\n" +
            "BEGIN \r\n" +
            " \r\n" +
            "SELECT @SATISMIKTAR= ABS(ISNULL((SELECT  SUM(MIKTAR) FROM [ML_005_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE TRCODE = 7 AND EKIMNO = @EKIMNO AND BRANCH = @BRANCH AND SAFHA=@SAFHA AND ACTLINE = @ACTLINE),0)) \r\n" +
            " \r\n" +
            "SELECT @DONEMSONUMIKTAR= ISNULL((SELECT  SUM(MIKTAR) FROM [ML_005_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE TRCODE = 15 AND EKIMNO = @EKIMNO AND BRANCH = @BRANCH AND SAFHA=@SAFHA AND ACTLINE = @ACTLINE),0) \r\n" +
            "IF @SATISMIKTAR>0 \r\n" +
            "BEGIN \r\n" +
            " \r\n" +
            "INSERT INTO [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_" + period + "] \r\n" +
            "( \r\n" +
            "[SOURCEREF] \r\n" +
            ",[TRCODE] \r\n" +
            ",[IOCODE] \r\n" +
            ",[ITEMREF] \r\n" +
            ",[MIKTAR] \r\n" +
            ",[LOTREF] \r\n" +
            ",[TUTAR] \r\n" +
            ",[EKIMNO] \r\n" +
            ",[ACTLINE] \r\n" +
            ",[SAFHA] \r\n" +
            ",[UNITEKODU] \r\n" +
            ",[KAYNAKEKIMNO] \r\n" +
            ",[BRANCH] \r\n" +
            ") \r\n" +
            "SELECT   \r\n" +
            "[SOURCEREF] \r\n" +
            ",507 \r\n" +
            ",[IOCODE] \r\n" +
            ",[ITEMREF] \r\n" +
            ",[MIKTAR] \r\n" +
            ",[LOTREF] \r\n" +
            ",([TUTAR] * @SATISMIKTAR ) /(@DONEMSONUMIKTAR+@SATISMIKTAR) \r\n" +
            ",[EKIMNO] \r\n" +
            ",[ACTLINE] \r\n" +
            ",[SAFHA] \r\n" +
            ",[UNITEKODU] \r\n" +
            ",-1 \r\n" +
            ",[BRANCH] \r\n" +
            "FROM [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE LOGICAREF =@MALIYETHESAPREF \r\n" +
            "SELECT  @NEWMALIYETHESAPREF = SCOPE_IDENTITY() \r\n" +
            " \r\n" +
            "INSERT INTO   [MALIYET].[dbo].[ML_005_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] \r\n" +
            "SELECT  \r\n" +
            "@NEWMALIYETHESAPREF \r\n" +
            ",[KATEGORI] \r\n" +
            ",([TUTAR] * @SATISMIKTAR ) /(@DONEMSONUMIKTAR+@SATISMIKTAR)  \r\n" +
            "FROM [MALIYET].[dbo].[ML_005_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] WHERE MALIYETHESAPREF =@MALIYETHESAPREF \r\n" +
            "END \r\n" +
            "IF @DONEMSONUMIKTAR>0 \r\n" +
            "BEGIN   \r\n" +
            "INSERT INTO [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_" + period + "] \r\n" +
            "( \r\n" +
            "[SOURCEREF] \r\n" +
            ",[TRCODE] \r\n" +
            ",[IOCODE] \r\n" +
            ",[ITEMREF] \r\n" +
            ",[MIKTAR] \r\n" +
            ",[LOTREF] \r\n" +
            ",[TUTAR] \r\n" +
            ",[EKIMNO] \r\n" +
            ",[ACTLINE] \r\n" +
            ",[SAFHA] \r\n" +
            ",[UNITEKODU] \r\n" +
            ",[KAYNAKEKIMNO] \r\n" +
            ",[BRANCH] \r\n" +
            ") \r\n" +
            "SELECT   \r\n" +
            "[SOURCEREF] \r\n" +
            ",515 \r\n" +
            ",1 \r\n" +
            ",[ITEMREF] \r\n" +
            ",[MIKTAR] \r\n" +
            ",[LOTREF] \r\n" +
            ",([TUTAR] * @DONEMSONUMIKTAR *-1 ) / (@DONEMSONUMIKTAR+@SATISMIKTAR)  \r\n" +
            ",[EKIMNO] \r\n" +
            ",[ACTLINE] \r\n" +
            ",[SAFHA] \r\n" +
            ",[UNITEKODU] \r\n" +
            ",-1 \r\n" +
            ",[BRANCH] \r\n" +
            "FROM [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_" + period + "] WHERE LOGICAREF =@MALIYETHESAPREF \r\n" +
            "SELECT  @NEWMALIYETHESAPREF = SCOPE_IDENTITY() \r\n" +
            "INSERT INTO   [MALIYET].[dbo].[ML_005_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] \r\n" +
            "SELECT  \r\n" +
            "@NEWMALIYETHESAPREF \r\n" +
            ",[KATEGORI] \r\n" +
            ",([TUTAR] * @DONEMSONUMIKTAR  *-1 ) /(@DONEMSONUMIKTAR+@SATISMIKTAR)  \r\n" +
            "FROM [MALIYET].[dbo].[ML_005_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "] WHERE MALIYETHESAPREF =@MALIYETHESAPREF \r\n" +
            "END \r\n" +
            " \r\n" +
            " \r\n" +
            "IF @DONEMSONUMIKTAR >0 OR @SATISMIKTAR>0  \r\n" +
            "BEGIN \r\n" +
            " \r\n" +
            "INSERT INTO [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_TEMP_" + period + "] \r\n" +
            "( LOGICAREF \r\n" +
            ",[SOURCEREF] \r\n" +
            ",[TRCODE] \r\n" +
            ",[IOCODE] \r\n" +
            ",[ITEMREF] \r\n" +
            ",[MIKTAR] \r\n" +
            ",[LOTREF] \r\n" +
            ",[TUTAR] \r\n" +
            ",[EKIMNO] \r\n" +
            ",[ACTLINE] \r\n" +
            ",[SAFHA] \r\n" +
            ",[UNITEKODU] \r\n" +
            ",[KAYNAKEKIMNO] \r\n" +
            ",[BRANCH] \r\n" +
            ") \r\n" +
            "SELECT LOGICAREF \r\n" +
            ",[SOURCEREF] \r\n" +
            ",[TRCODE] \r\n" +
            ",[IOCODE] \r\n" +
            ",[ITEMREF] \r\n" +
            ",[MIKTAR] \r\n" +
            ",[LOTREF] \r\n" +
            ",[TUTAR] \r\n" +
            ",[EKIMNO] \r\n" +
            ",[ACTLINE] \r\n" +
            ",[SAFHA] \r\n" +
            ",[UNITEKODU] \r\n" +
            ",[KAYNAKEKIMNO] \r\n" +
            ",[BRANCH] FROM [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_" + period + "]   WHERE LOGICAREF  =@MALIYETHESAPREF \r\n" +
            " \r\n" +
            " \r\n" +
            " \r\n" +
            "INSERT INTO [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_KATEGORI_TEMP_" + period + "] \r\n" +
            "( MALIYETHESAPREF \r\n" +
            ",KATEGORI,TUTAR \r\n" +
            ") \r\n" +
            "SELECT MALIYETHESAPREF \r\n" +
            ",KATEGORI,TUTAR FROM [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "]   WHERE MALIYETHESAPREF  =@MALIYETHESAPREF \r\n" +
            " \r\n" +
            "UPDATE [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_" + period + "]  SET TUTAR =0,KAYNAKEKIMNO=-1 WHERE LOGICAREF  =@MALIYETHESAPREF \r\n" +
            " \r\n" +
            "UPDATE [dbo].[ML_005_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "]  SET TUTAR =0 WHERE MALIYETHESAPREF  =@MALIYETHESAPREF \r\n" +
            " \r\n" +
            " \r\n" +
            "END \r\n" +
            " \r\n" +
            "FETCH NEXT FROM CURSOR_CIMLENME INTO  \r\n" +
            "@MALIYETHESAPREF, @EKIMNO,@ACTLINE,@SAFHA,@BRANCH,@CIMLENMETUTAR; \r\n" +
            "END; \r\n" +
            " \r\n" +
            "CLOSE CURSOR_CIMLENME; \r\n" +
            " \r\n" +
            "DEALLOCATE CURSOR_CIMLENME; \r\n";
            return sql;
        }

        // D2 (2026-10): SAYIM DUZELTMESI. Donem sonu stogu (YARIMAMUL DsStok toplami) 0 olan yari mamul
        // anahtarinda kalan tutar DONEMSONU'da 515'e yazilmadigi icin sessizce dusuyordu (or. sayimla sifirlanan
        // negatif devirler). Bu prosedur o kalani TRCODE 590 (IOCODE 4, MIKTAR 0) satiri ve kategori bazinda
        // karsi KATEGORI satirlariyla kapatir: devretmez (DEVREDEN yalniz 15/515), SMM'ye girmez, raporda gorunur.
        // KAYNAKEKIMNO: -2 = DS stok 0; -4 = DS stok 0 ve anahtarda satis (7/507) var (SMM kalintisi).
        // YARIMAMUL satiri olmayan anahtarlar kapsam disi (zincir kopuklugu olabilir, gizlenmemeli).
        // DonemSonuInsert'te DONEMSONUHESAPLAMA ve CIMLENMETUTARDAGITIM'den SONRA calisir.
        public static string SayimDuzeltmeProsedurOlustur(string period, string versiyon)
        {
            string mh = "[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "]";
            string kat = "[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "]";
            string ym = "[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "]";
            string sql =
            "CREATE PROCEDURE [dbo].[ML_" + firmno + "_" + versiyon + "_SAYIMDUZELTME_" + period + "] \r\n" +
            "AS \r\n" +
            "SET NOCOUNT ON \r\n" +
            "SET XACT_ABORT ON \r\n" +
            "-- D2 SAYIM DUZELTMESI TRCODE 590 (DsStok=0 yari mamul anahtarinda kalan tutar) \r\n" +
            "-- KAYNAKEKIMNO: -2 = DS stok 0; -4 = DS stok 0 ve anahtarda satis (7/507) var (SMM kalintisi) \r\n" +
            "IF OBJECT_ID('tempdb..#SD_YM') IS NOT NULL DROP TABLE #SD_YM \r\n" +
            "SELECT [Ekim No] AS EKIMNO, ACTLINE, CAST(GRUPKODU AS NVARCHAR(50)) COLLATE DATABASE_DEFAULT AS SAFHA, CAST(BRANCH AS INT) AS BRANCH, \r\n" +
            "SUM(ISNULL(DSSTOK,0)) AS DSSTOK, \r\n" +
            "CASE WHEN COUNT(DISTINCT [Ünite Kodu]) = 1 THEN LEFT(MIN([Ünite Kodu]),50) ELSE NULL END AS UNITEKODU \r\n" +
            "INTO #SD_YM FROM " + ym + " \r\n" +
            "WHERE [Ekim No] > 0 AND ACTLINE IS NOT NULL AND GRUPKODU IS NOT NULL AND BRANCH IS NOT NULL \r\n" +
            "GROUP BY [Ekim No], ACTLINE, GRUPKODU, CAST(BRANCH AS INT) \r\n" +
            "IF OBJECT_ID('tempdb..#SD_KAT') IS NOT NULL DROP TABLE #SD_KAT \r\n" +
            "SELECT M.EKIMNO, M.ACTLINE, M.SAFHA, M.BRANCH, K.KATEGORI, \r\n" +
            "SUM(CASE WHEN M.TRCODE IN (15,515) THEN -ISNULL(K.TUTAR,0) ELSE ISNULL(K.TUTAR,0) END) AS KALAN \r\n" +
            "INTO #SD_KAT \r\n" +
            "FROM " + mh + " M INNER JOIN " + kat + " K ON K.MALIYETHESAPREF = M.LOGICAREF \r\n" +
            "WHERE ISNULL(M.EKIMNO,0) > 0 AND M.ACTLINE IS NOT NULL AND M.SAFHA IN ('1','2','3','4','5') AND M.TRCODE <> 590 \r\n" +
            "GROUP BY M.EKIMNO, M.ACTLINE, M.SAFHA, M.BRANCH, K.KATEGORI \r\n" +
            "HAVING ROUND(SUM(CASE WHEN M.TRCODE IN (15,515) THEN -ISNULL(K.TUTAR,0) ELSE ISNULL(K.TUTAR,0) END),4) <> 0 \r\n" +
            "-- yalniz YARIMAMUL satiri olan ve DsStok toplami 0 olan anahtarlar kalir \r\n" +
            "DELETE FROM #SD_KAT WHERE NOT EXISTS (SELECT 1 FROM #SD_YM Y WHERE Y.EKIMNO = #SD_KAT.EKIMNO AND Y.ACTLINE = #SD_KAT.ACTLINE AND Y.SAFHA = #SD_KAT.SAFHA AND Y.BRANCH = #SD_KAT.BRANCH AND ABS(Y.DSSTOK) < 0.0001) \r\n" +
            "IF OBJECT_ID('tempdb..#SD_KEY') IS NOT NULL DROP TABLE #SD_KEY \r\n" +
            "SELECT KT.EKIMNO, KT.ACTLINE, KT.SAFHA, KT.BRANCH, SUM(KT.KALAN) AS KALAN, MAX(Y.UNITEKODU) AS UNITEKODU, -2 AS ISARET \r\n" +
            "INTO #SD_KEY \r\n" +
            "FROM #SD_KAT KT INNER JOIN #SD_YM Y ON Y.EKIMNO = KT.EKIMNO AND Y.ACTLINE = KT.ACTLINE AND Y.SAFHA = KT.SAFHA AND Y.BRANCH = KT.BRANCH \r\n" +
            "GROUP BY KT.EKIMNO, KT.ACTLINE, KT.SAFHA, KT.BRANCH \r\n" +
            "UPDATE SK SET ISARET = -4 FROM #SD_KEY SK WHERE EXISTS (SELECT 1 FROM " + mh + " S WHERE S.TRCODE IN (7,507) AND S.EKIMNO = SK.EKIMNO AND S.ACTLINE = SK.ACTLINE AND S.SAFHA = SK.SAFHA AND S.BRANCH = SK.BRANCH) \r\n" +
            "DECLARE @SD_YENI TABLE (LOGICAREF INT, EKIMNO INT, ACTLINE INT, SAFHA NVARCHAR(50), BRANCH INT) \r\n" +
            "BEGIN TRAN \r\n" +
            "DELETE FROM " + kat + " WHERE MALIYETHESAPREF IN (SELECT LOGICAREF FROM " + mh + " WHERE TRCODE = 590) \r\n" +
            "DELETE FROM " + mh + " WHERE TRCODE = 590 \r\n" +
            "INSERT INTO " + mh + " (SOURCEREF, TRCODE, IOCODE, ITEMREF, MIKTAR, LOTREF, TUTAR, EKIMNO, ACTLINE, SAFHA, UNITEKODU, KAYNAKEKIMNO, BRANCH) \r\n" +
            "OUTPUT inserted.LOGICAREF, inserted.EKIMNO, inserted.ACTLINE, inserted.SAFHA, inserted.BRANCH INTO @SD_YENI \r\n" +
            "SELECT NULL, 590, 4, SK.EKIMNO, 0, 0, -SK.KALAN, SK.EKIMNO, SK.ACTLINE, SK.SAFHA, SK.UNITEKODU, SK.ISARET, SK.BRANCH FROM #SD_KEY SK \r\n" +
            "INSERT INTO " + kat + " (MALIYETHESAPREF, KATEGORI, TUTAR) \r\n" +
            "SELECT N.LOGICAREF, KT.KATEGORI, -KT.KALAN FROM #SD_KAT KT \r\n" +
            "INNER JOIN @SD_YENI N ON N.EKIMNO = KT.EKIMNO AND N.ACTLINE = KT.ACTLINE AND N.SAFHA = KT.SAFHA AND N.BRANCH = KT.BRANCH \r\n" +
            "COMMIT TRAN \r\n";
            return sql;
        }

            public static string DonemsonuProsedurOlustur(string period,string versiyon)
        {
             string str = "";
            str=  
            "create PROCEDURE[dbo].[ML_005_"+versiyon+"_DONEMSONUHESAPLAMA_"+period+"] \r\n" +
            "AS \r\n" +
            "DECLARE @TRCODE INT \r\n" +
            "DECLARE @IOCODE INT \r\n" +
            "DECLARE @ITEMREF INT \r\n" +
            "DECLARE @MIKTAR FLOAT \r\n" +
            "DECLARE @LOTREF INT \r\n" +
            "DECLARE @TUTAR FLOAT \r\n" +
            "DECLARE @EKIMNO INT \r\n" +
            "DECLARE @ACTLINE INT \r\n" +
            "DECLARE @SAFHA INT \r\n" +
            "DECLARE @UNITEKODU NVARCHAR(20) \r\n" +
            "DECLARE @MALIYETHESAPREF INT \r\n" +
            "DECLARE @BRANCH INT \r\n" +
            "DECLARE @TRCODE15 INT \r\n" +

            "DECLARE @EKIMMIKTAR FLOAT \r\n" +


            "DECLARE @EKIMITEMREF INT \r\n" +

            "DECLARE @UNITEMIKTAR FLOAT \r\n" +

            "DECLARE @KATSAYI FLOAT \r\n" +


            "DECLARE @SAFHADONEMSONUSTOK FLOAT \r\n" +

            "DECLARE @UNITETUTAR FLOAT \r\n" +

            "DELETE FROM[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"]  where MALIYETHESAPREF IN \r\n" +
            "( \r\n" +
            "SELECT LOGICAREF FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"]  where TRCODE IN(15, 515, 590) \r\n" +
            ") \r\n" +
            "DELETE FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"]  where TRCODE IN(15, 515, 590) \r\n" +


            "--DELETE FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"]    WHERE TRCODE = 12 AND IOCODE = 4   AND ISNULL(EKIMNO,0)= 0  AND ITEMREF  NOT IN(SELECT ITEMREF FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] WHERE EKIMNO> 0 AND TRCODE IN(13, 513))     \r\n" +
            "--DELETE FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"]    WHERE TRCODE = 12 AND IOCODE = 4     AND ITEMREF  NOT IN(SELECT ITEMREF FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] WHERE EKIMNO> 0 AND TRCODE = 513)  \r\n" +




            "--SELECT SUM(TUTAR) FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"]    WHERE TRCODE = 12 AND IOCODE = 4     AND ITEMREF  NOT IN(SELECT ITEMREF FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] WHERE EKIMNO> 0 AND TRCODE = 513)  \r\n" +


            "IF OBJECT_ID('ML_005_"+versiyon+ "_DAGITIMSIZSARF_" + period + "', 'U') IS NOT NULL DROP TABLE[ML_005_" + versiyon+"_DAGITIMSIZSARF_"+period+"] \r\n" +
            "SELECT* INTO[ML_005_"+versiyon+"_DAGITIMSIZSARF_"+period+"] FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"]    WHERE TRCODE = 12 AND IOCODE = 4    AND ITEMREF NOT IN(SELECT YARIMAMUL_MIKTAR.ITEMREF FROM [ML_005_"+versiyon+ "_YARIMAMUL_MIKTAR_" + period + "] YARIMAMUL_MIKTAR ) AND ITEMREF  NOT IN(SELECT ITEMREF FROM[ML_005_" + versiyon+"_MALIYETHESAP_"+period+"] WHERE EKIMNO> 0 AND TRCODE = 513)  \r\n" +

            "DECLARE CRS_LOTLU CURSOR FOR \r\n" +
            "--select 15 AS TRCODE,1 AS IOCODE, ITEMREF, SUM(MIKTAR) , ISNULL(LOTREF, 0)  , SUM(KATEGORI.TUTAR) AS TUTAR,0 AS EKIMNO, NULL AS ACTLINE, NULL AS SAFHA, NULL AS UNITEKODU FROM \r\n" +
            "--[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETHESAP INNER JOIN[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI ON KATEGORI.MALIYETHESAPREF = MALIYETHESAP.LOGICAREF WHERE ISNULL(EKIMNO,0) = 0  AND ISNULL(LOTREF,0)> 0 AND TRCODE<> 15  GROUP BY ITEMREF,LOTREF \r\n" +
            "SELECT 15 AS TRCODE,1 AS IOCODE, ITEMREF, SUM(MIKTAR) AS MIKTAR, ISNULL(LOTREF, 0) AS LOTREF, SUM(TUTAR) AS TUTAR,0 AS EKIMNO, NULL AS ACTLINE, NULL AS SAFHA, NULL AS UNITEKODU, BRANCH  FROM( \r\n" +
            "select    1 AS IOCODE, ITEMREF, SUM(MIKTAR) AS MIKTAR, ISNULL(LOTREF, 0) AS LOTREF, (SELECT SUM(KATEGORI.TUTAR) FROM[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"]  KATEGORI WHERE KATEGORI.MALIYETHESAPREF IN(MALIYETHESAP.LOGICAREF)) AS TUTAR, EKIMNO, ACTLINE, CASE WHEN LEN(SAFHA)= 0 THEN 0 ELSE SAFHA END AS SAFHA,BRANCH FROM \r\n" +
            "[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETHESAP \r\n" +
            "WHERE      ISNULL(EKIMNO, 0) = 0  AND ISNULL(LOTREF,0)> 0 AND TRCODE<> 15  GROUP BY SAFHA,EKIMNO,ACTLINE,ITEMREF,MALIYETHESAP.LOGICAREF ,LOTREF,BRANCH \r\n" +
            ")V GROUP BY ITEMREF, LOTREF, BRANCH \r\n" +


            "OPEN CRS_LOTLU \r\n" +

            "FETCH NEXT FROM CRS_LOTLU INTO @TRCODE, @IOCODE, @ITEMREF, @MIKTAR, @LOTREF, @TUTAR, @EKIMNO, @ACTLINE, @SAFHA, @UNITEKODU, @BRANCH \r\n" +

            "WHILE @@FETCH_STATUS = 0 \r\n" +

            "BEGIN \r\n" +



            "BEGIN \r\n" +

            "INSERT INTO[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"]  (TRCODE, IOCODE, ITEMREF, MIKTAR, LOTREF, TUTAR, EKIMNO, ACTLINE, SAFHA, UNITEKODU, BRANCH) \r\n" +

            "VALUES(@TRCODE, @IOCODE, @ITEMREF, @MIKTAR, @LOTREF, @TUTAR, @EKIMNO, @ACTLINE, @SAFHA, NULL, @BRANCH) SELECT @MALIYETHESAPREF = SCOPE_IDENTITY() \r\n" +



            "INSERT INTO[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"](MALIYETHESAPREF, TUTAR, KATEGORI) \r\n" +

            "SELECT @MALIYETHESAPREF,SUM(TUTAR),KATEGORI FROM[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] WHERE MALIYETHESAPREF IN( \r\n" +

            "select LOGICAREF FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] where   ITEMREF = @ITEMREF AND LOTREF = @LOTREF  AND TRCODE <> 15 AND   BRANCH = @BRANCH \r\n" +

            ") GROUP BY KATEGORI \r\n" +
            "END \r\n" +






            "FETCH NEXT FROM CRS_LOTLU  INTO @TRCODE, @IOCODE, @ITEMREF, @MIKTAR, @LOTREF, @TUTAR, @EKIMNO, @ACTLINE, @SAFHA, @UNITEKODU, @BRANCH \r\n" +


            "END \r\n" +

            "CLOSE CRS_LOTLU \r\n" +

            "DEALLOCATE CRS_LOTLU \r\n" +

            "DECLARE CRS_LOTSUZ CURSOR FOR \r\n" +
            "--select 15 AS TRCODE,1 AS IOCODE, ITEMREF, SUM(MIKTAR) ,0  ,SUM(KATEGORI.TUTAR) AS TUTAR,0 AS EKIMNO, NULL AS ACTLINE, NULL AS SAFHA, NULL AS UNITEKODU FROM \r\n" +
            "--[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"]   MALIYETHESAP INNER JOIN[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI ON KATEGORI.MALIYETHESAPREF = MALIYETHESAP.LOGICAREF  WHERE ISNULL(EKIMNO,0) = 0  AND ISNULL(LOTREF ,0)= 0 AND TRCODE<> 15  GROUP BY ITEMREF \r\n" +

            "SELECT 15 AS TRCODE,1 AS IOCODE, ITEMREF, SUM(MIKTAR) AS MIKTAR,0  ,SUM(TUTAR) AS TUTAR, ISNULL(EKIMNO, 0) as EKIMNO ,ISNULL(ACTLINE, 0) as ACTLINE, ISNULL(SAFHA, 0) as SAFHA,NULL AS UNITEKODU,BRANCH FROM( \r\n" +
            "select    1 AS IOCODE, ITEMREF, SUM(  MIKTAR  ) AS MIKTAR,0  AS A, CASE WHEN ISNULL(EKIMNO,0)> 0 THEN 0 ELSE(SELECT SUM(KATEGORI.TUTAR) FROM[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"]  KATEGORI WHERE KATEGORI.MALIYETHESAPREF IN(MALIYETHESAP.LOGICAREF)) END AS TUTAR,EKIMNO,ACTLINE,CASE WHEN LEN(SAFHA) = 0 THEN 0 ELSE SAFHA END AS SAFHA,BRANCH FROM \r\n" +
            "[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETHESAP \r\n" +
            "WHERE(ISNULL(LOTREF, 0) = 0 AND TRCODE <> 15 AND ISNULL(EKIMNO, 0) = 0) or(ISNULL(LOTREF, 0) = 0 AND TRCODE <> 15 AND TRCODE < 500   AND ISNULL(EKIMNO, 0) > 0 and FITAP_H.DBO.F((SELECT ITEMIC.CODE FROM GOLDSON.DBO.LG_005_ITEMS ITEMIC WHERE ITEMIC.LOGICALREF = ITEMREF)) IN('F', 'A') ) GROUP BY SAFHA,EKIMNO,ACTLINE,ITEMREF,MALIYETHESAP.LOGICAREF ,BRANCH \r\n" +
            ")V GROUP BY ITEMREF, ISNULL(EKIMNO, 0) , ISNULL( SAFHA, 0), ISNULL( ACTLINE, 0), BRANCH \r\n" +

            "OPEN CRS_LOTSUZ \r\n" +

            "FETCH NEXT FROM CRS_LOTSUZ INTO @TRCODE, @IOCODE, @ITEMREF, @MIKTAR, @LOTREF, @TUTAR, @EKIMNO, @ACTLINE, @SAFHA, @UNITEKODU, @BRANCH \r\n" +


            "WHILE @@FETCH_STATUS = 0 \r\n" +

            "BEGIN \r\n" +


            "PRINT 'CRS_LOTSUZ ITEMREF:' + CAST(@ITEMREF AS NVARCHAR(10)) + '  EKIMNO:' + CAST(@EKIMNO AS NVARCHAR(10)) \r\n" +

            "IF @SAFHA> 0 \r\n" +

            "BEGIN \r\n" +
            "select @SAFHADONEMSONUSTOK = sum(ISNULL(DSSTOK, 0))  FROM[ML_005_"+versiyon+"_YARIMAMUL_MIKTAR_"+period+"] WHERE[Ekim No] = @EKIMNO and ACTLINE = @ACTLINE and GRUPKODU = @SAFHA AND BRANCH = @BRANCH \r\n" +

            "DECLARE Cur2 CURSOR FOR \r\n" +

            "SELECT[Ünite Kodu],sum(ISNULL(DSSTOK, 0)) AS DSSTOK,(sum(ISNULL(DSSTOK, 0))) *@TUTAR / @SAFHADONEMSONUSTOK  AS UNITETUTAR,(sum(ISNULL(DSSTOK, 0)))  / @SAFHADONEMSONUSTOK AS KATSAYI FROM[ML_005_"+versiyon+"_YARIMAMUL_MIKTAR_"+period+"] WHERE[Ekim No] = @EKIMNO and ACTLINE = @ACTLINE and GRUPKODU = @SAFHA AND BRANCH = @BRANCH GROUP BY[Ünite Kodu] HAVING sum(ISNULL(DSSTOK,0))<> 0 \r\n" +

            "OPEN Cur2; \r\n" +
            "FETCH NEXT FROM Cur2 INTO @UNITEKODU, @UNITEMIKTAR, @UNITETUTAR, @KATSAYI \r\n" +

            "WHILE @@FETCH_STATUS = 0 \r\n" +

            "BEGIN \r\n" +

            "INSERT INTO[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"](TRCODE, IOCODE, ITEMREF, MIKTAR, LOTREF, TUTAR, EKIMNO, ACTLINE, SAFHA, UNITEKODU, BRANCH) \r\n" +

            "VALUES(@TRCODE, @IOCODE, @ITEMREF, @UNITEMIKTAR, @LOTREF, @UNITETUTAR, @EKIMNO, @ACTLINE, @SAFHA, @UNITEKODU, @BRANCH) SELECT @MALIYETHESAPREF = SCOPE_IDENTITY() \r\n" +



            "INSERT INTO[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"](MALIYETHESAPREF, TUTAR, KATEGORI) \r\n" +

            "SELECT @MALIYETHESAPREF,SUM(TUTAR) * @KATSAYI,KATEGORI FROM[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] WHERE MALIYETHESAPREF IN( \r\n" +

            "select LOGICAREF FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] where    ISNULL(EKIMNO, 0) = 0  AND ITEMREF = @ITEMREF AND LOTREF = @LOTREF  AND TRCODE NOT IN(15, 515) AND  ISNULL(TUTAR, 0) <> 0 AND BRANCH = @BRANCH \r\n" +

            ") GROUP BY KATEGORI \r\n" +


            "FETCH NEXT FROM Cur2 INTO @UNITEKODU,@UNITEMIKTAR,@UNITETUTAR,@KATSAYI \r\n" +
            "END; \r\n" +
            "CLOSE Cur2; \r\n" +
            "DEALLOCATE Cur2; \r\n" +
            "END \r\n" +
            "ELSE \r\n" +

            "BEGIN \r\n" +
            "INSERT INTO[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"](TRCODE, IOCODE, ITEMREF, MIKTAR, LOTREF, TUTAR, EKIMNO, ACTLINE, SAFHA, UNITEKODU, BRANCH) \r\n" +

            "VALUES(@TRCODE, @IOCODE, @ITEMREF, @MIKTAR, @LOTREF, @TUTAR, @EKIMNO, @ACTLINE, @SAFHA, NULL, @BRANCH) SELECT @MALIYETHESAPREF = SCOPE_IDENTITY() \r\n" +



            "INSERT INTO[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"](MALIYETHESAPREF, TUTAR, KATEGORI) \r\n" +

            "SELECT @MALIYETHESAPREF,SUM(TUTAR),KATEGORI FROM[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] WHERE MALIYETHESAPREF IN( \r\n" +

            "select LOGICAREF FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] where  BRANCH = @BRANCH AND ITEMREF = @ITEMREF AND ISNULL(EKIMNO, 0) = 0 AND   ISNULL(LOTREF, 0) = 0 AND   TRCODE NOT IN(15, 515) AND  ISNULL(TUTAR, 0) <> 0 \r\n" +

            ") GROUP BY KATEGORI \r\n" +

            "END \r\n" +

            "FETCH NEXT FROM CRS_LOTSUZ  INTO @TRCODE, @IOCODE, @ITEMREF, @MIKTAR, @LOTREF, @TUTAR, @EKIMNO, @ACTLINE, @SAFHA, @UNITEKODU, @BRANCH \r\n" +

            "END \r\n" +

            "CLOSE CRS_LOTSUZ \r\n" +

            "DEALLOCATE CRS_LOTSUZ \r\n" +








            "--  INSERT INTO[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"]  (TRCODE, IOCODE, ITEMREF, MIKTAR, LOTREF, TUTAR, EKIMNO, ACTLINE, SAFHA, BRANCH) \r\n" +
            "--VALUES(15, 1, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL) \r\n" +

            "DECLARE CRS_EKIMNO CURSOR FOR \r\n" +
            "--select    1 AS IOCODE, ITEMREF, SUM(CASE WHEN TRCODE >= 500 THEN MIKTAR ELSE 0 END ) ,0   ,SUM(KATEGORI.TUTAR) AS TUTAR, EKIMNO, ACTLINE, SAFHA FROM \r\n" +
            "--[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETHESAP INNER JOIN[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] KATEGORI ON KATEGORI.MALIYETHESAPREF = MALIYETHESAP.LOGICAREF \r\n" +
            "--WHERE ISNULL(EKIMNO,0)> 0 AND TRCODE NOT IN(515) GROUP BY SAFHA,EKIMNO,ACTLINE,ITEMREF HAVING ROUND(SUM(KATEGORI.TUTAR), 4) <> 0 \r\n" +
            "SELECT 1 AS IOCODE, ITEMREF, SUM(MIKTAR) AS MIKTAR,0  ,SUM(TUTAR) AS TUTAR, EKIMNO, ACTLINE, SAFHA, BRANCH FROM( \r\n" +
            "select    1 AS IOCODE, ITEMREF, SUM(MIKTAR) AS MIKTAR, 0  AS A, (SELECT SUM(KATEGORI.TUTAR) FROM[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"]  KATEGORI WHERE KATEGORI.MALIYETHESAPREF IN(MALIYETHESAP.LOGICAREF)) AS TUTAR, EKIMNO, ACTLINE, SAFHA, BRANCH FROM \r\n" +
            "[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] MALIYETHESAP \r\n" +
            "WHERE   ISNULL(EKIMNO, 0) > 0 AND TRCODE NOT IN(515) GROUP BY SAFHA,EKIMNO,ACTLINE,ITEMREF,MALIYETHESAP.LOGICAREF ,BRANCH \r\n" +
            ")V GROUP BY SAFHA, EKIMNO, ACTLINE, ITEMREF, BRANCH  HAVING ROUND(SUM(TUTAR),4) <> 0 \r\n" +

            "OPEN CRS_EKIMNO \r\n" +

            "FETCH NEXT FROM CRS_EKIMNO INTO @IOCODE, @ITEMREF, @MIKTAR, @LOTREF, @TUTAR, @EKIMNO, @ACTLINE, @SAFHA, @BRANCH \r\n" +

            "WHILE @@FETCH_STATUS = 0 \r\n" +

            "BEGIN \r\n" +


            "PRINT 'CRS_EKIMNO ' + CAST(@EKIMNO AS NVARCHAR(10)) \r\n" +


            "IF @SAFHA> 0 \r\n" +

            "BEGIN \r\n" +

            "SELECT  @SAFHADONEMSONUSTOK = sum(ISNULL(DSSTOK, 0))   FROM[ML_005_"+versiyon+"_YARIMAMUL_MIKTAR_"+period+"] WHERE[Ekim No] = @EKIMNO and ACTLINE = @ACTLINE and GRUPKODU = @SAFHA AND BRANCH = @BRANCH \r\n" +

            "DECLARE Cur2 CURSOR FOR \r\n" +




            "SELECT[Ünite Kodu],@MIKTAR* sum(ISNULL(DSSTOK,0))  / @SAFHADONEMSONUSTOK AS DSSTOK, ((sum(ISNULL(DSSTOK, 0))) * @TUTAR) / @SAFHADONEMSONUSTOK   AS UNITETUTAR, sum(ISNULL(DSSTOK, 0))  / @SAFHADONEMSONUSTOK AS KATSAYI FROM[ML_005_"+versiyon+"_YARIMAMUL_MIKTAR_"+period+"] WHERE[Ekim No] = @EKIMNO and ACTLINE = @ACTLINE and GRUPKODU = @SAFHA AND BRANCH = @BRANCH GROUP BY[Ünite Kodu] HAVING sum(ISNULL(DSSTOK,0))<> 0 \r\n" +

            "OPEN Cur2; \r\n" +
                        "FETCH NEXT FROM Cur2 INTO @UNITEKODU, @UNITEMIKTAR, @UNITETUTAR, @KATSAYI \r\n" +

                        "WHILE @@FETCH_STATUS = 0 \r\n" +

            "BEGIN \r\n" +


            "INSERT INTO[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"](TRCODE, IOCODE, ITEMREF, MIKTAR, LOTREF, TUTAR, EKIMNO, ACTLINE, SAFHA, BRANCH, UNITEKODU) \r\n" +

            "VALUES(515, @IOCODE, @ITEMREF, @UNITEMIKTAR, @LOTREF, @UNITETUTAR, @EKIMNO, @ACTLINE, @SAFHA, @BRANCH, @UNITEKODU) SELECT @MALIYETHESAPREF = SCOPE_IDENTITY() \r\n" +



            "INSERT INTO[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"](MALIYETHESAPREF, TUTAR, KATEGORI) \r\n" +

            "SELECT @MALIYETHESAPREF,SUM(TUTAR) * @KATSAYI,KATEGORI FROM[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] WHERE MALIYETHESAPREF IN( \r\n" +

            "select LOGICAREF FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] where EKIMNO = @EKIMNO   and ACTLINE = @ACTLINE AND SAFHA = @SAFHA  AND ITEMREF = @ITEMREF AND BRANCH = @BRANCH AND TRCODE NOT IN(15, 515) \r\n" +

            ") GROUP BY KATEGORI \r\n" +





            "FETCH NEXT FROM Cur2 INTO @UNITEKODU,@UNITEMIKTAR,@UNITETUTAR,@KATSAYI \r\n" +
            "END; \r\n" +
            "CLOSE Cur2; \r\n" +
            "DEALLOCATE Cur2; \r\n" +
            "END \r\n" +
            "ELSE\r\n" +

            "BEGIN \r\n" +

            "INSERT INTO[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"](TRCODE, IOCODE, ITEMREF, MIKTAR, LOTREF, TUTAR, EKIMNO, ACTLINE, SAFHA, BRANCH, UNITEKODU) \r\n" +

            "VALUES(515, @IOCODE, @ITEMREF, @MIKTAR, @LOTREF, @TUTAR, @EKIMNO, @ACTLINE, @SAFHA, @BRANCH, @UNITEKODU) SELECT @MALIYETHESAPREF = SCOPE_IDENTITY() \r\n" +



            "INSERT INTO[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"](MALIYETHESAPREF, TUTAR, KATEGORI) \r\n" +

            "SELECT @MALIYETHESAPREF,SUM(TUTAR),KATEGORI FROM[ML_005_"+versiyon+"_MALIYETHESAP_KATEGORI_"+period+"] WHERE MALIYETHESAPREF IN( \r\n" +

            "select LOGICAREF FROM[ML_005_"+versiyon+"_MALIYETHESAP_"+period+"] where EKIMNO = @EKIMNO   and ACTLINE = @ACTLINE AND SAFHA = @SAFHA  AND ITEMREF = @ITEMREF AND BRANCH = @BRANCH AND UNITEKODU = @UNITEKODU AND TRCODE NOT IN(15, 515) \r\n" +

            ") GROUP BY KATEGORI \r\n" +




            "END\r\n" +

            "FETCH NEXT FROM CRS_EKIMNO  INTO @IOCODE, @ITEMREF, @MIKTAR, @LOTREF, @TUTAR, @EKIMNO, @ACTLINE, @SAFHA, @BRANCH \r\n" +

            "END\r\n" +

            "CLOSE CRS_EKIMNO \r\n" +

            "DEALLOCATE CRS_EKIMNO \r\n";

            return str;

        }

        public static string UnitePayListe(string sart, int periodref)
         { 
             string _select =
            "SELECT CASE WHEN ICMALCOUNT>0 THEN 'Var' else 'Yok' end as Tekrar ,* FROM( \r\n" +
            "SELECT   INNERICMAL.ICMALCOUNT, EMCENTER.CODE AS[Kaynak Ünite Kodu], EMCENTER.DEFINITION_ AS[Kaynak Ünite Adı], ICMAL_PERIOD.TOPLAM_HIZMET_MIKTAR as [Toplam Hizmet Miktar], EMCENTERDETAY.CODE AS[Hedef Ünite Kodu], EMCENTERDETAY.DEFINITION_ AS[Hedef Ünite Adı], DETAY.HIZMET_MIKTAR as [Hizmet Miktar] \r\n" +
            "FROM ML_"+firmno+"_ICMAL ICMAL \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = ICMAL.EMCENTERREF \r\n" +
            "LEFT JOIN ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIOD ON ICMAL_PERIOD.ICMALREF = ICMAL.LOGICALREF \r\n" +
            "LEFT JOIN ML_"+firmno+"_ICMAL_PERIOD_DETAY DETAY ON DETAY.ICMALPERIODREF = ICMAL_PERIOD.LOGICALREF \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTERDETAY ON EMCENTERDETAY.LOGICALREF = DETAY.EMCENTERREF \r\n" +
            "CROSS APPLY( \r\n" +
            "SELECT COUNT(*)  AS ICMALCOUNT \r\n" +
            "FROM ML_"+firmno+"_ICMAL ICMAL1 \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER1 ON EMCENTER1.LOGICALREF = ICMAL1.EMCENTERREF \r\n" +
            "LEFT JOIN ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIOD1 ON ICMAL_PERIOD1.ICMALREF = ICMAL1.LOGICALREF \r\n" +
            "LEFT JOIN ML_"+firmno+"_ICMAL_PERIOD_DETAY DETAY1 ON DETAY1.ICMALPERIODREF = ICMAL_PERIOD1.LOGICALREF \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTERDETAY1 ON EMCENTERDETAY1.LOGICALREF = DETAY1.EMCENTERREF \r\n" +
            "WHERE ICMAL1.EMCENTERREF = DETAY.EMCENTERREF AND DETAY1.EMCENTERREF = ICMAL.EMCENTERREF AND ICMAL_PERIOD1.PERIODREF = ICMAL_PERIOD.PERIODREF \r\n" +
            ") INNERICMAL \r\n" +
            "WHERE ICMAL_PERIOD.PERIODREF = " + periodref + " \r\n" +

            ")V2  \r\n";





            //"SELECT EMCENTER.CODE AS [Kaynak Ünite Kodu],EMCENTER.DEFINITION_ AS [Kaynak Ünite Adı],ICMAL_PERIOD.TOPLAM_HIZMET_MIKTAR as [Toplam Hizmet Miktar],EMCENTERDETAY.CODE AS [Hedef Ünite Kodu],EMCENTERDETAY.DEFINITION_ AS [Hedef Ünite Adı],DETAY.HIZMET_MIKTAR  as [Hizmet Miktar] FROM ML_"+firmno+"_ICMAL ICMAL \r\n" +
            //"LEFT JOIN LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = ICMAL.EMCENTERREF \r\n" +
            //"LEFT JOIN ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIOD ON ICMAL_PERIOD.ICMALREF =ICMAL.LOGICALREF \r\n" +
            //"LEFT JOIN ML_"+firmno+"_ICMAL_PERIOD_DETAY DETAY ON DETAY.ICMALPERIODREF = ICMAL_PERIOD.LOGICALREF \r\n" +
            //"LEFT JOIN LG_"+firmno+"_EMCENTER EMCENTERDETAY ON EMCENTERDETAY.LOGICALREF = DETAY.EMCENTERREF \r\n" +
            //"WHERE ICMAL_PERIOD.PERIODREF = " + periodref + "    \r\n" ;

            return _select;
         }
         public static string UniteGiderTurListe(string periodkod)
         {

             string _select =
            "SELECT  DISTINCT TUR \r\n" +

            "FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "]  order bY TUR \r\n";

             return _select;
         }
         public static string UniteGiderListeGecici( string periodkod, int tur)
         { 
             string _select =
            "SELECT  SUM([Tutar]) as Tutar,sum([Döviz Tutar]) as [Döviz Tutar],[Kaynak Ünite Kodu] \r\n" +
            ",[Kategori Kodu] \r\n" +
            ",[Ünite Tipi] \r\n" +
           // ",[Başlangıç Ünite Kodu] \r\n" +
          
            "FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "] WHERE TUR =" + tur + " AND [Ünite Tipi]<>'O3' GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi] HAVING  SUM(ABS([Tutar]))> 0.0001 \r\n";

             return _select;
         }
         public static string UniteGiderListeGeciciListe(string periodkod, int tur)
         {



             string _select =
            "SELECT  SUM([Tutar]) as Tutar,sum([Döviz Tutar]) as [Döviz Tutar],[Kaynak Ünite Kodu] \r\n" +
            ",[Kategori Kodu] \r\n" +
            ",[Ünite Tipi] \r\n" +
            //",[Başlangıç Ünite Kodu] \r\n" +
            ",[Hedef Ünite Kodu] \r\n" +
            "FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "] WHERE TUR =" + tur + " GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi] ,[Hedef Ünite Kodu]  \r\n";

             return _select;
         }

     

         public static string AnaUniteAtananInsert(string periodkod,int periodref)
         {
             //string _select = String.Format("SELECT *,ISNULL(URETIM,0) + ISNULL(STOK,0) +  ISNULL(SATINALMA,0)  AS TOPLAM INTO [ML_"+firmno+"_ANAUNITEATANAN_{0}]  FROM (  \r\nselect L_CAPIWHOUSE.NAME AS AMBAR,EMCENTER.CODE,EMCENTER.DEFINITION_, ITEMS.NAME ,  \r\nSATINALMA= (SELECT SUM(ISNULL(AMOUNT,0)*UINFO2/UINFO1) FROM LG_"+firmno+"_01_STLINE STLINE WHERE STLINE.TRCODE=1 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0 AND STLINE.STOCKREF=ITEMS.LOGICALREF AND STLINE.SOURCEINDEX=L_CAPIWHOUSE.NR AND STLINE.DATE_ BETWEEN '2013-11-01 00:00:00.000' AND '2013-11-30 00:00:00.000'),  \r\nSTOK= (SELECT SUM(ISNULL(ONHAND,0)) FROM LV_"+firmno+"_01_STINVTOT WHERE STOCKREF=ITEMS.LOGICALREF AND INVENNO=L_CAPIWHOUSE.NR AND DATE_<'2013-11-01 00:00:00.000'),  \r\nL_CAPIWHOUSE.NR,  \r\nURETIM =   \r\n(  \r\nSELECT SUM(ISNULL(ACTAMOUNT,0)) FROM "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDACT SEEDACT  \r\nWHERE  SEEDACT.IOCODE = 1 AND SEEDACT.TRCODE = UNITE_FITAP.TRCODE AND ((SEEDACT.CIMLENMEODAREF IN (UNITE_FITAP.SOURCEREF) AND SEEDACT.CIMLENMEODAREF IS NOT NULL)   \r\nOR (MASAREF IN (SELECT LOGICALREF FROM "+fitapdatabase+".DBO.FMASA FMASA WHERE FMASA.ODA IN (SELECT ODA.LOGICALREF FROM "+fitapdatabase+".DBO.FODA FODA WHERE FODA.SERA IN (UNITE_FITAP.SOURCEREF )) ) AND SEEDACT.MASAREF IS NOT NULL))  and PLANNO IN  \r\n(  \r\nSELECT PLNNO FROM "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDPLAN WHERE ITEMREF =ITEMS.LOGICALREF) AND ACTDATE BETWEEN '2013-11-01 00:00:00.000'  AND '2013-11-30 00:00:00.000'  \r\n),ITEMS.LOGICALREF  \r\nfrom ML_"+firmno+"_UNITE UNITE   \r\nINNER JOIN ML_"+firmno+"_UNITE_KALEM UNITE_KALEM ON UNITE.EMCENTERREF = UNITE_KALEM.UNITEREF  \r\nINNER JOIN LG_"+firmno+"_ITEMS ITEMS ON (ITEMS.STGRPCODE = UNITE_KALEM.ITEMGRP )  \r\nLEFT  JOIN ML_"+firmno+"_UNITE_DEPO UNITE_DEPO ON UNITE_DEPO.UNITEREF = UNITE.LOGICALREF  \r\nLEFT  JOIN L_CAPIWHOUSE  L_CAPIWHOUSE ON L_CAPIWHOUSE.LOGICALREF= UNITE_DEPO.DEPOREF AND L_CAPIWHOUSE.FIRMNR= " + Convert.ToInt32( firmno) + "   \r\nLEFT JOIN ML_"+firmno+"_UNITE_FITAP UNITE_FITAP ON UNITE_FITAP.EMCENTERREF = UNITE_KALEM.UNITEREF   \r\nINNER JOIN LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = UNITE.[EMCENTERREF] WHERE EMCENTER.SPECODE ='03'  \r\n) V where ABS(ISNULL(URETIM,0) + ISNULL(STOK,0) +  ISNULL(SATINALMA,0)) >0  \r\n", periodkod);




             string _select = "SELECT *  INTO [ML_"+firmno+"_ANAUNITEATANAN_"+periodkod+"] FROM (   \r\n" +
            "SELECT * FROM (     \r\n" +
            "select  NULL AS AMBAR,EMCENTER.CODE,EMCENTER.DEFINITION_,ITEMS.NAME,FITAPURETUM.PLANNO,SATINALMA=0,STOK=0,FITAPURETUM.TOPLAM AS URETIM,ITEMS.LOGICALREF AS ITEMREF,NULL AS NR   \r\n" +
            "from ML_"+firmno+"_UNITE UNITE     \r\n" +
            "INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = UNITE.[EMCENTERREF]   \r\n" +
            "LEFT JOIN ML_"+firmno+"_UNITE_FITAP UNITE_FITAP ON UNITE_FITAP.EMCENTERREF = EMCENTER.LOGICALREF    \r\n" +
            "CROSS APPLY   \r\n" +
            "(  SELECT SEEDPLAN.PLANNO,SEEDPLAN.ITEMREF,SEEDACT. \r\n" +
            "SEEDITEMREF,SUM(ISNULL(ACTAMOUNT,0)) AS TOPLAM FROM "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDACT SEEDACT   \r\n" +
            "CROSS APPLY ( \r\n" +
            "SELECT MIN(SEEDPLAN.PLNNO )AS PLANNO ,MIN(SEEDPLAN.ITEMREF) AS ITEMREF  FROM  "+fitapdatabase+".DBO.FT_"+firmno+"_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = SEEDACT.PLANNO   \r\n" +
            ")SEEDPLAN \r\n" +
            "WHERE  SEEDACT.IOCODE = 1 AND SEEDACT.TRCODE IN (UNITE_FITAP.TRCODE,UNITE_FITAP.ASITRCODE )    \r\n" +
            "AND (  \r\n" +
            "((SEEDACT.CIMLENMEODAREF IN (UNITE_FITAP.SOURCEREF) OR SEEDACT.CIMLENMEODAREF IN  \r\n" +
            "(SELECT LOGICALREF FROM "+fitapdatabase+".DBO.FT_"+firmno+"_GRAFTTABLE WHERE GRAFTROOMREF IN \r\n" + 
            "(UNITE_FITAP.ASISOURCEREF)))AND SEEDACT.CIMLENMEODAREF IS NOT NULL)   \r\n" +
            "OR (SEEDACT.MACHINEREF IN (UNITE_FITAP.SOURCEREF,UNITE_FITAP.ASISOURCEREF))    \r\n" +
            "OR (MASAREF IN (SELECT FMASA.LOGICALREF FROM "+fitapdatabase+".DBO.FT_"+firmno+"_FMASA FMASA WHERE FMASA.ODA IN (SELECT FODA.LOGICALREF FROM "+fitapdatabase+".DBO.FT_"+firmno+"_FODA FODA WHERE FODA.SERA IN (UNITE_FITAP.SOURCEREF )) ) AND SEEDACT.MASAREF IS NOT NULL)   \r\n" +
            ")  \r\n" +
            "and ACTDATE BETWEEN (select TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF =" + periodref + ")  AND (select TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF =" + periodref + ") GROUP BY SEEDACT.SEEDITEMREF,SEEDPLAN.PLANNO,SEEDPLAN.ITEMREF) FITAPURETUM   \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF = FITAPURETUM.ITEMREF   \r\n" +
            "WHERE EMCENTER.SPECODE ='03'    \r\n" +
            ")V  \r\n" +
            "UNION ALL  \r\n" +
            "SELECT * FROM (  \r\n" +
            "select L_CAPIWHOUSE.NAME AS AMBAR,EMCENTER.CODE,EMCENTER.DEFINITION_, ITEMS.NAME ,   null as PLNNO,  \r\n" +
            "SATINALMA=ISNULL( (SELECT SUM(ISNULL(AMOUNT,0)*UINFO2/UINFO1) FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_STLINE STLINE WHERE STLINE.TRCODE=1 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0 AND STLINE.STOCKREF=ITEMS.LOGICALREF AND STLINE.SOURCEINDEX=L_CAPIWHOUSE.NR AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF =" + periodref + ") AND (select TARIH2 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF =" + periodref + ")),0),     \r\n" +
            "STOK=ISNULL( (SELECT SUM(ISNULL(ONHAND,0)) FROM LV_"+firmno+"_01_STINVTOT WHERE STOCKREF=ITEMS.LOGICALREF AND INVENNO=L_CAPIWHOUSE.NR AND DATE_<(select TARIH1 FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF =" + periodref + ")),0), \r\n" +  
            "URETIM =0,ITEMS.LOGICALREF  AS ITEMREF,L_CAPIWHOUSE.NR  \r\n" +
            "from ML_"+firmno+"_UNITE UNITE     \r\n" +
            "INNER JOIN ML_"+firmno+"_UNITE_KALEM UNITE_KALEM ON UNITE.EMCENTERREF = UNITE_KALEM.UNITEREF    \r\n" +
            "INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON (ITEMS.STGRPCODE = UNITE_KALEM.ITEMGRP )    \r\n" +
            "LEFT  JOIN ML_"+firmno+"_UNITE_DEPO UNITE_DEPO ON UNITE_DEPO.UNITEREF = UNITE.LOGICALREF   \r\n" +
            "LEFT  JOIN [" + logodatabase + "].[dbo].L_CAPIWHOUSE  L_CAPIWHOUSE ON L_CAPIWHOUSE.LOGICALREF= UNITE_DEPO.DEPOREF AND L_CAPIWHOUSE.FIRMNR=" + Convert.ToInt32( firmno) + "     \r\n" +
            "INNER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = UNITE.[EMCENTERREF]   \r\n" +
            "WHERE EMCENTER.SPECODE ='03'  )V2 WHERE (SATINALMA + STOK)>0) V3  \r\n" ;


             return _select;

 
         }
         public static string AnaUniteAtananSelect(string periodkod, int periodref)
         {
             string _select = "select * from [ML_"+firmno+"_ANAUNITEATANAN_" + periodkod + "]";
             return _select;
 
         }

           public static string UniteAylikTutar( string periodkod,string unitekodu,string period,string versiyon)
           {
            //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
             string _select = "SELECT  SUM([Tutar]) as Tutar,SUM([Döviz Tutar]) as [Döviz Tutar], [Ünite Kodu],[Kategori Kodu]  \r\n" +
             "FROM [ML_"+firmno+"_"+ versiyon + "_MALIYETHESAP_OPERASYON_" + period + "]   WHERE  [Ünite Kodu]='" + unitekodu + "' GROUP BY [Ünite Kodu],[Kategori Kodu]  \r\n";
             return _select;
           }
           
           public static string UniteAylikCikisTutar(string periodkod, string versiyon, string sart)
           { 
                string _select = "SELECT SUM(MALIYETHESAP_KATEGORI.[Tutar]) AS Tutar,MALIYETHESAP_KATEGORI.KATEGORI as [Kategori Kodu], LOTREF,ITEMREF  FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + periodkod + "]  MALIYETHESAP_KATEGORI \r\n" +
                "INNER JOIN   [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+periodkod+ "] MALIYETHESAP ON MALIYETHESAP.LOGICAREF = MALIYETHESAP_KATEGORI.MALIYETHESAPREF \r\n" +
                "WHERE MALIYETHESAP.IOCODE  = 1     " + sart +" \r\n" +
                "GROUP BY MALIYETHESAP_KATEGORI.KATEGORI,LOTREF,ITEMREF \r\n";
                return _select;

           }

           //public static string UniteAylikGirisMiktar(string periodkod, string lotref)
           //{
           //    //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +


           //    string _select = " SELECT SUM(Nisan.MIKTAR) AS Miktar  FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_"+periodkod+"]  Nisan  \r\n" +
           //    "WHERE Nisan.IOCODE  = 1 AND TRCODE <> -1 AND  LOTREF = "+lotref+" \r\n";
           //    return _select;

           //}
           public static string UniteAylikGirisMiktar(string periodkod, string versiyon, string sart)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +


               string _select = " SELECT SUM(MALIYETHESAP.MIKTAR) AS Miktar  FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + periodkod + "]  MALIYETHESAP  \r\n" +
               "WHERE MALIYETHESAP.IOCODE  = 1 AND TRCODE <> -1     " + sart + " \r\n";
               return _select;

           }
          
           public static string MaliyetHesapTrcode(string periodkod, string versiyon, string sart )
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +


               string _select = "SELECT  TRCODE FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + periodkod + "] Nisan   \r\n" +
                "WHERE Nisan.IOCODE  = 1     " + sart + " \r\n";
               
               return _select;

           }

           public static string UniteAylikCikisTutarToplam(string periodkod, string versiyon,string sart)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +


                string _select = "SELECT SUM(KATEGORI_Nisan.[Tutar]) as Tutar,  SUM(Nisan.MIKTAR) AS Miktar,LOTREF,ITEMREF  FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + periodkod + "]  KATEGORI_Nisan \r\n" +
                "INNER JOIN   [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + periodkod + "] Nisan ON Nisan.LOGICAREF = KATEGORI_Nisan.MALIYETHESAPREF \r\n" +
                "WHERE Nisan.IOCODE  = 1     " + sart + " \r\n" +
                "GROUP BY  LOTREF,ITEMREF \r\n";
                return _select;

           }
           public static string UniteAylikMiktar(string periodkod, string versiyon, string sart)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
               string _select = "SELECT  SUM([MIKTAR]) as Miktar   \r\n" +
               "FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + periodkod + "]  where   1=1 " + sart + "   \r\n";
               return _select;
           }


           public static string UniteKategoriToplamTutar(string periodkod,   string versiyon,string sart)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
               string _select = "SELECT  SUM([Tutar]) as Tutar   \r\n" +
               "FROM [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + periodkod + "]  where   1=1 " + sart + "   \r\n";
               return _select;
           }

           public static string SeedplanLineno(string ekimno )
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
               string _select = "SELECT TOP 1  LINENO_  \r\n" +
               "FROM ["+fitapdatabase+"].[dbo].[FT_"+firmno+"_SEEDPLAN]  where   1=1 AND plnno='" + ekimno + "'   \r\n";
               return _select;
           }
           public static string SeedplanItemref(string ekimno,string lineno)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
               string _select = "SELECT ITEMREF  \r\n" +
               "FROM ["+fitapdatabase+"].[dbo].[FT_"+firmno+"_SEEDPLAN]  where   1=1 AND ORFLINEREF IN (SELECT ORFLINEREF FROM ["+fitapdatabase+"].[dbo].[FT_"+firmno+"_SEEDPLAN]  where   plnno='" + ekimno + "' )    \r\n";
               return _select;
           }
      
           public static string TohumTipi(string itemref)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
               string _select = "SELECT  ["+fitapdatabase+"].[dbo].T((SELECT CODE FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS WHERE LOGICALREF=" + itemref + "),'')  \r\n";
      
               return _select;
           }
        public static string AnacUstReferans(string itemref,int lineno,string versiyon,string period)
        {
            //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
             

            string _select = "SELECT STCREF from  MALIYET.dbo.[ML_"+firmno+"_" + versiyon + "_STCOMPLN_" + period + "] WHERE MAINCREF =" + itemref+" and LINENO_ ="+lineno+" \r\n";

            return _select;
        }

        public static string OncekiDonem(string periodkod)
        {
            string _select = "SELECT top 1 KOD FROM ML_"+firmno+"_PERIOD WHERE AKTIF=1 AND TARIH2 < (SELECT IC.TARIH1 FROM ML_"+firmno+"_PERIOD IC WHERE IC.KOD = '"+ periodkod + "' ) ORDER BY TARIH2 DESC \r\n";
            return _select;
        }

        public static string SayımNo(string periodkod)
        {
            string _select = "SELECT RIGHT(CAST(YEAR(IC.TARIH2) as nvarchar(4)), 2) +RIGHT( '0'+ CAST(MONTH(IC.TARIH2) as nvarchar(4)),2) FROM ML_"+firmno+"_PERIOD IC WHERE IC.KOD = '" + periodkod + "'";

            return _select;
        }

       
        public static string UniteGiderListeGeciciSonTur( string periodkod)
         { 
            // string _select =
            //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
            //",[Kategori Kodu] \r\n" +
            //",[Ünite Tipi] \r\n" +
            //",[Başlangıç Ünite Kodu] \r\n" +
            //"FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI] WHERE TUR =(SELECT MAX(TUR) FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI]) GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi],[Başlangıç Ünite Kodu] \r\n";

             string _select = "SELECT  SUM([Tutar]) as Tutar,SUM([Döviz Tutar]) as [Döviz Tutar],[Kaynak Ünite Kodu],EMCENTERKAYNAK.DEFINITION_ as [Kaynak Ünite Adı],EMCENTERKAYNAK.CODE + '-' +EMCENTERKAYNAK.DEFINITION_ [Kaynak Ünite Kodu ve Adı]  \r\n" +
             ",[Kategori Kodu]  \r\n" +
             ",[Ünite Tipi]  \r\n" +
           //  ",[Başlangıç Ünite Kodu]  \r\n" +
            // ",EMCENTERBASLANGIC.DEFINITION_ as [Başlangıç Ünite Adı],   \r\n" +
             //",[Hedef Ünite Kodu]  \r\n" +
             ",EMCENTERHEDEF.DEFINITION_ as [Hedef Ünite Adı]   \r\n" +
             ",CASE WHEN [Kategori Kodu] LIKE 'S%' THEN 'Sabit' ELSE 'Değişken' end AS [Kategori] \r\n" +
             ",CASE WHEN ISNULL('','') ='' THEN 'Direkt' ELSE 'Şarj Edilen' end as [Dağıtım Tipi] \r\n" +
             "FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "]  LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu]  \r\n" +
              "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTERKAYNAK ON EMCENTERKAYNAK.CODE=[Kaynak Ünite Kodu] \r\n" +

             "WHERE TUR =(SELECT MAX(TUR) FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "]) GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi],  EMCENTERHEDEF.DEFINITION_ ,EMCENTERKAYNAK.DEFINITION_,EMCENTERKAYNAK.CODE \r\n";

             return _select;
         }

         public static string DurusGiderleri(string period , string versiyon , string kategori, string satirtipi)
         { 
             string _select = " SELECT  SUM([Tutar]) *-1 as TUTAR  ,[Kategori Kodu] AS KATEGORI,'Duruş Giderleri' as SATIRTIPI  \r\n" +
              "FROM  [ML_"+firmno+"_"+ versiyon + "_MALIYETHESAP_OPERASYON_" + period + "]   WHERE  [Ünite Kodu] NOT IN (SELECT DISTINCT UNITEKODU FROM [dbo].[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] WHERE TRCODE =-1 )   AND [Ünite Kodu] NOT LIKE '%A4%' AND [Ünite Kodu] NOT LIKE '%B4%'  AND [Ünite Kodu] NOT LIKE '%A5%'   AND [Ünite Kodu] NOT LIKE '%B5%' and   [Kategori Kodu]='" + kategori + "' GROUP BY  [Kategori Kodu] ";
             return _select;
         }
        public static string KATEGORIDETAYTUTARDENGE(string period, string versiyon, string kategori)
        {
            string _select = " SELECT   *  \r\n" +
             "FROM ["+Sqltext.maliyetdatabase+"].[dbo].[tFT_"+firmno+"_"+ versiyon + "_KATEGORIDETAYTUTARDENGE_"+ period + "]('"+kategori+"')";
            return _select;
        }
        public static string URUNDETAYTUTARDENGE(string period, string versiyon, string kategori,string urunkodu)
        {
            string _select = " SELECT   *  \r\n" +
             "FROM ["+Sqltext.maliyetdatabase + "].[dbo].[tFT_"+firmno+"_"+ versiyon + "_URUNDETAYTUTARDENGE_" + period + "]('" + kategori + "','"+ urunkodu + "') ORDER BY SIRA";
            return _select;
        }
        public static string PazarlamaveSatis(string period , string kategori, string satirtipi ,string versiyon)
         {
             // string _select =
             //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
             //",[Kategori Kodu] \r\n" +
             //",[Ünite Tipi] \r\n" +
             //",[Başlangıç Ünite Kodu] \r\n" +
             //"FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI] WHERE TUR =(SELECT MAX(TUR) FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI]) GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi],[Başlangıç Ünite Kodu] \r\n";

             //string _select = "SELECT  SUM([Tutar]) as TUTAR  ,KATEGORI," + satirtipi + " as SATIRTIPI \r\n" +

             //    //",[Hedef Ünite Kodu]  \r\n" +

             ////",CASE WHEN [Kategori Kodu] LIKE 'S%' THEN 'Sabit' ELSE 'Değişken' end AS [Kategori] \r\n" +
             ////",CASE WHEN ISNULL([Başlangıç Ünite Kodu],'') ='' THEN 'Direkt' ELSE 'Şarj Edilen' end as [Dağıtım Tipi] \r\n" +
             //"FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "] LEFT OUTER JOIN LG_"+firmno+"_EMCENTER EMCENTERBASLANGIC ON EMCENTERBASLANGIC.CODE=[Başlangıç Ünite Kodu]  LEFT OUTER JOIN LG_"+firmno+"_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE EMCENTER.CODE NOT IN (SELECT DISTINCT UNITEKODU FROM [dbo].[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + periodkod + "] WHERE TRCODE =-1 AND TUTAR>0) AND TUR =(SELECT MAX(TUR) FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "]) GROUP BY  [Kategori Kodu] \r\n";

             //string _select = " SELECT  SUM([Tutar]) * -1 as TUTAR  ,[Kategori Kodu] AS KATEGORI,'"+satirtipi+"' as SATIRTIPI  \r\n" +
             // "FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + period + "]    LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE   TUR =(SELECT MAX(TUR) FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + period + "]) AND ([Kaynak Ünite Kodu]   LIKE '%A4%' OR [Kaynak Ünite Kodu]   LIKE '%B4%'  )  and   [Kategori Kodu]='" + kategori + "' GROUP BY  [Kategori Kodu] ";

            string _select = " SELECT  SUM([Tutar]) * -1 as TUTAR  ,[Kategori Kodu] AS KATEGORI,'" + satirtipi + "' as SATIRTIPI  \r\n" +
              "FROM [ML_"+firmno+"_"+ versiyon + "_MALIYETHESAP_OPERASYON_" + period + "]    WHERE    (LEFT([Ünite Kodu],2) IN('A4','B4' ))  and   [Kategori Kodu]='" + kategori + "' GROUP BY  [Kategori Kodu] ";


            

            return _select;
         }


         public static string GenelYonetim(string periodkod, string kategori, string satirtipi, string period,string versiyon)
         {
             // string _select =
             //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
             //",[Kategori Kodu] \r\n" +
             //",[Ünite Tipi] \r\n" +
             //",[Başlangıç Ünite Kodu] \r\n" +
             //"FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI] WHERE TUR =(SELECT MAX(TUR) FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI]) GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi],[Başlangıç Ünite Kodu] \r\n";

             //string _select = "SELECT  SUM([Tutar]) as TUTAR  ,KATEGORI," + satirtipi + " as SATIRTIPI \r\n" +

             //    //",[Hedef Ünite Kodu]  \r\n" +

             ////",CASE WHEN [Kategori Kodu] LIKE 'S%' THEN 'Sabit' ELSE 'Değişken' end AS [Kategori] \r\n" +
             ////",CASE WHEN ISNULL([Başlangıç Ünite Kodu],'') ='' THEN 'Direkt' ELSE 'Şarj Edilen' end as [Dağıtım Tipi] \r\n" +
             //"FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "] LEFT OUTER JOIN LG_"+firmno+"_EMCENTER EMCENTERBASLANGIC ON EMCENTERBASLANGIC.CODE=[Başlangıç Ünite Kodu]  LEFT OUTER JOIN LG_"+firmno+"_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE EMCENTER.CODE NOT IN (SELECT DISTINCT UNITEKODU FROM [dbo].[ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + periodkod + "] WHERE TRCODE =-1 AND TUTAR>0) AND TUR =(SELECT MAX(TUR) FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "]) GROUP BY  [Kategori Kodu] \r\n";

             //string _select = " SELECT  SUM([Tutar]) * -1 as TUTAR  ,[Kategori Kodu] AS KATEGORI,'" + satirtipi + "' as SATIRTIPI  \r\n" +
             // "FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + period + "]    LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE   TUR =(SELECT MAX(TUR) FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + period + "]) AND ([Kaynak Ünite Kodu]   LIKE '%A5%' or [Kaynak Ünite Kodu]   LIKE '%B5%'     )  and   [Kategori Kodu]='" + kategori + "' GROUP BY  [Kategori Kodu] ";


            string _select = " SELECT  SUM([Tutar]) * -1 as TUTAR  ,[Kategori Kodu] AS KATEGORI,'" + satirtipi + "' as SATIRTIPI  \r\n" +
            "FROM [ML_"+firmno+"_"+ versiyon + "_MALIYETHESAP_OPERASYON_" + period + "]    WHERE     (LEFT([Ünite Kodu],2) IN('A5','B5' ))  and   [Kategori Kodu]='" + kategori + "' GROUP BY  [Kategori Kodu] ";





            return _select;
         }


 
         //16112014_1755 Tohum sarfı olmayınca kategori bazındaki tutar sorguda null geldi. ISNULL(TUTAR,0) eklendi.

           public static string EkimGirislerToplam(string ekimno, string actline, string Unite, string period,string versiyon)
         {
             string _select = "select  MALIYETHESAP.TRCODE,MALIYETHESAP.ITEMREF   ,SUM( MALIYETHESAP.MIKTAR) AS MIKTAR,MALIYETHESAP_KATEGORI.KATEGORI, ISNULL( SUM(MALIYETHESAP_KATEGORI.TUTAR) ,0) AS TUTAR  from [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] MALIYETHESAP   \r\n" +
             "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE     \r\n" +
             "LEFT JOIN ML_"+firmno+"_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF    \r\n" +
             "LEFT JOIN ML_"+firmno+"_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE = MALIYETHESAP.SAFHA     \r\n" +
             "LEFT JOIN  [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF    \r\n" +
             "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF     \r\n" +
             "WHERE 1=1    and MALIYETHESAP.EKIMNO= '" + ekimno + "' and MALIYETHESAP.ACTLINE= '" + actline + "' and MALIYETHESAP.UNITEKODU = '" + Unite + "' and IOCODE IN (1)   GROUP BY   MALIYETHESAP.TRCODE,MALIYETHESAP.ITEMREF   , MALIYETHESAP_KATEGORI.KATEGORI  \r\n";
             return _select;
         }

        public static string EkimGirisler(string ekimno, string actline,  string grupkodu,string period, string versiyon,int branch,string sart)
        {
            string _select = "select   ISNULL( SUM(ISNULL(MIKTAR,0)),0) AS MIKTAR FROM  [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] MALIYETHESAP  WHERE 1=1    and MALIYETHESAP.EKIMNO= '" + ekimno + "' and MALIYETHESAP.ACTLINE= '" + actline + "' and MALIYETHESAP.SAFHA= '" + grupkodu + "'   and BRANCH =" + branch + " "+ sart+"  \r\n";
            return _select;
        }

        public static string EkimGirislerUniteli(string ekimno, string actline,string unitekodu ,string period,string versiyon)
        {
            string _select = "select   LOGICAREF,TRCODE,MIKTAR FROM  [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] MALIYETHESAP  WHERE 1=1    and MALIYETHESAP.EKIMNO= '" + ekimno + "' and MALIYETHESAP.ACTLINE= '" + actline + "'   and IOCODE IN (1) AND TRCODE NOT IN(16,516)  \r\n";
            return _select;
        }
         
        public static string EkimSarflar(string ekimno, string actline, string safha, string period, string versiyon, int branch)
        {
            string _select = "select   * FROM  [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] MALIYETHESAP  WHERE 1=1    and MALIYETHESAP.EKIMNO= '" + ekimno + "' and MALIYETHESAP.ACTLINE= '" + actline + "' and MALIYETHESAP.SAFHA = '" + safha + "' and TRCODE  IN(12,512) and (IOCODE IN (4) ) and MALIYETHESAP.BRANCH = '" + branch + "'  \r\n";
            return _select;
        }

        public static string EkimTransfer(string ekimno, string actline, string safha, string period,string versiyon, int branch,string trcode)
        {
            string _select = "select   * FROM  [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] MALIYETHESAP  WHERE 1=1  and TRCODE IN(" + trcode + ")  and MALIYETHESAP.EKIMNO= '" + ekimno + "' and MALIYETHESAP.ACTLINE= '" + actline + "' and MALIYETHESAP.SAFHA = '" + safha + "' and IOCODE IN (4) and MALIYETHESAP.BRANCH = '" + branch + "'   \r\n";
            return _select;
        }
         
        public static string YarimamulHataTespitRaporu( string period, string versiyon)
        {
            string yarimamulTablosu = "[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "]";
            string tabloKontrolu =
            "IF OBJECT_ID(N'dbo." + yarimamulTablosu + "', N'U') IS NULL \r\n" +
            "BEGIN \r\n" +
            "SELECT CAST('" + period + "' AS NVARCHAR(50)) AS [Dönem],CAST(N'Analiz tablosu bulunamadı' AS NVARCHAR(100)) AS [Durum] \r\n" +
            ",CAST(NULL AS INT) AS [İşyeri],CAST(NULL AS NVARCHAR(100)) AS [Grup Adı] \r\n" +
            ",CAST(NULL AS INT) AS [Ekim No],CAST(NULL AS NVARCHAR(200)) AS [Kalem Adı] \r\n" +
            ",CAST(NULL AS NVARCHAR(50)) AS [Kalem Kodu],CAST(NULL AS NVARCHAR(50)) AS [Ünite Kodu] \r\n" +
            ",CAST(NULL AS NVARCHAR(200)) AS [Ünite Adı],CAST(NULL AS FLOAT) AS [Miktar] \r\n" +
            ",CAST(NULL AS FLOAT) AS [Stok],CAST(NULL AS FLOAT) AS [Üretim],CAST(NULL AS FLOAT) AS [Transfer] \r\n" +
            ",CAST(NULL AS FLOAT) AS [Sarf],CAST(NULL AS FLOAT) AS [Bedelsiz],CAST(NULL AS FLOAT) AS [Çöp] \r\n" +
            ",CAST(NULL AS FLOAT) AS [Çimlenme Çöp],CAST(NULL AS FLOAT) AS [Satış],CAST(NULL AS FLOAT) AS [DS Stok] \r\n" +
            ",CAST(N'Seçili dönem ve versiyon için yarımamul hazırlık tablosu oluşmamış' AS NVARCHAR(200)) AS [Muhtemel Neden] \r\n" +
            ",CAST(0 AS BIT) AS [Analiz Hazır] \r\n" +
            "RETURN \r\n" +
            "END \r\n";

            string bosDetayKolonlari =
            ",CAST(0 AS FLOAT) AS Stok \r\n" +
            ",CAST(0 AS FLOAT) AS [Üretim] \r\n" +
            ",CAST(0 AS FLOAT) AS [Transfer] \r\n" +
            ",CAST(0 AS FLOAT) AS [Sarf] \r\n" +
            ",CAST(0 AS FLOAT) AS [Bedelsiz] \r\n" +
            ",CAST(0 AS FLOAT) AS [Çöp] \r\n" +
            ",CAST(0 AS FLOAT) AS [Çimlenme Çöp] \r\n" +
            ",CAST(0 AS FLOAT) AS [Satış] \r\n" +
            ",CAST(0 AS FLOAT) AS [DS Stok] \r\n";

            string _select =

            "select '"+ period + "' as Dönem,'Sarf ve üretim miktarları eşit olmayan satırlar' as Durum,BRANCH as İşyeri,'' AS[Grup Adı],[Ekim No],[Kalem Adı],[Kalem Kodu] =(SELECT ITEMS.CODE FROM GOLDSON.DBO.LG_"+firmno+"_ITEMS ITEMS WHERE ITEMS.LOGICALREF =[Ekim No] ),'' as [Ünite Kodu],'' as [Ünite Adı] ,SUM(Miktar)  AS Miktar \r\n" +
            bosDetayKolonlari +
            ",CAST('Önceki safha sarfı ile sonraki safha üretimi eşleşmiyor' AS NVARCHAR(200)) AS [Muhtemel Neden] from  \r\n" +
            "(  \r\n" +
            "select SUM(SARF) as Miktar, [Ekim No], [Kalem Adı], BRANCH from [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] where GRUPKODU IN(1) group by[Ekim No],[Kalem Adı], BRANCH  \r\n" +
            "UNION ALL  \r\n" +
            "select SUM(Üretim) as Miktar,[Ekim No],[Kalem Adı],BRANCH from[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] where GRUPKODU IN(2) group by[Ekim No],[Kalem Adı], BRANCH  \r\n" +
            ")v group by[Ekim No],BRANCH,[Kalem Adı] HAVING SUM(Miktar)<>0  \r\n" +
            "UNION ALL  \r\n" +
            "select '" + period + "' as Dönem,'Sarf ve üretim miktarları eşit olmayan satırlar' as Durum,BRANCH as İşyeri,'' AS[Grup Adı],[Ekim No],[Kalem Adı],[Kalem Kodu] =(SELECT ITEMS.CODE FROM GOLDSON.DBO.LG_"+firmno+"_ITEMS ITEMS WHERE ITEMS.LOGICALREF =[Ekim No] ),'' as [Ünite Kodu],'' as [Ünite Adı] ,SUM(Miktar)  AS Miktar \r\n" +
            bosDetayKolonlari +
            ",CAST('Önceki safha sarfı ile sonraki safha üretimi eşleşmiyor' AS NVARCHAR(200)) AS [Muhtemel Neden] from  \r\n" +
            "(  \r\n" +
            "select SUM(SARF) as Miktar, [Ekim No], [Kalem Adı], BRANCH from [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] where GRUPKODU IN(2,4) group by[Ekim No],[Kalem Adı], BRANCH  \r\n" +
            "UNION ALL  \r\n" +
            "select SUM(Üretim) as Miktar,[Ekim No],[Kalem Adı],BRANCH from[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] where GRUPKODU IN(5) group by[Ekim No],[Kalem Adı], BRANCH  \r\n" +
            ")v group by[Ekim No],BRANCH,[Kalem Adı] HAVING SUM(Miktar)<>0  \r\n" +
            "UNION ALL  \r\n" +
            "select '" + period + "' as Dönem,'Dönem sonu formül farkı olan satırlar' as [Durum],BRANCH AS İşyeri,GRUPADI as [Grup Adı],[Ekim No],[Kalem Adı] \r\n" +
            ",[Kalem Kodu]=(SELECT ITEMS.CODE FROM " + logodatabase + ".DBO.LG_"+firmno+"_ITEMS ITEMS WHERE ITEMS.LOGICALREF=DIS.ITEMREF),[Ünite Kodu],[Ünite Adı] \r\n" +
            ",SUM(ISNULL(DSSTOK,0))-SUM(ISNULL(Stok,0)+ISNULL([Üretim],0)+ISNULL([Transfer],0)+ISNULL([Sarf],0)+ISNULL([Bedelsiz],0)+ISNULL([Çöp],0)+ISNULL([Çimlenme Çöp],0)+ISNULL([Satış],0)) AS Miktar \r\n" +
            ",SUM(ISNULL(Stok,0)) AS Stok,SUM(ISNULL([Üretim],0)) AS [Üretim],SUM(ISNULL([Transfer],0)) AS [Transfer] \r\n" +
            ",SUM(ISNULL([Sarf],0)) AS [Sarf],SUM(ISNULL([Bedelsiz],0)) AS [Bedelsiz],SUM(ISNULL([Çöp],0)) AS [Çöp] \r\n" +
            ",SUM(ISNULL([Çimlenme Çöp],0)) AS [Çimlenme Çöp],SUM(ISNULL([Satış],0)) AS [Satış],SUM(ISNULL(DSSTOK,0)) AS [DS Stok] \r\n" +
            ",CAST('DS stok alanı hareket toplamı ile eşleşmiyor; dönem sonu hesaplama adımı eksik veya eski kalmış olabilir' AS NVARCHAR(200)) AS [Muhtemel Neden] \r\n" +
            "FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] DIS \r\n" +
            "GROUP BY BRANCH,GRUPADI,[Ünite Kodu],[Ünite Adı],ACTLINE,[Ekim No],[Kalem Adı],ITEMREF \r\n" +
            "HAVING ABS(SUM(ISNULL(DSSTOK,0))-SUM(ISNULL(Stok,0)+ISNULL([Üretim],0)+ISNULL([Transfer],0)+ISNULL([Sarf],0)+ISNULL([Bedelsiz],0)+ISNULL([Çöp],0)+ISNULL([Çimlenme Çöp],0)+ISNULL([Satış],0)))>0.001 \r\n" +
            "UNION ALL  \r\n" +
            "select '" + period + "' as Dönem,'Satış birden fazla ekime yazılmış' as [Durum],DIS.BRANCH AS İşyeri,DIS.GRUPADI as [Grup Adı],DIS.[Ekim No],DIS.[Kalem Adı] \r\n" +
            ",[Kalem Kodu]=(SELECT ITEMS.CODE FROM " + logodatabase + ".DBO.LG_"+firmno+"_ITEMS ITEMS WHERE ITEMS.LOGICALREF=DIS.ITEMREF),DIS.[Ünite Kodu],DIS.[Ünite Adı],SUM(ISNULL(DIS.[Satış],0)) AS Miktar \r\n" +
            ",SUM(ISNULL(DIS.Stok,0)) AS Stok,SUM(ISNULL(DIS.[Üretim],0)) AS [Üretim],SUM(ISNULL(DIS.[Transfer],0)) AS [Transfer] \r\n" +
            ",SUM(ISNULL(DIS.[Sarf],0)) AS [Sarf],SUM(ISNULL(DIS.[Bedelsiz],0)) AS [Bedelsiz],SUM(ISNULL(DIS.[Çöp],0)) AS [Çöp] \r\n" +
            ",SUM(ISNULL(DIS.[Çimlenme Çöp],0)) AS [Çimlenme Çöp],SUM(ISNULL(DIS.[Satış],0)) AS [Satış],SUM(ISNULL(DIS.DSSTOK,0)) AS [DS Stok] \r\n" +
            ",CAST('Satış aynı ürün ve işyeri altında birden fazla ekim numarasına yazılmış; miktar ve SMM birden fazla kez etkilenebilir' AS NVARCHAR(200)) AS [Muhtemel Neden] \r\n" +
            "FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] DIS \r\n" +
            "WHERE DIS.GRUPKODU=5 AND ISNULL(DIS.[Satış],0)<>0 AND \r\n" +
            "(SELECT COUNT(DISTINCT IC.[Ekim No]) FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] IC WHERE IC.GRUPKODU=5 AND IC.BRANCH=DIS.BRANCH AND IC.ITEMREF=DIS.ITEMREF AND ISNULL(IC.[Satış],0)<>0)>1 \r\n" +
            "GROUP BY DIS.BRANCH,DIS.GRUPADI,DIS.[Ünite Kodu],DIS.[Ünite Adı],DIS.ACTLINE,DIS.[Ekim No],DIS.[Kalem Adı],DIS.ITEMREF \r\n" +
            "UNION ALL   \r\n" +
            "select '" + period + "' as Dönem,'Dönem sonu negatif olan satırlar' as [Durum],BRANCH AS İşyeri,GRUPADI as [Grup Adı],[Ekim No],[Kalem Adı],[Kalem Kodu] =(SELECT ITEMS.CODE FROM " + logodatabase + ".DBO.LG_"+firmno+"_ITEMS ITEMS WHERE ITEMS.LOGICALREF=DIS.ITEMREF),[Ünite Kodu],[Ünite Adı] , SUM(DSSTOK) as Miktar \r\n" +
            ",SUM(ISNULL(Stok,0)) AS Stok \r\n" +
            ",SUM(ISNULL([Üretim],0)) AS [Üretim] \r\n" +
            ",SUM(ISNULL([Transfer],0)) AS [Transfer] \r\n" +
            ",SUM(ISNULL([Sarf],0)) AS [Sarf] \r\n" +
            ",SUM(ISNULL([Bedelsiz],0)) AS [Bedelsiz] \r\n" +
            ",SUM(ISNULL([Çöp],0)) AS [Çöp] \r\n" +
            ",SUM(ISNULL([Çimlenme Çöp],0)) AS [Çimlenme Çöp] \r\n" +
            ",SUM(ISNULL([Satış],0)) AS [Satış] \r\n" +
            ",SUM(ISNULL(DSSTOK,0)) AS [DS Stok] \r\n" +
            ",CAST(CASE \r\n" +
            "WHEN (SELECT COUNT(DISTINCT IC.[Ekim No]) FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] IC WHERE IC.GRUPKODU = 5 AND IC.BRANCH = DIS.BRANCH AND IC.ITEMREF = DIS.ITEMREF AND ISNULL(IC.[Satış],0) <> 0) > 1 THEN 'Satış aynı ürün/işyeri altında birden fazla ekime yazılmış olabilir' \r\n" +
            "WHEN ABS(SUM(ISNULL([Satış],0))) > ABS(SUM(ISNULL(Stok,0)) + SUM(ISNULL([Üretim],0)) + SUM(ISNULL([Transfer],0)) + SUM(ISNULL([Bedelsiz],0))) THEN 'Satış miktarı mevcut stok/üretimden yüksek görünüyor' \r\n" +
            "WHEN SUM(ISNULL([Çimlenme Çöp],0)) < 0 THEN 'Sayım/çimlenme çöp düzeltmesi DS stokunu negatife çekiyor' \r\n" +
            "WHEN SUM(ISNULL([Sarf],0)) < 0 THEN 'Sarf çıkışı DS stokunu negatife çekiyor' \r\n" +
            "ELSE 'Stok + üretim + transfer, çıkışları karşılamıyor' END AS NVARCHAR(200)) AS [Muhtemel Neden] FROM  \r\n" +
            "[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] DIS group by   GRUPADI,[Ünite Kodu],[Ünite Adı],ACTLINE,[Ekim No] ,BRANCH,[Kalem Adı],ITEMREF  \r\n" +
            "HAVING SUM(DSSTOK)<0  \r\n" +
            "UNION ALL   \r\n" +
            "select '" + period + "' as Dönem,'Aşı girişi olmayan anaç ve üst satırları' as [Durum],BRANCH AS İşyeri,GRUPADI as [Grup Adı],[Ekim No],[Kalem Adı],[Kalem Kodu] =(SELECT ITEMS.CODE FROM " + logodatabase + ".DBO.LG_"+firmno+"_ITEMS ITEMS WHERE ITEMS.LOGICALREF=DIS.ITEMREF),[Ünite Kodu],[Ünite Adı] , SUM(Sarf) as Miktar \r\n" +
            bosDetayKolonlari +
            ",CAST('Aşılı üründe anaç/üst bağlantısı veya STCOMPLN reçete eşleşmesi eksik' AS NVARCHAR(200)) AS [Muhtemel Neden] from [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] DIS  WHERE GRUPKODU = 5  AND  \r\n" +
            "ITEMREF not IN(SELECT STCREF FROM MALIYET.dbo.[ML_"+firmno+"_" + versiyon + "_STCOMPLN_" + period + "] STCOMPLN WHERE MAINCREF " +
            "" +
            "IN (SELECT ITEMREF FROM [ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] IC WHERE GRUPKODU = 3 AND DIS.BRANCH = IC.BRANCH AND Üretim>0) AND STCOMPLN.LINENO_ IN (1,2)" +
            "" +
            "" +
            ") AND SARF<0   \r\n" +
            "GROUP BY  BRANCH, GRUPADI, [Ünite Adı], [Ünite Kodu], ACTLINE, [Ekim No], [Kalem Adı], ITEMREF  \r\n"+


            "UNION ALL  \r\n" +
            "select '" + period + "' as Dönem,'Dönem sonu miktarı bulunan ekimhane ve aşı odaları' as [Durum],BRANCH AS İşyeri,  \r\n" +
            "GRUPADI as [Grup Adı],[Ekim No],[Kalem Adı],[Kalem Kodu] =(SELECT ITEMS.CODE FROM " + logodatabase + ".DBO.LG_"+firmno+"_ITEMS ITEMS WHERE ITEMS.LOGICALREF=DIS.ITEMREF),[Ünite Kodu],[Ünite Adı] ,   \r\n" +
            "SUM(DSSTOK) as Miktar \r\n" +
            bosDetayKolonlari +
            ",CAST('Erken safhada dönem sonu stok kalmış; sonraki safhaya üretim/transfer kontrol edilmeli' AS NVARCHAR(200)) AS [Muhtemel Neden] from[ML_"+firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "] DIS WHERE GRUPKODU IN(1,3)   GROUP BY  BRANCH, GRUPADI, [Ünite Adı], [Ünite Kodu], ACTLINE, [Ekim No], [Kalem Adı], ITEMREF HAVING SUM(DSSTOK)>0  \r\n";

            return tabloKontrolu + "SELECT HATA.*,CAST(1 AS BIT) AS [Analiz Hazır] FROM (\r\n" + _select + "\r\n) HATA";
        }

        public static string MaliyetSonucHataTespitRaporu(string period, string versiyon)
        {
            string maliyetTablosu = "[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_" + period + "]";
            string kategoriTablosu = "[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period + "]";

            string _select =
            "IF OBJECT_ID(N'dbo." + maliyetTablosu + "', N'U') IS NULL OR OBJECT_ID(N'dbo." + kategoriTablosu + "', N'U') IS NULL \r\n" +
            "BEGIN \r\n" +
            "SELECT CAST(N'Bilgi' AS NVARCHAR(20)) AS [Önem] \r\n" +
            ",CAST(N'Maliyet sonucu bulunamadı' AS NVARCHAR(100)) AS [Kontrol] \r\n" +
            ",CAST(NULL AS INT) AS [İşyeri] \r\n" +
            ",CAST(NULL AS INT) AS [Ekim No] \r\n" +
            ",CAST(NULL AS NVARCHAR(20)) AS [Safha] \r\n" +
            ",CAST(NULL AS NVARCHAR(200)) AS [Kalem Adı] \r\n" +
            ",CAST(NULL AS NVARCHAR(50)) AS [Kalem Kodu] \r\n" +
            ",CAST(NULL AS INT) AS [Kayıt Sayısı] \r\n" +
            ",CAST(NULL AS FLOAT) AS [Miktar] \r\n" +
            ",CAST(NULL AS DECIMAL(20,2)) AS [Maliyet Tutarı] \r\n" +
            ",CAST(NULL AS DECIMAL(20,2)) AS [Kategori Tutarı] \r\n" +
            ",CAST(NULL AS DECIMAL(20,2)) AS [Tohum Tutarı] \r\n" +
            ",CAST(NULL AS DECIMAL(20,2)) AS [Tohum Birim Maliyeti] \r\n" +
            ",CAST(NULL AS DECIMAL(20,2)) AS [Tohum Payı %] \r\n" +
            ",CAST(NULL AS DECIMAL(20,2)) AS [Fark / Risk Tutarı] \r\n" +
            ",CAST(NULL AS INT) AS [Maliyet Hesap Ref] \r\n" +
            ",CAST(N'Seçili dönem ve versiyon için maliyet sonuç tabloları henüz oluşmamış' AS NVARCHAR(300)) AS [Muhtemel Neden] \r\n" +
            ",CAST(N'Önce hazırlık tablolarını oluşturup maliyeti çalıştırın.' AS NVARCHAR(300)) AS [Önerilen Kontrol] \r\n" +
            "RETURN \r\n" +
            "END \r\n" +
            ";WITH Satis AS \r\n" +
            "( \r\n" +
            "SELECT M.LOGICAREF,M.ITEMREF,M.LOTREF,M.EKIMNO,M.ACTLINE,M.SAFHA,M.BRANCH,M.TRCODE,ISNULL(M.MIKTAR,0) AS MIKTAR,ISNULL(M.TUTAR,0) AS TUTAR \r\n" +
            "FROM " + maliyetTablosu + " M WHERE M.TRCODE IN (7,507) \r\n" +
            "), \r\n" +
            "Kategori AS \r\n" +
            "( \r\n" +
            "SELECT K.MALIYETHESAPREF,SUM(ISNULL(K.TUTAR,0)) AS KategoriTutari \r\n" +
            ",SUM(CASE WHEN K.KATEGORI='D010' THEN ISNULL(K.TUTAR,0) ELSE 0 END) AS D010Tutari \r\n" +
            "FROM " + kategoriTablosu + " K INNER JOIN Satis S ON S.LOGICAREF=K.MALIYETHESAPREF \r\n" +
            "GROUP BY K.MALIYETHESAPREF \r\n" +
            "), \r\n" +
            "SatisGruplari AS \r\n" +
            "( \r\n" +
            "SELECT S.BRANCH,S.EKIMNO,S.ACTLINE,S.SAFHA,MIN(S.ITEMREF) AS ITEMREF,COUNT(DISTINCT S.ITEMREF) AS UrunSayisi \r\n" +
            ",COUNT(*) AS KayitSayisi,SUM(ABS(S.MIKTAR)) AS Miktar,SUM(ABS(S.TUTAR)) AS MaliyetTutari \r\n" +
            ",SUM(ABS(ISNULL(K.KategoriTutari,0))) AS KategoriTutari \r\n" +
            ",SUM(CASE WHEN " + fitapdatabase + ".DBO.F(SOURCEITEMS.CODE)='T' THEN ABS(ISNULL(K.D010Tutari,0)) ELSE 0 END) AS TohumTutari \r\n" +
            "FROM Satis S LEFT JOIN Kategori K ON K.MALIYETHESAPREF=S.LOGICAREF \r\n" +
            "LEFT JOIN " + logodatabase + ".[dbo].LG_" + firmno + "_ITEMS SOURCEITEMS ON SOURCEITEMS.LOGICALREF=S.ITEMREF \r\n" +
            "WHERE S.TRCODE=507 \r\n" +
            "GROUP BY S.BRANCH,S.EKIMNO,S.ACTLINE,S.SAFHA HAVING COUNT(*)>1 \r\n" +
            ") \r\n" +
            "SELECT CAST(CASE WHEN ABS(ABS(S.TUTAR)-ABS(ISNULL(K.KategoriTutari,0)))>CASE WHEN ABS(S.TUTAR)*0.01>1 THEN ABS(S.TUTAR)*0.01 ELSE 1 END THEN N'Kritik' ELSE N'Uyarı' END AS NVARCHAR(20)) AS [Önem] \r\n" +
            ",CAST(N'Kayıt-kategori tutar farkı' AS NVARCHAR(100)) AS [Kontrol] \r\n" +
            ",S.BRANCH AS [İşyeri],S.EKIMNO AS [Ekim No],CAST(S.SAFHA AS NVARCHAR(20)) AS [Safha] \r\n" +
            ",CAST(ITEMS.NAME AS NVARCHAR(200)) AS [Kalem Adı],CAST(ITEMS.CODE AS NVARCHAR(50)) AS [Kalem Kodu] \r\n" +
            ",1 AS [Kayıt Sayısı],ABS(S.MIKTAR) AS [Miktar],CAST(ABS(S.TUTAR) AS DECIMAL(20,2)) AS [Maliyet Tutarı] \r\n" +
            ",CAST(ABS(ISNULL(K.KategoriTutari,0)) AS DECIMAL(20,2)) AS [Kategori Tutarı] \r\n" +
            ",CAST(CASE WHEN " + fitapdatabase + ".DBO.F(ITEMS.CODE)='T' THEN ABS(ISNULL(K.D010Tutari,0)) ELSE 0 END AS DECIMAL(20,2)) AS [Tohum Tutarı] \r\n" +
            ",CAST(CASE WHEN " + fitapdatabase + ".DBO.F(ITEMS.CODE)='T' THEN ABS(ISNULL(K.D010Tutari,0))/NULLIF(ABS(S.MIKTAR),0) ELSE 0 END AS DECIMAL(20,2)) AS [Tohum Birim Maliyeti] \r\n" +
            ",CAST(CASE WHEN " + fitapdatabase + ".DBO.F(ITEMS.CODE)='T' THEN ABS(ISNULL(K.D010Tutari,0))/NULLIF(ABS(S.TUTAR),0)*100 ELSE 0 END AS DECIMAL(20,2)) AS [Tohum Payı %] \r\n" +
            ",CAST(ABS(ABS(S.TUTAR)-ABS(ISNULL(K.KategoriTutari,0))) AS DECIMAL(20,2)) AS [Fark / Risk Tutarı] \r\n" +
            ",S.LOGICAREF AS [Maliyet Hesap Ref] \r\n" +
            ",CAST(CASE WHEN K.MALIYETHESAPREF IS NULL THEN N'Satış maliyet kaydının kategori dağılımı oluşmamış' ELSE N'Toplam maliyet ile kategori dağılımı eşleşmiyor' END AS NVARCHAR(300)) AS [Muhtemel Neden] \r\n" +
            ",CAST(N'Maliyet hesap referansındaki kategori satırlarını ve toplam TUTAR güncellemesini karşılaştırın.' AS NVARCHAR(300)) AS [Önerilen Kontrol] \r\n" +
            "FROM Satis S LEFT JOIN Kategori K ON K.MALIYETHESAPREF=S.LOGICAREF \r\n" +
            "LEFT JOIN " + logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF=S.ITEMREF \r\n" +
            "WHERE ABS(ABS(S.TUTAR)-ABS(ISNULL(K.KategoriTutari,0)))>0.01 \r\n" +
            "UNION ALL \r\n" +
            "SELECT CAST(N'Kritik' AS NVARCHAR(20)) AS [Önem],CAST(N'SMM/tohum raporunda tekrar riski' AS NVARCHAR(100)) AS [Kontrol] \r\n" +
            ",SG.BRANCH AS [İşyeri],SG.EKIMNO AS [Ekim No],CAST(SG.SAFHA AS NVARCHAR(20)) AS [Safha] \r\n" +
            ",CAST(CASE WHEN SG.UrunSayisi=1 THEN ITEMS.NAME ELSE N'Birden fazla ürün' END AS NVARCHAR(200)) AS [Kalem Adı] \r\n" +
            ",CAST(CASE WHEN SG.UrunSayisi=1 THEN ITEMS.CODE ELSE N'Çoklu' END AS NVARCHAR(50)) AS [Kalem Kodu] \r\n" +
            ",SG.KayitSayisi AS [Kayıt Sayısı],SG.Miktar AS [Miktar],CAST(SG.MaliyetTutari AS DECIMAL(20,2)) AS [Maliyet Tutarı] \r\n" +
            ",CAST(SG.KategoriTutari AS DECIMAL(20,2)) AS [Kategori Tutarı] \r\n" +
            ",CAST(SG.TohumTutari AS DECIMAL(20,2)) AS [Tohum Tutarı] \r\n" +
            ",CAST(SG.TohumTutari/NULLIF(SG.Miktar,0) AS DECIMAL(20,2)) AS [Tohum Birim Maliyeti] \r\n" +
            ",CAST(SG.TohumTutari/NULLIF(SG.MaliyetTutari,0)*100 AS DECIMAL(20,2)) AS [Tohum Payı %] \r\n" +
            ",CAST(SG.MaliyetTutari*(SG.KayitSayisi-1) AS DECIMAL(20,2)) AS [Fark / Risk Tutarı] \r\n" +
            ",CAST(NULL AS INT) AS [Maliyet Hesap Ref] \r\n" +
            ",CAST(N'Aynı ekim, işyeri, safha ve aktivite için birden fazla 507 satış kaydı var; SMM ve tohum tutarı grup toplamını her kayıt için yeniden toplayabilir' AS NVARCHAR(300)) AS [Muhtemel Neden] \r\n" +
            ",CAST(N'507 kayıtlarını ürün ve lot bazında inceleyin; satış raporu toplamını benzersiz maliyet referansı üzerinden karşılaştırın.' AS NVARCHAR(300)) AS [Önerilen Kontrol] \r\n" +
            "FROM SatisGruplari SG LEFT JOIN " + logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF=SG.ITEMREF \r\n" +
            "UNION ALL \r\n" +
            "SELECT CAST(N'Kritik' AS NVARCHAR(20)) AS [Önem],CAST(N'Miktarsız maliyet kaydı' AS NVARCHAR(100)) AS [Kontrol] \r\n" +
            ",S.BRANCH AS [İşyeri],S.EKIMNO AS [Ekim No],CAST(S.SAFHA AS NVARCHAR(20)) AS [Safha] \r\n" +
            ",CAST(ITEMS.NAME AS NVARCHAR(200)) AS [Kalem Adı],CAST(ITEMS.CODE AS NVARCHAR(50)) AS [Kalem Kodu] \r\n" +
            ",1 AS [Kayıt Sayısı],ABS(S.MIKTAR) AS [Miktar],CAST(ABS(S.TUTAR) AS DECIMAL(20,2)) AS [Maliyet Tutarı] \r\n" +
            ",CAST(ABS(ISNULL(K.KategoriTutari,0)) AS DECIMAL(20,2)) AS [Kategori Tutarı] \r\n" +
            ",CAST(CASE WHEN " + fitapdatabase + ".DBO.F(ITEMS.CODE)='T' THEN ABS(ISNULL(K.D010Tutari,0)) ELSE 0 END AS DECIMAL(20,2)) AS [Tohum Tutarı] \r\n" +
            ",CAST(NULL AS DECIMAL(20,2)) AS [Tohum Birim Maliyeti] \r\n" +
            ",CAST(NULL AS DECIMAL(20,2)) AS [Tohum Payı %] \r\n" +
            ",CAST(ABS(S.TUTAR) AS DECIMAL(20,2)) AS [Fark / Risk Tutarı],S.LOGICAREF AS [Maliyet Hesap Ref] \r\n" +
            ",CAST(N'Miktar sıfır olduğu halde satış maliyet tutarı oluşmuş' AS NVARCHAR(300)) AS [Muhtemel Neden] \r\n" +
            ",CAST(N'Kaynak hareket miktarını ve maliyet satırının oluşturulma aşamasını kontrol edin.' AS NVARCHAR(300)) AS [Önerilen Kontrol] \r\n" +
            "FROM Satis S LEFT JOIN Kategori K ON K.MALIYETHESAPREF=S.LOGICAREF \r\n" +
            "LEFT JOIN " + logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF=S.ITEMREF \r\n" +
            "WHERE ABS(S.MIKTAR)<0.000001 AND ABS(S.TUTAR)>0.01 \r\n" +
            // D2: TRCODE 590 sayim duzeltmesi satirlari gorunur olsun (kalan tutar sessizce kapanmasin).
            "UNION ALL \r\n" +
            "SELECT CAST(CASE WHEN ABS(ISNULL(SD.TUTAR,0))>100000 THEN N'Kritik' ELSE N'Uyarı' END AS NVARCHAR(20)) AS [Önem] \r\n" +
            ",CAST(CASE WHEN SD.KAYNAKEKIMNO=-4 THEN N'Sayım düzeltmesi (satışlı ekim: SMM kalıntısı)' ELSE N'Sayım düzeltmesi (DS stok 0)' END AS NVARCHAR(100)) AS [Kontrol] \r\n" +
            ",SD.BRANCH AS [İşyeri],SD.EKIMNO AS [Ekim No],CAST(SD.SAFHA AS NVARCHAR(20)) AS [Safha] \r\n" +
            ",CAST(ITEMS.NAME AS NVARCHAR(200)) AS [Kalem Adı],CAST(ITEMS.CODE AS NVARCHAR(50)) AS [Kalem Kodu] \r\n" +
            ",1 AS [Kayıt Sayısı],ABS(ISNULL(SD.MIKTAR,0)) AS [Miktar],CAST(ISNULL(SD.TUTAR,0) AS DECIMAL(20,2)) AS [Maliyet Tutarı] \r\n" +
            ",CAST(ISNULL(SDK.KategoriTutari,0) AS DECIMAL(20,2)) AS [Kategori Tutarı] \r\n" +
            ",CAST(NULL AS DECIMAL(20,2)) AS [Tohum Tutarı],CAST(NULL AS DECIMAL(20,2)) AS [Tohum Birim Maliyeti],CAST(NULL AS DECIMAL(20,2)) AS [Tohum Payı %] \r\n" +
            ",CAST(ABS(ISNULL(SD.TUTAR,0)) AS DECIMAL(20,2)) AS [Fark / Risk Tutarı],SD.LOGICAREF AS [Maliyet Hesap Ref] \r\n" +
            ",CAST(CASE WHEN SD.KAYNAKEKIMNO=-4 THEN N'Dönem sonu stoku 0 olan satışlı ekimde 507 kullanılabilir tutardan farklı dağılmış (satış katsayısı 1''i aşmış ya da üretim tutarı eksik); fark 590 ile kapatıldı, SMM düzeltilmedi' ELSE N'Dönem sonu stoku 0 olan yarımamulde kalan tutar 515 yerine TRCODE 590 Sayım Düzeltmesi ile kapatıldı; devretmez, SMM''ye girmez' END AS NVARCHAR(300)) AS [Muhtemel Neden] \r\n" +
            ",CAST(N'Sayım farkını, negatif devri ve sarf/satış katsayısını inceleyin; tutar muhasebede sayım düzeltmesi kalemine alınır.' AS NVARCHAR(300)) AS [Önerilen Kontrol] \r\n" +
            "FROM " + maliyetTablosu + " SD \r\n" +
            "OUTER APPLY (SELECT SUM(ISNULL(K2.TUTAR,0)) AS KategoriTutari FROM " + kategoriTablosu + " K2 WHERE K2.MALIYETHESAPREF=SD.LOGICAREF) SDK \r\n" +
            "LEFT JOIN " + logodatabase + ".[dbo].LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF=SD.ITEMREF \r\n" +
            "WHERE SD.TRCODE=590 AND ABS(ISNULL(SD.TUTAR,0))>1 \r\n";

            return _select;
        }

        public static string DagitimsizUniteHataTespitRaporu(string period, string versiyon)
        {
            string yarimamulTablosu = "[ML_" + firmno + "_" + versiyon + "_YARIMAMUL_MIKTAR_" + period + "]";
            string operasyonTablosu = "[ML_" + firmno + "_" + versiyon + "_MALIYETHESAP_OPERASYON_" + period + "]";
            string _select =
            "IF OBJECT_ID(N'dbo." + yarimamulTablosu + "', N'U') IS NULL OR OBJECT_ID(N'dbo." + operasyonTablosu + "', N'U') IS NULL \r\n" +
            "BEGIN SELECT CAST(NULL AS NVARCHAR(50)) AS [Ünite Kodu],CAST(NULL AS NVARCHAR(200)) AS [Ünite Adı],CAST(0 AS BIT) AS [Analiz Hazır] RETURN END \r\n" +
            "SELECT[Ünite Kodu],[Ünite Adı],CAST(1 AS BIT) AS [Analiz Hazır] FROM [ML_"+firmno+"_"+ versiyon + "_YARIMAMUL_MIKTAR_" + period + "] WHERE[Ünite Kodu] NOT IN  \r\n" +
            "(  \r\n" +
            "SELECT [Ünite Kodu] FROM [ML_"+firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + period + "]  \r\n" + 
            ")   \r\n" +
            "GROUP BY[Ünite Kodu],[Ünite Adı]  \r\n";
            return _select;

        }
        public static string EkimSarflarToplam(string ekimno, string actline, string Unite, string period,string versiyon)
        {
            string _select = "select  MALIYETHESAP.TRCODE,MALIYETHESAP.ITEMREF   ,MALIYETHESAP.MIKTAR,MALIYETHESAP_KATEGORI.KATEGORI,  (MALIYETHESAP_KATEGORI.TUTAR)  AS TUTAR  from [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_" + period + "] MALIYETHESAP   \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE     \r\n" +
            "LEFT JOIN ML_"+firmno+"_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF    \r\n" +
            "LEFT JOIN ML_"+firmno+"_UNITEGRUP UNITEGRUP ON UNITEGRUP.CODE = MALIYETHESAP.SAFHA  \r\n" +
            "LEFT JOIN  [ML_"+firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF    \r\n" +
            "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF     \r\n" +
            "WHERE 1=1    and MALIYETHESAP.EKIMNO IN  " + ekimno + "  and  MALIYETHESAP.ACTLINE= '" + actline + "' and MALIYETHESAP.UNITEKODU = '" + Unite + "' and IOCODE IN (4)       \r\n";
            return _select;
        }
        public static string UniteGiderListeGeciciSonTurKategoriBazli(string periodkod, string unite, string period,string versiyon,string kategorifiltre)
         {


            string _select = "  select * from [ML_"+firmno+"_"+ versiyon + "_MALIYETHESAP_OPERASYON_" + period + "] WHERE [Ünite Kodu] = '" + unite + "' " + kategorifiltre;
             //string _select = "SELECT  SUM([Tutar]) as Tutar,SUM([Döviz Tutar]) as [Döviz Tutar],  \r\n" +
             //"[Kategori Kodu]   \r\n" + 
            //"FROM [ML_"+firmno+"_MALIYETDAGITIMGECICI_" + period + "]    WHERE  \r\n" +
            //"[Kaynak Ünite Kodu]='" + unite + "' and \r\n" +
            //"TUR ="+sonTur+" GROUP BY [Kategori Kodu]  \r\n";

            return _select;
          }

         public static string PivotTest(string sart, int periodref)
         {

             string _select = "select  PERIOD.KOD AS [DÖNEM],EMCENTER.DEFINITION_ AS [KAYNAK ÜNİTE ADI],EMCENTER.CODE AS [KAYNAK ÜNİTE KODU], ICMAL_PERIOD.TOPLAM_HIZMET_MIKTAR AS [TOPLAM HIZMET MIKTAR], \r\n" +
             "EMCENTERDETAY.DEFINITION_ AS [HEDEF ÜNİTE ADI],EMCENTERDETAY.CODE AS [HEDEF ÜNİTE KODU],ICMAL_PERIOD_DETAY.HIZMET_MIKTAR AS [HİZMET MİKTAR] \r\n" +
             "FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAY \r\n" +
             "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTERDETAY ON EMCENTERDETAY.LOGICALREF = ICMAL_PERIOD_DETAY.EMCENTERREF \r\n" +
             "LEFT JOIN ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIOD ON ICMAL_PERIOD.LOGICALREF = ICMAL_PERIOD_DETAY.ICMALPERIODREF \r\n" +
             "LEFT JOIN ML_"+firmno+"_PERIOD PERIOD ON ICMAL_PERIOD.PERIODREF =PERIOD.LOGICALREF \r\n" +
             "LEFT JOIN ML_"+firmno+"_ICMAL ICMAL  ON ICMAL_PERIOD.ICMALREF = ICMAL.LOGICALREF  \r\n" +
             "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = ICMAL.EMCENTERREF where PERIOD.LOGICALREF  = " + periodref + " ORDER BY PERIOD.TARIH1,ICMAL.EMCENTERREF,ICMAL_PERIOD_DETAY.EMCENTERREF \r\n";
             return _select;
         }
         public static string PivotTestDagilim(string sart, int periodref)
         {
             string _select = "select  PERIOD.KOD AS [DÖNEM], \r\n" +
             "EMCENTER.DEFINITION_ AS [KAYNAK ÜNİTE ADI], \r\n" +
             "EMCENTER.CODE AS [KAYNAK ÜNİTE KODU], \r\n" +
             "ICMAL_PERIOD.TOPLAM_HIZMET_MIKTAR AS [TOPLAM HIZMET MIKTAR], \r\n" +
             "EMCENTERDETAY.DEFINITION_ AS [HEDEF ÜNİTE ADI], \r\n" +
             "EMCENTERDETAY.CODE AS [HEDEF ÜNİTE KODU], \r\n" +
             "CASE WHEN DEGISKEN_HESAP_TIP.LOGICALREF = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE   ICMAL_PERIOD_DETAYIC.EMCENTERREF =EMCENTERDETAY.LOGICALREF AND ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE ICMAL_PERIOD_DETAY.HIZMET_MIKTAR END AS [HİZMET MİKTAR], \r\n" +
             "DEGISKEN_HESAP_TIP.KOD, \r\n" +
             "EMCENTER.LOGICALREF \r\n" +
             "FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAY \r\n" +
             "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTERDETAY ON EMCENTERDETAY.LOGICALREF = ICMAL_PERIOD_DETAY.EMCENTERREF \r\n" +
             "LEFT JOIN ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIOD ON ICMAL_PERIOD.LOGICALREF = ICMAL_PERIOD_DETAY.ICMALPERIODREF \r\n" +
             "LEFT JOIN ML_"+firmno+"_PERIOD PERIOD ON ICMAL_PERIOD.PERIODREF =PERIOD.LOGICALREF \r\n" +
             "LEFT JOIN ML_"+firmno+"_ICMAL ICMAL  ON ICMAL_PERIOD.ICMALREF = ICMAL.LOGICALREF  \r\n" +
             "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = ICMAL.EMCENTERREF  \r\n" +
             "LEFT JOIN ML_"+firmno+"_UNITE UNITE ON UNITE.EMCENTERREF = EMCENTER.LOGICALREF \r\n" +
             "LEFT JOIN [ML_"+firmno+"_DEGISKEN_HESAP_TIP]  DEGISKEN_HESAP_TIP ON  UNITE.DEGISKEN_HESAP_TIPREF = DEGISKEN_HESAP_TIP.LOGICALREF \r\n" +
             "where PERIOD.LOGICALREF = " + periodref + " ORDER BY PERIOD.TARIH1,ICMAL.EMCENTERREF,ICMAL_PERIOD_DETAY.EMCENTERREF \r\n";
             return _select;
 
         }
         public static string KaynakHedefUniteOran(string sart, int periodref)
         {


             //string _select = "SELECT *,   ORAN =CAST( (100 * [HİZMET MİKTAR] /  [TOPLAM HİZMET MİKTAR] ) AS DECIMAL(18,4)) FROM (  \r\n" +
             //"select  PERIOD.KOD AS [DÖNEM], \r\n" +
             //"EMCENTER.DEFINITION_ AS [KAYNAK ÜNİTE ADI], \r\n" +
             //"EMCENTER.CODE AS [KAYNAK ÜNİTE KODU], \r\n" +
             //"ICMAL.TOPLAM_HIZMET_MIKTAR AS [TOPLAM HIZMET MIKTAR], \r\n" +
             //"EMCENTERDETAY.DEFINITION_ AS [HEDEF ÜNİTE ADI],\r\n" +
             //"EMCENTERDETAY.CODE AS [HEDEF ÜNİTE KODU],  \r\n" +
             //"HIZMET_MIKTAR AS [DÖNEM_HİZMET], \r\n" +
             //"CASE WHEN DEGISKEN_HESAP_TIP.LOGICALREF = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE   ICMAL_PERIOD_DETAYIC.EMCENTERREF =EMCENTERDETAY.LOGICALREF AND ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE ICMAL_PERIOD_DETAY.HIZMET_MIKTAR END AS [HİZMET MİKTAR], \r\n" +
             //"CASE WHEN DEGISKEN_HESAP_TIP.LOGICALREF = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE     ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE     ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF =PERIOD.LOGICALREF )    ) END AS [TOPLAM HİZMET MİKTAR], \r\n" +


             //"DEGISKEN_HESAP_TIP.KOD, \r\n" +
             //"EMCENTER.LOGICALREF \r\n" +
             //"FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAY \r\n" +
             //"LEFT JOIN LG_"+firmno+"_EMCENTER EMCENTERDETAY ON EMCENTERDETAY.LOGICALREF = ICMAL_PERIOD_DETAY.EMCENTERREF \r\n" +
             //"LEFT JOIN ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIOD ON ICMAL_PERIOD.LOGICALREF = ICMAL_PERIOD_DETAY.ICMALPERIODREF \r\n" +
             //"LEFT JOIN ML_"+firmno+"_PERIOD PERIOD ON ICMAL_PERIOD.PERIODREF =PERIOD.LOGICALREF \r\n" +
             //"LEFT JOIN ML_"+firmno+"_ICMAL ICMAL  ON ICMAL_PERIOD.ICMALREF = ICMAL.LOGICALREF  \r\n" +
             //"LEFT JOIN LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = ICMAL.EMCENTERREF  \r\n" +
             //"LEFT JOIN ML_"+firmno+"_UNITE UNITE ON UNITE.EMCENTERREF = EMCENTER.LOGICALREF \r\n" +
             //"LEFT JOIN [ML_"+firmno+"_DEGISKEN_HESAP_TIP]  DEGISKEN_HESAP_TIP ON  UNITE.DEGISKEN_HESAP_TIPREF = DEGISKEN_HESAP_TIP.LOGICALREF \r\n" +
             //"where PERIOD.LOGICALREF = " + periodref + " ) V \r\n";
             string _select = "SELECT *, [DEĞİŞKEN ORAN] =ISNULL(CAST( (100 * CAST(  [DEĞİŞKEN HİZMET MİKTAR]  AS DECIMAL(22,14) )  / NULLIF( [DEĞİŞKEN TOPLAM HİZMET MİKTAR] ,0) ) AS DECIMAL(22,14)),0),  \r\n" +
             "[DEĞİŞKEN_ORAN_HESAP] =  CAST( [DEĞİŞKEN HİZMET MİKTAR] AS DECIMAL(22,14))   /   CAST( NULLIF( [DEĞİŞKEN TOPLAM HİZMET MİKTAR], 0) AS DECIMAL(22,14)) ,  \r\n" +
             "[SABİT_ORAN_HESAP] =    CAST(  [DEĞİŞKEN HİZMET MİKTAR]  AS DECIMAL(22,14)) / CAST( NULLIF( [DEĞİŞKEN TOPLAM HİZMET MİKTAR], 0) AS DECIMAL(22,14)),  \r\n" +
             "[SABİT ORAN] = ISNULL(CAST( (100 *  CAST(  [SABİT HİZMET MİKTAR]  AS DECIMAL(22,14) ) /  NULLIF([SABİT TOPLAM HİZMET MİKTAR],0)) AS DECIMAL(22,14)),0) \r\n" +

             "FROM (   \r\n" +
             "select  PERIOD.KOD AS [DÖNEM],  \r\n" +
             "EMCENTER.CODE +' - ' + EMCENTER.DEFINITION_ AS [KAYNAK ÜNİTE ADI],  \r\n" +
             "EMCENTER.CODE AS [KAYNAK ÜNİTE KODU], \r\n" +
             "EMCENTER.SPECODE AS [KAYNAK ÜNİTE TİPİ] ,  \r\n" +
             "ICMAL_PERIOD.TOPLAM_HIZMET_MIKTAR AS [TOPLAM HIZMET MIKTAR], \r\n" +
             "EMCENTERDETAY.CODE +' - ' + EMCENTERDETAY.DEFINITION_ AS [HEDEF ÜNİTE ADI], \r\n" +
             "EMCENTERDETAY.CODE AS [HEDEF ÜNİTE KODU],  \r\n" +
             "EMCENTERDETAY.SPECODE AS [HEDEF ÜNİTE TİPİ],  \r\n" +
             "HIZMET_MIKTAR AS [HİZMET MİKTAR], \r\n" +
             "CASE WHEN DEGISKEN_HESAP_TIP.LOGICALREF = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE   ICMAL_PERIOD_DETAYIC.EMCENTERREF =EMCENTERDETAY.LOGICALREF AND ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE ICMAL_PERIOD_DETAY.HIZMET_MIKTAR END AS [DEĞİŞKEN HİZMET MİKTAR], \r\n" +
             "CASE WHEN DEGISKEN_HESAP_TIP.LOGICALREF = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE     ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE     ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF =PERIOD.LOGICALREF )    ) END AS [DEĞİŞKEN TOPLAM HİZMET MİKTAR], \r\n" +
              "BIRIM.KOD AS BIRIM , \r\n" +
             "CASE WHEN SABIT_HESAP_TIP.LOGICALREF  = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE   ICMAL_PERIOD_DETAYIC.EMCENTERREF =EMCENTERDETAY.LOGICALREF AND ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE ICMAL_PERIOD_DETAY.HIZMET_MIKTAR END AS [SABİT HİZMET MİKTAR],  \r\n" +
             "CASE WHEN SABIT_HESAP_TIP.LOGICALREF  = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE     ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE     ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF =PERIOD.LOGICALREF )    ) END AS [SABİT TOPLAM HİZMET MİKTAR],  \r\n" +
             "DEGISKEN_HESAP_TIP.KOD, \r\n" +
             "EMCENTER.LOGICALREF \r\n" +
             "FROM ML_"+firmno+"_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAY \r\n" +
             "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTERDETAY ON EMCENTERDETAY.LOGICALREF = ICMAL_PERIOD_DETAY.EMCENTERREF \r\n" +
             "LEFT JOIN ML_"+firmno+"_ICMAL_PERIOD ICMAL_PERIOD ON ICMAL_PERIOD.LOGICALREF = ICMAL_PERIOD_DETAY.ICMALPERIODREF \r\n" +
             "LEFT JOIN ML_"+firmno+"_PERIOD PERIOD ON ICMAL_PERIOD.PERIODREF =PERIOD.LOGICALREF \r\n" +
             "LEFT JOIN ML_"+firmno+"_ICMAL ICMAL  ON ICMAL_PERIOD.ICMALREF = ICMAL.LOGICALREF  \r\n" +
             "LEFT JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = ICMAL.EMCENTERREF  \r\n" +
             "LEFT JOIN ML_"+firmno+"_UNITE UNITE ON UNITE.EMCENTERREF = EMCENTER.LOGICALREF \r\n" +
             "LEFT JOIN ML_"+firmno+"_BIRIM BIRIM ON UNITE.BIRIMREF = BIRIM.LOGICALREF \r\n" +
             "LEFT JOIN [ML_"+firmno+"_DEGISKEN_HESAP_TIP]  DEGISKEN_HESAP_TIP ON  UNITE.DEGISKEN_HESAP_TIPREF = DEGISKEN_HESAP_TIP.LOGICALREF \r\n" +
             "LEFT JOIN [ML_"+firmno+"_SABIT_HESAP_TIP]  SABIT_HESAP_TIP ON  UNITE.SABIT_HESAP_TIPREF = SABIT_HESAP_TIP.LOGICALREF \r\n" +
             "where   HIZMET_MIKTAR >0  and ICMAL.LOGICALREF IS NOT NULL AND ICMAL_PERIOD.LOGICALREF IS NOT NULL AND  PERIOD.LOGICALREF = " + periodref + " )  V \r\n";

 

 
 


             return _select;
         }
         public static string DonemSonuStok(string sart, int periodref)
         {


             string _select = "SELECT  \r\n" +
            "[Kalem Kodu]=ITEMS.CODE, \r\n" +
            "[Kalem Açıklaması]=ITEMS.NAME, \r\n" +
            "Lotno=SERILOTN.CODE, \r\n" +
            "Miktar=TOTAMNT, \r\n" +
            "Tutar=TOTVAL, \r\n" +
            "[Tutar USD]=TOTCURR, \r\n" +

            "STOCKREF=ITEMS.LOGICALREF, \r\n" +
            "PRDCOST.STTRANSREF \r\n" +


            "FROM " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_PRDCOST  PRDCOST \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_ITEMS ITEMS ON ITEMS.LOGICALREF=PRDCOST.ITEMREF  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_SLTRANS SLTRANS ON SLTRANS.LOGICALREF=PRDCOST.STTRANSREF  \r\n" +
            "LEFT OUTER JOIN " + Sqltext.logodatabase + ".[dbo].LG_"+firmno+"_01_SERILOTN SERILOTN ON SLTRANS.SLREF=SERILOTN.LOGICALREF where PRDCOST.PRDENDDATE BETWEEN (SELECT DateAdd(mm,1,TARIH1) FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ")  AND  (SELECT DateAdd(mm,1,TARIH2) FROM ML_"+firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n";


             return _select;
         }
    }


}
