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
using Wpf256;

namespace AppDRO
{
    public partial class cnDocsPDispatchNotes : Wpf256.cnDocs
    {
        private EdlDRO.Compras.cmDocDispatchNote objDoc;
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        private List<EdlDRO.enTemplate> _Templates = new List<EdlDRO.enTemplate>();
        //private int WarehID=1;
        private bool SelItem;
        public cnDocsPDispatchNotes()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocDispatchNote def = new EdlDRO.Compras.cmDocDispatchNote();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocDispatchNote();
            _oBrl = new BrlDRO.Compras.brDocsDispatchNotes();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocDispatchNote)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewP.ItemsSource = objDoc.Pgroup;
            dtgDViewS.ItemsSource = objDoc.Series;
        }

        #region GetParameters
        public override void GetParameters()
        {
            try
            {
                BrlDRO.Compras.brTemplates oBit = new BrlDRO.Compras.brTemplates();
                _Templates = oBit.GetList(Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            SelItem = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                //FacTipoID.IsEnabled = objDoc.SupplierID == 0 ? false : true;
                //LaboratoryID.IsEnabled = objDoc.SupplierID == 0 ? false : true;
                AgentID.IsEnabled = objDoc.SupplierID == 0 ? false : true;
            }
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                //objDoc.SuppPayID = 0;
                objDoc.FacTypeID = 0;
                objDoc.InvTypeID = 0;
                objDoc.LaboratoryID = 0;
                objDoc.AgentID = 0;
                objDoc.IngID = 0;
                objDoc.Income = new EdlDRO.Compras.cmIncome();
            }
            //SuppPayID.UpdList(objDoc.SuppPayID, true, SelItem);
            //FacTipoID.UpdList(objDoc.SupplierID, true, SelItem);
            //LaboratoryID.UpdList(objDoc.SupplierID, true, SelItem);
            AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
                BrlDRO.Compras.brDocsDispatchNotes oBrl = new BrlDRO.Compras.brDocsDispatchNotes();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    TempCarrier.UpdTemp(this.FormID, objDoc.IngID);
                    objDoc.ItemsList();
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        public override void ItemDetailView(string View)
        {
            if (View == "S")
            {
                if (objDoc.DocID != 0 & objDoc.Series.Count == 0)
                {
                    oSerial.Clear();
                    BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
                    sBrl.GetSeries(oSerial, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    objDoc.Series.AddRange(oSerial);
                }
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}


