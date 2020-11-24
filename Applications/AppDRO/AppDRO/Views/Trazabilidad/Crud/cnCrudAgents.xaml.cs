using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class cnCrudAgents : Wpf256.cnCRUD
    {
        public cnCrudAgents()
        {
            _UpdateTabDetail = true;
            EdlDRO.cmCrudAgent def = new EdlDRO.cmCrudAgent();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudAgent();
            _oBrl = new BrlDRO.brCrudAgents();
            InitializeComponent();
            EdlDRO.cmCrudAgent obj = (EdlDRO.cmCrudAgent)_oEntContext;
            dtgAdmDocs.ItemsSource = obj.AdmDocs;
        }

        #region ItemDetails
        public override void ItemDetailNew()
        {
            EdlDRO.cmCrudAgent obj = (EdlDRO.cmCrudAgent)_oEntContext;
            BrlDRO.brCrudAgents oBrl = new BrlDRO.brCrudAgents();
            try
            {
                oBrl.GetAdmDocs(obj.AdmDocs, 0, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            EdlDRO.cmCrudAgent obj = (EdlDRO.cmCrudAgent)_oEntContext;
            if (obj.AgentID != 0)
            {
                BrlDRO.brCrudAgents oBrl = new BrlDRO.brCrudAgents();
                try
                {
                    oBrl.GetAdmDocs(obj.AdmDocs, obj.AgentID, obj.ATypeID, Wpf256.bcApplication._UserLog);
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
                BrlDRO.brCrudAgents oBrl = new BrlDRO.brCrudAgents();
                try
                {
                    if (Index > _oEntCollection.Count - 1)
                    {
                        _AddRetVal = oBrl.AddData(_oEntContext, Wpf256.bcApplication._UserLog);
                        AfterAddItem();
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Wpf256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        int Result = oBrl.UpdData(_oEntContext, Wpf256.bcApplication._UserLog);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        Wpf256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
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
            EdlDRO.cmCrudAgent obj = (EdlDRO.cmCrudAgent)_oEntContext;
        }
    }
}

