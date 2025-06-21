using System;
using System.Windows;
using WebROS.Models;

namespace ClienteWs
{
    public partial class MainWindow : Window
    {
        #region Constructor
        public MainWindow()
        {
            InitializeComponent();
        }
        #endregion //Constructor

        #region btnSolicitarPedido
        private void btnSolicitarPedido_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ucPedido ucPed = new ucPedido();
                ucPed.txtNroPedido.Text = "6001011";
                ucPed.txtCodCliente.Text = "14";
                ucPed.txtCodFacturacion.Text = "0";
                ucPed.txtCodConvenio.Text = "102";
                ucPed.txtCriterioRepos.Text = "0";
                ucPed.txtTipoPedido.Text = "R";
                ucPed.txtTipoEnvio.Text = "0";
                foreach (ucRenglon item in ucPed.spRenglones.Children)
                {
                    item.txtNroRenglon.Text = "1";
                    item.txtTroquel.Text = "3164315";
                    item.txtCodBarras.Text = "7795990000019";
                    item.txtCodAlfabeta.Text = "46651";
                    item.txtPVP.Text = "1500";
                    item.txtPReferencia.Text = "1500";
                    item.txtCantidad.Text = "1";
                    item.txtNroAutorizacion.Text = "00302413284029";
                    item.txtRenglonAutorizacion.Text = "1";
                }
                Window ucPedido = Helpers.AbrirVentana(ucPed, "Pedido de Prueba", 760, 500);
                ucPedido.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion //btnSolicitarPedidoPrueba

        #region btnDatosFacturacion
        private void btnDatosFacturacion_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                WebROS.Models.enDocDatosFacturacion oFacturacion = new WebROS.Models.enDocDatosFacturacion();
                oFacturacion.CodigoCliente = 135;
                oFacturacion.Pedidos.Add(new enDatosFacturacionPedido() { NumeroPedido = 42328194, NumeroReferencia = 0 });
                oFacturacion.Pedidos.Add(new enDatosFacturacionPedido() { NumeroPedido = 42327392, NumeroReferencia = 0 });
                oFacturacion.Pedidos.Add(new enDatosFacturacionPedido() { NumeroPedido = 42321254, NumeroReferencia = 0 });
                oFacturacion.Pedidos.Add(new enDatosFacturacionPedido() { NumeroPedido = 42321092, NumeroReferencia = 0 });
                oFacturacion.Pedidos.Add(new enDatosFacturacionPedido() { NumeroPedido = 42320742, NumeroReferencia = 0 });
                WebROS.Biz.brPedidos oBiz = new WebROS.Biz.brPedidos();
                string Resuesta = oBiz.GetDatosFacturacion(oFacturacion);
                MessageBox.Show(Resuesta);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion
    }
}