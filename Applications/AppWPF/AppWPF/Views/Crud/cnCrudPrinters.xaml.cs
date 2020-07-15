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
    public partial class cnCrudPrinters : Wpf256.cnCRUD
    {
        private bool Tab0Refresh = false;
        public cnCrudPrinters()
        {
            EdlWPF.cmCrudPrinter def = new EdlWPF.cmCrudPrinter();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            def.Maintenance = false;
            _oNewContext = def;
            _oEntContext = new EdlWPF.cmCrudPrinter();
            _oBrl = new BrlWPF.brCrudPrinters();
            InitializeComponent();
            EdlWPF.cmCrudPrinter obj = (EdlWPF.cmCrudPrinter)_oEntContext;
            dtgPrinterTrays.ItemsSource = obj.PrinterTrays;
        }

        #region ItemDetails
        public override void ItemDetailClear()
        {
            Tab0Refresh = false;
        }
        public override void ItemDetailNew()
        {
            EdlWPF.cmCrudPrinter obj = (EdlWPF.cmCrudPrinter)_oEntContext;
            BrlWPF.brCrudPrinters oBrl = new BrlWPF.brCrudPrinters();
            try
            {
                oBrl.GetPrinterTrays(obj.PrinterTrays, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            EdlWPF.cmCrudPrinter obj = (EdlWPF.cmCrudPrinter)_oEntContext;
            if (obj.PrinterID != 0)
            {
                BrlWPF.brCrudPrinters oBrl = new BrlWPF.brCrudPrinters();
                try
                {
                    switch (TabName)
                    {
                        case "Tab0":
                            if (!Tab0Refresh)
                            {
                                Tab0Refresh = true;
                                oBrl.GetPrinterTrays(obj.PrinterTrays, obj.PrinterID, Wpf256.bcApplication._UserLog);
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
                BrlWPF.brCrudPrinters oBrl = new BrlWPF.brCrudPrinters();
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
