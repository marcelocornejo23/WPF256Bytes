using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.IO;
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
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Win32.TaskScheduler;
using LiveCharts;


namespace App256
{
    public partial class ucGraphic4 : Wpf256.bcChildWindow
    {

        public ucGraphic4()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }


        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Double ValueL = 1895;
            Double ValueR = 3665;
            ChartValues<double> series1 = new ChartValues<double>();
            ChartValues<double> series2 = new ChartValues<double>();
            series1.Insert(0, (double)ValueL);
            series2.Insert(0, (double)ValueR);
            Chart.Series.Add(new PieSeries
            {
                Title = "PENDIENTE",
                Values = series1,
                Fill = System.Windows.Media.Brushes.White,
                Stroke = System.Windows.Media.Brushes.Gray,
                DataLabels = true,
                FontSize = 36,
                Foreground = System.Windows.Media.Brushes.Black
            });
            Chart.Series.Add(new PieSeries
            {
                Title = "SERIALIZADO",
                Values = series2,
                Fill = System.Windows.Media.Brushes.Red,
                Stroke = System.Windows.Media.Brushes.Gray,
                DataLabels = true,
                FontSize = 36,
                Foreground = System.Windows.Media.Brushes.White
            });
            Chart.Update();
        }
    }
}


