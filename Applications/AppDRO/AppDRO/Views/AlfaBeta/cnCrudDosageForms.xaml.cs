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
    public partial class cnCrudDosageForms : Wpf256.cnCRUD
    {
        private EdlDRO.AlfaBeta.cmCrudDosageForm objDat;
        public cnCrudDosageForms()
        {
            EdlDRO.AlfaBeta.cmCrudDosageForm def = new EdlDRO.AlfaBeta.cmCrudDosageForm();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oDefContext = def;
            _oEntContext = new EdlDRO.AlfaBeta.cmCrudDosageForm();
            _oBrl = new BrlDRO.AlfaBeta.brCrudDosageForms();
            InitializeComponent();
            objDat = (EdlDRO.AlfaBeta.cmCrudDosageForm)_oEntContext;
            dtgDosageForms.ItemsSource = objDat.DosageForms;
        }

        #region ItemDetails
        public override void ItemDetailShow()
        {
            if (objDat.DosageID != 0)
            {
                BrlDRO.AlfaBeta.brCrudDosageForms oBrl = new BrlDRO.AlfaBeta.brCrudDosageForms();
                try
                {
                    oBrl.GetDosageFormComps(objDat.DosageForms, objDat.DosageID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion
    }
}

