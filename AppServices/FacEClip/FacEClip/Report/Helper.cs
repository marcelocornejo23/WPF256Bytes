using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacEClip.Report
{
    public class Helper
    {
        #region GenQRBitmap
        public static System.Drawing.Bitmap GenQRBitmap(string QRText)
        {
            if (String.IsNullOrWhiteSpace(QRText)) QRText = "";
            QRCoder.QRCodeGenerator qrGenerator = new QRCoder.QRCodeGenerator();
            QRCoder.QRCodeData qrData = qrGenerator.CreateQrCode(QRText, QRCoder.QRCodeGenerator.ECCLevel.H);
            QRCoder.QRCode qrCode = new QRCoder.QRCode(qrData);
            System.Drawing.Bitmap qrBitmap = qrCode.GetGraphic(8, System.Drawing.Color.Black, System.Drawing.Color.White, false);
            return qrBitmap;
        }
        #endregion
    }
}
