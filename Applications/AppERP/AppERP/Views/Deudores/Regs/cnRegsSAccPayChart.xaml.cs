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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LiveCharts;
using System.Drawing;

namespace AppERP
{
    public partial class cnRegsSAccPayChart : Wpf256.cnPopup
    {
        public cnRegsSAccPayChart()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                EdlERP.Deudores.cmAccountControl obj = (EdlERP.Deudores.cmAccountControl)ucp.DataContext;
                if (obj != null)
                {
                    if (obj.Facturas.Count == 0)
                        obj.Facturas.Add(new EdlERP.General.dgMensual());
                    if (obj.Pagos.Count == 0)
                        obj.Pagos.Add(new EdlERP.General.dgMensual());
                    if (obj.Plazos.Count == 0)
                        obj.Plazos.Add(new EdlERP.General.dgMensual());
                    string[] AxisXLabel = new string[12];
                    ChartValues<double> series1 = new ChartValues<double>();
                    ChartValues<double> series2 = new ChartValues<double>();
                    ChartValues<double> series3 = new ChartValues<double>();
                    #region Values
                    int Index = 0;
                    int Month = obj.DateIni.Month;
                    for (int i = 1; i < 13; i++)
                    {
                        string MontShortName = Edl256.Helper.GetMonthShortName(Month);
                        AxisXLabel[Index] = MontShortName;
                        decimal Value1 = 0;
                        decimal Value2 = 0;
                        decimal Value3 = 0;
                        switch (MontShortName)
                        {
                            case "ENE":
                                Value1 = obj.Facturas[0].ENE;
                                Value2 = obj.Pagos[0].ENE;
                                Value3 = obj.Plazos[0].ENE;
                                break;
                            case "FEB":
                                Value1 = obj.Facturas[0].FEB;
                                Value2 = obj.Pagos[0].FEB;
                                Value3 = obj.Plazos[0].FEB;
                                break;
                            case "MAR":
                                Value1 = obj.Facturas[0].MAR;
                                Value2 = obj.Pagos[0].MAR;
                                Value3 = obj.Plazos[0].MAR;
                                break;
                            case "ABR":
                                Value1 = obj.Facturas[0].ABR;
                                Value2 = obj.Pagos[0].ABR;
                                Value3 = obj.Plazos[0].ABR;
                                break;
                            case "MAY":
                                Value1 = obj.Facturas[0].MAY;
                                Value2 = obj.Pagos[0].MAY;
                                Value3 = obj.Plazos[0].MAY;
                                break;
                            case "JUN":
                                Value1 = obj.Facturas[0].JUN;
                                Value2 = obj.Pagos[0].JUN;
                                Value3 = obj.Plazos[0].JUN;
                                break;
                            case "JUL":
                                Value1 = obj.Facturas[0].JUL;
                                Value2 = obj.Pagos[0].JUL;
                                Value3 = obj.Plazos[0].JUL;
                                break;
                            case "AGO":
                                Value1 = obj.Facturas[0].AGO;
                                Value2 = obj.Pagos[0].AGO;
                                Value3 = obj.Plazos[0].AGO;
                                break;
                            case "SEP":
                                Value1 = obj.Facturas[0].SEP;
                                Value2 = obj.Pagos[0].SEP;
                                Value3 = obj.Plazos[0].SEP;
                                break;
                            case "OCT":
                                Value1 = obj.Facturas[0].OCT;
                                Value2 = obj.Pagos[0].OCT;
                                Value3 = obj.Plazos[0].OCT;
                                break;
                            case "NOV":
                                Value1 = obj.Facturas[0].NOV;
                                Value2 = obj.Pagos[0].NOV;
                                Value3 = obj.Plazos[0].NOV;
                                break;
                            case "DIC":
                                Value1 = obj.Facturas[0].DIC;
                                Value2 = obj.Pagos[0].DIC;
                                Value3 = obj.Plazos[0].DIC;
                                break;
                        }
                        series1.Insert(Index, (double)Value1);
                        series2.Insert(Index, (double)Value2);
                        series3.Insert(Index, (double)Value3);
                        Index++;
                        Month++;
                        if (Month == 13) Month = 1;
                    }
                    #endregion

                    ChartComparativa.AxisX.Labels = AxisXLabel;
                    ChartComparativa.AxisX.IsEnabled = false;
                    ChartComparativa.AxisY.MinValue = 0;
                    ChartComparativa.Series.Add(new BarSeries
                    {
                        Title = "VENTAS",
                        Values = series1,
                        Fill = FindResource("SelectedBackgroundBrush") as SolidColorBrush,
                        Stroke = System.Windows.Media.Brushes.Transparent
                    });
                    ChartComparativa.Series.Add(new BarSeries
                    {
                        Title = "COBRANZAS",
                        Values = series2,
                        Fill = FindResource("FocusedBackgroundBrush") as SolidColorBrush,
                        Stroke = System.Windows.Media.Brushes.Transparent
                    });


                    ChartPlazos.AxisX.Labels = AxisXLabel;
                    ChartPlazos.AxisX.IsEnabled = false;
                    ChartPlazos.AxisY.MinValue = 0;
                    ChartPlazos.AxisY.ShowLabels = false;
                    ChartPlazos.Series.Add(new LineSeries
                    {
                        Title = "PLAZOS",
                        Values = series3,
                        DataLabels = true,
                        Fill = FindResource("PressedBackgroundBrush") as SolidColorBrush,
                        Stroke = System.Windows.Media.Brushes.Black
                    }); ;
                }
            }
        }
        #endregion
    }
}
