using System;
using System.Numerics;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace RsaWinFormsDemo
{
    public partial class Form1 : Form
    {
        private RSA rsaCore;

        public Form1()
        {
            InitializeComponent();   // ВАЖЛИВО
            InitUI();
        }

        // UI елементи
        Button btnGen;
        Button btnDialog;
        Button btnEnc;
        Button btnDec;
        Button btnExample;

        TextBox txtInput;
        TextBox txtCipher;
        TextBox txtPubKey;
        TextBox txtPrivKey;
        TextBox txtLog;

        private void InitUI()
        {
            // Кнопки
            btnGen = new Button { Text = "Генерація ключів", Left = 10, Top = 10, Width = 150 };
            btnDialog = new Button { Text = "Діалог ключа", Left = 170, Top = 10, Width = 150 };
            btnEnc = new Button { Text = "Шифрування", Left = 330, Top = 10, Width = 120 };
            btnDec = new Button { Text = "Розшифрування", Left = 460, Top = 10, Width = 120 };
            btnExample = new Button { Text = "Перевірка RSA", Left = 590, Top = 10, Width = 150 };

            // Поля
            txtInput = new TextBox { Left = 10, Top = 50, Width = 760 };
            txtCipher = new TextBox { Left = 10, Top = 80, Width = 760 };
            txtPubKey = new TextBox { Left = 10, Top = 120, Width = 760, Height = 100, Multiline = true };
            txtPrivKey = new TextBox { Left = 10, Top = 230, Width = 760, Height = 100, Multiline = true };
            txtLog = new TextBox { Left = 10, Top = 340, Width = 760, Height = 200, Multiline = true, ScrollBars = ScrollBars.Vertical };

            Controls.AddRange(new Control[]
            {
                btnGen, btnDialog, btnEnc, btnDec, btnExample,
                txtInput, txtCipher, txtPubKey, txtPrivKey, txtLog
            });

            // Обробники
            btnGen.Click += GenerateKeys;
            btnDialog.Click += OpenDialog;
            btnEnc.Click += EncryptData;
            btnDec.Click += DecryptData;
            btnExample.Click += NumericExample;

            txtInput.Text = "Test message";
        }

        private void GenerateKeys(object s, EventArgs e)
        {
            rsaCore = RSA.Create(2048);
            txtPubKey.Text = ExportXml(rsaCore.ExportParameters(false));
            txtPrivKey.Text = ExportXml(rsaCore.ExportParameters(true));
            Log("Згенеровано ключі.");
        }

        private void OpenDialog(object s, EventArgs e)
        {
            var dlg = new PublicKeyDialog();
            dlg.SetKey(txtPubKey.Text);
            if (dlg.ShowDialog() == DialogResult.OK)
                txtPubKey.Text = dlg.GetKey();
        }

        private void EncryptData(object s, EventArgs e)
        {
            var rsa = RSA.Create();
            rsa.ImportParameters(ImportXml(txtPubKey.Text));

            byte[] data = Encoding.UTF8.GetBytes(txtInput.Text);
            byte[] enc = rsa.Encrypt(data, RSAEncryptionPadding.Pkcs1);

            txtCipher.Text = Convert.ToBase64String(enc);
            Log("Зашифровано.");
        }

        private void DecryptData(object s, EventArgs e)
        {
            byte[] enc = Convert.FromBase64String(txtCipher.Text);
            byte[] dec = rsaCore.Decrypt(enc, RSAEncryptionPadding.Pkcs1);
            txtInput.Text = Encoding.UTF8.GetString(dec);
            Log("Розшифровано.");
        }

        private void NumericExample(object s, EventArgs e)
        {
            BigInteger p = 61, q = 53;
            BigInteger n = p * q;
            BigInteger eVal = 17;
            BigInteger dVal = 413;
            BigInteger m = 65;

            var c = BigInteger.ModPow(m, eVal, n);
            var m2 = BigInteger.ModPow(c, dVal, n);

            Log($"Приклад RSA: m={m}, c={c}, m'={m2}");
        }

        void Log(string s) => txtLog.AppendText(s + "\r\n");

        // XML-подібні ф-ції
        string ExportXml(RSAParameters p)
        {
            string T(string n, byte[] v) =>
                v != null ? $"<{n}>{Convert.ToBase64String(v)}</{n}>\n" : "";

            return "<RSAKey>\n" +
                   T("Modulus", p.Modulus) +
                   T("Exponent", p.Exponent) +
                   T("P", p.P) +
                   T("Q", p.Q) +
                   T("DP", p.DP) +
                   T("DQ", p.DQ) +
                   T("InverseQ", p.InverseQ) +
                   T("D", p.D) +
                   "</RSAKey>";
        }

        RSAParameters ImportXml(string xml)
        {
            byte[] Get(string tag)
            {
                int i = xml.IndexOf("<" + tag + ">");
                if (i < 0) return null;
                i += tag.Length + 2;
                int j = xml.IndexOf("</" + tag + ">", i);
                if (j < 0) return null;
                return Convert.FromBase64String(xml.Substring(i, j - i));
            }

            return new RSAParameters
            {
                Modulus = Get("Modulus"),
                Exponent = Get("Exponent"),
                P = Get("P"),
                Q = Get("Q"),
                DP = Get("DP"),
                DQ = Get("DQ"),
                InverseQ = Get("InverseQ"),
                D = Get("D")
            };
        }
    }
}
