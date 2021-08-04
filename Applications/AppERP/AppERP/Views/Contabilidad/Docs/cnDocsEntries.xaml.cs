using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppERP
{
    public partial class cnDocsEntries : Wpf256.cnDocs
    {
        private EdlERP.cmDocEntries objDoc;
        public cnDocsEntries()
        {
            _IsCnDocs = true;
            EdlERP.cmDocEntries def = new EdlERP.cmDocEntries();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.cmDocEntries();
            _oBrl = new BrlERP.brDocsEntries();
            InitializeComponent();
            objDoc = (EdlERP.cmDocEntries)_oEntContext;
            dtgEntriesDetail.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            EdlERP.cmDocEntries def = new EdlERP.cmDocEntries();
            Edl256.InpcHelper.ResetProperties(def);
            def.EntDate = DateTime.Now;
            _oNewContext = def;
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            objDoc.EntryID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            UpdFilesAttachments(objDoc.DocID);
        }
        #endregion

        #region ItemDetails
        public override void ItemDetailShow()
        {
            if (objDoc.EntryID != 0)
            {
                BrlERP.brDocsEntries oBrl = new BrlERP.brDocsEntries();
                try
                {
                    oBrl.GetDetails(objDoc.Detail, objDoc.EntryID);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            decimal amountdeb = 0;
            decimal amounthab = 0;
            foreach (EdlERP.dgEntriesDetail item in objDoc.Detail)
            {
                amountdeb += item.AmountDeb;
                amounthab += item.AmountHab;
            }
            if (amountdeb != amounthab) RetVal = "NO COINCIDE LA PARTIDA DOBLE";
            return RetVal;
        }
        #endregion

        #region ItemSave
        public override bool ItemSave(int Index)
        {
            Boolean Flag = false;
            if (ValidSave())
            {
                BrlERP.brDocsEntries oBrl = new BrlERP.brDocsEntries();
                try
                {
                    EdlERP.cmDocEntries objEnt = new EdlERP.cmDocEntries();
                    if (objEnt.Detail.Count > 0)
                    {
                        if (String.IsNullOrWhiteSpace(objEnt.Detail[objEnt.Detail.Count - 1].AccountID))
                            objEnt.Detail.RemoveAt(objEnt.Detail.Count - 1);
                    }
                    if (Index > _oEntCollection.Count - 1)
                    {
                        _AddRetVal = oBrl.AddData(_oEntContext, Wpf256.bcApplication._UserLog);
                        AfterAddItem();
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Edl256.InpcHelper.CopyObject(_oEntContext, obj);
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        int Result = oBrl.UpdData(_oEntContext, Wpf256.bcApplication._UserLog);
                        Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                    }
                    Flag = true;
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE GRABACION", exCmd);
                }
            }
            return Flag;
        }
        #endregion

        public override void Debug()
        {
        }
    }
}

