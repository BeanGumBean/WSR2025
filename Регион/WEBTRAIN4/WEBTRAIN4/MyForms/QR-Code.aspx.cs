using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DBLib;
using QRCoder;
using WEBTRAIN4.Manager;

namespace WEBTRAIN4.MyForms
{
    public partial class QR_Code : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ClassWorker myworker = SelectedWorker.worker;
            string vCard = $"BEGIN:VCARD\n" + $"VERSION:3.0\n" + $"N:{myworker.LastName} " + $"{myworker.FirstName}\n" + $"ORG:ГК Дороги России\n" + $"TITLE:{myworker.Post}\n" + $"TEL;WORK;VOICE:{myworker.Phone}\n" + $"TEL;CELL:{myworker.Phone}\n" + $"EMAIL;WORK;INTERNET:{myworker.Email}\n" + $"END:VCARD\n";
            using (QRCodeGenerator QRGen = new QRCodeGenerator())
            {
                using (QRCodeData QRData = QRGen.CreateQrCode(vCard, QRCodeGenerator.ECCLevel.Q))
                {
                    using (QRCoder.QRCode QrCode = new QRCoder.QRCode(QRData))
                    {
                        using (Bitmap qrBit = QrCode.GetGraphic(20))
                        {
                            using (MemoryStream stream = new MemoryStream())
                            {
                                qrBit.Save(stream, ImageFormat.Png);
                                byte[] bytes = stream.ToArray();
                                string base64 = Convert.ToBase64String(bytes);
                                QRCode.ImageUrl = "data: image/png;base64," + base64;
                            }
                        }
                    }
                }
            }
        }
    }
}