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

namespace AppWPF
{
    public partial class cnCrudComputers : Wpf256.cnCRUD
    {
        private bool Tab0Refresh = false;
        public cnCrudComputers()
        {
            EdlWPF.cmCrudComputer def = new EdlWPF.cmCrudComputer();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            def.Maintenance = false;
            _oNewContext = def;
            _oEntContext = new EdlWPF.cmCrudComputer();
            _oBrl = new BrlWPF.brCrudComputers();
            InitializeComponent();
            EdlWPF.cmCrudComputer obj = (EdlWPF.cmCrudComputer)_oEntContext;
            dtgPrinterForms.ItemsSource = obj.PrinterForms;
        }

        #region ItemDetails
        public override void ItemDetailClear()
        {
            Tab0Refresh = false;
        }
        public override void ItemDetailNew()
        {
            EdlWPF.cmCrudComputer obj = (EdlWPF.cmCrudComputer)_oEntContext;
            BrlWPF.brCrudComputers oBrl = new BrlWPF.brCrudComputers();
            try
            {
                oBrl.GetPrinterForms(obj.PrinterForms, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            EdlWPF.cmCrudComputer obj = (EdlWPF.cmCrudComputer)_oEntContext;
            if (obj.ComputerID != 0)
            {
                BrlWPF.brCrudComputers oBrl = new BrlWPF.brCrudComputers();
                try
                {
                    switch (TabName)
                    {
                        case "Tab0":
                            if (!Tab0Refresh)
                            {
                                Tab0Refresh = true;
                                oBrl.GetPrinterForms(obj.PrinterForms, obj.ComputerID, Wpf256.bcApplication._UserLog);
                            }
                            break;
                    }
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
                BrlWPF.brCrudComputers oBrl = new BrlWPF.brCrudComputers();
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
