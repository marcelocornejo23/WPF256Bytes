using ClienteWs.Models;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using WebROS.Models;
using WPF.MDI;

namespace ClienteWs
{
    public partial class ucPedido : UserControl
    {
        #region Variables
        private MdiChild mdiChild = new MdiChild();
        #endregion //Variables

        #region Constructor
        public ucPedido()
        {
            InitializeComponent();
        }
        #endregion //Constructor

        #region Eventos
        private void btnAddRenglon_Click(object sender, RoutedEventArgs e)
        {
            ucRenglon renglon = new ucRenglon();

            renglon.btnRemoveRenglon.Click += new RoutedEventHandler(btnRemoveRenglon_Click);
            this.mdiChild.Height += 70;
            this.Height += 70;
            spRenglones.Children.Add(renglon);
        }

        private void btnRemoveRenglon_Click(object sender, RoutedEventArgs e)
        {
            if (spRenglones.Children.Count > 1)
            {
                foreach (ucRenglon item in spRenglones.Children)
                {
                    if (!item.btnRemoveRenglon.IsFocused)
                    {
                        continue;
                    }

                    spRenglones.Children.Remove(item);
                    mdiChild.Height -= 70;
                    this.Height -= 70;

                    break;
                }
            }
        }

        private void SolicitarPedidoWeb(object sender, RoutedEventArgs e)
        {
            try
            {
                Models.SolicitudPedido oPedido = new Models.SolicitudPedido();
                oPedido.NumeroPedido = Convert.ToInt32(txtNroPedido.Text);
                oPedido.CodigoCliente = Convert.ToInt32(txtCodCliente.Text);
                oPedido.CodigoFacturacion = Convert.ToInt32(txtCodFacturacion.Text);
                oPedido.CodigoConvenio = txtCodConvenio.Text;
                oPedido.CriterioReposicion = txtCriterioRepos.Text;
                oPedido.TipoPedido = txtTipoPedido.Text;
                oPedido.TipoEnvio = Convert.ToInt32(txtTipoEnvio.Text);
                oPedido.Renglones = new Models.SolicitudPedidoRenglones();
                oPedido.Renglones.Renglon = new Models.SolicitudPedidoRenglon[spRenglones.Children.Count];

                int i = 0;

                foreach (ucRenglon item in spRenglones.Children)
                {
                    Models.SolicitudPedidoRenglon oRenglon = new Models.SolicitudPedidoRenglon();
                    oRenglon.NumeroRenglon = Convert.ToInt32(item.txtNroRenglon.Text);
                    oRenglon.Producto = new Models.SolicitudPedidoProducto();
                    oRenglon.Producto.Troquel = item.txtTroquel.Text;
                    oRenglon.Producto.CodigoBarras = item.txtCodBarras.Text;
                    oRenglon.Producto.CodigoAlfabeta = Convert.ToInt32(item.txtCodAlfabeta.Text);
                    oRenglon.Producto.PrecioPublico = Convert.ToDecimal(item.txtPVP.Text);
                    oRenglon.Producto.PrecioReferencia = Convert.ToDecimal(item.txtPReferencia.Text);
                    oRenglon.Cantidad = Convert.ToInt32(item.txtCantidad.Text);
                    oRenglon.Autorizacion = new Models.SolicitudPedidoAutorizacion();
                    oRenglon.Autorizacion.NumeroAutorizacion = item.txtNroAutorizacion.Text;
                    oRenglon.Autorizacion.RenglonAutorizacion = Convert.ToInt32(item.txtRenglonAutorizacion.Text);
                    oPedido.Renglones.Renglon[i++] = oRenglon;
                }

                string XmlRetVal = Helpers.SerializeObjectToCleanXML(oPedido); //SerializeXML(oPedido);
                File.WriteAllText("Pedido " + txtNroPedido.Text + ".xml", XmlRetVal, Encoding.UTF8);
                Process.Start("Pedido " + txtNroPedido.Text + ".xml");
                using (WsPedidos.WSPedidosClient ws = new WsPedidos.WSPedidosClient())
                {
                    ws.ClientCredentials.UserName.UserName = "igmR0sf4r";
                    ws.ClientCredentials.UserName.Password = "igmP4ssw0rd*963.";
                    var Response = ws.SolicitarPedido(XmlRetVal);
                    MessageBox.Show(Response);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void SolicitarPedidoDeb(object sender, RoutedEventArgs e)
        {
            try
            {
                WebROS.Models.enDocPedido oPedido = new WebROS.Models.enDocPedido();
                oPedido.NumeroPedido = Convert.ToInt32(txtNroPedido.Text);
                oPedido.CodigoCliente = Convert.ToInt32(txtCodCliente.Text);
                oPedido.CodigoFacturacion = Convert.ToInt32(txtCodFacturacion.Text);
                oPedido.CodigoConvenio = txtCodConvenio.Text;
                oPedido.CriterioReposicion = txtCriterioRepos.Text;
                oPedido.TipoPedido = txtTipoPedido.Text;
                oPedido.TipoEnvio = Convert.ToInt32(txtTipoEnvio.Text);
                int i = 0;
                foreach (ucRenglon item in spRenglones.Children)
                {
                    WebROS.Models.enPedidoRenglon oRenglon = new WebROS.Models.enPedidoRenglon();
                    oRenglon.NumeroRenglon = Convert.ToInt32(item.txtNroRenglon.Text);
                    oRenglon.Troquel = item.txtTroquel.Text;
                    oRenglon.CodigoBarras = item.txtCodBarras.Text;
                    oRenglon.CodigoAlfaBeta = Convert.ToInt32(item.txtCodAlfabeta.Text);
                    oRenglon.PrecioPublico = Convert.ToDecimal(item.txtPVP.Text);
                    oRenglon.PrecioReferencia = Convert.ToDecimal(item.txtPReferencia.Text);
                    oRenglon.CantidadPedida = Convert.ToInt32(item.txtCantidad.Text);
                    oRenglon.AutorizacionNumero = item.txtNroAutorizacion.Text;
                    oRenglon.AutorizacionNumeroRenglon = Convert.ToInt32(item.txtRenglonAutorizacion.Text);
                    oPedido.Renglones.Add(oRenglon);
                }
                WebROS.Biz.brPedidos oBiz = new WebROS.Biz.brPedidos();
                oBiz.UpdSolicitarPedidos(oPedido);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion 
    }
}