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
            _oDefContext = def;

            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.Trazabilidad.rgTransmission obj = (EdlDRO.Trazabilidad.rgTransmission)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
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
                EdlDRO.Trazabilidad.rgTransmission obj = (EdlDRO.Trazabilidad.rgTransmission)_oEntContext;
                obj.EventGroupID = eventgroupid;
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
                EdlDRO.Trazabilidad.rgTransmission obj = (EdlDRO.Trazabilidad.rgTransmission)_oEntContext;
                obj.EventGroupID = eventgroupid;
                obj.TransTypeID = transtypeid;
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
            EdlDRO.Trazabilidad.rgTransmission obj = (EdlDRO.Trazabilidad.rgTransmission)_oEntContext;
            obj.TransTypeID = EventGroupID.oEntity.TransTypeID;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.Trazabilidad.rgTransmission obj = (EdlDRO.Trazabilidad.rgTransmission)_oEntContext;
            if (obj.EventGroupID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR EL TIPO DE EVENTO");
            }
            else
            {
                try
                {
                    eventgroupid = obj.EventGroupID;
                    transtypeid = obj.TransTypeID;
                    SntDRO.brTransInf oBrl = new SntDRO.brTransInf();
                    oBrl.GetPendTransmissions(obj.Detail, obj.DateIni, obj.DateEnd,
                        obj.EventGroupID, obj.TransTypeID,
                        Wpf256.bcApplication._UserLog);
                    if (obj.Detail.Count > 0)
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
                    }
                    else
                    {
                        Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRARON REGISTROS PENDIENTES DE TRANSMISION");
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
            EdlDRO.Trazabilidad.rgTransmission obj = (EdlDRO.Trazabilidad.rgTransmission)_oEntContext;
            if (obj.Detail.Count == 0)
                RetVal = "NO EXISTEN TRANSACCIONES PENDIENTES PARA TRANSMITIR";
            else
            {
                if (obj.MaxTransmits < 1)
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
                EdlDRO.Trazabilidad.rgTransmission obj = (EdlDRO.Trazabilidad.rgTransmission)_oEntContext;
                pgbBegin(obj.Detail.Count);
                for (int i = 0; i < obj.Detail.Count; i++)
                {
                    idcurr = obj.Detail[i].Doc + obj.Detail[i].DocID.ToString().Trim();
                    if (obj.TransTypeID < 3)
                    {
                        idcurr = idcurr + obj.Detail[i].ProductID.ToString().Trim() +
                            obj.Detail[i].BatchID.ToString().Trim();
                        if (obj.TransTypeID == 1)
                            idcurr = idcurr + obj.Detail[i].SerialID.ToString().Trim();
                    }
                    if (idprev != idcurr || series > obj.MaxTransmits)
                    {
                        series = 0;
                        Transmission(i);
                        objTrans.Clear();
                    }
                    idprev = idcurr;
                    objTrans.Add(obj.Detail[i]);
                    series++;
                }
                Transmission(obj.Detail.Count);
                ErrMsg= obj.SumQtyErr > 0? "ERRORES":"";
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
                    oBrl.InfData("I",objTrans, Wpf256.bcApplication.AppTesting, Wpf256.bcApplication._UserLog);
                    EdlDRO.Trazabilidad.rgTransmission obj = (EdlDRO.Trazabilidad.rgTransmission)_oEntContext;
                    for (int i = 0; i < objTrans.Count; i++)
                    {
                        obj.Detail.Where(x => x.Doc == objTrans[i].Doc &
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
            EdlDRO.Trazabilidad.rgTransmission obj = (EdlDRO.Trazabilidad.rgTransmission)_oEntContext;
            Dispatcher.Invoke(() =>
            {
                Wpf256.CustomControls.bcTextBlox val = SumQtyPro.Template.FindName("txt", SumQtyPro) as Wpf256.CustomControls.bcTextBlox;
                val.Text = obj.SumQtyPro.ToString();
                val = SumQtyErr.Template.FindName("txt", SumQtyErr) as Wpf256.CustomControls.bcTextBlox;
                val.Text = obj.SumQtyErr.ToString();
                val = SumQtyFal.Template.FindName("txt", SumQtyFal) as Wpf256.CustomControls.bcTextBlox;
                val.Text = obj.SumQtyFal!=0?obj.SumQtyFal.ToString():obj.SumQtyEok.ToString();
                Wpf256.CustomControls.bcTextBlock lbl = SumQtyFal.Template.FindName("lbl", SumQtyFal) as Wpf256.CustomControls.bcTextBlock;
                lbl.Text = obj.SumQtyFal != 0 ? "PENDIENTES" : "SIN ERRORES";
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
