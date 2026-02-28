namespace ClassicalCipherMailApp;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.lblInput = new System.Windows.Forms.Label();
        this.txtInput = new System.Windows.Forms.TextBox();
        this.lblOutput = new System.Windows.Forms.Label();
        this.txtOutput = new System.Windows.Forms.TextBox();
        this.lblMethod = new System.Windows.Forms.Label();
        this.cmbMethod = new System.Windows.Forms.ComboBox();
        this.lblKey1 = new System.Windows.Forms.Label();
        this.txtKey1 = new System.Windows.Forms.TextBox();
        this.lblKey2 = new System.Windows.Forms.Label();
        this.txtKey2 = new System.Windows.Forms.TextBox();
        this.btnEncrypt = new System.Windows.Forms.Button();
        this.btnDecrypt = new System.Windows.Forms.Button();
        this.grpEmail = new System.Windows.Forms.GroupBox();
        this.lblSmtpServer = new System.Windows.Forms.Label();
        this.txtSmtpServer = new System.Windows.Forms.TextBox();
        this.lblSmtpPort = new System.Windows.Forms.Label();
        this.txtSmtpPort = new System.Windows.Forms.TextBox();
        this.lblEmailFrom = new System.Windows.Forms.Label();
        this.txtEmailFrom = new System.Windows.Forms.TextBox();
        this.lblPassword = new System.Windows.Forms.Label();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.lblEmailTo = new System.Windows.Forms.Label();
        this.txtEmailTo = new System.Windows.Forms.TextBox();
        this.btnSendEmail = new System.Windows.Forms.Button();
        this.lblInfo = new System.Windows.Forms.Label();
        this.grpEmail.SuspendLayout();
        this.SuspendLayout();
        // 
        // lblInput
        // 
        this.lblInput.AutoSize = true;
        this.lblInput.Location = new System.Drawing.Point(12, 15);
        this.lblInput.Name = "lblInput";
        this.lblInput.Size = new System.Drawing.Size(89, 15);
        this.lblInput.TabIndex = 0;
        this.lblInput.Text = "Metin Girişi:";
        // 
        // txtInput
        // 
        this.txtInput.Location = new System.Drawing.Point(12, 33);
        this.txtInput.Multiline = true;
        this.txtInput.Name = "txtInput";
        this.txtInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtInput.Size = new System.Drawing.Size(560, 100);
        this.txtInput.TabIndex = 1;
        // 
        // lblOutput
        // 
        this.lblOutput.AutoSize = true;
        this.lblOutput.Location = new System.Drawing.Point(12, 145);
        this.lblOutput.Name = "lblOutput";
        this.lblOutput.Size = new System.Drawing.Size(50, 15);
        this.lblOutput.TabIndex = 2;
        this.lblOutput.Text = "Çıktı:";
        // 
        // txtOutput
        // 
        this.txtOutput.Location = new System.Drawing.Point(12, 163);
        this.txtOutput.Multiline = true;
        this.txtOutput.Name = "txtOutput";
        this.txtOutput.ReadOnly = true;
        this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtOutput.Size = new System.Drawing.Size(560, 100);
        this.txtOutput.TabIndex = 3;
        // 
        // lblMethod
        // 
        this.lblMethod.AutoSize = true;
        this.lblMethod.Location = new System.Drawing.Point(12, 275);
        this.lblMethod.Name = "lblMethod";
        this.lblMethod.Size = new System.Drawing.Size(99, 15);
        this.lblMethod.TabIndex = 4;
        this.lblMethod.Text = "Şifreleme Yöntemi:";
        // 
        // cmbMethod
        // 
        this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbMethod.FormattingEnabled = true;
        this.cmbMethod.Location = new System.Drawing.Point(12, 293);
        this.cmbMethod.Name = "cmbMethod";
        this.cmbMethod.Size = new System.Drawing.Size(200, 23);
        this.cmbMethod.TabIndex = 5;
        this.cmbMethod.SelectedIndexChanged += new System.EventHandler(this.cmbMethod_SelectedIndexChanged);
        // 
        // lblKey1
        // 
        this.lblKey1.AutoSize = true;
        this.lblKey1.Location = new System.Drawing.Point(12, 325);
        this.lblKey1.Name = "lblKey1";
        this.lblKey1.Size = new System.Drawing.Size(48, 15);
        this.lblKey1.TabIndex = 6;
        this.lblKey1.Text = "Anahtar:";
        // 
        // txtKey1
        // 
        this.txtKey1.Location = new System.Drawing.Point(12, 343);
        this.txtKey1.Name = "txtKey1";
        this.txtKey1.Size = new System.Drawing.Size(200, 23);
        this.txtKey1.TabIndex = 7;
        // 
        // lblKey2
        // 
        this.lblKey2.AutoSize = true;
        this.lblKey2.Location = new System.Drawing.Point(230, 325);
        this.lblKey2.Name = "lblKey2";
        this.lblKey2.Size = new System.Drawing.Size(54, 15);
        this.lblKey2.TabIndex = 8;
        this.lblKey2.Text = "Anahtar 2:";
        // 
        // txtKey2
        // 
        this.txtKey2.Location = new System.Drawing.Point(230, 343);
        this.txtKey2.Name = "txtKey2";
        this.txtKey2.Size = new System.Drawing.Size(200, 23);
        this.txtKey2.TabIndex = 9;
        // 
        // btnEncrypt
        // 
        this.btnEncrypt.Location = new System.Drawing.Point(12, 380);
        this.btnEncrypt.Name = "btnEncrypt";
        this.btnEncrypt.Size = new System.Drawing.Size(100, 35);
        this.btnEncrypt.TabIndex = 10;
        this.btnEncrypt.Text = "Şifrele";
        this.btnEncrypt.UseVisualStyleBackColor = true;
        this.btnEncrypt.Click += new System.EventHandler(this.btnEncrypt_Click);
        // 
        // btnDecrypt
        // 
        this.btnDecrypt.Location = new System.Drawing.Point(130, 380);
        this.btnDecrypt.Name = "btnDecrypt";
        this.btnDecrypt.Size = new System.Drawing.Size(100, 35);
        this.btnDecrypt.TabIndex = 11;
        this.btnDecrypt.Text = "Çöz";
        this.btnDecrypt.Click += new System.EventHandler(this.btnDecrypt_Click);
        // 
        // grpEmail
        // 
        this.grpEmail.Controls.Add(this.lblInfo);
        this.grpEmail.Controls.Add(this.btnSendEmail);
        this.grpEmail.Controls.Add(this.txtEmailTo);
        this.grpEmail.Controls.Add(this.lblEmailTo);
        this.grpEmail.Controls.Add(this.txtPassword);
        this.grpEmail.Controls.Add(this.lblPassword);
        this.grpEmail.Controls.Add(this.txtEmailFrom);
        this.grpEmail.Controls.Add(this.lblEmailFrom);
        this.grpEmail.Controls.Add(this.txtSmtpPort);
        this.grpEmail.Controls.Add(this.lblSmtpPort);
        this.grpEmail.Controls.Add(this.txtSmtpServer);
        this.grpEmail.Controls.Add(this.lblSmtpServer);
        this.grpEmail.Location = new System.Drawing.Point(450, 275);
        this.grpEmail.Name = "grpEmail";
        this.grpEmail.Size = new System.Drawing.Size(340, 200);
        this.grpEmail.TabIndex = 12;
        this.grpEmail.TabStop = false;
        this.grpEmail.Text = "E-posta Gönder";
        // 
        // lblSmtpServer
        // 
        this.lblSmtpServer.AutoSize = true;
        this.lblSmtpServer.Location = new System.Drawing.Point(6, 40);
        this.lblSmtpServer.Name = "lblSmtpServer";
        this.lblSmtpServer.Size = new System.Drawing.Size(79, 15);
        this.lblSmtpServer.TabIndex = 0;
        this.lblSmtpServer.Text = "SMTP Sunucu:";
        // 
        // txtSmtpServer
        // 
        this.txtSmtpServer.Location = new System.Drawing.Point(6, 58);
        this.txtSmtpServer.Name = "txtSmtpServer";
        this.txtSmtpServer.Size = new System.Drawing.Size(150, 23);
        this.txtSmtpServer.TabIndex = 1;
        this.txtSmtpServer.Text = "smtp.gmail.com";
        // 
        // lblSmtpPort
        // 
        this.lblSmtpPort.AutoSize = true;
        this.lblSmtpPort.Location = new System.Drawing.Point(162, 40);
        this.lblSmtpPort.Name = "lblSmtpPort";
        this.lblSmtpPort.Size = new System.Drawing.Size(32, 15);
        this.lblSmtpPort.TabIndex = 2;
        this.lblSmtpPort.Text = "Port:";
        // 
        // txtSmtpPort
        // 
        this.txtSmtpPort.Location = new System.Drawing.Point(162, 58);
        this.txtSmtpPort.Name = "txtSmtpPort";
        this.txtSmtpPort.Size = new System.Drawing.Size(60, 23);
        this.txtSmtpPort.TabIndex = 3;
        this.txtSmtpPort.Text = "587";
        // 
        // lblEmailFrom
        // 
        this.lblEmailFrom.AutoSize = true;
        this.lblEmailFrom.Location = new System.Drawing.Point(6, 88);
        this.lblEmailFrom.Name = "lblEmailFrom";
        this.lblEmailFrom.Size = new System.Drawing.Size(40, 15);
        this.lblEmailFrom.TabIndex = 4;
        this.lblEmailFrom.Text = "Gönderen:";
        // 
        // txtEmailFrom
        // 
        this.txtEmailFrom.Location = new System.Drawing.Point(6, 106);
        this.txtEmailFrom.Name = "txtEmailFrom";
        this.txtEmailFrom.Size = new System.Drawing.Size(216, 23);
        this.txtEmailFrom.TabIndex = 5;
        // 
        // lblPassword
        // 
        this.lblPassword.AutoSize = true;
        this.lblPassword.Location = new System.Drawing.Point(6, 136);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new System.Drawing.Size(33, 15);
        this.lblPassword.TabIndex = 6;
        this.lblPassword.Text = "Şifre:";
        // 
        // txtPassword
        // 
        this.txtPassword.Location = new System.Drawing.Point(6, 154);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PasswordChar = '*';
        this.txtPassword.Size = new System.Drawing.Size(216, 23);
        this.txtPassword.TabIndex = 7;
        // 
        // lblEmailTo
        // 
        this.lblEmailTo.AutoSize = true;
        this.lblEmailTo.Location = new System.Drawing.Point(228, 88);
        this.lblEmailTo.Name = "lblEmailTo";
        this.lblEmailTo.Size = new System.Drawing.Size(40, 15);
        this.lblEmailTo.TabIndex = 8;
        this.lblEmailTo.Text = "Alıcı:";
        // 
        // txtEmailTo
        // 
        this.txtEmailTo.Location = new System.Drawing.Point(228, 106);
        this.txtEmailTo.Name = "txtEmailTo";
        this.txtEmailTo.Size = new System.Drawing.Size(106, 23);
        this.txtEmailTo.TabIndex = 9;
        // 
        // btnSendEmail
        // 
        this.btnSendEmail.Location = new System.Drawing.Point(6, 183);
        this.btnSendEmail.Name = "btnSendEmail";
        this.btnSendEmail.Size = new System.Drawing.Size(328, 30);
        this.btnSendEmail.TabIndex = 10;
        this.btnSendEmail.Text = "E-posta Gönder";
        this.btnSendEmail.UseVisualStyleBackColor = true;
        this.btnSendEmail.Click += new System.EventHandler(this.btnSendEmail_Click);
        // 
        // lblInfo
        // 
        this.lblInfo.AutoSize = true;
        this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Italic);
        this.lblInfo.ForeColor = System.Drawing.Color.DarkBlue;
        this.lblInfo.Location = new System.Drawing.Point(6, 22);
        this.lblInfo.Name = "lblInfo";
        this.lblInfo.Size = new System.Drawing.Size(0, 12);
        this.lblInfo.TabIndex = 11;
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 485);
        this.Controls.Add(this.grpEmail);
        this.Controls.Add(this.btnDecrypt);
        this.Controls.Add(this.btnEncrypt);
        this.Controls.Add(this.txtKey2);
        this.Controls.Add(this.lblKey2);
        this.Controls.Add(this.txtKey1);
        this.Controls.Add(this.lblKey1);
        this.Controls.Add(this.cmbMethod);
        this.Controls.Add(this.lblMethod);
        this.Controls.Add(this.txtOutput);
        this.Controls.Add(this.lblOutput);
        this.Controls.Add(this.txtInput);
        this.Controls.Add(this.lblInput);
        this.Name = "Form1";
        this.Text = "Klasik Şifreleme ve E-posta Uygulaması";
        this.grpEmail.ResumeLayout(false);
        this.grpEmail.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label lblInput;
    private System.Windows.Forms.TextBox txtInput;
    private System.Windows.Forms.Label lblOutput;
    private System.Windows.Forms.TextBox txtOutput;
    private System.Windows.Forms.Label lblMethod;
    private System.Windows.Forms.ComboBox cmbMethod;
    private System.Windows.Forms.Label lblKey1;
    private System.Windows.Forms.TextBox txtKey1;
    private System.Windows.Forms.Label lblKey2;
    private System.Windows.Forms.TextBox txtKey2;
    private System.Windows.Forms.Button btnEncrypt;
    private System.Windows.Forms.Button btnDecrypt;
    private System.Windows.Forms.GroupBox grpEmail;
    private System.Windows.Forms.Label lblSmtpServer;
    private System.Windows.Forms.TextBox txtSmtpServer;
    private System.Windows.Forms.Label lblSmtpPort;
    private System.Windows.Forms.TextBox txtSmtpPort;
    private System.Windows.Forms.Label lblEmailFrom;
    private System.Windows.Forms.TextBox txtEmailFrom;
    private System.Windows.Forms.Label lblPassword;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Label lblEmailTo;
    private System.Windows.Forms.TextBox txtEmailTo;
    private System.Windows.Forms.Button btnSendEmail;
    private System.Windows.Forms.Label lblInfo;
}
