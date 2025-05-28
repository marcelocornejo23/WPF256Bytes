using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brProductsSer
    {
        #region GetList
        public List<EdlDRO.dgProdSerDetail> GetList(string SearchText, bool SearchByID, int SearchSource, int StockID, string UserLog)
        {
            List<EdlDRO.dgProdSerDetail> oEntities = new List<EdlDRO.dgProdSerDetail>();
            try
            {
                DalDRO.daProductsSer oDal = new DalDRO.daProductsSer();
                DataTable dt = oDal.GetList(SearchText, SearchByID, SearchSource, StockID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProdSerDetail oEntity = new EdlDRO.dgProdSerDetail();
                    oEntity.PackID = Bdl256.fnHelper.ConvertToInt32(dr["PackID"]);
                    oEntity.LabelPack = dr["LabelPack"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.BatchID = Bdl256.fnHelper.ConvertToInt32(dr["BatchID"]);
                    oEntity.Batch = dr["Batch"].ToString().Trim();
                    oEntity.VtoDate = Bdl256.fnHelper.ConvertToDateTime(dr["VtoDate"]);
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.WarehName = dr["WarehName"].ToString().Trim();
                    oEntity.SerialID = Bdl256.fnHelper.ConvertToInt32(dr["SerialID"]);
                    oEntity.SerialPackID = Bdl256.fnHelper.ConvertToInt32(dr["SerialPackID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.TraceCode = dr["TraceCode"].ToString().Trim();
                    oEntity.LabelCode = dr["LabelCode"].ToString().Trim();
                    oEntity.SerieLength = Bdl256.fnHelper.ConvertToInt32(dr["SerieLength"]);
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.QtyDisp = Bdl256.fnHelper.ConvertToInt32(dr["QtyDisp"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion

        #region GetByLabel
        public EdlDRO.enProduct GetByLabel(string Search, string UserLog)
        {
            EdlDRO.enProduct oEntity = new EdlDRO.enProduct();
            try
            {
                DalDRO.daProductsSer oDal = new DalDRO.daProductsSer();
                DataTable dt = oDal.GetByLabel(Search, UserLog);
                if (dt.Rows.Count == 1)
                {
                    DataRow dr = dt.Rows[0];
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.UnitPack = Bdl256.fnHelper.ConvertToInt32(dr["UnitPack"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.HTypeID= Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                    oEntity.CTempID= Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.ProdFraID = Bdl256.fnHelper.ConvertToInt32(dr["ProdFraID"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }

    public class brGS1Code
    {
        #region ChkGS1Code
        public static EdlDRO.enGS1Code ChkGS1Code(string Lectura, List<EdlDRO.enGS1Sep> oGS1Sep)
        {
            foreach (EdlDRO.enGS1Sep osep in oGS1Sep)
            {
                Lectura = Lectura.Substring(0, osep.Pos) + "*" +
                    Lectura.Substring(osep.Pos, Lectura.Length - osep.Pos);
            }
            Lectura = Lectura.Replace("+", "");
            Lectura = Lectura.Replace(")", "");
            Lectura = Lectura.Replace("(", "");
            EdlDRO.enGS1Code obj = new EdlDRO.enGS1Code();
            obj.Lectura = Lectura.Replace("*", "");
            bool FlagVarLen = false;
            bool FlagGtin = false;
            bool FlagGln = false;
            bool FlagLote = false;
            bool FlagFecVto = false;
            bool FlagFecEla = false;
            bool FlagSerie = false;
            int LotSerMax = 20;
            int LotSerLen = 0;
            for (int i = 0; i < Lectura.Length; i++)
            {
                if (Lectura.Substring(i, 1) == "*")
                {
                    if (obj.SepUno == 0) obj.SepUno = i;
                    else obj.SepDos = i;
                    FlagVarLen = false;
                    LotSerLen = 0;
                    i++;
                }
                if (LotSerLen > LotSerMax)
                {
                    FlagVarLen = false;
                    LotSerLen = 0;
                }
                if (!FlagVarLen)
                {
                    FlagLote = false;
                    FlagSerie = false;
                    if (Lectura.Length >= i + 3)
                    {
                        switch (Lectura.Substring(i, 2))
                        {
                            case "01":
                                if (!FlagGtin)
                                {
                                    obj.Gtin = Lectura.Substring(i + 2, 14);
                                    obj.LabelCode = obj.LabelCode + "01" + obj.Gtin;
                                    obj.GS1Code = obj.GS1Code + " (01) " + obj.Gtin;
                                    i = i + 1 + obj.Gtin.Length;
                                    FlagGtin = true;
                                }
                                break;
                            case "41":
                                if (!FlagGln)
                                {
                                    obj.Gln = Lectura.Substring(i + 3, 13);
                                    obj.LabelCode = obj.LabelCode + "414" + obj.Gln;
                                    obj.GS1Code = obj.GS1Code + " (414) " + obj.Gln;
                                    i = i + 2 + obj.Gln.Length;
                                    FlagGln = true;
                                }
                                break;
                            case "11":
                                if (!FlagFecEla)
                                {
                                    obj.FecEla = Lectura.Substring(i + 2, 6);
                                    obj.LabelCode = obj.LabelCode + "11" + obj.FecEla;
                                    obj.GS1Code = obj.GS1Code + " (11) " + obj.FecEla;
                                    i = i + 1 + obj.FecEla.Length;
                                    FlagFecEla = true;
                                }
                                break;
                            case "17":
                                if (!FlagFecVto)
                                {
                                    obj.FecVto = Lectura.Substring(i + 2, 6);
                                    obj.LabelCode = obj.LabelCode + "17" + obj.FecVto;
                                    obj.GS1Code = obj.GS1Code + " (17) " + obj.FecVto;
                                    i = i + 1 + obj.FecVto.Length;
                                    FlagFecVto = true;
                                }
                                break;
                            case "10":
                                if (!FlagLote)
                                {
                                    obj.Lote = Lectura.Substring(i + 2, 1);
                                    obj.LabelCode = obj.LabelCode + "10" + obj.Lote;
                                    obj.GS1Code = obj.GS1Code + " (10) " + obj.Lote;
                                    i = i + 2;
                                    FlagLote = true;
                                    FlagVarLen = true;
                                }
                                break;
                            case "21":
                                if (!FlagSerie)
                                {
                                    obj.Serie = Lectura.Substring(i + 2, 1);
                                    obj.LabelCode = obj.LabelCode + "21" + obj.Serie;
                                    obj.GS1Code = obj.GS1Code + " (21) " + obj.Serie;
                                    i = i + 2;
                                    FlagSerie = true;
                                    FlagVarLen = true;
                                }
                                break;
                        }
                    }
                }
                else
                {
                    LotSerLen++;
                    if (FlagLote)
                    {
                        obj.Lote = obj.Lote + Lectura.Substring(i, 1);
                    }
                    if (FlagSerie)
                    {
                        obj.Serie = obj.Serie + Lectura.Substring(i, 1);
                    }
                    obj.LabelCode = obj.LabelCode + Lectura.Substring(i, 1);
                    obj.GS1Code = obj.GS1Code + Lectura.Substring(i, 1);
                }
            }
            if (obj.Lote.ToString().Length != 0 & obj.FecVto.ToString().Length == 0) obj.LabelCode = obj.LabelCode + " E R R O R";
            if (obj.Lote.ToString().Length == 0 & obj.FecVto.ToString().Length != 0) obj.LabelCode = obj.LabelCode + " E R R O R";
            if (obj.GS1Code.Length != 0) obj.GS1Code = obj.GS1Code.Substring(1, obj.GS1Code.Length - 1);
            if (obj.LabelCode.Length > 16 & obj.Serie.Length != 0)
                obj.TraceCode = obj.LabelCode.Substring(0, 16) + "21" + obj.Serie;
            return obj;
        }
        #endregion

        #region ChkLabelCode
        public static string ChkLabelCode(string LabelCode, List<EdlDRO.enGS1Sep> oGS1Sep,
            string ProductGtin, string ProductGln, string ProductBatch,
            bool ProductGenBatch, bool ProductSntInf, bool ChkSntInf)
        {
            string RetVal = "";
            try
            {
                EdlDRO.enGS1Code oGS1Code = ChkGS1Code(LabelCode, oGS1Sep);
                if (LabelCode != oGS1Code.Lectura)
                    RetVal = "DECODIFICACION ERRONEA " + LabelCode;
                else
                {
                    if (ProductGtin != oGS1Code.Gtin)
                        RetVal = "NO COINCIDE EL NUMERO DEL GTIN " + oGS1Code.Gtin;
                    else
                    {
                        if (ProductGln != oGS1Code.Gln)
                            RetVal = "NO COINCIDE EL NUMERO DE GLN " + oGS1Code.Gln;
                        else
                        {
                            if (ProductGenBatch && ProductBatch != oGS1Code.Lote)
                            {
                                RetVal = "NO COINCIDE EL NUMERO DE LOTE" + oGS1Code.Lote;
                            }
                            else
                            {
                                if (ChkSntInf && String.IsNullOrEmpty(oGS1Code.Gtin))
                                    RetVal = "*ESTE PRODUCTO DEBE INFORMARSE A ANMAT, DEBERIA ESTAR TRAZADO POR EL LABORATORIO" +
                                        Environment.NewLine + Environment.NewLine + "CONFIRME SI DESEA INGRESARLO CON TRAZA DE DROGUERIA";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion
    }
}
