using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.AlfaBeta
{
    public class brUpdAlfaBeta
    {
        #region AddTherapeuticClass ACCIOFAR.TXT
        public int AddTherapeuticClass(List<EdlDRO.AlfaBeta.enAlfaBetaCommon> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnAlfaBetaCommon/enAlfaBetaCommon";
                DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                Flag = oDal.AddTherapeuticClass(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region AddDosageForms FORMAS.TXT
        public int AddDosageForms(List<EdlDRO.AlfaBeta.enAlfaBetaCommon> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnAlfaBetaCommon/enAlfaBetaCommon";
                DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                Flag = oDal.AddDosageForms(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region AddDrugs MONODRO.TXT
        public int AddDrugs(List<EdlDRO.AlfaBeta.enAlfaBetaCommon> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnAlfaBetaCommon/enAlfaBetaCommon";
                DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                Flag = oDal.AddDrugs(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region AddMultiDrugs NUEVADRO.TXT
        public int AddMultiDrugs(List<EdlDRO.AlfaBeta.enAlfaBetaCommon> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnAlfaBetaCommon/enAlfaBetaCommon";
                DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                Flag = oDal.AddMultiDrugs(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region AddSizeTypes TAMANOS.TXT
        public int AddSizeTypes(List<EdlDRO.AlfaBeta.enAlfaBetaCommon> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnAlfaBetaCommon/enAlfaBetaCommon";
                DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                Flag = oDal.AddSizeTypes(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region AddUnitTypes TIPOUNID.TXT
        public int AddUnitTypes(List<EdlDRO.AlfaBeta.enAlfaBetaCommon> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnAlfaBetaCommon/enAlfaBetaCommon";
                DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                Flag = oDal.AddUnitTypes(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region AddUnitsOfMeasurment UPOTENCI.TXT
        public int AddUnitsOfMeasurement(List<EdlDRO.AlfaBeta.enAlfaBetaCommon> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnAlfaBetaCommon/enAlfaBetaCommon";
                DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                Flag = oDal.AddUnitsOfMeasurement(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region AddAdministrationMethods VIAS.TXT
        public int AddAdministrationMethods(List<EdlDRO.AlfaBeta.enAlfaBetaCommon> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnAlfaBetaCommon/enAlfaBetaCommon";
                DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                Flag = oDal.AddAdministrationMethods(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region AddLaboratories LABORATOIOS.TXT
        public int AddLaboratories(List<EdlDRO.AlfaBeta.enAlfaBetaCommon> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnAlfaBetaCommon/enAlfaBetaCommon";
                DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                Flag = oDal.AddLaboratories(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region UpdBarCode BAREXTRA.TXT
        public int UpdBarCode(List<EdlDRO.AlfaBeta.enAlfaBetaBarextra> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnAlfaBetaBarextra/enAlfaBetaBarextra";
                DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                Flag = oDal.UpdBarCode(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region UpdGtin GTIN.TXT
        public int UpdGtin(List<EdlDRO.AlfaBeta.enAlfaBetaGtin> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnAlfaBetaGtin/enAlfaBetaGtin";
                DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                Flag = oDal.UpdGtin(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region UpdManextra MANEXTRA.TXT
        public int UpdManextra(List<EdlDRO.AlfaBeta.enAlfaBetaManextra> oCollection, string UserLog)
        {
            int MaxRecords = 5000;
            int Flag = -1;
            try
            {
                int Records = 0;
                List<EdlDRO.AlfaBeta.enAlfaBetaManextra> oCols = new List<EdlDRO.AlfaBeta.enAlfaBetaManextra>();
                for (int i = 0; i < oCollection.Count; i++)
                {
                    Records++;
                    if (Records > 0 & Records > MaxRecords)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCols);
                        string XmlPath = "ArrayOfEnAlfaBetaManextra/enAlfaBetaManextra";
                        DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                        Flag = oDal.UpdManextra(XmlPath, XmlCollection, UserLog);
                        oCols = new List<EdlDRO.AlfaBeta.enAlfaBetaManextra>();
                        Records = 0;
                    }
                    oCols.Add(oCollection[i]);
                }
                if (oCols.Count > 0)
                {
                    string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCols);
                    string XmlPath = "ArrayOfEnAlfaBetaManextra/enAlfaBetaManextra";
                    DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                    Flag = oDal.UpdManextra(XmlPath, XmlCollection, UserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region AddManualDat ManualDat
        public int AddManualDat(List<EdlDRO.AlfaBeta.enAlfaBetaManualDat> oCollection, string UserLog)
        {
            int ProRecords = 0;
            int MaxRecords = 5000;
            int Flag = -1;
            try
            {
                int Records = 0;
                List<EdlDRO.AlfaBeta.enAlfaBetaManualDat> oCols = new List<EdlDRO.AlfaBeta.enAlfaBetaManualDat>();
                for (int i = 0; i < oCollection.Count; i++)
                {
                    Records++;
                    if (Records > 0 & Records > MaxRecords)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCols);
                        string XmlPath = "ArrayOfEnAlfaBetaManualDat/enAlfaBetaManualDat";
                        DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                        Flag = oDal.AddManualDat(XmlPath, XmlCollection, UserLog);
                        ProRecords = ProRecords + oCols.Count;
                        oCols = new List<EdlDRO.AlfaBeta.enAlfaBetaManualDat>();
                        Records = 0;
                    }
                    oCols.Add(oCollection[i]);
                }
                if (oCols.Count > 0)
                {
                    string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCols);
                    string XmlPath = "ArrayOfEnAlfaBetaManualDat/enAlfaBetaManualDat";
                    DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                    Flag = oDal.AddManualDat(XmlPath, XmlCollection, UserLog);
                    ProRecords = ProRecords + oCols.Count;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region AddProdMultiDrugs REGNUEVA.TXT
        public int AddProdMultiDrugs(List<EdlDRO.AlfaBeta.enAlfaBetaRegNueva> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnAlfaBetaRegNueva/enAlfaBetaRegNueva";
                DalDRO.AlfaBeta.daUpdAlfaBeta oDal = new DalDRO.AlfaBeta.daUpdAlfaBeta();
                Flag = oDal.AddProdMultiDrugs(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }
}
