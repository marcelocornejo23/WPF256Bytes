using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace Wpf256
{
    public partial class BrowserWindow : Window
    {
        public BrowserWindow()
        {
            InitializeComponent();
            Inicializar();
        }

        private async void Inicializar()
        {
            await WebViewer.EnsureCoreWebView2Async();
        }

        public void NavegarA(string url)
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out Uri uri))
            {
                WebViewer.Source = uri;
            }
            else
            {
                MessageBox.Show("URL no válida");
            }
        }
    }
}
