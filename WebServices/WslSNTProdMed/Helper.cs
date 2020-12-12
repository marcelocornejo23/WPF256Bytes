using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Web.Services3;
using Microsoft.Web.Services3.Design;
using System.Xml;

namespace WslSNTProdMed.Helpers
{
    #region UserNameTokenPolicy
    public class UsernameTokenPolicy : Policy
    {
        public UsernameTokenPolicy()
        {
            this.Assertions.Add(new RequireActionHeaderAssertion());
            this.Assertions.Add(new UsernameOverTransportAssertion());
            this.Assertions.Add(new RemoveTimeStampAssertion());
        }
    }
    #endregion

    #region RemoveTimeStampAssertion
    public class RemoveTimeStampAssertion : PolicyAssertion
    {
        public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
        {
            return null;
        }

        public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
        {
            return new RemoveTimeStampSoapFilter();
        }

        public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
        {
            return null;
        }

        public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
        {
            return null;
        }
    }
    #endregion

    #region RemoveTimeStampSoapFilter
    public class RemoveTimeStampSoapFilter : SoapFilter
    {
        public override SoapFilterResult ProcessMessage(SoapEnvelope envelope)
        {
            #region Eliminación del nodo <wsu:Timestamp>
            // Había que sacarlo para que funcion en .NET
            XmlNodeList list = envelope.Header.GetElementsByTagName("wsu:Timestamp");
            if (list.Count == 1)
            {
                XmlNode node = list[0];
                node.ParentNode.RemoveChild(node);
            }
            #endregion //Eliminación del nodo <wsu:Timestamp>

            #region Agregado 10/08/16 a partir de observación (Mail) de Cristian Aballay <caballay@bdev.com.ar>
            list = envelope.Header.GetElementsByTagName("wsu:Created");
            if (list.Count == 1)
            {
                XmlNode node = list[0];
                node.ParentNode.RemoveChild(node);
            }

            list = envelope.Header.GetElementsByTagName("wsse:Nonce");
            if (list.Count == 1)
            {
                XmlNode node = list[0];
                node.ParentNode.RemoveChild(node);
            }
            #endregion //Agregado 10/08/16 a partir de observación (Mail) de Cristian Aballay <caballay@bdev.com.ar>

            return SoapFilterResult.Continue;
        }
    }
    #endregion
}
