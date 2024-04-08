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
    public partial class cnRegsTransacInf : Wpf256.cnRegs
    {
        private bool eventgroupinit = false;
        private int eventgroupid;
        private int transtypeid;
        EdlDRO.Trazabilidad.rgTransmission objReg;
        List<SntDRO.dgTransmission> objTrans = new List<SntDRO.dgTransmission>();
        public cnRegsTransacInf()
        {
            _oEntContext = new EdlDRO.Trazabilidad.rgTransmission();

            SntDRO.edParameter oParameters = SntDRO.brTransHelper.GetParameters();
            EdlDRO.Trazabilidad.rgTransmission def = new EdlDRO.Trazabilidad.rgTransmission();
            Edl256.InpcHelper.ResetProperties(def);
            def.MaxTransmits = oParameters.SNTMaxTransmits;
            def.DateIni = oParameters.SNTDateIni;
            def.DateEnd = DateTime.Now;
            def.CreDate = DateTime.Now;
            def.Continuo = true;
            _oDefContext = def;
            ShowErrPassword = true;
            EnabledErrProcess = false;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Trazabilidad.rgTransmission)_oEntContext;
            dtgDetail.ItemsSource = objReg.Detail;
            OkMsg = true;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BrlDRO.brEventGroups oBrl = new BrlDRO.brEventGroups();
                List<EdlDRO.enEventGroup> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                eventgroupid = 0;
                foreach (EdlDRO.enEventGroup oEntity in oEntities)
                {
                    string MenuParameter = this.MenuParameter;
                    MenuParameter = MenuParameter.Replace("Recp", "Recepcion");
                    if (MenuParameter.ToUpper().Trim() == oEntity.Name.ToUpper().Trim())
                    {
                        eventgroupinit = true;
                        eventgroupid = oEntity.EventGroupID;
                        break;
                    }
                }
                objReg.EventGroupID = eventgroupid;
                Init();
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Wpf256.CustomControls.bcTextBlox val = SumQtyPro.Template.FindName("txt", SumQtyPro) as Wpf256.CustomControls.bcTextBlox;
                val.Text = "";
                val = SumQtyErr.Template.FindName("txt", SumQtyErr) as Wpf256.CustomControls.bcTextBlox;
                val.Text = "";
                val = SumQtyFal.Template.FindName("txt", SumQtyFal) as Wpf256.CustomControls.bcTextBlox;
                val.Text = "";
                Wpf256.CustomControls.bcTextBlock lbl = SumQtyFal.Template.FindName("lbl", SumQtyFal) as Wpf256.CustomControls.bcTextBlock;
                lbl.Text = "PENDIENTES";
                objReg.EventGroupID = eventgroupid;
                objReg.TransTypeID = transtypeid;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                DateIni.IsEnabled = true;
                DateEnd.IsEnabled = true;
                EventGroupID.IsEnabled = !eventgroupinit;
                TransTypeID.IsEnabled = true;
                MaxTransmits.IsEnabled = true;
                btnSearch.IsEnabled = true;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region EventGroupID_RaiseValueChanged
        private void EventGroupID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            objReg.TransTypeID = EventGroupID.oEntity.TransTypeID;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (objReg.EventGroupID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR EL TIPO DE EVENTO");
            }
            else
            {
                try
                {
                    pgbBegin(5);
                    eventgroupid = objReg.EventGroupID;
                    transtypeid = objReg.TransTypeID;
                    pgbUpdate(2);
                    SntDRO.brTransInf oBrl = new SntDRO.brTransInf();
                    oBrl.GetPendTransmissions(objReg.Detail, objReg.DateIni, objReg.DateEnd,
                        objReg.EventGroupID, objReg.TransTypeID,
                        Wpf256.bcApplication._UserLog);
                    pgbUpdate(4);
                    if (objReg.Detail.Count > 0)
                    {
                        DateIni.IsEnabled = false;
                        DateEnd.IsEnabled = false;
                        EventGroupID.IsEnabled = false;
                        TransTypeID.IsEnabled = false;
                        MaxTransmits.IsEnabled = false;
                        btnSearch.IsEnabled = false;
                        Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                        if (chw != null)
                        {
                            Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                            ucr.btnEnabled(true, true);
                        }
                        pgbEnd();
                    }
                    else
                    {
                        pgbEnd();
                        Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRARON REGISTROS PENDIENTES DE TRANSMISION");
                    }
                }
                catch (Exception exCmd)
                {
                    pgbEnd();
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
            if (objReg.Detail.Count == 0)
                RetVal = "NO EXISTEN TRANSACCIONES PENDIENTES PARA TRANSMITIR";
            else
            {
                if (objReg.MaxTransmits < 1)
                    RetVal = "LA CANTIDAD MAXIMA DE SERIES A TRANSMITIR DEBE SER MAYOR QUE CERO";
            }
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
                pgbBegin(objReg.Detail.Count);
                for (int i = 0; i < objReg.Detail.Count; i++)
                {
                    idcurr = objReg.Detail[i].Doc + objReg.Detail[i].DocID.ToString().Trim();
                    if (objReg.TransTypeID < 3)
                    {
                        idcurr = idcurr + objReg.Detail[i].ProductID.ToString().Trim() +
                            objReg.Detail[i].BatchID.ToString().Trim();
                        if (objReg.TransTypeID == 1)
                            idcurr = idcurr + objReg.Detail[i].SerialID.ToString().Trim();
                    }
                    if (idprev != idcurr || series > objReg.MaxTransmits)
                    {
                        series = 0;
                        Transmission(i);
                        objTrans.Clear();
                    }
                    idprev = idcurr;
                    objTrans.Add(objReg.Detail[i]);
                    series++;
                }
                Transmission(objReg.Detail.Count);
                ErrMsg = objReg.SumQtyErr > 0? "ERRORES":"";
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
                if (objTrans.Count > 0)
                {
                    SntDRO.brTransUpd oBrl = new SntDRO.brTransUpd();
                    oBrl.InfData("I", objReg.Continuo, objTrans, Wpf256.bcApplication.AppTesting, Wpf256.bcApplication._UserLog);
                    for (int i = 0; i < objTrans.Count; i++)
                    {
                        objReg.Detail.Where(x => x.Doc == objTrans[i].Doc &
                            x.DocID == objTrans[i].DocID &
                            x.SerialID == objTrans[i].SerialID)
                            .Update(x => x.InfTransNum = objTrans[i].InfTransNum)
                            .Update(x => x.InfErrMsg = objTrans[i].InfErrMsg);
                    }
                }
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
            Dispatcher.Invoke(() =>
            {
                Wpf256.CustomControls.bcTextBlox val = SumQtyPro.Template.FindName("txt", SumQtyPro) as Wpf256.CustomControls.bcTextBlox;
                val.Text = objReg.SumQtyPro.ToString();
                val = SumQtyErr.Template.FindName("txt", SumQtyErr) as Wpf256.CustomControls.bcTextBlox;
                val.Text = objReg.SumQtyErr.ToString();
                val = SumQtyFal.Template.FindName("txt", SumQtyFal) as Wpf256.CustomControls.bcTextBlox;
                val.Text = objReg.SumQtyFal!=0?objReg.SumQtyFal.ToString():objReg.SumQtyEok.ToString();
                Wpf256.CustomControls.bcTextBlock lbl = SumQtyFal.Template.FindName("lbl", SumQtyFal) as Wpf256.CustomControls.bcTextBlock;
                lbl.Text = objReg.SumQtyFal != 0 ? "PENDIENTES" : "SIN ERRORES";
                //dtgDetail.Items.Refresh();
                //dtgDetail.SelectedIndex = Index;
                //if (dtgDetail.SelectedItem != null)
                    //dtgDetail.ScrollIntoView(dtgDetail.SelectedItem);
                    pgbUpdate(Proc);
            });
        }
        #endregion

        #region UnLockTransmit
        public override void EndProcess()
        {
            UnLockTransmit();
        }
        public override void Cancel() 
        {
            UnLockTransmit();
        }
        private void UnLockTransmit()
        {
            try
            {
                SntDRO.brTransUpd oBrl = new SntDRO.brTransUpd();
                foreach (EdlDRO.Trazabilidad.dgUnLock item in objReg.UnLock)
                {
                    oBrl.LocData(item.LocDate, item.LocUser, item.Doc, Wpf256.bcApplication._UserLog);
                }
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
        }
        #endregion
    }
}
