using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Maliyet
{
    public static class sqltext
    {
        public static string PeriodTumListe(string sart)
        {
            string _select = " SELECT * from ML_004_PERIOD WHERE 1=1   " + sart;


            return _select;
        }
        public static string PeriodListe(string sart)
        {
            string _select = " SELECT * from ML_004_PERIOD WHERE 1=1 and AKTIF='1' "+sart;


            return _select;
        }

          public static string KategoriListe(string period)
        {
           // string _select = "SELECT DISTINCT KATEGORI FROM [ML_004_MALIYETHESAP_KATEGORI_"+period+"]";

            string _select = "SELECT * FROM ML_004_KATEGORI";

            return _select;
        }


        public static string KategoriToplam(string period,string sart,string kategori,string fieldname)
        {

            string _select =
             "SELECT KATEGORI,SUM(ISNULL(TUTAR,0)) AS  TUTAR,SATIRTIPI FROM (SELECT KATEGORI ,sum(ISNULL(TUTAR,0)) as TUTAR,'" + fieldname + "' AS SATIRTIPI FROM [ML_004_MALIYETHESAP_KATEGORI_" + period + "] WHERE KATEGORI ='" + kategori + "' AND  MALIYETHESAPREF IN \r\n" +
             "( \r\n" +
             "select LOGICAREF FROM [ML_004_MALIYETHESAP_" + period + "] WHERE 1=1 " + sart + " \r\n" +
             ") GROUP BY KATEGORI \r\n" +
             "UNION ALL  \r\n" +
             "SELECT '" + kategori + "' AS KATEGORI,0 AS TUTAR, '" + fieldname + "' as SATIRTIPI  ) v GROUP BY KATEGORI,SATIRTIPI \r\n";

            return _select;
        }

        public static string OperasyonKategoriToplam(string period, string sart, string kategori, string fieldname)
        {


            string _select = "SELECT [Kategori Kodu] AS KATEGORI, SUM([Tutar]) as TUTAR, '" + fieldname + "' AS SATIRTIPI    \r\n" +
            "    \r\n" +

           "FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + period+ "] LEFT OUTER JOIN LG_004_EMCENTER EMCENTERBASLANGIC ON EMCENTERBASLANGIC.CODE=[Başlangıç Ünite Kodu]  LEFT OUTER JOIN LG_004_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + period + "])  AND [Kategori Kodu] ='" + kategori + "' GROUP BY  [Kategori Kodu]  ";


            return _select;
        }

    
        
        public static string IcmalRaporDistinct(string sart, string distinct,string period)
        {
            string _select = "select  DISTINCT " + distinct + "     from [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP  \r\n" +
            "LEFT JOIN LG_004_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_004_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_004_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF   \r\n" +
            "LEFT JOIN  [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF  \r\n" +

            "LEFT JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "WHERE 1=1   " + sart + "   \r\n";

            return _select;
        }


        public static string IcmalRaporGrup(string sart,string satirtipi,string satirtipfiltre ,string period)
        {
            string _select = "select *,  TUTAR /NULLIF(MIKTAR,0)  as BIRIMMALIYET from ( select '" + satirtipi + "' as SATIRTIPI,MALIYETHESAP.ACTLINE,MALIYETHESAP.UNITEKODU,EMCENTER.DEFINITION_,SUM(ISNULL(  MALIYETHESAP.MIKTAR   ,0))  AS MIKTAR, ( SELECT  SUM( MALIYETHESAP_KATEGORI.TUTAR) FROM [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN (MALIYETHESAP.LOGICAREF) )      AS TUTAR  from [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN LG_004_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_004_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_004_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF   \r\n" +
            //"LEFT JOIN  [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF  \r\n" +
            "LEFT JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "WHERE 1=1  " + sart +" "+satirtipfiltre + "  \r\n" +
            "GROUP BY  \r\n" +
            " MALIYETHESAP.UNITEKODU,MALIYETHESAP.EKIMNO,MALIYETHESAP.ACTLINE,EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF,MALIYETHESAP.LOGICAREF,MALIYETHESAP.IOCODE )V \r\n";

            return _select;
        }
        public static string IcmalRaporGrupYariMamul(string sart, string satirtipi, string satirtipfiltre,string period)
        {
            string _select = "select *,  TUTAR /NULLIF(MIKTAR,0)  as BIRIMMALIYET from ( select '" + satirtipi + "' as SATIRTIPI,MALIYETHESAP.ACTLINE,MALIYETHESAP.UNITEKODU,EMCENTER.DEFINITION_,SUM(ISNULL(  MALIYETHESAP.MIKTAR   ,0))  AS MIKTAR, ( SELECT  SUM( MALIYETHESAP_KATEGORI.TUTAR) FROM [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN (MALIYETHESAP.LOGICAREF) )     AS TUTAR  from [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN LG_004_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_004_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_004_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF   \r\n" +
                //"LEFT JOIN  [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF  \r\n" +
            "LEFT JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "WHERE 1=1  " + sart + " " + satirtipfiltre + "  \r\n" +
            "GROUP BY  \r\n" +
            " MALIYETHESAP.UNITEKODU,MALIYETHESAP.EKIMNO,MALIYETHESAP.ACTLINE,EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF,MALIYETHESAP.LOGICAREF,MALIYETHESAP.IOCODE )V \r\n";

            return _select;
        }



        public static string IcmalRaporGrupYariMamul(string sart, string satirtipi, string satirtipfiltre, string trcode, string iocode,string period)
        {
            string _select = "select *,  TUTAR /NULLIF(MIKTAR,0)  as BIRIMMALIYET from ( select '" + satirtipi + "' as SATIRTIPI,MALIYETHESAP.ACTLINE,MALIYETHESAP.UNITEKODU,EMCENTER.DEFINITION_,SUM(ISNULL(  MALIYETHESAP.MIKTAR   ,0))  AS MIKTAR, ( SELECT  SUM( MALIYETHESAP_KATEGORI.TUTAR) FROM [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN (  (select LOGICAREF from  [ML_004_MALIYETHESAP_" + period + "] ICHESAP WHERE ICHESAP.UNITEKODU = MALIYETHESAP.UNITEKODU AND  ICHESAP.EKIMNO =MALIYETHESAP.EKIMNO AND   ICHESAP.ACTLINE =MALIYETHESAP.ACTLINE  AND ICHESAP.TRCODE IN (" + trcode + ")  AND ICHESAP.IOCODE =" + iocode + ")) )     AS TUTAR  from [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN LG_004_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_004_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_004_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF   \r\n" +
            "LEFT JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "WHERE 1=1  " + sart + " " + satirtipfiltre + "  \r\n" +
            "GROUP BY  \r\n" +
            "MALIYETHESAP.UNITEKODU,MALIYETHESAP.EKIMNO,MALIYETHESAP.ACTLINE,EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF ,MALIYETHESAP.IOCODE )V \r\n";

            return _select;
        }

        public static string IcmalRaporGrupYariMamulSatisDenge(string sart, string satirtipi, string satirtipfiltre, string trcode, string iocode, string period)
        {
            string _select = "select *,  TUTAR /NULLIF(MIKTAR,0)  as BIRIMMALIYET from ( select '" + satirtipi + "' as SATIRTIPI,MALIYETHESAP.ACTLINE,MALIYETHESAP.UNITEKODU,EMCENTER.DEFINITION_,SUM(ISNULL(  MALIYETHESAP.MIKTAR   ,0))  AS MIKTAR, ( SELECT  SUM( MALIYETHESAP_KATEGORI.TUTAR) FROM [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN (  (select LOGICAREF from  [ML_004_MALIYETHESAP_" + period + "] ICHESAP WHERE ICHESAP.UNITEKODU = MALIYETHESAP.UNITEKODU AND  ICHESAP.EKIMNO =MALIYETHESAP.EKIMNO AND   ICHESAP.ACTLINE =MALIYETHESAP.ACTLINE  AND ICHESAP.TRCODE IN (" + trcode + ")  AND ICHESAP.IOCODE =" + iocode + ")) )     AS TUTAR  from [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN LG_004_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_004_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_004_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF   \r\n" +
            "LEFT JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "WHERE 1=1  " + sart + " " + satirtipfiltre + "  \r\n" +
            "GROUP BY  \r\n" +
            "MALIYETHESAP.UNITEKODU,MALIYETHESAP.EKIMNO,MALIYETHESAP.ACTLINE,EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF ,MALIYETHESAP.IOCODE )V \r\n";

            return _select;
        }
        //public static string IcmalRaporGrupYariMamul(string sart, string satirtipi, string satirtipfiltre,string trcode ,string iocode)
        //{
        //    string _select = "select *,  TUTAR /NULLIF(MIKTAR,0)  as BIRIMMALIYET from ( select '" + satirtipi + "' as SATIRTIPI,MALIYETHESAP.UNITEKODU,EMCENTER.DEFINITION_,SUM(ISNULL(  MALIYETHESAP.MIKTAR *  CASE WHEN IOCODE = 1 THEN 1 ELSE -1 END ,0))  AS MIKTAR, ( SELECT  SUM( MALIYETHESAP_KATEGORI.TUTAR) FROM [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI  WHERE MALIYETHESAPREF IN (  (select LOGICAREF from  [ML_004_MALIYETHESAP_" + period + "] ICHESAP WHERE ICHESAP.UNITEKODU = MALIYETHESAP.UNITEKODU AND  ICHESAP.EKIMNO =MALIYETHESAP.EKIMNO AND ICHESAP.TRCODE IN (" + trcode + ") AND ITEMREF>-1 AND ICHESAP.IOCODE =" + iocode + ")) ) *  CASE WHEN IOCODE = 1 THEN 1 ELSE -1 END    AS TUTAR  from [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
        //    "LEFT JOIN LG_004_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
        //    "LEFT JOIN ML_004_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
        //    "LEFT JOIN ML_004_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF   \r\n" +
        //    "LEFT JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
        //    "LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
        //    "WHERE 1=1  " + sart + " " + satirtipfiltre + "  \r\n" +
        //    "GROUP BY  \r\n" +
        //    "MALIYETHESAP.UNITEKODU,MALIYETHESAP.EKIMNO,EMCENTER.DEFINITION_,  ITEMS.NAME ,UNITEGRUP.DEFINITION_ ,MALIYETHESAP.ITEMREF,MALIYETHESAP.LOGICAREF,MALIYETHESAP.IOCODE )V \r\n";

        //    return _select;
        //}

        public static string IcmalRaporKategori(string sart, string satirtipfiltre, string period)
        {
            string _select = "select   (SELECT  DEFINITION_  FROM LG_004_specodes where CODETYPE=1 AND SPECODETYPE =35 AND SPECODE= MALIYETHESAP_KATEGORI.KATEGORI)    as KALEM,MALIYETHESAP_KATEGORI.KATEGORI, SUM(MALIYETHESAP_KATEGORI.TUTAR)  AS TUTAR  from [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN LG_004_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_004_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_004_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF   \r\n" +
            "LEFT JOIN  [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF  \r\n" +
              "LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "LEFT JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "WHERE 1=1   " + sart + " " + satirtipfiltre + "     \r\n" +
            "GROUP BY  \r\n" +
            "  MALIYETHESAP_KATEGORI.KATEGORI ORDER BY MALIYETHESAP_KATEGORI.KATEGORI \r\n";

            return _select;
        }

        public static string IcmalRaporKategoriUretim(string sart, string satirtipfiltre,string period)
        {
            string _select = "SELECT SUM(MIKTAR) AS MIKTAR,SUM(TUTAR) AS TUTAR,KALEM,KATEGORI FROM( select CASE WHEN MALIYETHESAP_KATEGORI.KATEGORI = 'D010' THEN  ITEMS.NAME ELSE (SELECT  DEFINITION_  FROM LG_004_specodes where CODETYPE=1 AND SPECODETYPE =35 AND SPECODE= MALIYETHESAP_KATEGORI.KATEGORI)  END as KALEM, CASE WHEN MALIYETHESAP_KATEGORI.KATEGORI <> 'D010' THEN NULL ELSE MALIYETHESAP.MIKTAR    END as MIKTAR,MALIYETHESAP_KATEGORI.KATEGORI ,  (MALIYETHESAP_KATEGORI.TUTAR)    AS TUTAR  from [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN LG_004_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_004_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_004_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF   \r\n" +
            "INNER JOIN  [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF  \r\n" +
            "LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "LEFT JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "WHERE 1=1   " + sart + " " + satirtipfiltre + "   )v GROUP BY   KALEM,KATEGORI \r\n" +
            " ORDER BY  KATEGORI \r\n";

            return _select;
        }


        public static string DengeRaporKategori(string period , string kategori, string satirtipi,string sart )
        {
            string _select = "SELECT KATEGORI, SUM(TUTAR) AS TUTAR,'"+satirtipi+"' as SATIRTIPI  FROM( select CASE WHEN MALIYETHESAP_KATEGORI.KATEGORI = 'D010' THEN  ITEMS.NAME ELSE (SELECT  DEFINITION_  FROM LG_004_specodes where CODETYPE=1 AND SPECODETYPE =35 AND SPECODE= MALIYETHESAP_KATEGORI.KATEGORI)  END as KALEM, CASE WHEN MALIYETHESAP_KATEGORI.KATEGORI <> 'D010' THEN NULL ELSE MALIYETHESAP.MIKTAR    END as MIKTAR,MALIYETHESAP_KATEGORI.KATEGORI ,  (MALIYETHESAP_KATEGORI.TUTAR)    AS TUTAR  from [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN LG_004_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_004_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF  \r\n" +
            "LEFT JOIN ML_004_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF   \r\n" +
            "INNER JOIN  [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF  \r\n" +
            "LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF   \r\n" +
            "LEFT JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF   \r\n" +
            "WHERE 1=1  and MALIYETHESAP_KATEGORI.KATEGORI ='" + kategori + "'   " +sart+"    )v GROUP BY    KATEGORI \r\n" +
            " ORDER BY  KATEGORI \r\n";
            return _select;
        }
        public static string IcmalRaporBos( string satirtipi )
        {
            string _select = "select '" + satirtipi + "' as SATIRTIPI,NULL AS UNITEKODU,NULL AS  DEFINITION_, NULL AS MIKTAR,  NULL AS TUTAR "; 
        

            return _select;
        }

        
                
        public static string UniteListeKalemDagilim(string sart)
        {
            string _select = " SELECT CODE from LG_004_EMCENTER WHERE 1=1 and  " + sart +" ORDER BY CODE";


            return _select;
        }
        public static string UrunListe(string sart)
        {
            string _select = " SELECT LOGICALREF,CODE,NAME,FITAP_H.DBO.T(ITEMS.CODE,'') AS FIDETIP from LG_004_ITEMS ITEMS WHERE 1=1   and (FITAP_H.DBO.F(ITEMS.CODE) = 'F' or FITAP_H.DBO.F(ITEMS.CODE) = 'A')   " + sart + "  ORDER BY ITEMS.NAME ";


            return _select;
        }
        public static string DuzAsiKontrol(int itemref)
        {
            string _select = " SELECT FITAP_H.DBO.F(ITEMS.CODE) FROM LG_004_ITEMS ITEMS WHERE ITEMS.LOGICALREF =" + itemref;


            return _select;
        }
        public static string UstAnacListe(int itemref)
        {
            string _select = " SELECT STCREF,LINENO_ FROM FITAP_H.DBO.FT_004_STCOMPLN STCOMPLN WHERE STCOMPLN.MAINCREF =" + itemref +" order by LINENO_";


            return _select;
        }
        public static string IcmalPeriodListe(string sart)
        {
            string _select = " SELECT  * from ML_004_ICMAL_PERIOD WHERE 1=1 " + sart;


            return _select;
        }
        public static string PeriodDetayListe(string sart)
        {
            string _select = " SELECT  * from ML_004_ICMAL_PERIOD_DETAY WHERE 1=1 " + sart;


            return _select;
        }
        public static string OperasyonListe(string sart)
        {
            string _select = " SELECT * from ML_004_OPERASYON WHERE 1=1 " + sart;


            return _select;
        }
        public static string RotaListe(string sart)
        {
            string _select = " SELECT * from ML_004_ROTA WHERE 1=1 " + sart;


            return _select;
        }
        public static string RotaOperasyon(string sart)
        {
            string _select = " SELECT * from ML_004_ROTA_OPERASYON WHERE 1=1 " + sart;


            return _select;
        }
        public static string HedefKaynakUnite(string sart)
        {
            string _select = " SELECT * from ML_004_KAYNAK_HEDEF_UNITE WHERE 1=1 " + sart;


            return _select;
        }
        public static string ReceteDetay(string sart)
        {
            string _select = " SELECT * from ML_004_RECETE_DETAY RECETE_DETAY \r\n" +
             
            "WHERE 1=1 " + sart;


            return _select;
        }

        public static string UrunBirim(string itemref)
        {
            string _select = " SELECT CODE,LOGICALREF FROM LG_004_UNITSETL WHERE UNITSETREF=(SELECT UNITSETREF FROM LG_004_ITEMS WHERE LOGICALREF="+itemref+") AND MAINUNIT=1" ;
             
            return _select;
        }
        public static string UniteListe(string sart )
        {
            string _select = "SELECT EMCENTER.LOGICALREF AS EMCENTERLOGICALREF, EMCENTER.CODE AS KOD, EMCENTER.DEFINITION_ AS AD, \r\n" +
            "UNITE.*, \r\n" +
            "[Depo Adı] = L_CAPIWHOUSE.NAME, \r\n" +
            "[Değişken Hesaplama Tipi] = DEGISKEN_HESAP_TIP.AD, \r\n" +
            "[Sabit Hesaplama Tipi] = SABIT_HESAP_TIP.AD, \r\n" +
            "[Birim] = BIRIM.AD, \r\n" +
            "[Ana Ünite Tip] = ANA_UNITE_TIP.AD, \r\n" +
            "[Depo] = L_CAPIWHOUSE.NAME \r\n" +
            "FROM LG_004_EMCENTER EMCENTER \r\n" +
            "LEFT JOIN ML_004_UNITE UNITE ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF  \r\n" +
            "LEFT JOIN  ML_004_DEGISKEN_HESAP_TIP DEGISKEN_HESAP_TIP ON DEGISKEN_HESAP_TIP.LOGICALREF=UNITE.DEGISKEN_HESAP_TIPREF \r\n" +
            "LEFT JOIN  ML_004_SABIT_HESAP_TIP  SABIT_HESAP_TIP ON SABIT_HESAP_TIP.LOGICALREF=UNITE.SABIT_HESAP_TIPREF \r\n" +
            "LEFT JOIN  ML_004_BIRIM  BIRIM ON UNITE.BIRIMREF=BIRIM.LOGICALREF \r\n" +
            "LEFT JOIN  ML_004_ANA_UNITE_TIP  ANA_UNITE_TIP ON ANA_UNITE_TIP.LOGICALREF= UNITE.ANA_UNITE_TIPREF \r\n" +

            "LEFT JOIN  L_CAPIWHOUSE  L_CAPIWHOUSE ON L_CAPIWHOUSE.LOGICALREF= UNITE.DEPOREF AND L_CAPIWHOUSE.FIRMNR=4 where EMCENTER.CYPHCODE='720-730'   "+sart+" \r\n";
             
            return _select;
        }
        public static string UniteKalemListe(string sart)
        {
            string _select = " SELECT * FROM ML_004_UNITE_KALEM WHERE 1=1" + sart;

            return _select;
        }
        public static string UniteDepoListe(string sart)
        {
            string _select = " SELECT * FROM ML_004_UNITE_DEPO WHERE 1=1" + sart;

            return _select;
        }
        public static string UniteKatsayiListe(string sart)
        {
            string _select = " SELECT * FROM ML_004_UNITE_KATSAYI WHERE 1=1" + sart;

            return _select;
        }
        
        public static string UniteVeriListe(string sart)
        {
            string _select = "SELECT ICMAL.*,EMCENTER.CODE AS KOD,EMCENTER.DEFINITION_ AS AD FROM ML_004_ICMAL ICMAL  \r\n" +
            "LEFT JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = ICMAL.EMCENTERREF  \r\n" +
            "LEFT JOIN ML_004_UNITE UNITE ON UNITE.EMCENTERREF = EMCENTER.LOGICALREF   WHERE EMCENTER.CYPHCODE='720-730' \r\n";
            
            return _select;
        }

         public static string SorguListe(string sart,int periodref)
        {
           string _select = "SELECT \r\n" +
           "[Kalem Kodu]=ITEMS.CODE, \r\n" +
           "[Kalem Açıklaması]=ITEMS.NAME, \r\n" +
           "Lotno=SERILOTN.CODE, \r\n" +
           "Miktar=SUM(  ( CASE WHEN TRCODE IN (6)    THEN -1 ELSE 1 END )*(CASE  WHEN STLINE.IOCODE IN(1,2) THEN 1 ELSE -1 END) *CASE WHEN SLTRANS.LOGICALREF IS NULL THEN STLINE.AMOUNT ELSE SLTRANS.MAINAMOUNT END), \r\n" +
           "Birim=(select CODE FROM LG_004_UNITSETL WHERE UNITSETREF=ITEMS.UNITSETREF AND MAINUNIT=1), \r\n" +
            "Ambar =LCAPIWHOUSE.NAME,[Ambar No] =LCAPIWHOUSE.NR, \r\n" +
          // "Tutar=SUM( ( CASE WHEN TRCODE IN (6)    THEN -1 ELSE 1 END ) * (CASE WHEN STLINE.IOCODE IN(1,2) THEN 1 ELSE -1 END)*(VATMATRAH+DIFFPRICE)), \r\n" +
           "Tutar=SUM(  (CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END)*CASE WHEN SLTRANS.LOGICALREF IS NULL THEN  (VATMATRAH+DIFFPRICE) else ((VATMATRAH+DIFFPRICE)/STLINE.AMOUNT*(STLINE.UINFO2/STLINE.UINFO1))*SLTRANS.MAINAMOUNT   END) , \r\n" +
           "[Tutar USD]=SUM( ( CASE WHEN TRCODE IN (6)    THEN -1 ELSE 1 END ) * (CASE    WHEN STLINE.IOCODE IN(1,2) THEN 1 ELSE -1 END)*((VATMATRAH+DIFFPRICE)/NULLIF(REPORTRATE,0))), \r\n" +
           "Slref=SERILOTN.LOGICALREF, \r\n" +
           "Stockref=ITEMS.LOGICALREF \r\n" +
           "FROM LG_004_01_STLINE STLINE \r\n" +
           "LEFT OUTER JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF \r\n" +
           "LEFT OUTER JOIN LG_004_01_SLTRANS SLTRANS ON SLTRANS.STTRANSREF =STLINE.LOGICALREF  \r\n" +
           "LEFT OUTER JOIN LG_004_01_SERILOTN SERILOTN ON SLTRANS.SLREF =SERILOTN.LOGICALREF \r\n" +
           "LEFT JOIN L_CAPIWHOUSE LCAPIWHOUSE ON LCAPIWHOUSE.NR = STLINE.SOURCEINDEX \r\n" +
           "WHERE  LCAPIWHOUSE.FIRMNR= 4 and  TRCODE IN (1,6) AND LINETYPE=0 AND STLINE.CANCELLED=0 AND BILLED=1  and STLINE.DATE_ BETWEEN (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ")   AND \r\n" +
           "ITEMS.LOGICALREF=STLINE.STOCKREF "+sart+" GROUP  BY LCAPIWHOUSE.NAME,LCAPIWHOUSE.NR,ITEMS.LOGICALREF,ITEMS.CODE,ITEMS.NAME,ITEMS.UNITSETREF,SERILOTN.CODE,SERILOTN.LOGICALREF,ITEMS.LOGICALREF \r\n";

            return _select;
        }
         public static string BaglantisizUniteListe(string sart, int periodref)
         {
            
                 //"SELECT CODE as KOD,DEFINITION_ AS AD FROM  LG_004_EMCENTER EMCENTER WHERE EMCENTER.LOGICALREF NOT IN (   \r\n" +
                 //"SELECT  ICMAL.EMCENTERREF  FROM LG_004_EMCENTER EMCENTER  \r\n" +
                 //"LEFT JOIN  ML_004_ICMAL ICMAL  ON EMCENTER.LOGICALREF  = ICMAL.EMCENTERREF  \r\n" +
                 //"LEFT JOIN  ML_004_ICMAL_PERIOD ICMAL_PERIOD  ON ICMAL_PERIOD.ICMALREF  = ICMAL.LOGICALREF  \r\n" +
                 //"WHERE  (CODE LIKE 'A1%' OR CODE LIKE 'A2%')   AND ICMAL_PERIOD.PERIODREF =" + periodref + "  \r\n" +
                 //") AND (CODE LIKE 'A1%' OR CODE LIKE 'A2%')   \r\n";

            string _select = "SELECT CODE as KOD,DEFINITION_ AS AD FROM  LG_004_EMCENTER EMCENTER WHERE EMCENTER.LOGICALREF NOT IN (    \r\n" +
            "SELECT  ISNULL(ICMAL.EMCENTERREF,0)  FROM LG_004_EMCENTER EMCENTER   \r\n" +
            "LEFT JOIN  ML_004_ICMAL ICMAL  ON EMCENTER.LOGICALREF  = ICMAL.EMCENTERREF   \r\n" +
            "LEFT JOIN  ML_004_ICMAL_PERIOD ICMAL_PERIOD  ON ICMAL_PERIOD.ICMALREF  = ICMAL.LOGICALREF   \r\n" +
            "LEFT JOIN  ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAY  ON ICMAL_PERIOD_DETAY.ICMALPERIODREF  = ICMAL_PERIOD.LOGICALREF   \r\n" +
            "WHERE ( (CODE LIKE 'A1%' OR CODE LIKE 'A2%')   AND ICMAL_PERIOD.PERIODREF ="+periodref+"   \r\n" +
            ") AND (CODE LIKE 'A1%' OR CODE LIKE 'A2%')   OR ICMAL_PERIOD_DETAY.LOGICALREF IS NULL) \r\n";

             
             return _select;
         }
         public static string UniteKategoriToplam(string sart, int periodref )
         {
             string _select = "select * from  [GOLDSON].[dbo].[vML_004_UNITEKATEGORITOPLAM] where 1=1 " +sart;
             return _select;
         }


         public static string MaliyetHesapGirisBirimMaliyet(string sart, string periodkod)
         {
             string _select = "SELECT   ISNULL( SUM(ISNULL(TUTAR,0))/ SUM(NULLIF(ISNULL(MIKTAR,0),0)),0) as BirimFiyat  FROM    [ML_004_MALIYETHESAP_" + periodkod + "]  MALIYETHESAP WHERE  1=1    " + sart;
             
             return _select;

         }

         public static string MaliyetHesapRapor(string sart, string period)
         {
             string _select = "select   MALIYETHESAP.MIKTAR,MALIYETHESAP.UNITEKODU,MALIYETHESAP.EKIMNO,MALIYETHESAP.ACTLINE,EMCENTER.DEFINITION_,MALIYETHESAP_KATEGORI.KATEGORI,MALIYETHESAP_KATEGORI.TUTAR, CASE WHEN MALIYETHESAP.ITEMREF = -1 THEN 'Operasyon Maliyeti' ELSE ITEMS.NAME END AS ITEMNAME,UNITEGRUP.DEFINITION_ AS SAFHAADI  from [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP \r\n" +
            "LEFT JOIN LG_004_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE   \r\n" +
            "LEFT JOIN ML_004_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF \r\n" +
            "LEFT JOIN ML_004_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF  \r\n" +
            "LEFT JOIN  [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF \r\n" +
            "LEFT JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = MALIYETHESAP.ITEMREF  \r\n" +
            "WHERE MALIYETHESAP.EKIMNO>0  \r\n";
             return _select;
         }
         public static string DonemIciLotsuzHareketDokumu(string sart )
         {
             //Tutar=SUM(  (CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END)*  (VATMATRAH+DIFFPRICE)    
             string _select = "SELECT ITEMS.LOGICALREF AS ITEMREF,TRCODE,SUM(AMOUNT  * (UINFO2/UINFO1)) AS MIKTAR,SUM((CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END)*(VATMATRAH+DIFFPRICE))  AS TUTAR   FROM     [GOLDSON].[dbo].[LG_004_01_STLINE] STLINE INNER JOIN [GOLDSON].[dbo].LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = STLINE.STOCKREF  LEFT OUTER JOIN LG_004_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=STLINE.ACCOUNTREF   WHERE ITEMS.ACTIVE=0  AND  ITEMS.CARDTYPE =10  AND ITEMS.TRACKTYPE =0  AND STLINE.LINETYPE =0 AND STLINE.CANCELLED = 0  " + sart + " GROUP BY TRCODE,ITEMS.LOGICALREF      ";
             return _select;
         }

         public static string DonemIciLotsuzHareketCikisDokumu(string sart,string period)
         {
             //Tutar=SUM(  (CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END)*  (VATMATRAH+DIFFPRICE)    
             string _select = "SELECT ITEMS.LOGICALREF AS ITEMREF,TRCODE,SUM(AMOUNT  * (UINFO2/UINFO1)) AS MIKTAR,SUM((CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END)*(VATMATRAH+DIFFPRICE))  AS TUTAR, case when   LEFT(EMUHACC.CODE,2) NOT IN ('15','71') THEN 0 ELSE 1 END AS URETIM  FROM     [GOLDSON].[dbo].[LG_004_01_STLINE] STLINE INNER JOIN [GOLDSON].[dbo].LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = STLINE.STOCKREF  LEFT OUTER JOIN LG_004_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=STLINE.ACCOUNTREF   WHERE ITEMS.ACTIVE=0  AND  ITEMS.CARDTYPE =10  AND ITEMS.TRACKTYPE =0  AND STLINE.LINETYPE =0 AND STLINE.CANCELLED = 0 AND STLINE.STOCKREF IN (select  DISTINCT  ITEMREF FROM [ML_004_MALIYETHESAP_" + period + "] WHERE TRCODE IN (0,1) AND ISNULL(EKIMNO,0)=0 AND ISNULL(LOTREF,0) =0 AND ITEMREF IS NOT NULL) " + sart + " GROUP BY TRCODE,ITEMS.LOGICALREF , LEFT(EMUHACC.CODE,2)    ";
             return _select;
         }
         public static string DonemIciLotluHareketDokumu(string sart)
         {
             //string _select = "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT)  FROM     [GOLDSON].[dbo].[LG_004_01_STLINE] STLINE WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT), SLREF FROM     [GOLDSON].[dbo].[LG_004_01_SLTRANS] SLTRANS WHERE   CANCELLED = 0  " + sart + " GROUP BY FICHETYPE ,SLREF    ";

             //return _select;


             string _select = "SELECT ITEMREF,TRCODE,SUM(MIKTAR) AS MIKTAR,SLREF,SUM(TUTAR) AS TUTAR,INVENNO AS AMBAR,EMCENTER.CODE as UNITEKODU FROM (  \r\n" +
             "SELECT FICHETYPE AS  TRCODE,SUM(  CASE WHEN  IOCODE IN(1) THEN 1 ELSE -1 END * AMOUNT  *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) AS MIKTAR, TUTAR = CASE WHEN FICHETYPE =50 THEN 0 ELSE ( SELECT    SUM(VATMATRAH) / SUM( CASE WHEN STLINE.IOCODE IN(1) THEN 1 ELSE -1 END * AMOUNT  * ISNULL((UINFO2/NULLIF(UINFO1,0)),0) )  FROM     [GOLDSON].[dbo].[LG_004_01_STLINE] STLINE  \r\n" +
             "WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT  *  ISNULL((UINFO2/NULLIF(UINFO1,0)),0)) END, SLREF ,INVENNO,ITEMREF  FROM     [GOLDSON].[dbo].[LG_004_01_SLTRANS] SLTRANS  \r\n" +
             "WHERE CANCELLED = 0  AND ITEMREF NOT IN (103313)  " + sart + "    GROUP BY ITEMREF,FICHETYPE ,SLREF,STTRANSREF ,INVENNO)V \r\n" +
             "LEFT JOIN L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  V.INVENNO AND L_CAPIWHOUSE.FIRMNR = 4 \r\n" +
             "LEFT JOIN   [ML_004_UNITE_DEPO]  UNITE_DEPO ON UNITE_DEPO.DEPOREF =L_CAPIWHOUSE.LOGICALREF \r\n" +
             "LEFT JOIN [ML_004_UNITE] UNITE ON UNITE.LOGICALREF = UNITE_DEPO.UNITEREF  \r\n" +
             "LEFT JOIN [LG_004_EMCENTER] EMCENTER ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF \r\n" +
             
             "GROUP BY TRCODE ,SLREF,INVENNO ,EMCENTER.CODE,ITEMREF   \r\n";
             return _select;
         }
         public static string AylikGirisHammaddeListesi(string sart, string period)
         {
             string _select = "select  DISTINCT  ITEMREF FROM [ML_004_MALIYETHESAP_" + period + "] WHERE TRCODE IN (0,1) AND ISNULL(EKIMNO,0)=0  AND ITEMREF IS NOT NULL " + sart;
             return _select;
         }
         //public static string DonemIciLotluHareketDokumu(string sart)
         //{
         //    //string _select = "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT)  FROM     [GOLDSON].[dbo].[LG_004_01_STLINE] STLINE WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT), SLREF FROM     [GOLDSON].[dbo].[LG_004_01_SLTRANS] SLTRANS WHERE   CANCELLED = 0  " + sart + " GROUP BY FICHETYPE ,SLREF    ";

         //    //return _select;
            
         //    string _select = "SELECT TRCODE,SUM(MIKTAR) AS MIKTAR,SLREF,SUM(TUTAR) AS TUTAR,INVENNO AS AMBAR,EMCENTER.CODE as UNITEKODU FROM (  \r\n" +
         //    "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT  * (UINFO2/UINFO1)) AS MIKTAR, TUTAR = CASE WHEN FICHETYPE =50 THEN 0 ELSE (SELECT SUM(VATMATRAH) / SUM(AMOUNT  * (UINFO2/UINFO1))  FROM     [GOLDSON].[dbo].[LG_004_01_STLINE] STLINE  \r\n" +
         //    "WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT  * (UINFO2/UINFO1)) END, SLREF ,INVENNO  FROM     [GOLDSON].[dbo].[LG_004_01_SLTRANS] SLTRANS  \r\n" +
         //    "WHERE CANCELLED = 0    " + sart + "    GROUP BY FICHETYPE ,SLREF,STTRANSREF ,INVENNO)V \r\n" +
         //    "LEFT JOIN L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  V.INVENNO AND L_CAPIWHOUSE.FIRMNR = 4 \r\n" +
         //    "LEFT JOIN   [ML_004_UNITE_DEPO]  UNITE_DEPO ON UNITE_DEPO.DEPOREF =L_CAPIWHOUSE.LOGICALREF \r\n" +
         //    "LEFT JOIN [ML_004_UNITE] UNITE ON UNITE.LOGICALREF = UNITE_DEPO.UNITEREF  \r\n" +
         //    "LEFT JOIN [LG_004_EMCENTER] EMCENTER ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF \r\n" +
         //    "GROUP BY TRCODE ,SLREF,INVENNO ,EMCENTER.CODE \r\n";
         //    return _select;
         //}
         public static string DonemIciLotluHareketDokumuSayi(string sart)
         {
             //string _select = "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT)  FROM     [GOLDSON].[dbo].[LG_004_01_STLINE] STLINE WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT), SLREF FROM     [GOLDSON].[dbo].[LG_004_01_SLTRANS] SLTRANS WHERE   CANCELLED = 0  " + sart + " GROUP BY FICHETYPE ,SLREF    ";

             //return _select;

             string _select = "  \r\n" +
             "SELECT  COUNT(*) FROM     [GOLDSON].[dbo].[LG_004_01_SLTRANS] SLTRANS  \r\n" +
             "WHERE CANCELLED = 0    " + sart + "     \r\n";
          
             return _select;
         }

         public static string DonemIciLotluAmbarliHareketDokumu(string sart,string period)
         {
             //string _select = "SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT)  FROM     [GOLDSON].[dbo].[LG_004_01_STLINE] STLINE WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT), SLREF FROM     [GOLDSON].[dbo].[LG_004_01_SLTRANS] SLTRANS WHERE   CANCELLED = 0  " + sart + " GROUP BY FICHETYPE ,SLREF    ";

             //return _select;

             //string _select = "SELECT TRCODE,SUM(MIKTAR) AS MIKTAR,SLREF,SUM(TUTAR) AS TUTAR,INVENNO FROM (  \r\n" +
             //"SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT),INVENNO  FROM     [GOLDSON].[dbo].[LG_004_01_STLINE] STLINE  \r\n" +
             //"WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT), SLREF,INVENNO FROM     [GOLDSON].[dbo].[LG_004_01_SLTRANS] SLTRANS  \r\n" +
             //"WHERE CANCELLED = 0      " + sart + " GROUP BY FICHETYPE ,SLREF,STTRANSREF )V GROUP BY TRCODE ,SLREF,INVENNO \r\n";
             //return _select;

             //string _select = "SELECT  SUM(MIKTAR) AS MIKTAR,SLREF,SUM(TUTAR) AS TUTAR,INVENNO AS AMBAR,EMCENTER.CODE as UNITEKODU FROM (    \r\n" +
             //"SELECT FICHETYPE AS  TRCODE,SUM(AMOUNT  * (UINFO2/UINFO1)) AS MIKTAR, TUTAR = (SELECT SUM(VATMATRAH) / SUM(AMOUNT  * (UINFO2/UINFO1))  FROM     [GOLDSON].[dbo].[LG_004_01_STLINE] STLINE   \r\n" +
             //"WHERE  STLINE.LOGICALREF =SLTRANS.STTRANSREF ) * SUM(AMOUNT  * (UINFO2/UINFO1)), SLREF ,INVENNO  FROM     [GOLDSON].[dbo].[LG_004_01_SLTRANS] SLTRANS   \r\n" +
             //"WHERE CANCELLED = 0  " +sart + " GROUP BY FICHETYPE ,SLREF,STTRANSREF ,INVENNO)V  \r\n" +
             //"LEFT JOIN L_CAPIWHOUSE L_CAPIWHOUSE ON L_CAPIWHOUSE.NR =  V.INVENNO AND L_CAPIWHOUSE.FIRMNR = 4  \r\n" +
             //"LEFT JOIN [ML_004_UNITE_DEPO]  UNITE_DEPO ON UNITE_DEPO.DEPOREF =L_CAPIWHOUSE.LOGICALREF  \r\n" +
             //"LEFT JOIN [ML_004_UNITE] UNITE ON UNITE.LOGICALREF = UNITE_DEPO.UNITEREF  \r\n" +
             //"LEFT JOIN [LG_004_EMCENTER] EMCENTER ON EMCENTER.LOGICALREF = UNITE.EMCENTERREF  \r\n" +
             //"GROUP BY  SLREF,INVENNO ,EMCENTER.CODE order by SLREF  \r\n";

             string _select = " SELECT ITEMREF,LOTREF,SUM(MIKTAR) AS MIKTAR, UNITEKODU FROM [GOLDSON].[dbo].[ML_004_MALIYETHESAP_" + period + "] WHERE 1=1     " + sart + " GROUP BY UNITEKODU,LOTREF,ITEMREF ";
             return _select;


         }
         public static string DonemIciHareketDokumu(string sart,string period)
         { 
             string _select = " SELECT LOGICAREF,ITEMREF,LOTREF, ISNULL(MIKTAR,0) AS MIKTAR, UNITEKODU,TRCODE FROM [GOLDSON].[dbo].[ML_004_MALIYETHESAP_" + period + "] WHERE 1=1     " + sart + "  ";
             return _select;
 
         }

         //public static string DonemBasiHareketDokumu(string sart)
         //{
            

         //}



         public static string YariMamulDonemiciToplam(string firmno, string period, string periodref,string grupkodu,string sart="")
         {
             //162977
             //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
             //string _select = "SELECT  * FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
             //return _select;
          
             //162084 son test edilen ekim no
             string _select = "SELECT  ITEMREF,STGRPCODE,FIDETIP,GRUPKODU,TRCODE,[Ünite Kodu],[Ekim No],Sum(Stok) as Stok,SUm(Üretim) as Üretim,Sum(Transfer) as Transfer,Sum(Sarf) as Sarf,sum(VIOLSAAT) as VIOLSAAT,ACTLINE,sum(Bedelsiz) as Bedelsiz, sum(Çöp) as Çöp,Sum(Satış) as Satış,SEEDITEMREF,MAX(SIRA) AS SIRA   FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "]   WHERE GRUPKODU ='" + grupkodu + "'       " + sart + "  GROUP BY  ITEMREF,STGRPCODE,FIDETIP,GRUPKODU,TRCODE,[Ünite Kodu],[Ekim No], ACTLINE,SEEDITEMREF  ORDER BY [Ekim No] ,ACTLINE,GRUPKODU,MAX(SIRA) ";
             return _select;
         }

         public static string YariMamulSatis(string firmno, string period )
         {
             //162977
             //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
             //string _select = "SELECT  * FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
             //return _select;

             //162084 son test edilen ekim no
             string _select = "select ITEMREF,STGRPCODE,FIDETIP,GRUPKODU,[Ekim No],ACTLINE,SUM(Satış) as SATIS from [ML_004_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU =5 group by   [Ekim No],ACTLINE,ITEMREF,STGRPCODE,FIDETIP,GRUPKODU HAVING SUM(Satış)<>0";
             return _select;
         }

         public static string YariMamulUniteler(string firmno, string period, string periodref )
         {
             //162977
             //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
             //string _select = "SELECT  * FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
             //return _select;

             //162084 son test edilen ekim no
             string _select = "SELECT   [Ünite Kodu]     FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU IN(1,3)        GROUP BY  [Ünite Kodu] ";
             return _select;
         }

        public static string UretimKontrol( string period,string sart)
        {
            //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
            string _select = " SELECT  COUNT(*) FROM [ML_004_YARIMAMUL_MIKTAR_" + period + "] WHERE 1=1 "+sart ;
         
            return _select;
        }
         public static string YariMamulUretimToplam(string firmno, string period,  string grupkodu, string sart = "")
         {
             //162977
             //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
             //string _select = "SELECT  * FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
             //return _select;

             //162084 son test edilen ekim no
             string _select = "SELECT   SUm(Üretim) as Üretim  FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "'       " + sart + "   ";
             return _select;
         }
         public static string YariMamulDonemSonuToplam(string firmno, string period, string periodref, string grupkodu, string sart = "")
         {
             //162977
             //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
             //string _select = "SELECT  * FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
             //return _select;

             //162084 son test edilen ekim no
             string _select = "select * from ( SELECT  ITEMREF,FIDETIP,GRUPKODU,TRCODE,[Ünite Kodu],[Ekim No] ,ACTLINE,(Sum(Stok) + Sum(Üretim) + Sum(Transfer) + Sum(Sarf) +sum(Bedelsiz)  + sum(Çöp) + Sum(Satış))  as DsSonu  FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "'       " + sart + "  GROUP BY  ITEMREF,FIDETIP,GRUPKODU,TRCODE,[Ünite Kodu],[Ekim No], ACTLINE )v where DsSonu>0  ORDER BY [Ekim No] ,ACTLINE,GRUPKODU ";
             return _select;
         }
         public static string YariMamulDonemici(string firmno, string period, string periodref, string grupkodu, string sart = "")
         {
             //162977
             //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
             //string _select = "SELECT  * FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
             //return _select;

             //162084 son test edilen ekim no
             string _select = "SELECT  ITEMREF,FIDETIP,GRUPKODU,TRCODE,[Ünite Kodu],[Ekim No],Stok,Üretim,Transfer,Sarf,VIOLSAAT,ACTLINE,Bedelsiz,Çöp,Satış,GIRISUNITE,CIKISUNITE FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "'       " + sart + "  ORDER BY [Ekim No] ,ACTLINE,GRUPKODU,SIRA";
             return _select;
         }
         public static string YariMamulDonemiciMiktarlar(string firmno, string period, string periodref, string miktarsutun, string sart = "")
         {
             //162977
             //Ekim miktarı ve ekim no burdada gömül. Bunun neden parametrik olmadığına bakılacak. Gömülü yer amount ile değiştirildi. 153618 ekim no ekim no ile değiştirildi.
             //string _select = "SELECT  * FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU ='" + grupkodu + "' and [Ekim No] IN ('154032','154033','154034')  "+sart+" " ;
             //return _select;

             //162084 son test edilen ekim no
             string _select = "SELECT  " + miktarsutun + " FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] WHERE  1=1  " + sart + " ";
             return _select;
         }
         public static string YariMamulDonemiciGrup(string firmno, string period, string periodref, string fidetip)
         {
             string _select = "SELECT  DISTINCT GRUPKODU,GRUPADI FROM [ML_" + firmno + "_YARIMAMUL_MIKTAR_" + period + "] where   FIDETIP='" + fidetip + "' ORDER BY GRUPKODU  ";
             return _select;
         }
            public static string YariMamulReceteMalzeme(string firmno, string sart)
         {
             string _select = "SELECT  ROTA_OPERASYON.SIRA,ROTA.AD,OPERASYON.AD,RECETE_DETAY.*,RECETE.* from ML_004_RECETE_DETAY RECETE_DETAY  \r\n" +
             "LEFT JOIN ML_004_RECETE RECETE ON RECETE.LOGICALREF = RECETE_DETAY.RECETEREF \r\n" +
             "LEFT JOIN ML_004_OPERASYON OPERASYON ON OPERASYON.LOGICALREF = RECETE_DETAY.OPERASYONREF \r\n" +
             "LEFT JOIN ML_004_ROTA ROTA ON ROTA.LOGICALREF = RECETE.ROTAREF \r\n" +
             "LEFT JOIN ML_004_ROTA_OPERASYON ROTA_OPERASYON ON ROTA_OPERASYON.OPERASYONREF= OPERASYON.LOGICALREF AND ROTA_OPERASYON.ROTAREF = ROTA.LOGICALREF \r\n" +
             "WHERE 1=1 "+sart+" \r\n";
             return _select;
         }

         public static string YariMamulKatsayi(string firmno, string itemref, string ürüngurubu, string unitekodu,string period)
        {
                // "SELECT Üretim,URUNGRUBU,KATSAYI,Üretim*KATSAYI AS TOPLAM,GRUPKODU  \r\n" +
            string _select =  
            "SELECT  KATSAYI  \r\n" +
            "FROM ( \r\n" +
            "SELECT   KATSAYI = ISNULL( \r\n" +
            "( \r\n" +
            "SELECT   RECETE_DETAY.MIKTAR  from ML_004_RECETE_DETAY RECETE_DETAY   \r\n" +
            "LEFT JOIN ML_004_RECETE RECETE ON RECETE.LOGICALREF = RECETE_DETAY.RECETEREF  \r\n" +
            "LEFT JOIN ML_004_OPERASYON OPERASYON ON OPERASYON.LOGICALREF = RECETE_DETAY.OPERASYONREF  \r\n" +
            "LEFT JOIN ML_004_ROTA ROTA ON ROTA.LOGICALREF = RECETE.ROTAREF  \r\n" +
            "LEFT JOIN ML_004_ROTA_OPERASYON ROTA_OPERASYON ON ROTA_OPERASYON.OPERASYONREF= OPERASYON.LOGICALREF AND ROTA_OPERASYON.ROTAREF = ROTA.LOGICALREF  \r\n" +
            "WHERE 1=1  and ITEMREF IN ( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + itemref + ") )      AND RECETE.SPECODE IN (" + ürüngurubu + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2  \r\n" +
            ") ,1),GRUPKODU \r\n" +
            "FROM [ML_004_YARIMAMUL_MIKTAR_" + period + "]  YARIMAMUL INNER JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = YARIMAMUL.ITEMREF  where  ITEMS.STGRPCODE IN (" + ürüngurubu + ")  AND YARIMAMUL.[Ünite Kodu]IN (" + unitekodu + ") AND GRUPKODU IN (1,3) GROUP BY STGRPCODE,GRUPKODU  \r\n" +
            ")V ";
 
            return _select;
        }

        public static string YariMamulKatsayiToplam(string firmno, string itemref, string ürüngurubu,string unitekodu,string period)
        {
            string _select ="SELECT sum(Üretim*KATSAYI) AS TOPLAM  \r\n" +
            "FROM ( \r\n" +
            "SELECT SUM(Üretim) AS Üretim,ITEMS.STGRPCODE as URUNGRUBU, KATSAYI = ISNULL( \r\n" +
            "( \r\n" +
            "SELECT   RECETE_DETAY.MIKTAR  from ML_004_RECETE_DETAY RECETE_DETAY   \r\n" +
            "LEFT JOIN ML_004_RECETE RECETE ON RECETE.LOGICALREF = RECETE_DETAY.RECETEREF  \r\n" +
            "LEFT JOIN ML_004_OPERASYON OPERASYON ON OPERASYON.LOGICALREF = RECETE_DETAY.OPERASYONREF  \r\n" +
            "LEFT JOIN ML_004_ROTA ROTA ON ROTA.LOGICALREF = RECETE.ROTAREF  \r\n" +
            "LEFT JOIN ML_004_ROTA_OPERASYON ROTA_OPERASYON ON ROTA_OPERASYON.OPERASYONREF= OPERASYON.LOGICALREF AND ROTA_OPERASYON.ROTAREF = ROTA.LOGICALREF  \r\n" +
            "WHERE 1=1  and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + itemref + ") )   AND RECETE.SPECODE IN (" + ürüngurubu + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2  \r\n" +
            ") ,1),GRUPKODU \r\n" +
            "FROM [ML_004_YARIMAMUL_MIKTAR_" + period + "]  YARIMAMUL INNER JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = YARIMAMUL.ITEMREF  where YARIMAMUL.[Ünite Kodu]IN (" + unitekodu + ") and  GRUPKODU IN (1,3) GROUP BY STGRPCODE,GRUPKODU  \r\n" +
            ")V  \r\n";
 
            return _select;
        }

        public static string UrunSarfToplam(string firmno, string sart,string period)
        {
            string _select = "SELECT SUM(MIKTAR)   FROM [ML_004_MALIYETHESAP_" + period + "]  MALIYETHESAP   WHERE TRCODE = 12 AND IOCODE = 4  " + sart + " \r\n";
            return _select;
        }
         public static string SarfEdilenMalzeme(string firmno, string sart)
         {
             string _select = "SELECT STOCKREF,(AMOUNT * (UINFO2/UINFO1)) AS AMOUNT ,DATE_   FROM LG_004_01_STLINE  STLINE   WHERE TRCODE = 20 " + sart + " \r\n";
             return _select;
         }
         public static string SarfEdilenMalzemeListeAylik(string firmno, string sart,string period)
         {
             string _select = "SELECT * FROM ( SELECT DISTINCT  STOCKREF ,SPECODE2,MIKTAR =ISNULL((SELECT SUM(MALIYETHESAP.MIKTAR) FROM [ML_004_MALIYETHESAP_" + period + "]   MALIYETHESAP WHERE MALIYETHESAP.ITEMREF = STLINE.STOCKREF AND  MALIYETHESAP.TRCODE = 12 AND MALIYETHESAP.IOCODE = 4 ),0)   FROM LG_004_01_STLINE  STLINE      WHERE STLINE.TRCODE = 20 " + sart + " GROUP BY  STOCKREF ,SPECODE2 )V WHERE MIKTAR<>0\r\n";
            
             return _select;
         }

         public static string YarimamulKatsayiToplam(string firmno, string sart,string period)
         {
             //KATSAYI,TOPLAM,MIKTAR
             string _select = "SELECT STOCKREF,ANAKATSAYI  FROM [ML_004_YARIMAMUL_KATSAYI_" + period + "] where 1=1 " + sart;

             return _select;
         }
         public static string YarimamulKatsayiEkimNoluToplam(string firmno, string sart,string period)
         {
             //KATSAYI,TOPLAM,MIKTAR
             string _select = "SELECT STOCKREF,ANAKATSAYI  FROM [ML_004_YARIMAMUL_KATSAYI_EKIMNOLU_" + period + "] where 1=1 " + sart;

             return _select;
         }
         public static string SarfEdilenMalzemeUniteListeAylik(string firmno, string sart)
         {
             string _select = "SELECT DISTINCT STLINE.SPECODE2 AS UNITE  FROM LG_004_01_STLINE  STLINE   WHERE ISNULL(STLINE.SPECODE2,'')<>'' AND TRCODE = 20 " + sart + " \r\n";
             return _select;
         }
         public static string SarfEdilenMalzemeToplam(string firmno, string sart)
         {
             string _select = "SELECT STOCKREF,(SUM(ISNULL(AMOUNT,0)) * (UINFO2/UINFO1)) AS AMOUNT    FROM LG_004_01_STLINE  STLINE   WHERE TRCODE = 20 " + sart + " group by STOCKREF,UINFO2,UINFO1 \r\n";
             return _select;
         }
          public static string SarfEdilenTohum(string firmno, string sart)
         {
            string _select ="SELECT SEEDITEMREF AS STOCKREF,SEEDACT.ACTAMOUNT AS AMOUNT,SEEDACT.ACTDATE AS DATE_   FROM FITAP_H_MALIYET.DBO.FT_004_SEEDACT SEEDACT \r\n" +
            "LEFT JOIN ML_004_UNITE_FITAP UNITE_FITAP ON SEEDACT.MACHINEREF IN(  UNITE_FITAP.SOURCEREF ,UNITE_FITAP.ASISOURCEREF ) AND UNITE_FITAP.TRCODE =0 \r\n" +
            "LEFT JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = UNITE_FITAP.[EMCENTERREF]    \r\n" +
            "WHERE 1=1   "+sart+"  \r\n" ;
            return _select;
         }


         public static string FitapUretimActdate(string firmno, string planno,string actline,string unite)
         {
             string _select = "SELECT * FROM   [dbo].[tFT_" + firmno + "_FITAPURETIM_ACTDATE] (  " + planno + " , " + actline + " , '" + unite + "') \r\n";
             return _select;
         }

          public static string FitapSarfAnacUstToplamActdate(string firmno,  int fideref ,string lineno_ ,string period)
         {
             //string _select = "SELECT * FROM [dbo].[tFT_" + firmno + "_FITAPSARF_ANACUST] (   " + fideref + "," + periodref + "," + lineno_ + ") \r\n";
             //return _select;
             // AND STCOMPLN.MAINCREF =" + fideref + "
             string _select = " select  SUM(SARF) as Sarf,[Ünite Kodu],[Ekim No],ACTLINE,GRUPKODU FROM [ML_004_YARIMAMUL_MIKTAR_" + period + "]    WHERE GRUPKODU =5 AND ITEMREF =" + fideref + "  AND SARF<0 GROUP BY [Ünite Kodu],[Ekim No],ACTLINE,GRUPKODU   ";
             return _select;
         }
          public static string FitapSarfEdilecekAnacUst(string firmno,string period)
          {
              //string _select = "SELECT * FROM [dbo].[tFT_" + firmno + "_FITAPSARF_ANACUST] (   " + fideref + "," + periodref + "," + lineno_ + ") \r\n";
              //return _select;
              // AND STCOMPLN.MAINCREF =" + fideref + "
              string _select = " select  (SARF) as Sarf,[Ünite Kodu],[Ekim No],ACTLINE,GRUPKODU,ITEMREF FROM [ML_004_YARIMAMUL_MIKTAR_" + period + "]  YARIMAMUL   WHERE GRUPKODU =5  AND ITEMREF IN (SELECT STCREF FROM FITAP_H_MALIYET.dbo.FT_004_STCOMPLN STCOMPLN WHERE MAINCREF IN (SELECT ITEMREF FROM [ML_004_YARIMAMUL_MIKTAR_" + period + "] WHERE GRUPKODU=3 ) AND STCOMPLN.LINENO_ IN (1,2)) AND SARF<0 GROUP BY [Ünite Kodu],[Ekim No],ACTLINE,GRUPKODU,ITEMREF,Sarf  ";
              return _select;
          }
      
         public static string FitapUretimToplamActdate(string firmno,  string unite,string datetime)
         {
             string _select = "SELECT * FROM   [dbo].[tFT_" + firmno + "_FITAPURETIMTOPLAM_ACTDATE] (  '" + unite + "',CONVERT(datetime,'" + datetime + "',104)) \r\n";
             return _select;
         }


         public static string FitapUretimToplamAylik(string firmno, string unite, string periodref)
         {
             string _select = "SELECT * FROM   [dbo].[tFT_" + firmno + "_FITAPURETIMTOPLAM_AYLIK] (  '" + unite + "',  " + periodref + ") \r\n";
             return _select;
         }

         public static string FitapUretimUrunToplamAylik(string firmno,string stcref ,string period )
         {
             //string _select = "SELECT * FROM   [dbo].[tFT_" + firmno + "_FITAPURETIMURUNTOPLAM_AYLIK] (  '" + itemref + "','" + unite + "',  " + periodref + ") \r\n";
             //return _select;
             string _select = " select SUM(Üretim) as Üretim  FROM [ML_004_YARIMAMUL_MIKTAR_" + period + "] where GRUPKODU = 3 AND ITEMREF IN(SELECT MAINCREF FROM FITAP_H_MALIYET.dbo.FT_004_STCOMPLN WHERE STCREF =" + stcref + " )";
             return _select;

         }
         public static string UretimSarfMiktar(string firmno, string sart,string period)
         {
             string _select = "SELECT ISNULL( SUM(ISNULL(MIKTAR,0)),0) as   MIKTAR FROM [ML_004_MALIYETHESAP_" + period + "] WHERE 1=1   " + sart + " \r\n";
             return _select;
         }

          public static string HammaddeKategoriTl(string firmno, string sart,string period)
         {
             string _select = "SELECT SUM(TUTAR) as TUTAR,KATEGORI FROM  [GOLDSON].[dbo].[ML_004_MALIYETHESAP_KATEGORI_" + period + "]  \r\n" +
             "WHERE MALIYETHESAPREF IN (SELECT LOGICAREF FROM  [GOLDSON].[dbo].[ML_004_MALIYETHESAP_" + period + "] where 1=1 " + sart + " )  group by KATEGORI";
             return _select;
         }



         public static string YariMamulCursor(string firmno,string period,string periodref )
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

             "FROM [GOLDSON].[dbo].[ML_004_MALIYETHESAP_"+period+"_YARIMAMULTEMP]  \r\n" +
             "UNION ALL  \r\n" +
             "SELECT NULL AS LOGICALREF,NULL AS TRCODE,SEEDPLAN.ITEMREF,  SUM(SEEDACT.ACTAMOUNT) AS MIKTAR, NULL AS TUTAR , SEEDACT.PLANNO AS EKIMNO, SEEDACT.ACTLINE,CASE WHEN SEEDACT.TRCODE = 0 THEN 0 ELSE 10 END AS SAFHA,EMCENTER.CODE AS UNITEKODU  from FITAP_H_MALIYET.DBO.FT_004_SEEDACT  SEEDACT  cross apply  \r\n" +
             "(   \r\n" +
             "SELECT MIN(SEEDPLAN.PLNNO )AS PLANNO ,MIN(SEEDPLAN.ITEMREF) AS ITEMREF  FROM  FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = SEEDACT.PLANNO     \r\n" +
             ")SEEDPLAN   \r\n" +

             "LEFT JOIN ML_004_UNITE_FITAP  UNITE_FITAP ON SEEDACT.MACHINEREF IN (UNITE_FITAP.SOURCEREF,UNITE_FITAP.ASISOURCEREF) OR (UNITE_FITAP.ASITRCODE = 11 AND SEEDACT.TRCODE = 11  AND  seedact.CIMLENMEODAREF IN (SELECT LOGICALREF FROM FITAP_H_MALIYET.DBO.FT_004_GRAFTTABLE WHERE GRAFTROOMREF IN  \r\n" +
             "(UNITE_FITAP.ASISOURCEREF)))   \r\n" +
             "LEFT JOIN  LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = UNITE_FITAP.EMCENTERREF  \r\n" +
             "where seedact.actdate between (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ") AND (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ") AND seedact.TRCODE IN (0,11) AND seedact.IOCODE =1  \r\n" +
             "GROUP BY SEEDPLAN.ITEMREF,EMCENTER.CODE,SEEDACT.TRCODE,SEEDACT.PLANNO,SEEDACT.ACTLINE  \r\n";


             return _select;

	

         }

         public static string LotsuzStoklar(string sart)
         {
             string _select = "SELECT LOGICALREF ,CODE,NAME FROM     [GOLDSON].[dbo].[LG_004_ITEMS] WHERE ACTIVE=0    AND TRACKTYPE =0  " + sart;

             return _select;

         }

         public static string LotluStoklar(string sart)
         {
             string _select = "SELECT LOGICALREF ,CODE,NAME FROM     [GOLDSON].[dbo].[LG_004_ITEMS] WHERE ACTIVE=0    AND TRACKTYPE =1  " + sart;

             return _select;

         }

         public static string Test2(string sart, int periodref, string DONEM)
         {



            // string _select = "Select *,  Satis =CASE WHEN TRCODE IN (2,12) THEN FITAP_H_MALIYET.DBO.SATIS_BY_PLANNO_004(MALIYET.[Ekim No],'2014-01-31') / (SELECT COUNT(GRUPADI) FROM GOLDSON.DBO.[tFT_004_ACT_BY_DATE_MALIYET](GETDATE())  WHERE [Ekim No] =MALIYET.[Ekim No] )   ELSE 0 END from [tFT_004_ACT_BY_DATE_MALIYET](GETDATE())";

            // string _select = " SELECT Satıs1= CASE WHEN GRUPADI='5-SERALAR' THEN  (ISNULL (FITAP_H_MALIYET.DBO.SATIS_BY_PLANNO_004( MALIYET.[Ekim No] ,'2014-01-31') ,0) / (SELECT COUNT(*) FROM FITAP_H_MALIYET.DBO.MALIYETTEST  WHERE [Ekim No] =MALIYET.[Ekim No] AND GRUPADI='5-SERALAR')) ELSE 0 END ,* FROM  FITAP_H_MALIYET.DBO.MALIYETTEST MALIYET ";

             string _select = "SELECT *,Dsstok =Stok+Üretim+Transfer+Sarf+Satıs FROM ( SELECT *,Satıs =-CEILING(CAST ( case when Satıs1  > 0 then Satıs1 +248 else 0 END AS FLOAT)) FROM (   \r\n" +
            "SELECT Satıs1= CASE WHEN GRUPADI='5-SERALAR' THEN ISNULL (FITAP_H_MALIYET.DBO.SATIS_BY_PLANNO_004( MALIYET.[Ekim No] ,'2014-01-31') ,0) / (SELECT COUNT(*) FROM FITAP_H_MALIYET.DBO.MALIYETTEST  WHERE [Ekim No] =MALIYET.[Ekim No] AND GRUPADI='5-SERALAR') ELSE 0 END ,* FROM  FITAP_H_MALIYET.DBO.MALIYETTEST MALIYET    \r\n" +
            ")V )V1    \r\n" ;
             return _select;
         }
         public static string GiderlerinKalemlereDagilimi(string firmno,string sart, int periodref ,string DONEM)
         {
            
             string _select = "SELECT * from [GOLDSON].[dbo].[tFT_" + firmno + "_AYLIK_HAMMADDEMIKTARBALANS]( (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + "), (select TARIH2 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ") ) where 1=1 " + sart + " \r\n";
             return _select;
 
         }

         public static string AylikEkimBalans(string firmno, string sart, int periodref,  string period)
         {

             string _select = "SELECT * from [GOLDSON].[dbo].[ML_004_YARIMAMUL_MIKTAR_" + period + "] where 1=1 " + sart + " \r\n";
             return _select;
             //string _select = "SELECT * from [GOLDSON].[dbo].[tFT_" + firmno + "_ACT_BY_DATE_MALIYET]( (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + "), (select TARIH2 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ") ) where 1=1 " + sart + " \r\n";
             //return _select;

         }

         public static string UretimMaliyetiBirimAnalizi(string firmno, string sart, int periodref,  string period)
         {

             string _select = "SELECT   * FROM [GOLDSON].[dbo].[vML_004_URETIMMALIYETIBIRIMANALIZI-" + period + "] where 1=1 " + sart + " \r\n";
             return _select;
             //string _select = "SELECT * from [GOLDSON].[dbo].[tFT_" + firmno + "_ACT_BY_DATE_MALIYET]( (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + "), (select TARIH2 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ") ) where 1=1 " + sart + " \r\n";
             //return _select;

         }
         public static string AylikHammaddeMaliyet(string firmno, string sart, int periodref, string DONEM)
         {


             string _select = " SELECT PERIODCOST.*,ITEMS.NAME AS URUNADI,ITEMS.CODE as URUNKODU FROM ML_" + firmno + "_PERIODCOST PERIODCOST LEFT JOIN LG_" + firmno + "_ITEMS ITEMS ON ITEMS.LOGICALREF = PERIODCOST.STOCKREF where PERIOD = (select TARIH1 FROM ML_" + firmno + "_PERIOD WHERE LOGICALREF =" + periodref + ")    \r\n";
             return _select;

         }
         public static string AylikFideMaliyet(string sart, int periodref, string DONEM)
         {
             string _select = "SELECT * from [GOLDSON].[dbo].[tFT_004_AYLIKFIDEMALIYET](GETDATE()) where 1=1 " + sart + " \r\n";
             return _select;
         }

         public static string MaliyetHesapKontrol(string sart, int periodref, string period)
         {
             string _select =
            "SELECT SUM(MIKTAR) AS MIKTAR,TRCODE,SUM(TUTAR) AS TUTAR,ITEMS.CODE as URUNKODU,ITEMS.NAME as URUNADI ,case   TRCODE when  -1 then 'Operasyon Maliyet' when 0 then 'Dönem Başı' when 7 THEN  'Satış' when 50 then 'Envanter Giriş' when 12 then 'Üretime Sarf' else 'Diğer' END As [Satır Tipi],SERILOTN.CODE AS LOTNO  \r\n" +
            "FROM [GOLDSON].[dbo].[ML_004_MALIYETHESAP_" + period + "] Nisan   \r\n" +
            "LEFT JOIN LG_004_ITEMS ITEMS on ITEMS.LOGICALREF = Nisan.ITEMREF   \r\n" +
            "LEFT JOIN LG_004_01_SERILOTN SERILOTN on SERILOTN.LOGICALREF = Nisan.LOTREF   \r\n" +
            "GROUP BY TRCODE,ITEMS.CODE,ITEMS.NAME ,SERILOTN.CODE \r\n";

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
            //"Ünite=(SELECT CODE FROM LG_004_EMCENTER WHERE LOGICALREF=STLINE.CENTERREF),  \r\n" +
            //"Kebir=(SELECT CODE FROM LG_004_EMUHACC WHERE LOGICALREF=STLINE.ACCOUNTREF),  \r\n" +
            //"Usd=CASE WHEN STLINE.REPORTRATE=0  THEN 0 ELSE STLINE.VATMATRAH/STLINE.REPORTRATE END  \r\n" +


            //"FROM LG_004_01_STLINE STLINE   \r\n" +
            //"LEFT OUTER JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF  \r\n" +
            //"LEFT OUTER JOIN LG_004_UNITSETL UNITSETL ON UNITSETL.UNITSETREF=ITEMS.UNITSETREF AND LINENR=1  \r\n" +
            //"WHERE STLINE.TRCODE IN(12) AND STLINE.STFICHEREF<>0 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0  and STLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n";


            // string _select = " SELECT * , CEILING((TOTALACTAMOUNT *100)/ Miktar) AS ORAN FROM(SELECT  \r\n" +
            //"Tarih=STLINE.DATE_,  \r\n" +
            //"[Malzeme Kodu]=ITEMS.CODE,  \r\n" +
            //"[Malzeme Adı]=ITEMS.NAME,  \r\n" +
            //"Birim=UNITSETL.CODE,  \r\n" +
            //"Miktar=STLINE.AMOUNT*(STLINE.UINFO2/STLINE.UINFO1),  \r\n" +
            //"SEEDACT.ACTAMOUNT,  \r\n" +
            //"TOTALACTAMOUNT =(SELECT SUM(ISNULL(ACTAMOUNT,0))  FITAP_H.DBO.FT_004_SEEDACT SEEDACT ON   SEEDACT.LOTREF = SERILOTN.LOGICALREF AND SEEDACT.ACTDATE BETWEEN (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ") AND SEEDACT.TRCODE =0 AND SEEDACT.IOCODE = 1 ),  \r\n" +
            //"Tutar=STLINE.VATMATRAH,  \r\n" +
            //"Ünite=(SELECT CODE FROM LG_004_EMCENTER WHERE LOGICALREF=STLINE.CENTERREF),  \r\n" +
            //"Kebir=(SELECT CODE FROM LG_004_EMUHACC WHERE LOGICALREF=STLINE.ACCOUNTREF),  \r\n" +
            //"Usd=CASE WHEN STLINE.REPORTRATE=0  THEN 0 ELSE STLINE.VATMATRAH/STLINE.REPORTRATE END,  \r\n" +
            //"SERILOTN.NAME AS LOT,  \r\n" +
            //"SEEDACT.PLANNO,   \r\n" +
            //"FITAP_H.DBO.T( ITEMS.CODE,'') AS TOHUMTIPI  \r\n" +
            //"FROM LG_004_01_STLINE STLINE   \r\n" +
            //"LEFT OUTER JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF  \r\n" +
 
            //"LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.ITEMREF =ITEMS.LOGICALREF  \r\n" +
            //"LEFT OUTER JOIN LG_004_UNITSETL UNITSETL ON UNITSETL.UNITSETREF=ITEMS.UNITSETREF AND UNITSETL.LINENR=1  \r\n" +
            //"LEFT JOIN FITAP_H.DBO.FT_004_SEEDACT SEEDACT ON   SEEDACT.LOTREF = SERILOTN.LOGICALREF AND SEEDACT.ACTDATE BETWEEN (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ") AND SEEDACT.TRCODE =0 AND SEEDACT.IOCODE = 1       \r\n" +
           
            //"WHERE STLINE.TRCODE IN(12) AND STLINE.STFICHEREF<>0 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0   AND  STLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + "))    \r\n" +
            //" ORDER BY [Malzeme Adı]  \r\n";



            
            //"SELECT * , CEILING((TOTALACTAMOUNT *100)/ Miktar) AS ORAN FROM   \r\n" +
            //"(SELECT     \r\n" +
            //"Tarih=STLINE.DATE_,     \r\n" +
            //"[Malzeme Kodu]=ITEMS.CODE,     \r\n" +
            //"[Malzeme Adı]=ITEMS.NAME,     \r\n" +
            //"Birim=UNITSETL.CODE,     \r\n" +
            //"Miktar=STLINE.AMOUNT*(STLINE.UINFO2/STLINE.UINFO1),     \r\n" +
            //"SEEDACT.ACTAMOUNT,     \r\n" +
            //"TOTALACTAMOUNT =(SELECT SUM(ISNULL(ACTAMOUNT,0))  from FITAP_H.DBO.FT_004_SEEDACT SEEDACT where    SEEDACT.LOTREF = SERILOTN.LOGICALREF AND SEEDACT.ACTDATE BETWEEN (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND SEEDACT.TRCODE =0 AND SEEDACT.IOCODE = 1 ),    \r\n" +
            //"Tutar=STLINE.VATMATRAH,     \r\n" +
            //"Ünite=(SELECT CODE FROM LG_004_EMCENTER WHERE LOGICALREF=STLINE.CENTERREF),     \r\n" +
            //"Kebir=(SELECT CODE FROM LG_004_EMUHACC WHERE LOGICALREF=STLINE.ACCOUNTREF),     \r\n" +
            //"Usd=CASE WHEN STLINE.REPORTRATE=0  THEN 0 ELSE STLINE.VATMATRAH/STLINE.REPORTRATE END,     \r\n" +
            //"SERILOTN.NAME AS LOT,     \r\n" +
            //"SEEDACT.PLANNO,      \r\n" +
            //"FITAP_H.DBO.T( ITEMS.CODE,'') AS TOHUMTIPI    \r\n" +
            //"FROM LG_004_01_STLINE STLINE     \r\n" +
            //"LEFT OUTER JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF    \r\n" +
            //"LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.ITEMREF =ITEMS.LOGICALREF     \r\n" +
            //"LEFT OUTER JOIN LG_004_UNITSETL UNITSETL ON UNITSETL.UNITSETREF=ITEMS.UNITSETREF AND UNITSETL.LINENR=1    \r\n" +
            //"LEFT JOIN FITAP_H.DBO.FT_004_SEEDACT SEEDACT ON   SEEDACT.LOTREF = SERILOTN.LOGICALREF AND SEEDACT.ACTDATE BETWEEN (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND SEEDACT.TRCODE =0 AND SEEDACT.IOCODE = 1         \r\n" +
            //"WHERE STLINE.TRCODE IN(12) AND STLINE.STFICHEREF<>0 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0   AND  STLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = 1))    v order by [MALZEME ADI]   \r\n";
            //"   SELECT  \r\n" +
            //"ITEMS.LOGICALREF AS ITEMREF,     \r\n" +
            //"Tarih=STLINE.DATE_,      \r\n" +
            //"[Malzeme Kodu]=ITEMS.CODE,     \r\n" +
            //"[Malzeme Adı]=ITEMS.NAME,      \r\n" +
            //"Birim=UNITSETL.CODE,  \r\n" +
            //"STLINEAMOUNT =STLINE.AMOUNT*(STLINE.UINFO2/STLINE.UINFO1),    \r\n" +
            //"Miktar=0,       \r\n" +
 
            //"Tutar=STLINE.VATMATRAH,  \r\n" +
            //"Ünite=(SELECT CODE FROM LG_004_EMCENTER WHERE LOGICALREF=STLINE.CENTERREF),      \r\n" +
            //"Kebir=(SELECT CODE FROM LG_004_EMUHACC WHERE LOGICALREF=STLINE.ACCOUNTREF),     \r\n" +
            //"Usd=CASE WHEN STLINE.REPORTRATE=0  THEN 0 ELSE STLINE.VATMATRAH/STLINE.REPORTRATE END,    \r\n" +
            //"   LOTNO='',  \r\n" +
            //"TohumToplam =0, \r\n" +
            //"    TohumEkimNo=0, \r\n" + 
            //"'' AS TOHUMTIPI,  \r\n" +
            //"SEEDITEMREF=0,PLANNO=0,LOTNO='',ACTAMOUNT=0,  \r\n" +
            // "ORAN=0    \r\n" +
            //"FROM LG_004_01_STLINE STLINE       \r\n" +
            //"LEFT OUTER JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF      \r\n" +

            //"LEFT OUTER JOIN LG_004_UNITSETL UNITSETL ON UNITSETL.UNITSETREF=ITEMS.UNITSETREF AND UNITSETL.LINENR=1     \r\n" +

            //"WHERE STLINE.TRCODE IN(12) AND STLINE.STFICHEREF<>0 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0   AND  STLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND FITAP_H.DBO.F( ITEMS.CODE ) <>'T'  \r\n" +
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
            //"    Ünite=(SELECT CODE FROM LG_004_EMCENTER WHERE LOGICALREF=STLINE.CENTERREF),      \r\n" +
            //"    Kebir=(SELECT CODE FROM LG_004_EMUHACC WHERE LOGICALREF=STLINE.ACCOUNTREF),      \r\n" +
            //"    Usd=CASE WHEN STLINE.REPORTRATE=0  THEN 0 ELSE STLINE.VATMATRAH/STLINE.REPORTRATE END,  \r\n" +
            //"    SERILOTN.NAME AS LOTNO,  \r\n" +
            //"    TohumToplam =FITAPVTOHUM.ACTAMOUNT, \r\n" +
            //"    TohumEkimNo =FITAPVTOHUM.PLANNO, \r\n" +
            //"    FITAP_H.DBO.T( ITEMS.CODE,'' ) AS TOHUMTIPI     \r\n" +
            //"    FROM LG_004_01_STLINE STLINE      \r\n" +
            //"    LEFT OUTER JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF   \r\n" +
            //"    LEFT JOIN LG_004_01_SLTRANS SLTRANS ON SLTRANS.STTRANSREF = STLINE.LOGICALREF   \r\n" +
            //"    LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = SLTRANS.SLREF  \r\n" +
            //"    LEFT OUTER JOIN LG_004_UNITSETL UNITSETL ON UNITSETL.UNITSETREF=ITEMS.UNITSETREF AND UNITSETL.LINENR=1     \r\n" +
            //"    WHERE STLINE.TRCODE IN(12) AND STLINE.STFICHEREF<>0 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0   AND  STLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND FITAP_H.DBO.F( ITEMS.CODE ) ='T'  \r\n" +
            //"    )V0 group  by Tarih, [Malzeme Kodu],[Malzeme Adı],Birim, Tutar,Ünite, Kebir,Usd,LOTNO,TOHUMTIPI ,STLINEAMOUNT,ITEMREF  \r\n" +
            //"    )V1 LEFT JOIN   \r\n" +
            //"    (SELECT SEEDITEMREF,PLANNO,LOTNO = (SELECT NAME FROM LG_004_01_SERILOTN WHERE LOGICALREF = LOTREF),SUM(ACTAMOUNT) AS ACTAMOUNT FROM FITAP_H.DBO.FT_004_SEEDACT WHERE TRCODE =0 AND IOCODE = 1 AND   \r\n" +
            //"    ACTDATE BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = 1)  \r\n" +
            //"    GROUP BY PLANNO,LOTREF,SEEDITEMREF ) FITAPV ON FITAPV.LOTNO = V1.LOTNO AND FITAPV.SEEDITEMREF = V1.ITEMREF    \r\n" +
            //"    (SELECT SEEDITEMREF,PLANNO,LOTNO = (SELECT NAME FROM LG_004_01_SERILOTN WHERE LOGICALREF = LOTREF),SUM(ACTAMOUNT) AS ACTAMOUNT FROM FITAP_H.DBO.FT_004_SEEDACT WHERE TRCODE =0 AND IOCODE = 1 AND   \r\n" +
            //"    ACTDATE BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = 1)  \r\n" +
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
            "Ünite=(SELECT CODE FROM LG_004_EMCENTER WHERE LOGICALREF=STLINE.CENTERREF),     \r\n" +
            "Kebir=(SELECT CODE FROM LG_004_EMUHACC WHERE LOGICALREF=STLINE.ACCOUNTREF),      \r\n" +
            "Usd=CASE WHEN STLINE.REPORTRATE=0  THEN 0 ELSE STLINE.VATMATRAH/STLINE.REPORTRATE END,   \r\n" +
            "SERILOTN.NAME AS LOTNO,   \r\n" +
            "FITAP_H.DBO.T( ITEMS.CODE,'' ) AS TOHUMTIPI  ,  \r\n" +
            "TOPLAMTOHUM =(SELECT SUM(ACTAMOUNT) AS ACTAMOUNT FROM FITAP_H.DBO.FT_004_SEEDACT WHERE TRCODE =0 AND IOCODE = 1 AND    \r\n" +
            "ACTDATE BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND SEEDITEMREF = ITEMS.LOGICALREF )      \r\n" +
            "FROM LG_004_01_STLINE STLINE       \r\n" +
            "LEFT OUTER JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF=STLINE.STOCKREF     \r\n" +
            "LEFT JOIN LG_004_01_SLTRANS SLTRANS ON SLTRANS.STTRANSREF = STLINE.LOGICALREF     \r\n" +
            "LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = SLTRANS.SLREF    \r\n" +
            "LEFT OUTER JOIN LG_004_UNITSETL UNITSETL ON UNITSETL.UNITSETREF=ITEMS.UNITSETREF AND UNITSETL.LINENR=1      \r\n" +
            "WHERE STLINE.TRCODE IN(12) AND STLINE.STFICHEREF<>0 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0   AND  STLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND FITAP_H.DBO.F( ITEMS.CODE ) ='T'    \r\n" +
            ")V0 group  by Tarih, [Malzeme Kodu],[Malzeme Adı],Birim, Tutar,Ünite, Kebir,Usd,LOTNO,TOHUMTIPI ,Miktar,ITEMREF    \r\n" +
            ")V1 LEFT JOIN     \r\n" +
            "(SELECT SEEDITEMREF AS SEEDITEMREF2,PLANNO,LOTNO2 = (SELECT NAME FROM LG_004_01_SERILOTN WHERE LOGICALREF = LOTREF),SUM(ACTAMOUNT) AS ACTAMOUNT FROM FITAP_H.DBO.FT_004_SEEDACT WHERE TRCODE =0 AND IOCODE = 1 AND     \r\n" +
            "ACTDATE BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = 1)    \r\n" +
            "GROUP BY PLANNO,LOTREF,SEEDITEMREF ) FITAPV ON FITAPV.LOTNO2 = V1.LOTNO AND FITAPV.SEEDITEMREF2 = V1.ITEMREF   \r\n" +
            "LEFT JOIN    \r\n" +
            "(select LOTNO1,SUM(TOTALACTAMOUNT) AS TOTALACTAMOUNT,SEEDITEMREF  from ( (SELECT LOTNO1 = (SELECT NAME FROM LG_004_01_SERILOTN WHERE LOGICALREF = LOTREF),SEEDITEMREF, ACTAMOUNT AS TOTALACTAMOUNT FROM FITAP_H.DBO.FT_004_SEEDACT WHERE TRCODE =0 AND IOCODE = 1 AND    \r\n" +
            "ACTDATE BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = 1) AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = 1)    \r\n" +
            ") )vtoplam0  GROUP BY  SEEDITEMREF,LOTNO1 )FITAPVTOPLAM ON FITAPVTOPLAM.LOTNO1 = V1.LOTNO AND FITAPVTOPLAM.SEEDITEMREF = V1.ITEMREF  \r\n" +

            ")v3  ORDER BY [Malzeme Adı]    \r\n";





             return _select;
         }
         public static string FideMaliyetListe(string sart, int itemref, DateTime tarih,decimal miktar)
         {

            // string _select = "  \r\n" +
            //"SELECT  \r\n" +
            //"[Malzeme Kodu]=ITEMS.CODE,  \r\n" +
            //"[Malzeme Açıklaması]=ITEMS.NAME,  \r\n" +
            //"Grup=ITEMS.STGRPCODE,  \r\n" +
            //"SEEDITEM.NAME AS [Ürün Adı],  \r\n" +
            //"[Birim Fiyat]= dbo.FF_004_SONALIS(ISNULL(STCOMPLN.STCREF,0)) ,  \r\n" +
            //"[Birim]='Adet',   \r\n" +
            //"[Miktar] = 1, \r\n" +
            //"[Toplam] = " + miktar.ToString() + "  *  dbo.FF_004_SONALIS(ISNULL(STCOMPLN.STCREF,0))    \r\n" +
            //"FROM LG_004_ITEMS ITEMS     \r\n" +
            //"LEFT JOIN  FITAP_H.DBO.FT_004_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF  \r\n" +
            //"LEFT OUTER JOIN LG_004_ITEMS SEEDITEM ON SEEDITEM.LOGICALREF=STCOMPLN.STCREF  \r\n" +
            //"where ITEMS.LOGICALREF =" + itemref + "   \r\n" +
            //"UNION ALL \r\n" +
 
            // "SELECT \r\n" +
            // "[Malzeme Kodu]=ITEMS.CODE, \r\n" +
            // "[Malzeme Açıklaması]=ITEMS.NAME, \r\n" +
            // "Grup=ITEMS.STGRPCODE, \r\n" +
            // "ITEMURUN.NAME AS [Ürün Adı], \r\n" +
            // "[Birim Fiyat]=  MIKTAR*DBO.FF_004_SONALIS (RECETE_DETAY.ITEMREF)  , \r\n" +
            // "[Birim]=UNITSETL.CODE,   \r\n" +
            // "[Miktar] =MIKTAR, \r\n" +
            // "[Toplam] = " + miktar.ToString() + "  * MIKTAR* DBO.FF_004_SONALIS (RECETE_DETAY.ITEMREF)   \r\n" +
            // "FROM LG_004_ITEMS ITEMS    \r\n" +
            // "LEFT OUTER JOIN ML_004_RECETE RECETE ON RECETE.SPECODE=ITEMS.STGRPCODE AND " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " > (" + tarih.Year + "+YIL1)*10000+AY1*100+GUN1 AND  " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " <(" + tarih.Year + "+YIL2)*10000+AY2*100+GUN2 \r\n" +
            // "LEFT JOIN ML_004_RECETE_DETAY RECETE_DETAY ON RECETE_DETAY.RECETEREF = RECETE.LOGICALREF  \r\n" +
            // "LEFT OUTER JOIN LG_004_ITEMS ITEMURUN ON ITEMURUN.LOGICALREF=RECETE_DETAY.ITEMREF \r\n" +
            // "LEFT OUTER JOIN LG_004_UNITSETL UNITSETL on UNITSETL.LOGICALREF = RECETE_DETAY.BIRIMREF \r\n" +
            // "LEFT JOIN  FITAP_H.DBO.FT_004_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF \r\n" +
            // "where ITEMS.LOGICALREF =" + itemref + " \r\n";
             string _select = "SELECT \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE, \r\n" +
            "[Malzeme Açıklaması]=ITEMS.NAME, \r\n" +
            "EkimNo=AYSONU.EKIMNO, \r\n" +
            "AYSONU.ROTA ,AYSONU.OPERASYON , \r\n" +
            "Grup=ITEMS.STGRPCODE, \r\n" +
            "SEEDITEMS.NAME AS [Ürün Adı], \r\n" +
            "YardımcıMadde=  MIKTAR*DBO.FF_004_SONALIS (STCOMPLN.STCREF) *TOPLAM ,\r\n" +
            "Tohum=dbo.FF_004_MALIYETLENDIRME_URUN(ISNULL(STCOMPLN.STCREF,0),TOPLAM,1)*TOPLAM,\r\n" +
            "AYSONU.TOPLAM \r\n" +
            "FROM AYSONU AYSONU \r\n" +
            "LEFT OUTER JOIN (SELECT ITEMREF,DOCODE FROM LG_004_DISPLINE GROUP BY DOCODE,ITEMREF) TMP ON TMP.DOCODE=AYSONU.EKIMNO  \r\n" +

            "LEFT JOIN FITAP_H.DBO.FT_004_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = TMP.ITEMREF \r\n" +
            "LEFT JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = TMP.ITEMREF \r\n" +
            "LEFT JOIN LG_004_ITEMS SEEDITEMS ON SEEDITEMS.LOGICALREF = STCOMPLN.STCREF \r\n" +
            "LEFT OUTER JOIN ML_004_RECETE RECETE ON RECETE.SPECODE=ITEMS.STGRPCODE AND 20131015 > (2013+YIL1)*10000+AY1*100+GUN1 AND 20131015 <(2013+YIL2)*10000+AY2*100+GUN2 \r\n" +
            "LEFT JOIN ML_004_RECETE_DETAY RECETE_DETAY ON RECETE_DETAY.RECETEREF = RECETE.LOGICALREF  \r\n" +
            "WHERE FITAP_H.DBO.F(ITEMS.CODE)='F' AND ITEMS.LOGICALREF =" + itemref + " \r\n" +


            "UNION ALL \r\n" +

            "SELECT \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE, \r\n" +
            "[Malzeme Açıklaması]=ITEMS.NAME, \r\n" +
            "EkimNo=AYSONU.EKIMNO, \r\n" +
            "AYSONU.ROTA ,AYSONU.OPERASYON , \r\n" +
            "Grup=ITEMS.STGRPCODE, \r\n" +
            "ITEMURUN.NAME AS [Ürün Adı], \r\n" +
            "YardımcıMadde=  MIKTAR*DBO.FF_004_SONALIS (RECETE_DETAY.ITEMREF) *TOPLAM , \r\n" +
            "Tohum=dbo.FF_004_MALIYETLENDIRME_URUN(ISNULL(RECETE_DETAY.ITEMREF,0),TOPLAM,1)*TOPLAM, \r\n" +
            "AYSONU.TOPLAM \r\n" +
            "FROM AYSONU AYSONU \r\n" +
            "LEFT OUTER JOIN (SELECT ITEMREF,DOCODE FROM LG_004_DISPLINE GROUP BY DOCODE,ITEMREF) TMP ON TMP.DOCODE=AYSONU.EKIMNO  \r\n" +
            "LEFT OUTER JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF=TMP.ITEMREF \r\n" +
            "LEFT OUTER JOIN ML_004_RECETE RECETE ON RECETE.SPECODE=ITEMS.STGRPCODE AND 20131015 > (2013+YIL1)*10000+AY1*100+GUN1 AND 20131015 <(2013+YIL2)*10000+AY2*100+GUN2 \r\n" +
            "LEFT JOIN ML_004_RECETE_DETAY RECETE_DETAY ON RECETE_DETAY.RECETEREF = RECETE.LOGICALREF  \r\n" +
            "LEFT OUTER JOIN LG_004_ITEMS ITEMURUN ON ITEMURUN.LOGICALREF=RECETE_DETAY.ITEMREF \r\n" +
            "where  ITEMS.LOGICALREF =" + itemref + " ";

            return _select;
         }
         public static string FideMaliyetListeAsili(string sart, int itemref,int ustitemref,int anacitemref, DateTime tarih, decimal miktar)
         {
             // Üst
             // Anaç
             //Aşı
             string _select = "  \r\n" +
            "SELECT  \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE,  \r\n" +
            "[Malzeme Açıklaması]=ITEMS.NAME,  \r\n" +
            "Grup=ITEMS.STGRPCODE,  \r\n" +
            "SEEDITEM.NAME AS [Ürün Adı],  \r\n" +
            "[Birim Fiyat]= dbo.FF_004_SONALIS(ISNULL(STCOMPLN.STCREF,0)) ,  \r\n" +
            "[Miktar] = " + miktar + ", \r\n" +
            "[Toplam] = " + miktar.ToString() + "  *  dbo.FF_004_SONALIS(ISNULL(STCOMPLN.STCREF,0))    \r\n" +
            "FROM LG_004_ITEMS ITEMS     \r\n" +
            "LEFT JOIN  FITAP_H.DBO.FT_004_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF  \r\n" +
            "LEFT OUTER JOIN LG_004_ITEMS SEEDITEM ON SEEDITEM.LOGICALREF=STCOMPLN.STCREF  \r\n" +
            "where ITEMS.LOGICALREF =" + ustitemref + "   \r\n" +
            "UNION ALL \r\n" +

             "SELECT \r\n" +
             "[Malzeme Kodu]=ITEMS.CODE, \r\n" +
             "[Malzeme Açıklaması]=ITEMS.NAME, \r\n" +
             "Grup=ITEMS.STGRPCODE, \r\n" +
             "ITEMURUN.NAME AS [Ürün Adı], \r\n" +
             "[Birim Fiyat]=  MIKTAR*DBO.FF_004_SONALIS (RECETE_DETAY.ITEMREF) , \r\n" +
             "[Miktar] =MIKTAR, \r\n" +
             "[Toplam] = " + miktar.ToString() + "  * MIKTAR*DBO.FF_004_SONALIS (RECETE_DETAY.ITEMREF)  \r\n" +
             "FROM LG_004_ITEMS ITEMS    \r\n" +
             "LEFT OUTER JOIN ML_004_RECETE RECETE ON RECETE.SPECODE=ITEMS.STGRPCODE AND " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " > (" + tarih.Year + "+YIL1)*10000+AY1*100+GUN1 AND  " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " <(" + tarih.Year + "+YIL2)*10000+AY2*100+GUN2 \r\n" +
             "LEFT JOIN ML_004_RECETE_DETAY RECETE_DETAY ON RECETE_DETAY.RECETEREF = RECETE.LOGICALREF  \r\n" +
             "LEFT OUTER JOIN LG_004_ITEMS ITEMURUN ON ITEMURUN.LOGICALREF=RECETE_DETAY.ITEMREF \r\n" +
             "LEFT JOIN  FITAP_H.DBO.FT_004_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF \r\n" +
             "where ITEMS.LOGICALREF =" + ustitemref + " \r\n" +
             //anaç
             "UNION ALL \r\n" +
             "SELECT  \r\n" +
           "[Malzeme Kodu]=ITEMS.CODE,  \r\n" +
           "[Malzeme Açıklaması]=ITEMS.NAME,  \r\n" +
           "Grup=ITEMS.STGRPCODE,  \r\n" +
           "SEEDITEM.NAME AS [Ürün Adı],  \r\n" +
           "[Birim Fiyat]= dbo.FF_004_SONALIS(ISNULL(STCOMPLN.STCREF,0)) ,  \r\n" +
            "[Miktar] = " + miktar + ", \r\n" +
            "[Toplam] = " + miktar.ToString() + "  *  dbo.FF_004_SONALIS(ISNULL(STCOMPLN.STCREF,0))    \r\n" +
           "FROM LG_004_ITEMS ITEMS     \r\n" +
           "LEFT JOIN  FITAP_H.DBO.FT_004_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF  \r\n" +
           "LEFT OUTER JOIN LG_004_ITEMS SEEDITEM ON SEEDITEM.LOGICALREF=STCOMPLN.STCREF  \r\n" +
           "where ITEMS.LOGICALREF =" + anacitemref + "   \r\n" +
           "UNION ALL \r\n" +
           //anaç
            "SELECT \r\n" +
            "[Malzeme Kodu]=ITEMS.CODE, \r\n" +
            "[Malzeme Açıklaması]=ITEMS.NAME, \r\n" +
            "Grup=ITEMS.STGRPCODE, \r\n" +
            "ITEMURUN.NAME AS [Ürün Adı], \r\n" +
            "[Birim Fiyat]=  MIKTAR*DBO.FF_004_SONALIS (RECETE_DETAY.ITEMREF)   , \r\n" +
            "[Miktar] = MIKTAR, \r\n" +
            "[Toplam] = " + miktar.ToString() + "  * MIKTAR*DBO.FF_004_SONALIS (RECETE_DETAY.ITEMREF)  \r\n" +
            "FROM LG_004_ITEMS ITEMS    \r\n" +
            "LEFT OUTER JOIN ML_004_RECETE RECETE ON RECETE.SPECODE=ITEMS.STGRPCODE AND " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " > (" + tarih.Year + "+YIL1)*10000+AY1*100+GUN1 AND  " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " <(" + tarih.Year + "+YIL2)*10000+AY2*100+GUN2 \r\n" +
            "LEFT JOIN ML_004_RECETE_DETAY RECETE_DETAY ON RECETE_DETAY.RECETEREF = RECETE.LOGICALREF  \r\n" +
            "LEFT OUTER JOIN LG_004_ITEMS ITEMURUN ON ITEMURUN.LOGICALREF=RECETE_DETAY.ITEMREF \r\n" +
            "LEFT JOIN  FITAP_H.DBO.FT_004_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF \r\n" +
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
         "FROM LG_004_ITEMS ITEMS     \r\n" +
         "LEFT JOIN  FITAP_H.DBO.FT_004_STCOMPLN STCOMPLN ON STCOMPLN.MAINCREF = ITEMS.LOGICALREF  \r\n" +
         "LEFT OUTER JOIN LG_004_ITEMS SEEDITEM ON SEEDITEM.LOGICALREF=STCOMPLN.STCREF  \r\n" +
         "where ITEMS.LOGICALREF =" + itemref + "   \r\n" +
         "UNION ALL \r\n" +

          "SELECT \r\n" +
          "[Malzeme Kodu]=ITEMS.CODE, \r\n" +
          "[Malzeme Açıklaması]=ITEMS.NAME, \r\n" +
          "Grup=ITEMS.STGRPCODE, \r\n" +
          "ITEMURUN.NAME AS [Ürün Adı], \r\n" +
          "[Birim Fiyat]=  MIKTAR*DBO.FF_004_SONALIS (RECETE_DETAY.ITEMREF) , \r\n" +
          "[Miktar] = MIKTAR, \r\n" +
          "[Toplam] = " + miktar.ToString() + "  * MIKTAR*DBO.FF_004_SONALIS (RECETE_DETAY.ITEMREF)   \r\n" +
          "FROM LG_004_ITEMS ITEMS    \r\n" +
          "LEFT OUTER JOIN ML_004_RECETE RECETE ON RECETE.SPECODE=ITEMS.STGRPCODE AND " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " > (" + tarih.Year + "+YIL1)*10000+AY1*100+GUN1 AND  " + tarih.Year.ToString() + tarih.Month.ToString() + tarih.Day.ToString() + " <(" + tarih.Year + "+YIL2)*10000+AY2*100+GUN2 \r\n" +
          "LEFT JOIN ML_004_RECETE_DETAY RECETE_DETAY ON RECETE_DETAY.RECETEREF = RECETE.LOGICALREF  \r\n" +
          "LEFT OUTER JOIN LG_004_ITEMS ITEMURUN ON ITEMURUN.LOGICALREF=RECETE_DETAY.ITEMREF \r\n" +
  
          "where ITEMS.LOGICALREF =" + itemref + " \r\n";

             return _select;
         }
         public static string LookUpSorgu(string sart, string lookupAd)
         {
             string _select ="";
             switch (lookupAd)
            {
                case "Unite": _select = "SELECT LOGICALREF AS LOGICALREF,CODE AS KOD,DEFINITION_ AS AD FROM LG_004_EMCENTER EMCENTER  where 1=1 " + sart + " ORDER BY CODE"; break;
                case "Birim": _select = "SELECT LOGICALREF as LOGICALREF,KOD,AD FROM ML_004_BIRIM"; break;
                case "Period": _select = "SELECT LOGICALREF as LOGICALREF,KOD FROM ML_004_PERIOD WHERE AKTIF='1'"; break;
                case "Period2": _select = "SELECT LOGICALREF as LOGICALREF,KOD FROM ML_004_PERIOD WHERE AKTIF='1'"; break;
                case "AnaUniteTip": _select = "SELECT LOGICALREF as LOGICALREF,KOD,AD FROM ML_004_ANA_UNITE_TIP"; break;
                case "UniteTip": _select = "SELECT LOGICALREF as LOGICALREF,KOD,AD FROM ML_004_UNITE_TIP"; break;

                case "Depo": _select = " select LOGICALREF , KOD=CASE WHEN LEN(NR)=2 THEN  '0' + CAST(NR AS VARCHAR(3)) ELSE '00' + CAST(NR AS VARCHAR(3)) END , NAME AS AD  from L_CAPIWHOUSE WHERE FIRMNR =4 ORDER BY NR"; break;
                case "Katsayı": _select = " select LOGICALREF , KOD ,   AD  from ML_004_KATSAYI ORDER BY AD"; break;
                
                 case "SabitHesTip": _select = "SELECT LOGICALREF,KOD,AD from  ML_004_SABIT_HESAP_TIP \r\n"; break;
                case "DegiskenHesTip": _select = "SELECT LOGICALREF ,KOD,AD from ML_004_DEGISKEN_HESAP_TIP \r\n"; break;
                case "RotaOperasyon": _select = "SELECT LOGICALREF,AD,KOD from ML_004_OPERASYON ORDER BY KOD \r\n"; break;
                case "Operasyon": _select = "SELECT LOGICALREF,AD from ML_004_OPERASYON ORDER BY AD \r\n"; break;
                case "Urun": _select = "SELECT LOGICALREF,NAME AS AD,CODE AS KOD from LG_004_ITEMS   \r\n"; break;
                case "Urun2": _select = "SELECT LOGICALREF,NAME AS AD,CODE AS KOD from LG_004_ITEMS WHERE CARDTYPE = 10 order by name \r\n"; break;
                case "Rota": _select = "SELECT LOGICALREF,AD from ML_004_ROTA  ORDER BY   AD \r\n"; break;
                case "UrunGrup": _select = " SELECT specodes.SPECODE as LOGICALREF, specodes.SPECODE as KOD,specodes.DEFINITION_  as AD FROM LG_004_specodes specodes where CODETYPE=4 AND SPECODETYPE =0 ORDER BY   specodes.SPECODE \r\n"; break;
                case "Birim2": _select = " SELECT LOGICALREF, CODE AS KOD,CODE AS AD,UNITSETREF  FROM LG_004_UNITSETL  \r\n"; break;
                case "HedefUnite": _select = " SELECT LOGICALREF, CODE AS KOD,DEFINITION_ AS AD    FROM LG_004_EMCENTER EMCENTER    \r\n"; break;
                case "Unite2": _select = " SELECT LOGICALREF, CODE AS KOD,DEFINITION_ AS AD    FROM LG_004_EMCENTER EMCENTER   \r\n"; break;
                case "Unite3": _select = " SELECT LOGICALREF, CODE AS KOD,DEFINITION_ AS AD    FROM LG_004_EMCENTER EMCENTER    \r\n"; break;
                case "Unite5": _select = " SELECT LOGICALREF, CODE AS KOD,DEFINITION_ AS AD    FROM LG_004_EMCENTER EMCENTER  \r\n"; break;
                case "GrupAd": _select = " SELECT LOGICALREF, CODE AS KOD,DEFINITION_ AS AD    FROM ML_004_UNITEGRUP UNITEGRUP \r\n"; break;
             }

             
             return _select;
         }
         public static string ReceteListe(string sart )
         {

             string _select = "SELECT  RECETE.LOGICALREF,specodes.SPECODE,specodes.DEFINITION_ ,ROTA.AD AS ROTAAD ,RECETE.AY1,RECETE.GUN1,RECETE.AY2,RECETE.GUN2,RECETE.CARPAN   FROM LG_004_specodes specodes   \r\n" +
             "INNER JOIN ML_004_RECETE RECETE ON RECETE.SPECODE =specodes.SPECODE  \r\n"+
             "INNER JOIN ML_004_ROTA ROTA ON RECETE.ROTAREF =ROTA.LOGICALREF  \r\n" +
             "where CODETYPE=4 AND SPECODETYPE =0  ORDER BY specodes.SPECODE ";
         
             return _select;
         }
         public static string UniteGiderListe(string sart, int periodref)
         {

           //  string _select = "select \r\n" +
           //"[Kaynak Ünite Kodu]=EMCENTER.CODE, \r\n" +
           //"[Kaynak Ünite Açıklaması]=EMCENTER.DEFINITION_ , \r\n" +
           //"[Kategori Kodu]=EMUHACC.SPECODE,\r\n" +
           //"[Kategori Adı]=(SELECT  DEFINITION_  FROM LG_004_specodes where CODETYPE=1 AND SPECODETYPE =35 AND SPECODE=EMUHACC.SPECODE),\r\n" +
           //"Tutar=SUM(ACCDISTDETLN.CREDEBNET ),\r\n" +
           //"[Tutar USD]=SUM(ACCDISTDETLN.REPORTNET),\r\n" +
           //"EMCENTERREF=EMCENTER.LOGICALREF,\r\n" +
           //"EMUHACCREF=EMUHACC.LOGICALREF, \r\n" +
           //"[Ünite Tipi]=EMCENTER.SPECODE,  \r\n" +
           //"[Başlangıç Ünite Kodu]=''  \r\n" +

           //"FROM LG_004_01_EMFLINE EMFLINE \r\n" +
           //"LEFT OUTER JOIN LG_004_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=EMFLINE.ACCOUNTREF \r\n" +
           //"LEFT OUTER JOIN LG_004_01_ACCDISTDETLN ACCDISTDETLN ON ACCDISTDETLN.PREVLINEREF =EMFLINE.LOGICALREF \r\n" +
           //"LEFT OUTER JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF=ACCDISTDETLN.CENTERREF \r\n" +

           //"WHERE EMFLINE.CANCELLED=0  and (EMCENTER.CODE ='A1A001'  )  AND ( EMUHACC.CODE LIKE '720%' OR EMUHACC.CODE LIKE '730%' ) AND EMFLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n" +


           //"GROUP BY EMCENTER.LOGICALREF,EMUHACC.SPECODE,EMUHACC.CODE,EMCENTER.CODE,EMCENTER.DEFINITION_,EMUHACC.LOGICALREF,EMCENTER.SPECODE   \r\n";

           //  return _select;


            // string _select = "select \r\n" +
            //"[Kaynak Ünite Kodu]=EMCENTER.CODE, \r\n" +
            //"[Kaynak Ünite Açıklaması]=EMCENTER.DEFINITION_ , \r\n" +
            //"[Kategori Kodu]=EMUHACC.SPECODE,\r\n" +
            //"[Kategori Adı]=(SELECT  DEFINITION_  FROM LG_004_specodes where CODETYPE=1 AND SPECODETYPE =35 AND SPECODE=EMUHACC.SPECODE),\r\n" +
            //"Tutar=SUM(ACCDISTDETLN.CREDEBNET ),\r\n" +
            //"[Tutar USD]=SUM(ACCDISTDETLN.REPORTNET),\r\n" +
            //"EMCENTERREF=EMCENTER.LOGICALREF,\r\n" +

            //"[Ünite Tipi]=EMCENTER.SPECODE,  \r\n" +
            //"[Başlangıç Ünite Kodu]=''  \r\n" +

            //"FROM LG_004_01_EMFLINE EMFLINE \r\n" +
            //"LEFT OUTER JOIN LG_004_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=EMFLINE.ACCOUNTREF \r\n" +
            //"LEFT OUTER JOIN LG_004_01_ACCDISTDETLN ACCDISTDETLN ON ACCDISTDETLN.PREVLINEREF =EMFLINE.LOGICALREF \r\n" +
            //"LEFT OUTER JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF=ACCDISTDETLN.CENTERREF \r\n" +

            //"WHERE EMFLINE.CANCELLED=0  and (EMCENTER.CODE ='A1A001'  )  AND ( EMUHACC.CODE LIKE '720%' OR EMUHACC.CODE LIKE '730%' ) AND EMFLINE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n" +


            //"GROUP BY EMCENTER.LOGICALREF,EMUHACC.SPECODE, EMCENTER.CODE,EMCENTER.DEFINITION_, EMCENTER.SPECODE   \r\n";


             //string _select = "select \r\n" +
             //"[Kaynak Ünite Kodu]=EMCENTER.CODE, \r\n" +
             //"[Kategori Kodu]=EMUHACC.SPECODE,\r\n" +
             //"Tutar=SUM(CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET),\r\n" +
             //"[Döviz Tutar]=SUM((CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET) / NULLIF(ACCDISTDETLN.REPORTRATE,0)),\r\n" +
             //"[Ünite Tipi]=EMCENTER.SPECODE,  \r\n" +
             //"[Başlangıç Ünite Kodu]='',  \r\n" +
             //"[Hedef Ünite Kodu]=''  \r\n" +
             //"FROM LG_004_01_EMFLINE EMFLINE \r\n" +
             //"LEFT OUTER JOIN LG_004_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=EMFLINE.ACCOUNTREF \r\n" +
             //"LEFT OUTER JOIN LG_004_01_ACCDISTDETLN ACCDISTDETLN ON ACCDISTDETLN.PREVLINEREF =EMFLINE.LOGICALREF \r\n" +
             //"LEFT OUTER JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF=ACCDISTDETLN.CENTERREF \r\n" +
             //"LEFT OUTER JOIN  LG_EXCHANGE_004 EXCHANGE ON crtype = 1 and EDATE = EMFLINE.DOCDATE  \r\n" +
             //"WHERE EMFLINE.CANCELLED=0   AND ( EMUHACC.CODE LIKE '720%' OR EMUHACC.CODE LIKE '730%' ) AND EMFLINE.DOCDATE BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n" +


             //"GROUP BY EMCENTER.LOGICALREF,EMUHACC.SPECODE, EMCENTER.CODE,EMCENTER.DEFINITION_, EMCENTER.SPECODE   \r\n";

             string _select = "select \r\n" +
             "[Kaynak Ünite Kodu]=EMCENTER.CODE, \r\n" +
             "[Kategori Kodu]=EMUHACC.SPECODE,\r\n" +
             "Tutar=SUM(CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET),\r\n" +
             "[Döviz Tutar]=SUM((CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET) / EXCHANGE.RATES1),\r\n" +
             "[Ünite Tipi]=EMCENTER.SPECODE,  \r\n" +
             "[Başlangıç Ünite Kodu]='',  \r\n" +
             "[Hedef Ünite Kodu]=''  \r\n" +
             "FROM LG_004_01_EMFLINE EMFLINE \r\n" +
             "LEFT OUTER JOIN LG_004_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=EMFLINE.ACCOUNTREF \r\n" +
             "LEFT OUTER JOIN LG_004_01_ACCDISTDETLN ACCDISTDETLN ON ACCDISTDETLN.PREVLINEREF =EMFLINE.LOGICALREF \r\n" +
             "LEFT OUTER JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF=ACCDISTDETLN.CENTERREF \r\n" +
             "LEFT OUTER JOIN  LG_EXCHANGE_004 EXCHANGE ON crtype = 1 and EDATE = EMFLINE.DOCDATE  \r\n" +
             "WHERE EMFLINE.CANCELLED=0   AND ( EMUHACC.CODE LIKE '720%' OR EMUHACC.CODE LIKE '730%' ) AND EMFLINE.DOCDATE BETWEEN  (SELECT TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n" +

             "GROUP BY EMCENTER.LOGICALREF,EMUHACC.SPECODE, EMCENTER.CODE,EMCENTER.DEFINITION_, EMCENTER.SPECODE   \r\n";

             return _select;
         }
         public static string UniteGiderTurListe(string periodkod)
         {

             string _select =
            "SELECT  DISTINCT TUR \r\n" +

            "FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + periodkod + "]  order bY TUR \r\n";

             return _select;
         }
         public static string UniteGiderListeGecici( string periodkod, int tur)
         {



             string _select =
            "SELECT  SUM([Tutar]) as Tutar,sum([Döviz Tutar]) as [Döviz Tutar],[Kaynak Ünite Kodu] \r\n" +
            ",[Kategori Kodu] \r\n" +
            ",[Ünite Tipi] \r\n" +
            ",[Başlangıç Ünite Kodu] \r\n" +
          
            "FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + periodkod + "] WHERE TUR =" + tur + " GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi],[Başlangıç Ünite Kodu] \r\n";

             return _select;
         }
         public static string UniteGiderListeGeciciListe(string periodkod, int tur)
         {



             string _select =
            "SELECT  SUM([Tutar]) as Tutar,sum([Döviz Tutar]) as [Döviz Tutar],[Kaynak Ünite Kodu] \r\n" +
            ",[Kategori Kodu] \r\n" +
            ",[Ünite Tipi] \r\n" +
            ",[Başlangıç Ünite Kodu] \r\n" +
            ",[Hedef Ünite Kodu] \r\n" +
            "FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + periodkod + "] WHERE TUR =" + tur + " GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi],[Başlangıç Ünite Kodu],[Hedef Ünite Kodu]  \r\n";

             return _select;
         }

     

         public static string AnaUniteAtananInsert(string periodkod,int periodref)
         {
             //string _select = String.Format("SELECT *,ISNULL(URETIM,0) + ISNULL(STOK,0) +  ISNULL(SATINALMA,0)  AS TOPLAM INTO [ML_004_ANAUNITEATANAN_{0}]  FROM (  \r\nselect L_CAPIWHOUSE.NAME AS AMBAR,EMCENTER.CODE,EMCENTER.DEFINITION_, ITEMS.NAME ,  \r\nSATINALMA= (SELECT SUM(ISNULL(AMOUNT,0)*UINFO2/UINFO1) FROM LG_004_01_STLINE STLINE WHERE STLINE.TRCODE=1 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0 AND STLINE.STOCKREF=ITEMS.LOGICALREF AND STLINE.SOURCEINDEX=L_CAPIWHOUSE.NR AND STLINE.DATE_ BETWEEN '2013-11-01 00:00:00.000' AND '2013-11-30 00:00:00.000'),  \r\nSTOK= (SELECT SUM(ISNULL(ONHAND,0)) FROM LV_004_01_STINVTOT WHERE STOCKREF=ITEMS.LOGICALREF AND INVENNO=L_CAPIWHOUSE.NR AND DATE_<'2013-11-01 00:00:00.000'),  \r\nL_CAPIWHOUSE.NR,  \r\nURETIM =   \r\n(  \r\nSELECT SUM(ISNULL(ACTAMOUNT,0)) FROM FITAP_H.DBO.FT_004_SEEDACT SEEDACT  \r\nWHERE  SEEDACT.IOCODE = 1 AND SEEDACT.TRCODE = UNITE_FITAP.TRCODE AND ((SEEDACT.CIMLENMEODAREF IN (UNITE_FITAP.SOURCEREF) AND SEEDACT.CIMLENMEODAREF IS NOT NULL)   \r\nOR (MASAREF IN (SELECT LOGICALREF FROM FITAP_H.DBO.FMASA FMASA WHERE FMASA.ODA IN (SELECT ODA.LOGICALREF FROM FITAP_H.DBO.FODA FODA WHERE FODA.SERA IN (UNITE_FITAP.SOURCEREF )) ) AND SEEDACT.MASAREF IS NOT NULL))  and PLANNO IN  \r\n(  \r\nSELECT PLNNO FROM FITAP_H.DBO.FT_004_SEEDPLAN WHERE ITEMREF =ITEMS.LOGICALREF) AND ACTDATE BETWEEN '2013-11-01 00:00:00.000'  AND '2013-11-30 00:00:00.000'  \r\n),ITEMS.LOGICALREF  \r\nfrom ML_004_UNITE UNITE   \r\nINNER JOIN ML_004_UNITE_KALEM UNITE_KALEM ON UNITE.EMCENTERREF = UNITE_KALEM.UNITEREF  \r\nINNER JOIN LG_004_ITEMS ITEMS ON (ITEMS.STGRPCODE = UNITE_KALEM.ITEMGRP )  \r\nLEFT  JOIN ML_004_UNITE_DEPO UNITE_DEPO ON UNITE_DEPO.UNITEREF = UNITE.LOGICALREF  \r\nLEFT  JOIN L_CAPIWHOUSE  L_CAPIWHOUSE ON L_CAPIWHOUSE.LOGICALREF= UNITE_DEPO.DEPOREF AND L_CAPIWHOUSE.FIRMNR=4   \r\nLEFT JOIN ML_004_UNITE_FITAP UNITE_FITAP ON UNITE_FITAP.EMCENTERREF = UNITE_KALEM.UNITEREF   \r\nINNER JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = UNITE.[EMCENTERREF] WHERE EMCENTER.SPECODE ='03'  \r\n) V where ABS(ISNULL(URETIM,0) + ISNULL(STOK,0) +  ISNULL(SATINALMA,0)) >0  \r\n", periodkod);




             string _select = "SELECT *  INTO [ML_004_ANAUNITEATANAN_"+periodkod+"] FROM (   \r\n" +
            "SELECT * FROM (     \r\n" +
            "select  NULL AS AMBAR,EMCENTER.CODE,EMCENTER.DEFINITION_,ITEMS.NAME,FITAPURETUM.PLANNO,SATINALMA=0,STOK=0,FITAPURETUM.TOPLAM AS URETIM,ITEMS.LOGICALREF AS ITEMREF,NULL AS NR   \r\n" +
            "from ML_004_UNITE UNITE     \r\n" +
            "INNER JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = UNITE.[EMCENTERREF]   \r\n" +
            "LEFT JOIN ML_004_UNITE_FITAP UNITE_FITAP ON UNITE_FITAP.EMCENTERREF = EMCENTER.LOGICALREF    \r\n" +
            "CROSS APPLY   \r\n" +
            "(  SELECT SEEDPLAN.PLANNO,SEEDPLAN.ITEMREF,SEEDACT. \r\n" +
            "SEEDITEMREF,SUM(ISNULL(ACTAMOUNT,0)) AS TOPLAM FROM FITAP_H.DBO.FT_004_SEEDACT SEEDACT   \r\n" +
            "CROSS APPLY ( \r\n" +
            "SELECT MIN(SEEDPLAN.PLNNO )AS PLANNO ,MIN(SEEDPLAN.ITEMREF) AS ITEMREF  FROM  FITAP_H.DBO.FT_004_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.PLNNO = SEEDACT.PLANNO   \r\n" +
            ")SEEDPLAN \r\n" +
            "WHERE  SEEDACT.IOCODE = 1 AND SEEDACT.TRCODE IN (UNITE_FITAP.TRCODE,UNITE_FITAP.ASITRCODE )    \r\n" +
            "AND (  \r\n" +
            "((SEEDACT.CIMLENMEODAREF IN (UNITE_FITAP.SOURCEREF) OR SEEDACT.CIMLENMEODAREF IN  \r\n" +
            "(SELECT LOGICALREF FROM FITAP_H.DBO.FT_004_GRAFTTABLE WHERE GRAFTROOMREF IN \r\n" + 
            "(UNITE_FITAP.ASISOURCEREF)))AND SEEDACT.CIMLENMEODAREF IS NOT NULL)   \r\n" +
            "OR (SEEDACT.MACHINEREF IN (UNITE_FITAP.SOURCEREF,UNITE_FITAP.ASISOURCEREF))    \r\n" +
            "OR (MASAREF IN (SELECT FMASA.LOGICALREF FROM FITAP_H.DBO.FT_004_FMASA FMASA WHERE FMASA.ODA IN (SELECT FODA.LOGICALREF FROM FITAP_H.DBO.FT_004_FODA FODA WHERE FODA.SERA IN (UNITE_FITAP.SOURCEREF )) ) AND SEEDACT.MASAREF IS NOT NULL)   \r\n" +
            ")  \r\n" +
            "and ACTDATE BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + periodref + ")  AND (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + periodref + ") GROUP BY SEEDACT.SEEDITEMREF,SEEDPLAN.PLANNO,SEEDPLAN.ITEMREF) FITAPURETUM   \r\n" +
            "LEFT JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF = FITAPURETUM.ITEMREF   \r\n" +
            "WHERE EMCENTER.SPECODE ='03'    \r\n" +
            ")V  \r\n" +
            "UNION ALL  \r\n" +
            "SELECT * FROM (  \r\n" +
            "select L_CAPIWHOUSE.NAME AS AMBAR,EMCENTER.CODE,EMCENTER.DEFINITION_, ITEMS.NAME ,   null as PLNNO,  \r\n" +
            "SATINALMA=ISNULL( (SELECT SUM(ISNULL(AMOUNT,0)*UINFO2/UINFO1) FROM LG_004_01_STLINE STLINE WHERE STLINE.TRCODE=1 AND STLINE.LINETYPE=0 AND STLINE.CANCELLED=0 AND STLINE.STOCKREF=ITEMS.LOGICALREF AND STLINE.SOURCEINDEX=L_CAPIWHOUSE.NR AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + periodref + ") AND (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + periodref + ")),0),     \r\n" +
            "STOK=ISNULL( (SELECT SUM(ISNULL(ONHAND,0)) FROM LV_004_01_STINVTOT WHERE STOCKREF=ITEMS.LOGICALREF AND INVENNO=L_CAPIWHOUSE.NR AND DATE_<(select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + periodref + ")),0), \r\n" +  
            "URETIM =0,ITEMS.LOGICALREF  AS ITEMREF,L_CAPIWHOUSE.NR  \r\n" +
            "from ML_004_UNITE UNITE     \r\n" +
            "INNER JOIN ML_004_UNITE_KALEM UNITE_KALEM ON UNITE.EMCENTERREF = UNITE_KALEM.UNITEREF    \r\n" +
            "INNER JOIN LG_004_ITEMS ITEMS ON (ITEMS.STGRPCODE = UNITE_KALEM.ITEMGRP )    \r\n" +
            "LEFT  JOIN ML_004_UNITE_DEPO UNITE_DEPO ON UNITE_DEPO.UNITEREF = UNITE.LOGICALREF   \r\n" +
            "LEFT  JOIN L_CAPIWHOUSE  L_CAPIWHOUSE ON L_CAPIWHOUSE.LOGICALREF= UNITE_DEPO.DEPOREF AND L_CAPIWHOUSE.FIRMNR=4     \r\n" +
            "INNER JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = UNITE.[EMCENTERREF]   \r\n" +
            "WHERE EMCENTER.SPECODE ='03'  )V2 WHERE (SATINALMA + STOK)>0) V3  \r\n" ;


             return _select;

 
         }
         public static string AnaUniteAtananSelect(string periodkod, int periodref)
         {
          
             string _select = "select * from [ML_004_ANAUNITEATANAN_" + periodkod + "]";
             return _select;
 
         }

           public static string UniteAylikTutar( string periodkod,string unitekodu,string period)
         {
            //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
             string _select = "SELECT  SUM([Tutar]) as Tutar,SUM([Döviz Tutar]) as [Döviz Tutar],[Kaynak Ünite Kodu]  as [Ünite Kodu],[Kategori Kodu]  \r\n" +
             "FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + period + "] LEFT OUTER JOIN LG_004_EMCENTER EMCENTERBASLANGIC ON EMCENTERBASLANGIC.CODE=[Başlangıç Ünite Kodu]  LEFT OUTER JOIN LG_004_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + period + "] ) and [Kaynak Ünite Kodu]='" + unitekodu + "' GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu]  \r\n";
             return _select;
           }
           public static string UniteAylikCikisTutar(string periodkod, string sart)
           { 
                string _select = "SELECT SUM(KATEGORI_Nisan.[Tutar]) AS Tutar,KATEGORI_Nisan.KATEGORI as [Kategori Kodu], LOTREF,ITEMREF  FROM [GOLDSON].[dbo].[ML_004_MALIYETHESAP_KATEGORI_" + periodkod + "]  KATEGORI_Nisan \r\n" +
                "INNER JOIN   [GOLDSON].[dbo].[ML_004_MALIYETHESAP_"+periodkod+"] Nisan ON Nisan.LOGICAREF = KATEGORI_Nisan.MALIYETHESAPREF \r\n" +
                "WHERE Nisan.IOCODE  = 1     "+sart +" \r\n" +
                "GROUP BY KATEGORI_Nisan.KATEGORI,LOTREF,ITEMREF \r\n" ;
                return _select;

           }

           //public static string UniteAylikGirisMiktar(string periodkod, string lotref)
           //{
           //    //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +


           //    string _select = " SELECT SUM(Nisan.MIKTAR) AS Miktar  FROM [GOLDSON].[dbo].[ML_004_MALIYETHESAP_"+periodkod+"]  Nisan  \r\n" +
           //    "WHERE Nisan.IOCODE  = 1 AND TRCODE <> -1 AND  LOTREF = "+lotref+" \r\n";
           //    return _select;

           //}
           public static string UniteAylikGirisMiktar(string periodkod, string sart)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +


               string _select = " SELECT SUM(Nisan.MIKTAR) AS Miktar  FROM [GOLDSON].[dbo].[ML_004_MALIYETHESAP_" + periodkod + "]  Nisan  \r\n" +
               "WHERE Nisan.IOCODE  = 1 AND TRCODE <> -1     " + sart + " \r\n";
               return _select;

           }
           public static string MaliyetHesapTrcode(string periodkod, string sart)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +


               string _select = "SELECT  TRCODE FROM [GOLDSON].[dbo].[ML_004_MALIYETHESAP_" + periodkod + "] Nisan   \r\n" +
                "WHERE Nisan.IOCODE  = 1     " + sart + " \r\n";
               
               return _select;

           }

           public static string UniteAylikCikisTutarToplam(string periodkod, string sart)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +


                string _select = "SELECT SUM(KATEGORI_Nisan.[Tutar]) as Tutar,  SUM(Nisan.MIKTAR) AS Miktar,LOTREF,ITEMREF  FROM [GOLDSON].[dbo].[ML_004_MALIYETHESAP_KATEGORI_" + periodkod + "]  KATEGORI_Nisan \r\n" +
                "INNER JOIN   [GOLDSON].[dbo].[ML_004_MALIYETHESAP_" + periodkod + "] Nisan ON Nisan.LOGICAREF = KATEGORI_Nisan.MALIYETHESAPREF \r\n" +
                "WHERE Nisan.IOCODE  = 1     " + sart + " \r\n" +
                "GROUP BY  LOTREF,ITEMREF \r\n";
                return _select;

           }
           public static string UniteAylikMiktar(string periodkod, string sart)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
               string _select = "SELECT  SUM([MIKTAR]) as Miktar   \r\n" +
               "FROM [GOLDSON].[dbo].[ML_004_MALIYETHESAP_" + periodkod + "]  where   1=1 " + sart + "   \r\n";
               return _select;
           }


           public static string UniteKategoriToplamTutar(string periodkod, string sart)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
               string _select = "SELECT  SUM([Tutar]) as Tutar   \r\n" +
               "FROM [GOLDSON].[dbo].[ML_004_MALIYETHESAP_KATEGORI_" + periodkod + "]  where   1=1 " + sart + "   \r\n";
               return _select;
           }

           public static string SeedplanLineno(string ekimno )
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
               string _select = "SELECT TOP 1  LINENO_  \r\n" +
               "FROM [FITAP_H_MALIYET].[dbo].[FT_004_SEEDPLAN]  where   1=1 AND plnno='" + ekimno + "'   \r\n";
               return _select;
           }
           public static string SeedplanItemref(string ekimno,string lineno)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
               string _select = "SELECT ITEMREF  \r\n" +
               "FROM [FITAP_H_MALIYET].[dbo].[FT_004_SEEDPLAN]  where   1=1 AND ORFLINEREF IN (SELECT ORFLINEREF FROM [FITAP_H_MALIYET].[dbo].[FT_004_SEEDPLAN]  where   plnno='" + ekimno + "' )    \r\n";
               return _select;
           }

           public static string TohumTipi(string itemref)
           {
               //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
               string _select = "SELECT  [FITAP_H_MALIYET].[dbo].T((SELECT CODE FROM LG_004_ITEMS WHERE LOGICALREF=" + itemref + "),'')  \r\n";
      
               return _select;
           }
        public static string AnacUstReferans(string itemref,int lineno)
        {
            //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
            string _select = "SELECT STCREF from  [FITAP_H_MALIYET].[dbo].FT_004_STCOMPLN WHERE MAINCREF ="+itemref+" and LINENO_ ="+lineno+" \r\n";

            return _select;
        }
         public static string UniteGiderListeGeciciSonTur( string periodkod)
         {



            // string _select =
            //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
            //",[Kategori Kodu] \r\n" +
            //",[Ünite Tipi] \r\n" +
            //",[Başlangıç Ünite Kodu] \r\n" +
            //"FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI] WHERE TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI]) GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi],[Başlangıç Ünite Kodu] \r\n";

             string _select = "SELECT  SUM([Tutar]) as Tutar,SUM([Döviz Tutar]) as [Döviz Tutar],[Kaynak Ünite Kodu]  \r\n" +
             ",[Kategori Kodu]  \r\n" +
             ",[Ünite Tipi]  \r\n" +
             ",[Başlangıç Ünite Kodu]  \r\n" +
             ",EMCENTERBASLANGIC.DEFINITION_ as [Başlangıç Ünite Adı],   \r\n" +
             //",[Hedef Ünite Kodu]  \r\n" +
              "EMCENTERHEDEF.DEFINITION_ as [Hedef Ünite Adı]   \r\n" +
             ",CASE WHEN [Kategori Kodu] LIKE 'S%' THEN 'Sabit' ELSE 'Değişken' end AS [Kategori] \r\n" +
             ",CASE WHEN ISNULL([Başlangıç Ünite Kodu],'') ='' THEN 'Direkt' ELSE 'Şarj Edilen' end as [Dağıtım Tipi] \r\n" +
             "FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + periodkod + "] LEFT OUTER JOIN LG_004_EMCENTER EMCENTERBASLANGIC ON EMCENTERBASLANGIC.CODE=[Başlangıç Ünite Kodu]  LEFT OUTER JOIN LG_004_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + periodkod + "]) GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi],[Başlangıç Ünite Kodu],EMCENTERBASLANGIC.DEFINITION_,EMCENTERHEDEF.DEFINITION_  \r\n";

             return _select;
         }

         public static string DurusGiderleri(string period , string kategori, string satirtipi )
         { 
             // string _select =
             //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
             //",[Kategori Kodu] \r\n" +
             //",[Ünite Tipi] \r\n" +
             //",[Başlangıç Ünite Kodu] \r\n" +
             //"FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI] WHERE TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI]) GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi],[Başlangıç Ünite Kodu] \r\n";

             //string _select = "SELECT  SUM([Tutar]) as TUTAR  ,KATEGORI," + satirtipi + " as SATIRTIPI \r\n" +
              
             //    //",[Hedef Ünite Kodu]  \r\n" +

             ////",CASE WHEN [Kategori Kodu] LIKE 'S%' THEN 'Sabit' ELSE 'Değişken' end AS [Kategori] \r\n" +
             ////",CASE WHEN ISNULL([Başlangıç Ünite Kodu],'') ='' THEN 'Direkt' ELSE 'Şarj Edilen' end as [Dağıtım Tipi] \r\n" +
             //"FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + periodkod + "] LEFT OUTER JOIN LG_004_EMCENTER EMCENTERBASLANGIC ON EMCENTERBASLANGIC.CODE=[Başlangıç Ünite Kodu]  LEFT OUTER JOIN LG_004_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE EMCENTER.CODE NOT IN (SELECT DISTINCT UNITEKODU FROM [dbo].[ML_004_MALIYETHESAP_" + periodkod + "] WHERE TRCODE =-1 AND TUTAR>0) AND TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + periodkod + "]) GROUP BY  [Kategori Kodu] \r\n";

             string _select = " SELECT  SUM([Tutar]) *-1 as TUTAR  ,[Kategori Kodu] AS KATEGORI,'Duruş Giderleri' as SATIRTIPI  \r\n" +
              "FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + period + "] LEFT OUTER JOIN LG_004_EMCENTER EMCENTERBASLANGIC ON EMCENTERBASLANGIC.CODE=[Başlangıç Ünite Kodu]  LEFT OUTER JOIN LG_004_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE  [Kaynak Ünite Kodu] NOT IN (SELECT DISTINCT UNITEKODU FROM [dbo].[ML_004_MALIYETHESAP_" + period + "] WHERE TRCODE =-1 ) and  TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + period + "]) AND [Kaynak Ünite Kodu] NOT LIKE '%A4%'  AND [Kaynak Ünite Kodu] NOT LIKE '%A5%'  and   [Kategori Kodu]='" + kategori + "' GROUP BY  [Kategori Kodu] ";
             return _select;
         }
         public static string PazarlamaveSatis(string period , string kategori, string satirtipi )
         {
             // string _select =
             //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
             //",[Kategori Kodu] \r\n" +
             //",[Ünite Tipi] \r\n" +
             //",[Başlangıç Ünite Kodu] \r\n" +
             //"FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI] WHERE TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI]) GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi],[Başlangıç Ünite Kodu] \r\n";

             //string _select = "SELECT  SUM([Tutar]) as TUTAR  ,KATEGORI," + satirtipi + " as SATIRTIPI \r\n" +

             //    //",[Hedef Ünite Kodu]  \r\n" +

             ////",CASE WHEN [Kategori Kodu] LIKE 'S%' THEN 'Sabit' ELSE 'Değişken' end AS [Kategori] \r\n" +
             ////",CASE WHEN ISNULL([Başlangıç Ünite Kodu],'') ='' THEN 'Direkt' ELSE 'Şarj Edilen' end as [Dağıtım Tipi] \r\n" +
             //"FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + periodkod + "] LEFT OUTER JOIN LG_004_EMCENTER EMCENTERBASLANGIC ON EMCENTERBASLANGIC.CODE=[Başlangıç Ünite Kodu]  LEFT OUTER JOIN LG_004_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE EMCENTER.CODE NOT IN (SELECT DISTINCT UNITEKODU FROM [dbo].[ML_004_MALIYETHESAP_" + periodkod + "] WHERE TRCODE =-1 AND TUTAR>0) AND TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + periodkod + "]) GROUP BY  [Kategori Kodu] \r\n";

             string _select = " SELECT  SUM([Tutar]) * -1 as TUTAR  ,[Kategori Kodu] AS KATEGORI,'"+satirtipi+"' as SATIRTIPI  \r\n" +
              "FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + period + "] LEFT OUTER JOIN LG_004_EMCENTER EMCENTERBASLANGIC ON EMCENTERBASLANGIC.CODE=[Başlangıç Ünite Kodu]  LEFT OUTER JOIN LG_004_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE   TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + period + "]) AND [Kaynak Ünite Kodu]   LIKE '%A4%'    and   [Kategori Kodu]='" + kategori + "' GROUP BY  [Kategori Kodu] ";
             return _select;
         }


         public static string GenelYonetim(string periodkod, string kategori, string satirtipi, string period)
         {
             // string _select =
             //"SELECT  SUM([Tutar]) as Tutar,[Kaynak Ünite Kodu] \r\n" +
             //",[Kategori Kodu] \r\n" +
             //",[Ünite Tipi] \r\n" +
             //",[Başlangıç Ünite Kodu] \r\n" +
             //"FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI] WHERE TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI]) GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi],[Başlangıç Ünite Kodu] \r\n";

             //string _select = "SELECT  SUM([Tutar]) as TUTAR  ,KATEGORI," + satirtipi + " as SATIRTIPI \r\n" +

             //    //",[Hedef Ünite Kodu]  \r\n" +

             ////",CASE WHEN [Kategori Kodu] LIKE 'S%' THEN 'Sabit' ELSE 'Değişken' end AS [Kategori] \r\n" +
             ////",CASE WHEN ISNULL([Başlangıç Ünite Kodu],'') ='' THEN 'Direkt' ELSE 'Şarj Edilen' end as [Dağıtım Tipi] \r\n" +
             //"FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + periodkod + "] LEFT OUTER JOIN LG_004_EMCENTER EMCENTERBASLANGIC ON EMCENTERBASLANGIC.CODE=[Başlangıç Ünite Kodu]  LEFT OUTER JOIN LG_004_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE EMCENTER.CODE NOT IN (SELECT DISTINCT UNITEKODU FROM [dbo].[ML_004_MALIYETHESAP_" + periodkod + "] WHERE TRCODE =-1 AND TUTAR>0) AND TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + periodkod + "]) GROUP BY  [Kategori Kodu] \r\n";

             string _select = " SELECT  SUM([Tutar]) * -1 as TUTAR  ,[Kategori Kodu] AS KATEGORI,'" + satirtipi + "' as SATIRTIPI  \r\n" +
              "FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + period + "] LEFT OUTER JOIN LG_004_EMCENTER EMCENTERBASLANGIC ON EMCENTERBASLANGIC.CODE=[Başlangıç Ünite Kodu]  LEFT OUTER JOIN LG_004_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE   TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + period + "]) AND [Kaynak Ünite Kodu]   LIKE '%A5%'    and   [Kategori Kodu]='" + kategori + "' GROUP BY  [Kategori Kodu] ";
             return _select;
         }


 
         //16112014_1755 Tohum sarfı olmayınca kategori bazındaki tutar sorguda null geldi. ISNULL(TUTAR,0) eklendi.

           public static string EkimGirislerToplam(string ekimno, string actline, string Unite, string period)
         {
             string _select = "select  MALIYETHESAP.TRCODE,MALIYETHESAP.ITEMREF   ,SUM( MALIYETHESAP.MIKTAR) AS MIKTAR,MALIYETHESAP_KATEGORI.KATEGORI, ISNULL( SUM(MALIYETHESAP_KATEGORI.TUTAR) ,0) AS TUTAR  from [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP   \r\n" +
             "LEFT JOIN LG_004_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE     \r\n" +
             "LEFT JOIN ML_004_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF    \r\n" +
             "LEFT JOIN ML_004_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF     \r\n" +
             "LEFT JOIN  [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF    \r\n" +
             "LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF     \r\n" +
             "WHERE 1=1    and MALIYETHESAP.EKIMNO= '" + ekimno + "' and MALIYETHESAP.ACTLINE= '" + actline + "' and MALIYETHESAP.UNITEKODU = '" + Unite + "' and IOCODE IN (1)   GROUP BY   MALIYETHESAP.TRCODE,MALIYETHESAP.ITEMREF   , MALIYETHESAP_KATEGORI.KATEGORI  \r\n";
             return _select;
         }

        public static string EkimGirisler(string ekimno, string actline, string Unite, string period)
        {
            string _select = "select   LOGICAREF,TRCODE,MIKTAR FROM  [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP  WHERE 1=1    and MALIYETHESAP.EKIMNO= '" + ekimno + "' and MALIYETHESAP.ACTLINE= '" + actline + "' and MALIYETHESAP.UNITEKODU = '" + Unite + "' and IOCODE IN (1)   \r\n";
            return _select;
        }

        public static string EkimGirislerUnitesiz(string ekimno, string actline, string period)
        {
            string _select = "select   LOGICAREF,TRCODE,MIKTAR FROM  [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP  WHERE 1=1    and MALIYETHESAP.EKIMNO= '" + ekimno + "' and MALIYETHESAP.ACTLINE= '" + actline + "'   and IOCODE IN (1) AND TRCODE NOT IN(16,516)  \r\n";
            return _select;
        }


        public static string EkimSarflar(string ekimno, string actline, string Unite, string period)
        {
            string _select = "select   * FROM  [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP  WHERE 1=1    and MALIYETHESAP.EKIMNO= '" + ekimno + "' and MALIYETHESAP.ACTLINE= '" + actline + "' and MALIYETHESAP.UNITEKODU = '" + Unite + "' and IOCODE IN (4)   \r\n";
            return _select;
        }
        public static string EkimTransferler(string ekimno, string actline, string Unite,string trcode,string iocode,string period)
        {
            string _select = "select   * FROM  [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP  WHERE 1=1  and TRCODE IN(" + trcode + ")  and MALIYETHESAP.EKIMNO= '" + ekimno + "' and MALIYETHESAP.ACTLINE= '" + actline + "' and MALIYETHESAP.UNITEKODU = '" + Unite + "' and IOCODE IN (" + iocode + ")   \r\n";
            return _select;
        }

        public static string EkimSarflarToplam(string ekimno, string actline, string Unite, string period)
        {
            string _select = "select  MALIYETHESAP.TRCODE,MALIYETHESAP.ITEMREF   ,MALIYETHESAP.MIKTAR,MALIYETHESAP_KATEGORI.KATEGORI,  (MALIYETHESAP_KATEGORI.TUTAR)  AS TUTAR  from [ML_004_MALIYETHESAP_" + period + "] MALIYETHESAP   \r\n" +
            "LEFT JOIN LG_004_EMCENTER EMCENTER ON MALIYETHESAP.UNITEKODU = EMCENTER.CODE     \r\n" +
            "LEFT JOIN ML_004_UNITE UNITE ON  UNITE.[EMCENTERREF]   =EMCENTER.LOGICALREF    \r\n" +
            "LEFT JOIN ML_004_UNITEGRUP UNITEGRUP ON UNITEGRUP.LOGICALREF = UNITE.GRUPREF     \r\n" +
            "LEFT JOIN  [ML_004_MALIYETHESAP_KATEGORI_" + period + "] MALIYETHESAP_KATEGORI ON MALIYETHESAP_KATEGORI.MALIYETHESAPREF =MALIYETHESAP.LOGICAREF    \r\n" +
            "LEFT JOIN LG_004_01_SERILOTN SERILOTN ON SERILOTN.LOGICALREF = MALIYETHESAP.LOTREF     \r\n" +
            "WHERE 1=1    and MALIYETHESAP.EKIMNO IN  " + ekimno + "  and  MALIYETHESAP.ACTLINE= '" + actline + "' and MALIYETHESAP.UNITEKODU = '" + Unite + "' and IOCODE IN (4)       \r\n";
            return _select;
        }
        public static string UniteGiderListeGeciciSonTurKategoriBazli(string periodkod, string unite, string period)
         {
             string _select = "SELECT  SUM([Tutar]) as Tutar,SUM([Döviz Tutar]) as [Döviz Tutar],[Kaynak Ünite Kodu]  \r\n" +
             ",[Kategori Kodu]   \r\n" +
             ",[Ünite Tipi] ,  \r\n" +
             "EMCENTERHEDEF.DEFINITION_ as [Hedef Ünite Adı]    \r\n" +
             ",CASE WHEN [Kategori Kodu] LIKE 'S%' THEN 'Sabit' ELSE 'Değişken' end AS [Kategori]   \r\n" +
             "FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + period + "] LEFT OUTER JOIN LG_004_EMCENTER EMCENTERBASLANGIC ON EMCENTERBASLANGIC.CODE=[Başlangıç Ünite Kodu]  LEFT OUTER JOIN LG_004_EMCENTER EMCENTERHEDEF ON EMCENTERHEDEF.CODE=[Hedef Ünite Kodu] WHERE  \r\n" +
             "[Kaynak Ünite Kodu]='" + unite + "' and \r\n" +
             "TUR =(SELECT MAX(TUR) FROM [GOLDSON].[dbo].[ML_004_MALIYETDAGITIMGECICI_" + period + "]) GROUP BY [Kaynak Ünite Kodu],[Kategori Kodu],[Ünite Tipi] ,EMCENTERHEDEF.DEFINITION_   \r\n";

             return _select;
          }

         public static string PivotTest(string sart, int periodref)
         {

             string _select = "select  PERIOD.KOD AS [DÖNEM],EMCENTER.DEFINITION_ AS [KAYNAK ÜNİTE ADI],EMCENTER.CODE AS [KAYNAK ÜNİTE KODU], ICMAL_PERIOD.TOPLAM_HIZMET_MIKTAR AS [TOPLAM HIZMET MIKTAR], \r\n" +
             "EMCENTERDETAY.DEFINITION_ AS [HEDEF ÜNİTE ADI],EMCENTERDETAY.CODE AS [HEDEF ÜNİTE KODU],ICMAL_PERIOD_DETAY.HIZMET_MIKTAR AS [HİZMET MİKTAR] \r\n" +
             "FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAY \r\n" +
             "LEFT JOIN LG_004_EMCENTER EMCENTERDETAY ON EMCENTERDETAY.LOGICALREF = ICMAL_PERIOD_DETAY.EMCENTERREF \r\n" +
             "LEFT JOIN ML_004_ICMAL_PERIOD ICMAL_PERIOD ON ICMAL_PERIOD.LOGICALREF = ICMAL_PERIOD_DETAY.ICMALPERIODREF \r\n" +
             "LEFT JOIN ML_004_PERIOD PERIOD ON ICMAL_PERIOD.PERIODREF =PERIOD.LOGICALREF \r\n" +
             "LEFT JOIN ML_004_ICMAL ICMAL  ON ICMAL_PERIOD.ICMALREF = ICMAL.LOGICALREF  \r\n" +
             "LEFT JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = ICMAL.EMCENTERREF where PERIOD.LOGICALREF  = " + periodref + " ORDER BY PERIOD.TARIH1,ICMAL.EMCENTERREF,ICMAL_PERIOD_DETAY.EMCENTERREF \r\n";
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
             "CASE WHEN DEGISKEN_HESAP_TIP.LOGICALREF = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE   ICMAL_PERIOD_DETAYIC.EMCENTERREF =EMCENTERDETAY.LOGICALREF AND ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_004_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_004_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE ICMAL_PERIOD_DETAY.HIZMET_MIKTAR END AS [HİZMET MİKTAR], \r\n" +
             "DEGISKEN_HESAP_TIP.KOD, \r\n" +
             "EMCENTER.LOGICALREF \r\n" +
             "FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAY \r\n" +
             "LEFT JOIN LG_004_EMCENTER EMCENTERDETAY ON EMCENTERDETAY.LOGICALREF = ICMAL_PERIOD_DETAY.EMCENTERREF \r\n" +
             "LEFT JOIN ML_004_ICMAL_PERIOD ICMAL_PERIOD ON ICMAL_PERIOD.LOGICALREF = ICMAL_PERIOD_DETAY.ICMALPERIODREF \r\n" +
             "LEFT JOIN ML_004_PERIOD PERIOD ON ICMAL_PERIOD.PERIODREF =PERIOD.LOGICALREF \r\n" +
             "LEFT JOIN ML_004_ICMAL ICMAL  ON ICMAL_PERIOD.ICMALREF = ICMAL.LOGICALREF  \r\n" +
             "LEFT JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = ICMAL.EMCENTERREF  \r\n" +
             "LEFT JOIN ML_004_UNITE UNITE ON UNITE.EMCENTERREF = EMCENTER.LOGICALREF \r\n" +
             "LEFT JOIN [ML_004_DEGISKEN_HESAP_TIP]  DEGISKEN_HESAP_TIP ON  UNITE.DEGISKEN_HESAP_TIPREF = DEGISKEN_HESAP_TIP.LOGICALREF \r\n" +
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
             //"CASE WHEN DEGISKEN_HESAP_TIP.LOGICALREF = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE   ICMAL_PERIOD_DETAYIC.EMCENTERREF =EMCENTERDETAY.LOGICALREF AND ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_004_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_004_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE ICMAL_PERIOD_DETAY.HIZMET_MIKTAR END AS [HİZMET MİKTAR], \r\n" +
             //"CASE WHEN DEGISKEN_HESAP_TIP.LOGICALREF = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE     ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_004_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_004_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE     ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_004_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF =PERIOD.LOGICALREF )    ) END AS [TOPLAM HİZMET MİKTAR], \r\n" +


             //"DEGISKEN_HESAP_TIP.KOD, \r\n" +
             //"EMCENTER.LOGICALREF \r\n" +
             //"FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAY \r\n" +
             //"LEFT JOIN LG_004_EMCENTER EMCENTERDETAY ON EMCENTERDETAY.LOGICALREF = ICMAL_PERIOD_DETAY.EMCENTERREF \r\n" +
             //"LEFT JOIN ML_004_ICMAL_PERIOD ICMAL_PERIOD ON ICMAL_PERIOD.LOGICALREF = ICMAL_PERIOD_DETAY.ICMALPERIODREF \r\n" +
             //"LEFT JOIN ML_004_PERIOD PERIOD ON ICMAL_PERIOD.PERIODREF =PERIOD.LOGICALREF \r\n" +
             //"LEFT JOIN ML_004_ICMAL ICMAL  ON ICMAL_PERIOD.ICMALREF = ICMAL.LOGICALREF  \r\n" +
             //"LEFT JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = ICMAL.EMCENTERREF  \r\n" +
             //"LEFT JOIN ML_004_UNITE UNITE ON UNITE.EMCENTERREF = EMCENTER.LOGICALREF \r\n" +
             //"LEFT JOIN [ML_004_DEGISKEN_HESAP_TIP]  DEGISKEN_HESAP_TIP ON  UNITE.DEGISKEN_HESAP_TIPREF = DEGISKEN_HESAP_TIP.LOGICALREF \r\n" +
             //"where PERIOD.LOGICALREF = " + periodref + " ) V \r\n";
             string _select = "SELECT *,   [DEĞİŞKEN ORAN] =ISNULL(CAST( (100 * [DEĞİŞKEN HİZMET MİKTAR] / NULLIF( [DEĞİŞKEN TOPLAM HİZMET MİKTAR] ,0) ) AS DECIMAL(18,4)),0),  \r\n" +

             "[SABİT ORAN] = ISNULL(CAST( (100 * [SABİT HİZMET MİKTAR] /  NULLIF([SABİT TOPLAM HİZMET MİKTAR],0)) AS DECIMAL(18,4)),0) \r\n" +

             "FROM (   \r\n" +
             "select  PERIOD.KOD AS [DÖNEM],  \r\n" +
             "EMCENTER.DEFINITION_ AS [KAYNAK ÜNİTE ADI],  \r\n" +
             "EMCENTER.CODE AS [KAYNAK ÜNİTE KODU], \r\n" +
             "EMCENTER.SPECODE AS [KAYNAK ÜNİTE TİPİ] ,  \r\n" +
             "ICMAL_PERIOD.TOPLAM_HIZMET_MIKTAR AS [TOPLAM HIZMET MIKTAR], \r\n" +
             "EMCENTERDETAY.DEFINITION_ AS [HEDEF ÜNİTE ADI], \r\n" +
             "EMCENTERDETAY.CODE AS [HEDEF ÜNİTE KODU],  \r\n" +
             "EMCENTERDETAY.SPECODE AS [HEDEF ÜNİTE TİPİ],  \r\n" +
             "HIZMET_MIKTAR AS [HİZMET MİKTAR], \r\n" +
             "CASE WHEN DEGISKEN_HESAP_TIP.LOGICALREF = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE   ICMAL_PERIOD_DETAYIC.EMCENTERREF =EMCENTERDETAY.LOGICALREF AND ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_004_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_004_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE ICMAL_PERIOD_DETAY.HIZMET_MIKTAR END AS [DEĞİŞKEN HİZMET MİKTAR], \r\n" +
             "CASE WHEN DEGISKEN_HESAP_TIP.LOGICALREF = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE     ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_004_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_004_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE     ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_004_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF =PERIOD.LOGICALREF )    ) END AS [DEĞİŞKEN TOPLAM HİZMET MİKTAR], \r\n" +
              "BIRIM.KOD AS BIRIM , \r\n" +
             "CASE WHEN SABIT_HESAP_TIP.LOGICALREF  = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE   ICMAL_PERIOD_DETAYIC.EMCENTERREF =EMCENTERDETAY.LOGICALREF AND ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_004_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_004_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE ICMAL_PERIOD_DETAY.HIZMET_MIKTAR END AS [SABİT HİZMET MİKTAR],  \r\n" +
             "CASE WHEN SABIT_HESAP_TIP.LOGICALREF  = 2 THEN (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE     ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_004_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF IN (SELECT LOGICALREF FROM ML_004_PERIOD PERIODIC WHERE PERIODIC.TARIH1 <= PERIOD.TARIH1) )    ) ELSE (SELECT SUM(ISNULL(HIZMET_MIKTAR,0)) FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAYIC WHERE     ICMALPERIODREF IN (SELECT LOGICALREF FROM ML_004_ICMAL_PERIOD ICMAL_PERIODIC WHERE ICMALREF =ICMAL.LOGICALREF AND PERIODREF =PERIOD.LOGICALREF )    ) END AS [SABİT TOPLAM HİZMET MİKTAR],  \r\n" +
             "DEGISKEN_HESAP_TIP.KOD, \r\n" +
             "EMCENTER.LOGICALREF \r\n" +
             "FROM ML_004_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAY \r\n" +
             "LEFT JOIN LG_004_EMCENTER EMCENTERDETAY ON EMCENTERDETAY.LOGICALREF = ICMAL_PERIOD_DETAY.EMCENTERREF \r\n" +
             "LEFT JOIN ML_004_ICMAL_PERIOD ICMAL_PERIOD ON ICMAL_PERIOD.LOGICALREF = ICMAL_PERIOD_DETAY.ICMALPERIODREF \r\n" +
             "LEFT JOIN ML_004_PERIOD PERIOD ON ICMAL_PERIOD.PERIODREF =PERIOD.LOGICALREF \r\n" +
             "LEFT JOIN ML_004_ICMAL ICMAL  ON ICMAL_PERIOD.ICMALREF = ICMAL.LOGICALREF  \r\n" +
             "LEFT JOIN LG_004_EMCENTER EMCENTER ON EMCENTER.LOGICALREF = ICMAL.EMCENTERREF  \r\n" +
             "LEFT JOIN ML_004_UNITE UNITE ON UNITE.EMCENTERREF = EMCENTER.LOGICALREF \r\n" +
             "LEFT JOIN ML_004_BIRIM BIRIM ON UNITE.BIRIMREF = BIRIM.LOGICALREF \r\n" +
             "LEFT JOIN [ML_004_DEGISKEN_HESAP_TIP]  DEGISKEN_HESAP_TIP ON  UNITE.DEGISKEN_HESAP_TIPREF = DEGISKEN_HESAP_TIP.LOGICALREF \r\n" +
             "LEFT JOIN [ML_004_SABIT_HESAP_TIP]  SABIT_HESAP_TIP ON  UNITE.SABIT_HESAP_TIPREF = SABIT_HESAP_TIP.LOGICALREF \r\n" +
             "where ICMAL.LOGICALREF IS NOT NULL AND ICMAL_PERIOD.LOGICALREF IS NOT NULL AND  PERIOD.LOGICALREF = " + periodref + " )  V \r\n";

 

 
 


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


            "FROM LG_004_01_PRDCOST  PRDCOST \r\n" +
            "LEFT OUTER JOIN LG_004_ITEMS ITEMS ON ITEMS.LOGICALREF=PRDCOST.ITEMREF  \r\n" +
            "LEFT OUTER JOIN LG_004_01_SLTRANS SLTRANS ON SLTRANS.LOGICALREF=PRDCOST.STTRANSREF  \r\n" +
            "LEFT OUTER JOIN LG_004_01_SERILOTN SERILOTN ON SLTRANS.SLREF=SERILOTN.LOGICALREF where PRDCOST.PRDENDDATE BETWEEN (SELECT DateAdd(mm,1,TARIH1) FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ")  AND  (SELECT DateAdd(mm,1,TARIH2) FROM ML_004_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n";


             return _select;
         }
    }


}
