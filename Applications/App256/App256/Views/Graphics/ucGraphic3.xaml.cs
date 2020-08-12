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
    public partial class ucGraphic3 : Wpf256.bcChildWindow
    {

        public ucGraphic3()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }


        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Chart.Series.Add(new PieSeries
            {
                Title = "PENDIENTE",
                Values = new ChartValues<double> { 0, 1885, 5, 0},
                DataLabels = true
            });
            Chart.Series.Add(new PieSeries
            {
                Title = "CONTROLADO",
                Values = new ChartValues<double> { 1607, 1708, 273, 77 },
                DataLabels = true
            });
            Chart.Update();
        }
    }
}


