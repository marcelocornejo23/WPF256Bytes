using System;
using System.Collections.Generic;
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


namespace App256
{
    public partial class ucTesting0 : Wpf256.bcChildWindow
    {
        public ucTesting0()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {

        }
        #endregion

        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            Uri uri = new Uri(addressTextBox.Text, UriKind.Absolute);
            myBrowser.Source = uri;
        }
    }
}