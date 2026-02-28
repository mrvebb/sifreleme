using System;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace ClassicalCipherMailApp;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();

        cmbMethod.Items.AddRange(new[]
        {
            "Kaydırmalı",
            "Doğrusal",
            "Yer Değiştirme",
            "Sayı Anahtarlı",
            "Permütasyon",
            "Rota",
            "Zigzag"
        });

        cmbMethod.SelectedIndex = 0;
        UpdateKeyLabels();
        
        // Gmail için bilgilendirme
        lblInfo.Text = "Gmail için: Uygulama Şifresi kullanın (google.com/apppasswords)";
        lblInfo.Location = new System.Drawing.Point(6, 6);
        lblInfo.Size = new System.Drawing.Size(328, 30);
    }

    private void UpdateKeyLabels()
    {
        string method = cmbMethod.SelectedItem?.ToString() ?? "";
        
        switch (method)
        {
            case "Kaydırmalı":
                lblKey1.Text = "Kaydırma Miktarı:";
                lblKey2.Visible = false;
                txtKey2.Visible = false;
                break;
            case "Doğrusal":
                lblKey1.Text = "a (Aralarında Asal):";
                lblKey2.Text = "b:";
                lblKey2.Visible = true;
                txtKey2.Visible = true;
                break;
            case "Yer Değiştirme":
                lblKey1.Text = "Permütasyon Alfabesi:";
                lblKey2.Visible = false;
                txtKey2.Visible = false;
                break;
            case "Sayı Anahtarlı":
                lblKey1.Text = "Sayı Anahtarı:";
                lblKey2.Visible = false;
                txtKey2.Visible = false;
                break;
            case "Permütasyon":
                lblKey1.Text = "Permütasyon (örn: 3,1,2):";
                lblKey2.Visible = false;
                txtKey2.Visible = false;
                break;
            case "Rota":
                lblKey1.Text = "Sütun Sayısı:";
                lblKey2.Visible = false;
                txtKey2.Visible = false;
                break;
            case "Zigzag":
                lblKey1.Text = "Ray Sayısı:";
                lblKey2.Visible = false;
                txtKey2.Visible = false;
                break;
        }
    }

    private void cmbMethod_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateKeyLabels();
    }

    private ICipher CreateCipherFromUI()
    {
        string method = cmbMethod.SelectedItem?.ToString() ?? "";
        string k1 = txtKey1.Text;
        string k2 = txtKey2.Text;

        try
        {
            switch (method)
            {
                case "Kaydırmalı":
                    if (!int.TryParse(k1, out int shift))
                        throw new ArgumentException("Kaydırma miktarı sayı olmalıdır.");
                    return new ShiftCipher(shift);

                case "Doğrusal":
                    if (!int.TryParse(k1, out int a))
                        throw new ArgumentException("a sayı olmalıdır.");
                    if (!int.TryParse(k2, out int b))
                        throw new ArgumentException("b sayı olmalıdır.");
                    return new AffineCipher(a, b);

                case "Yer Değiştirme":
                    if (string.IsNullOrWhiteSpace(k1))
                        throw new ArgumentException("Permütasyon alfabesi girilmelidir.");
                    return new SubstitutionCipher(k1);

                case "Sayı Anahtarlı":
                    if (string.IsNullOrWhiteSpace(k1))
                        throw new ArgumentException("Sayı anahtarı girilmelidir.");
                    return new NumberKeyCipher(k1);

                case "Permütasyon":
                    if (string.IsNullOrWhiteSpace(k1))
                        throw new ArgumentException("Permütasyon girilmelidir.");
                    return new PermutationCipher(k1);

                case "Rota":
                    if (!int.TryParse(k1, out int cols))
                        throw new ArgumentException("Sütun sayısı sayı olmalıdır.");
                    return new RouteCipher(cols);

                case "Zigzag":
                    if (!int.TryParse(k1, out int rails))
                        throw new ArgumentException("Ray sayısı sayı olmalıdır.");
                    return new ZigZagCipher(rails);

                default:
                    throw new InvalidOperationException("Bilinmeyen yöntem.");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Anahtar hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return null;
        }
    }

    private void btnEncrypt_Click(object sender, EventArgs e)
    {
        var cipher = CreateCipherFromUI();
        if (cipher == null) return;

        string input = txtInput.Text;
        if (string.IsNullOrWhiteSpace(input))
        {
            MessageBox.Show("Lütfen şifrelenecek metni girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string encrypted = cipher.Encrypt(input);
            txtOutput.Text = encrypted;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Şifreleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDecrypt_Click(object sender, EventArgs e)
    {
        var cipher = CreateCipherFromUI();
        if (cipher == null) return;

        string input = txtInput.Text;
        if (string.IsNullOrWhiteSpace(input))
        {
            MessageBox.Show("Lütfen çözülecek metni girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string decrypted = cipher.Decrypt(input);
            txtOutput.Text = decrypted;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Çözme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSendEmail_Click(object sender, EventArgs e)
    {
        // KURAL: E-postada sadece şifreli metin olacak
        string cipherText = txtOutput.Text;
        if (string.IsNullOrWhiteSpace(cipherText))
        {
            MessageBox.Show("Önce şifreli metni üretin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string smtpServer = txtSmtpServer.Text;
            if (string.IsNullOrWhiteSpace(smtpServer))
            {
                MessageBox.Show("SMTP sunucu adresi girilmelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSmtpPort.Text, out int port))
            {
                MessageBox.Show("SMTP port sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string from = txtEmailFrom.Text;
            string password = txtPassword.Text;
            string to = txtEmailTo.Text;

            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
            {
                MessageBox.Show("Gönderen ve alıcı e-posta adresleri girilmelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var msg = new MailMessage(from, to);
            msg.Subject = "Sifreli Mesaj";    // Yöntem, anahtar vb. YOK
            msg.Body = cipherText;            // Sadece şifreli metin
            msg.IsBodyHtml = false;

            var client = new SmtpClient(smtpServer, port)
            {
                Credentials = new NetworkCredential(from, password),
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Timeout = 10000
            };

            // Gmail için özel ayarlar
            if (smtpServer.Contains("gmail.com"))
            {
                client.Port = 587;
            }

            client.Send(msg);
            MessageBox.Show("E-posta başarıyla gönderildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (System.Net.Mail.SmtpException smtpEx)
        {
            string errorMsg = "E-posta gönderilemedi: " + smtpEx.Message;
            
            if (smtpEx.Message.Contains("Authentication Required") || smtpEx.Message.Contains("5.7.0"))
            {
                errorMsg += "\n\nGmail kullanıyorsanız:\n" +
                           "1. Google Hesabınızda 2 Adımlı Doğrulamayı açın\n" +
                           "2. 'Uygulama Şifreleri' bölümünden yeni bir şifre oluşturun\n" +
                           "3. Oluşturulan 16 haneli şifreyi buraya girin\n\n" +
                           "Diğer e-posta sağlayıcıları için SMTP ayarlarınızı kontrol edin.";
            }
            
            MessageBox.Show(errorMsg, "E-posta Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show("E-posta gönderilemedi: " + ex.Message + 
                          "\n\nNot: Gmail için 'Uygulama Şifresi' kullanmanız gerekmektedir.", 
                          "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
