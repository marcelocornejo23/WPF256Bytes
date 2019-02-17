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

namespace AppDRO
{
    public partial class cnCrudLaboratories : Wpf256.cnCRUD
    {
        public cnCrudLaboratories()
        {
            EdlDRO.AlfaBeta.cmCrudLaboratory def = new EdlDRO.AlfaBeta.cmCrudLaboratory();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.AlfaBeta.cmCrudLaboratory();
            _oBrl = new BrlDRO.AlfaBeta.brCrudLaboratories();
            InitializeComponent();
            EdlDRO.AlfaBeta.cmCrudLaboratory obj = (EdlDRO.AlfaBeta.cmCrudLaboratory)_oEntContext;
            dtgParent.ItemsSource = obj.PriceList;
        }

        #region ItemDetails
        public override void ItemDetailShow()
        {
            EdlDRO.AlfaBeta.cmCrudLaboratory obj = (EdlDRO.AlfaBeta.cmCrudLaboratory)_oEntContext;
            if (obj.LaboratoryID != 0)
            {
                BrlDRO.AlfaBeta.brCrudLaboratories oBrl = new BrlDRO.AlfaBeta.brCrudLaboratories();
                oBrl.GetPriceList(obj.PriceList, obj.LaboratoryID);
            }
        }
        #endregion

        #region ItemSave
        public override bool ItemSave(int Index)
        {
            Boolean Flag = false;
            if (ValidSave())
            {
                BrlDRO.AlfaBeta.brCrudLaboratories oBrl = new BrlDRO.AlfaBeta.brCrudLaboratories();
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
    }
}

