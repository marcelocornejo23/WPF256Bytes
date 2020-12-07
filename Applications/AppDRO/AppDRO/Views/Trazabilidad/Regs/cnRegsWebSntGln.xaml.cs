using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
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
    public partial class cnRegsWebSntGln : Wpf256.cnRegs
    {

        List<SntDRO.dgTransmission> objTrans = new List<SntDRO.dgTransmission>();
        public cnRegsWebSntGln()
        {
            _oEntContext = new EdlDRO.rgAnmatAgentes();
            InitializeComponent();
            EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
        }

        #region Init
        public override void Init()
        {
            try
            {
                EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                Gln.IsEnabled = true;
                Cuit.IsEnabled = true;
                Descripcion.IsEnabled = true;
                ATypeID.IsEnabled = true;
                ProvinciaID.IsEnabled = true;
                LocalidadID.IsEnabled = true;
                btnSearch.IsEnabled = true;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
            if (string.IsNullOrEmpty(obj.Gln) & string.IsNullOrEmpty(obj.Cuit) & 
                string.IsNullOrEmpty(obj.Descripcion) & obj.ProvinciaID==0 &  obj.LocalidadID==0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR ALGUN PARAMETRO DE BUSQUEDA");
            }
            else
            {
                try
                {
                    Gln.IsEnabled = false;
                    Cuit.IsEnabled = false;
                    Descripcion.IsEnabled = false;
                    ATypeID.IsEnabled = false;
                    ProvinciaID.IsEnabled = false;
                    LocalidadID.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    //SntDRO.brTransInf oBrl = new SntDRO.brTransInf();
                    //oBrl.GetPendTransmissions(obj.Detail, obj.DateIni, obj.DateEnd,
                    //    obj.EventGroupID, obj.TransTypeID,
                    //    Wpf256.bcApplication._UserLog);
                    Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (chw != null)
                    {
                        Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                        ucr.btnEnabled(true, true);
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                    Init();
                }
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
            if (obj.Detail.Count == 0)
                RetVal = "NO SE OBTUVIERON DATOS";
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                string idprev = "";
                string idcurr = "";
                int series = 0;
                EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
                pgbBegin(obj.Detail.Count);
                //for (int i = 0; i < obj.Detail.Count; i++)
                //{
                //    idcurr = obj.Detail[i].Doc + obj.Detail[i].DocID.ToString().Trim();
                //    if (obj.TransTypeID < 3)
                //    {
                //        idcurr = idcurr + obj.Detail[i].ProductID.ToString().Trim() +
                //            obj.Detail[i].BatchID.ToString().Trim();
                //        if (obj.TransTypeID == 1)
                //            idcurr = idcurr + obj.Detail[i].SerialID.ToString().Trim();
                //    }
                //    if (idprev != idcurr || series > obj.MaxTransmits)
                //    {
                //        series = 0;
                //        Transmission(i);
                //        objTrans.Clear();
                //    }
                //    idprev = idcurr;
                //    objTrans.Add(obj.Detail[i]);
                //    series++;
                //}
                //Transmission(obj.Detail.Count);
                //ErrMsg= obj.SumQtyErr > 0? "ERRORES":"";
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region Transmission
        private void Transmission(int Index)
        {
            try
            {
                dtgUpdate(Index, Index + 1);
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
        }
        #endregion

        #region DtgUpdate
        private void dtgUpdate(int Index, int Proc)
        {
            EdlDRO.rgAnmatAgentes obj = (EdlDRO.rgAnmatAgentes)_oEntContext;
            Dispatcher.Invoke(() =>
            {
                //Wpf256.CustomControls.bcTextBlox val = SumQtyPro.Template.FindName("txt", SumQtyPro) as Wpf256.CustomControls.bcTextBlox;
                //val.Text = obj.SumQtyPro.ToString();
                //val = SumQtyErr.Template.FindName("txt", SumQtyErr) as Wpf256.CustomControls.bcTextBlox;
                //val.Text = obj.SumQtyErr.ToString();
                //val = SumQtyFal.Template.FindName("txt", SumQtyFal) as Wpf256.CustomControls.bcTextBlox;
                //val.Text = obj.SumQtyFal!=0?obj.SumQtyFal.ToString():obj.SumQtyEok.ToString();
                //Wpf256.CustomControls.bcTextBlock lbl = SumQtyFal.Template.FindName("lbl", SumQtyFal) as Wpf256.CustomControls.bcTextBlock;
                //lbl.Text = obj.SumQtyFal != 0 ? "PENDIENTES" : "SIN ERRORES";


                //dtgDetail.Items.Refresh();
                //dtgDetail.SelectedIndex = Index;
                //if (dtgDetail.SelectedItem != null)
                    //dtgDetail.ScrollIntoView(dtgDetail.SelectedItem);
                    pgbUpdate(Proc);
            });
        }
        #endregion
    }
}
