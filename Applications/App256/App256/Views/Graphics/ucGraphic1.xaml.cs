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
using System.CodeDom;

namespace App256
{
    public partial class ucGraphic1 : Wpf256.bcChildWindow
    {

        public ucGraphic1()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }


        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            List<ColSerie> Col0 = new List<ColSerie>();
            for (int i = 0; i < 9; i++)
            {
                ColSerie item = new ColSerie();
                item.Value = (i + 1) * 7;
                Col0.Add(item);
            }

            ChartValues<double> series = new ChartValues<double>();
            for (int i = 0; i < Col0.Count; i++)
            {
                series.Insert(i, Col0[i].Value);
            }

            Chart.Series.Add(new StackedBarSeries
            {
                Title = "Marcelo",
                Values = series,
                DataLabels = true
            });
            Chart.Series.Add(new StackedBarSeries
            {
                Title = "Luciano",
                Values = new ChartValues<double> { 3, 5, 8, 12, 8, 3, 90, 80, 70 },
                DataLabels = true
            });

            Col0 = new List<ColSerie>();
            for (int i = 0; i < 9; i++)
            {
                ColSerie item = new ColSerie();
                item.Value = (i + 1) * 5;
                Col0.Add(item);
            }
            series = new ChartValues<double>();
            for (int i = 0; i < Col0.Count; i++)
            {
                series.Insert(i, Col0[i].Value);
            }

            Chart.Series.Add(new StackedBarSeries
            {
                Title = "Jhonatan",
                Values = series,
                DataLabels = true
            });

            Col0 = new List<ColSerie>();
            for (int i = 0; i < 9; i++)
            {
                ColSerie item = new ColSerie();
                item.Value = (i + 1) * 4;
                Col0.Add(item);
            }
            series = new ChartValues<double>();
            for (int i = 0; i < Col0.Count; i++)
            {
                series.Insert(i, Col0[i].Value);
            }

            Chart.Series.Add(new StackedBarSeries
            {
                Title = "Martin",
                Values = series,
                DataLabels = true
            });

            Chart.Update();
        }
    }

    public class ColSerie
    {
        public int Value { get; set; }
    }
}


