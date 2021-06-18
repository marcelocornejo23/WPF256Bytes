using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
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
using Wpf256;

namespace AppDRO
{
    public partial class cnRegsSerLabels : Wpf256.cnRegs
    {
        EdlDRO.cmRegSerLabel objReg;
        public cnRegsSerLabels()
        {
            _oEntContext = new EdlDRO.cmRegSerLabel();
            EdlDRO.cmRegSerLabel def = new EdlDRO.cmRegSerLabel();
            Edl256.InpcHelper.ResetProperties(def);
            def.StockID = 1;
            def.ProcID = 1;
            def.Gln = System.Configuration.ConfigurationManager.AppSettings["EmpresaGLN"];
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.cmRegSerLabel)_oEntContext;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                StockID.IsEnabled = true;
                ProcID.IsEnabled = true;
                QtyLabel.IsEnabled = true;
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
            }
        }
        #endregion

        #region StockID_HandlerValueChanged
        private void StockID_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            objReg.NumLabel = StockID.oStock.NumLabel;
            if (objReg.ProcID == 1)
                objReg.IniLabel = objReg.NumLabel;
        }
        #endregion

        #region ProcID_HandlerValueChanged
        private void ProcID_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            if(objReg.ProcID==2)
            {
                objReg.IniLabel = 0;
                IniLabel.IsEnabled = true;
            }
            else
            {
                objReg.IniLabel = objReg.NumLabel;
                IniLabel.IsEnabled = false;
            }
        }
        #endregion

        #region btnExit
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                chw.Close();
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            if (String.IsNullOrEmpty(objReg.PrinterLab))
                PrinterLab.UpdList(PrinterLab.cboParameter);
            string RetVal = "";
            if (objReg.StockID == 0)
            {
                RetVal = "DEBE SELECCIONAR EL STOCK";
            }
            else
            {
                if (objReg.ProcID == 0)
                {
                    RetVal = "DEBE SELECCIONAR EL TIPO DE PROCESO";
                }
                else
                {
                    if (objReg.IniLabel == 0 || objReg.EndLabel == 0)
                    {
                        RetVal = "DEBE ESPECIFICARSE EL NUMERO INICIAL Y FINAL DE LAS ETIQUETAS A IMPRIMIR";
                    }
                    else
                    {
                        if (objReg.EndLabel < objReg.IniLabel)
                            RetVal = "EL NUMERO FINAL DEBE SER MAYOR O IGUAL AL NUMERO INICIAL";
                    }
                }
            }
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            try
            {
                StockID.IsEnabled = false;
                ProcID.IsEnabled = false;
                IniLabel.IsEnabled = false;
                QtyLabel.IsEnabled = false;
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return "";
        }
        #endregion

        #region PrintDoc
        public override void PrintDoc()
        {
            try
            {
                Wpf256.CustomControls.TaskDialog.Show("IMPRIMO LAS ETIQUETAS");
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        public override void Debug()
        {
        }
    }
}

