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
    public partial class cnCrudTransfTypes : Wpf256.cnCRUD
    {
        private EdlERP.cmCrudTransfTypes objDat;
        public cnCrudTransfTypes()
        {
            EdlERP.cmCrudTransfTypes def = new EdlERP.cmCrudTransfTypes();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlERP.cmCrudTransfTypes();
            _oBrl = new BrlERP.brCrudTransfTypes();
            InitializeComponent();
            objDat = (EdlERP.cmCrudTransfTypes)_oEntContext;
            dtgDocs.ItemsSource = objDat.Docs;
        }

        #region ItemDetails
        public override void ItemDetailNew()
        {
            BrlERP.brCrudTransfTypes oBrl = new BrlERP.brCrudTransfTypes();
            try
            {
                oBrl.GetTransfTypesDocs(objDat.Docs, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            if (objDat.TTypeID != 0)
            {
                BrlERP.brCrudTransfTypes oBrl = new BrlERP.brCrudTransfTypes();
                try
                {
                    oBrl.GetTransfTypesDocs(objDat.Docs, objDat.TTypeID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region ItemSave
        public override bool ItemSave(int Index)
        {
            Boolean Flag = false;
            if (ValidSave())
            {
                BrlERP.brCrudTransfTypes oBrl = new BrlERP.brCrudTransfTypes();
                try
                {
                    if (Index > _oEntCollection.Count - 1)
                    {
                        _AddRetVal = oBrl.AddData(_oEntContext, Wpf256.bcApplication._UserLog);
                        AfterAddItem();
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Edl256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        int Result = oBrl.UpdData(_oEntContext, Wpf256.bcApplication._UserLog);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                        AfterUpdItem();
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

