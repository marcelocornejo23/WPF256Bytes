using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
    public partial class cnCrudTemplates : Wpf256.cnCRUD
    {
        private EdlWPF.cmCrudTemplate objDat;
        public cnCrudTemplates()
        {
            EdlWPF.cmCrudTemplate def = new EdlWPF.cmCrudTemplate();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;

            #region DetailDefautl
            EdlWPF.dgTemplateDetails _oDefDetailContext = new EdlWPF.dgTemplateDetails();
            _oDefDetailContext.PageNo = 0;
            _oDefDetailContext.OrdNum = 0;
            _oDefDetailContext.Field = "";
            _oDefDetailContext.Label = "";
            _oDefDetailContext.AssemblyName = "";
            _oDefDetailContext.ClassName = "";
            _oDefDetailContext.CntAddRow = true;
            _oDefDetailContext.CntIsGridQuery = false;
            _oDefDetailContext.CntIsReadOnly = false;
            _oDefDetailContext.CntIsRequired = false;
            _oDefDetailContext.CntTipNote = "";
            _oDefDetailContext.CntVerticalOrientation = true;
            _oDefDetailContext.LblAlignment = "Justify";
            _oDefDetailContext.LblBackGround = "Transparent";
            _oDefDetailContext.LblFontSize = 11;
            _oDefDetailContext.LblFontStyle = "Italic";
            _oDefDetailContext.LblForeGround = "Black";
            _oDefDetailContext.LblWidth = 100;
            _oDefDetailContext.ValBinding = true;
            _oDefDetailContext.ValFontSize = 11;
            _oDefDetailContext.ValWidth = 200;
            _oDefDetailContext.TxtAlignment = "Left";
            _oDefDetailContext.TxtCharacterCasing = "Normal";
            _oDefDetailContext.TxtDataType = "";
            _oDefDetailContext.TxtMask = "";
            _oDefDetailContext.TxtMaxLength = 0;
            _oDefDetailContext.TxtStringFormatDisabled = "";
            _oDefDetailContext.TxtStringFormatEnabled = "";
            _oDefDetailContext.TxtValidationRule = "";
            #endregion

            _oEntContext = new EdlWPF.cmCrudTemplate();
            _oBrl = new BrlWPF.brCrudTemplates();
            InitializeComponent();
            objDat = (EdlWPF.cmCrudTemplate)_oEntContext;
            dtgParent.ItemsSource = objDat.Detail;
        }

        #region ItemDetails
        public override void ItemDetailShow()
        {
            if (objDat.TemplateID != 0)
            {
                BrlWPF.brCrudTemplates oBrl = new BrlWPF.brCrudTemplates();
                try
                {
                    oBrl.GetDetails(objDat.Detail, objDat.TemplateID, Wpf256.bcApplication._UserLog);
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
                BrlWPF.brCrudTemplates oBrl = new BrlWPF.brCrudTemplates();
                try
                {
                    if (objDat.Detail.Count > 0)
                    {
                        if (objDat.Detail[objDat.Detail.Count - 1].OrdNum == 0)
                            objDat.Detail.RemoveAt(objDat.Detail.Count - 1);
                    }
                    if (Index > _oEntCollection.Count - 1)
                    {
                        _AddRetVal = oBrl.newAddData(_oEntContext, Wpf256.bcApplication._UserLog);
                        AfterAddItem();
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Edl256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        int Result = oBrl.newUpdData(_oEntContext, Wpf256.bcApplication._UserLog);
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

        private void PadID_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            MenuID.UpdList(objDat.PadID);
        }
        public override void Debug()
        {
        }
    }
}
