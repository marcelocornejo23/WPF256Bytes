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
    public partial class cnCrudBankAccounts : Wpf256.cnCRUD
    {
        private EdlERP.cmCrudBankAccount objDat;
        private bool Tab1Refresh = false;
        public cnCrudBankAccounts()
        {
            _UpdateTabDetail = true;
            EdlERP.cmCrudBankAccount def = new EdlERP.cmCrudBankAccount();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlERP.cmCrudBankAccount();
            _oBrl = new BrlERP.brCrudBankAccounts();
            InitializeComponent();
            objDat = (EdlERP.cmCrudBankAccount)_oEntContext;
            dtgExpenses.ItemsSource = objDat.Expenses;
        }

        #region ItemDetails
        public override void ItemDetailClear()
        {
            Tab1Refresh = false;
        }
        public override void ItemDetailNew()
        {
            BrlERP.brCrudBankAccounts oBrl = new BrlERP.brCrudBankAccounts();
            try
            {
                oBrl.GetExpenses(objDat.Expenses, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            if (objDat.BankID != 0)
            {
                BrlERP.brCrudBankAccounts oBrl = new BrlERP.brCrudBankAccounts();
                try
                {
                    if (FormAction == Wpf256.Forms.Action.Update)
                    {
                        oBrl.GetExpenses(objDat.Expenses, objDat.BankID, Wpf256.bcApplication._UserLog);
                    }
                    else
                    {
                        switch (TabName)
                        {
                            case "Tab1":
                                if (!Tab1Refresh)
                                {
                                    Tab1Refresh = true;
                                    oBrl.GetExpenses(objDat.Expenses, objDat.BankID, Wpf256.bcApplication._UserLog);
                                }
                                break;
                        }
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
                BrlERP.brCrudBankAccounts oBrl = new BrlERP.brCrudBankAccounts();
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

        #region TabFocus
        public override void TabFocus()
        {
            if (FormAction != Wpf256.Forms.Action.Search)
                ItemDetailShow();
        }
        #endregion

        public override void Debug()
        {
        }
    }
}

