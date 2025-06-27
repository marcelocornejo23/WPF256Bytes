using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256
{
    public class cnDocTem : UserControl
    {
        public ucPopup ucp;
        public cnINPC ucParent;
        public List<Edl256.cmBaseINPC> _oEntCollection = new List<Edl256.cmBaseINPC>();
        public List<ecDataGridColumn> _oGrdCollection = new List<ecDataGridColumn>();
        public Edl256.cmDocs objDoc;
        public Brl256.brDocs oBiz;

        public static DependencyProperty cntQueryOrderProperty =
    DependencyProperty.Register("cntQueryOrder", typeof(string), typeof(cnDocTem), new UIPropertyMetadata(""));
        public string cntQueryOrder
        {
            get { return (string)base.GetValue(cntQueryOrderProperty); }
            set { SetValue(cntQueryOrderProperty, value); }
        }

        #region OnLoaded
        public void OnLoaded()
        {
            ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                SetDataGrid();
                SetCtrEnabled(false);
            }
        }
        #endregion

        #region SetDataGrid
        public void SetDataGrid()
        {
            ucParent = Wpf256.ControlsHelper.FindParentcnINPC(ucp);
            _oGrdCollection.Clear();
            Grid grd = (Grid)FindName("grdChildForm");
            if (grd != null)
            {
                foreach (CustomControls.ccLblBase ctr in ControlsHelper.FindLogicalChildren<CustomControls.ccLblBase>(grd))
                {
                    if (ctr.cntIsGridQuery)
                    {
                        string xx = ctr.Name;
                        bool AddColumn = true;
                        ecDataGridColumn obj = new ecDataGridColumn();
                        string classname = ctr.GetType().ToString();
                        if (classname.ToLower().Contains("cccbo"))
                        {
                            string cboEntityName = "";
                            if (ctr is CustomControls.ccLblComboMul)
                            {
                                CustomControls.ccLblComboMul cbo = (CustomControls.ccLblComboMul)ctr;
                                if (!String.IsNullOrEmpty(cbo.ValQuery))
                                {
                                    cboEntityName = cbo.cboEntityName;
                                    ComboMulQuery(cbo.ValQuery.Substring(0, 1), cbo);
                                    ComboMulQuery(cbo.ValQuery.Substring(1, 1), cbo);
                                    ComboMulQuery(cbo.ValQuery.Substring(2, 1), cbo);
                                    ComboMulQuery(cbo.ValQuery.Substring(3, 1), cbo);
                                    AddColumn = false;
                                }
                            }
                            else
                            {
                                if (ctr is CustomControls.ccLblComboBox)
                                {
                                    CustomControls.ccLblComboBox cbo = (CustomControls.ccLblComboBox)ctr;
                                    cboEntityName = cbo.cboEntityName;
                                }
                            }
                            obj.name = !String.IsNullOrEmpty(cboEntityName) ? cboEntityName : ctr.Name.Replace("ID", "Name");
                        }
                        else obj.name = ctr.Name;
                        if (AddColumn)
                        {
                            obj.name = obj.name.Substring(1, 1) == "_" ? obj.name.Substring(2, obj.name.Length - 2) : obj.name;
                            obj.header = obj.name == "Active" || obj.name == "StdId" ? ctr.Key.Substring(0, 1).ToUpper() :
                                ctr.cntKeyQuery != "" ? ctr.cntKeyQuery.ToUpper() : ctr.Key.Substring(0, ctr.Key.Length - 1).ToUpper();
                            obj.classname = classname;
                            obj.stringformat = ctr.txtStringFormatDisabled;
                            obj.width = ctr.valQueryWidth != 0 ? ctr.valQueryWidth : ctr.valWidth;
                            obj.alignment = ctr.txtTextAlignment;
                            obj.ordnum = obj.name == "Active" || obj.name == "StdId" ? 99 : ctr.cntTabOrder;
                            _oGrdCollection.Add(obj);
                        }
                    }
                }
            }
        }

        private void ComboMulQuery(string valQuery, CustomControls.ccLblComboMul cbo)
        {
            string colName = "";
            string colHeader = "";
            double colWidth = 0;
            int colOrder = cbo.cntTabOrder;
            double cntValWidth = cbo.valQueryWidth == 0 ? cbo.valWidth : cbo.valQueryWidth;
            string classname = cbo.GetType().ToString();
            string entityname = !String.IsNullOrEmpty(cbo.cboEntityName) ? cbo.cboEntityName : cbo.Name.Replace("ID", "Name");
            switch (valQuery)
            {
                case "0":
                    colHeader = cbo.col0Header;
                    colWidth = entityname.ToLower() == cbo.value0Path.ToLower() ? cntValWidth : cbo.valWidth;
                    colName = cbo.value0Path;
                    break;
                case "1":
                    colHeader = cbo.col1Header;
                    colWidth = entityname.ToLower() == cbo.value1Path.ToLower() ? cntValWidth : cbo.val1Width;
                    colName = cbo.value1Path;
                    break;
                case "2":
                    colHeader = cbo.col2Header;
                    colWidth = entityname.ToLower() == cbo.value2Path.ToLower() ? cntValWidth : cbo.val2Width;
                    colName = cbo.value2Path;
                    break;
                case "3":
                    colHeader = cbo.col3Header;
                    colWidth = entityname.ToLower() == cbo.value3Path.ToLower() ? cntValWidth : cbo.val3Width;
                    colName = cbo.value3Path;
                    break;
            }
            if (colName != "")
            {
                ecDataGridColumn obj = new ecDataGridColumn();
                obj.name = colName;
                obj.name = obj.name.Substring(1, 1) == "_" ? obj.name.Substring(2, obj.name.Length - 2) : obj.name;
                obj.header = colHeader.ToUpper();
                obj.width = colWidth;
                obj.ordnum = colOrder;
                obj.classname = classname;
                _oGrdCollection.Add(obj);
            }
        }
        #endregion

        #region QueryShow
        public void QueryShow(int ItemCount)
        {
            if (_oGrdCollection.Count > 0)
            {
                bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                if (Win != null)
                {
                    var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                    if (Men != null)
                    {
                        var Con = (MdiContainer)Men.FindName("cntMain");
                        if (Con != null)
                        {
                            double LeftMargin = 0;
                            double TopMargin = 0;
                            for (int i = 0; i < Con.Children.Count; i++)
                            {
                                MdiChild mdiChild = Con.Children[i];
                                if (mdiChild is MdiForm)
                                {
                                    if (mdiChild.FormID == ucParent.FormID)
                                    {
                                        LeftMargin = mdiChild.Position.X + mdiChild.ActualWidth;
                                        TopMargin = mdiChild.Position.Y;
                                        mdiChild.MdiFormVisible = true;
                                        break;
                                    }
                                }
                            }
                            ucParent._MdiFormVisible = true;
                            ucQueryTemp oQueryWin = new ucQueryTemp();
                            oQueryWin.ParentFormID = ucParent.FormID;
                            oQueryWin.Build(_oGrdCollection, _oEntCollection, Con.ActualHeight);
                            if (LeftMargin + oQueryWin.Width > Win.Width)
                            {
                                LeftMargin = Win.Width - oQueryWin.Width - 10;
                            }
                            Con.Children.Add(new MdiQuery
                            {
                                ParentFormID = ucParent.FormID,
                                FormID = "Query" + ucParent.FormID,
                                Margin = new Thickness(LeftMargin, TopMargin, 0, 0),
                                Title = "Seleccione un Registro",
                                Content = oQueryWin,
                                Width = oQueryWin.Width,
                                Height = oQueryWin.Height,
                                Resizable = false,
                                MaximizeBox = false,
                            });
                        }
                    }
                }
            }
        }
        #endregion

        #region Search
        public void Search(string Condition)
        {
            try
            {
                _oEntCollection = new List<Edl256.cmBaseINPC>();
                int ItemCount = oBiz.GetData(_oEntCollection, Condition, bcApplication._UserLog);
                if (ItemCount == 0)
                {
                    CustomControls.TaskDialog.Show("NO SE ENCONTRO NINGUN REGISTRO");
                }
                else
                {
                    if (ItemCount > 1)
                    {
                        _oEntCollection = InpcHelper.SortObj(_oEntCollection, cntQueryOrder);
                        QueryShow(ItemCount);
                    }
                    else
                    {
                        ItemShow(0);
                    }
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region SetCtrEnabled
        public void SetCtrEnabled(bool ctrlsEnabled)
        {
            try
            {
                foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
                {
                    ctrl.IsEnabled = ctrlsEnabled;
                }
                foreach (Wpf256.ccBtnToolBar ctrl in ControlsHelper.FindLogicalChildren<Wpf256.ccBtnToolBar>(this))
                {
                    ctrl.IsEnabled = ctrlsEnabled;
                }
            }
            catch { }
        }
        #endregion

        public virtual void ItemShow(int Index) { }
    }
}
