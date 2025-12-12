using System;
using System.Windows.Forms;
using System.Security.Cryptography;


namespace RsaWinFormsDemo
{
    public class PublicKeyDialog : Form
    {
        TextBox box;
        Button ok;
        Button cancel;
        Button generate;

        public PublicKeyDialog()
        {
            Text = "Вікно публічного ключа";
            Width = 600;
            Height = 300;

            box = new TextBox() { Left = 10, Top = 10, Width = 560, Height = 180, Multiline = true };
            generate = new Button() { Text = "Згенерувати 1024-біт", Left = 10, Top = 200, Width = 180 };
            ok = new Button() { Text = "OK", Left = 400, Top = 200, Width = 80 };
            cancel = new Button() { Text = "Cancel", Left = 490, Top = 200, Width = 80 };

            generate.Click += (s, e) =>
            {
                using (var r = RSA.Create(1024))
                {
                    var xml = "<PublicPreview>\n" +
                              Convert.ToBase64String(r.ExportParameters(false).Modulus) +
                              "\n</PublicPreview>";
                    box.Text = xml;
                }
            };

            ok.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { box, generate, ok, cancel });
        }

        public void SetKey(string xml) => box.Text = xml;
        public string GetKey() => box.Text;
    }
}
