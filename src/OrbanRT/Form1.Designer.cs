namespace OrbanRT
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtIp = new System.Windows.Forms.TextBox();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.txtFile = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.logBox = new System.Windows.Forms.RichTextBox();
            this.timerMonitor = new System.Windows.Forms.Timer(this.components);
            this.lblAllarme = new System.Windows.Forms.Label();
            this.txtFallbackText = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtIp
            // 
            this.txtIp.AccessibleName = "";
            this.txtIp.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtIp.Location = new System.Drawing.Point(22, 39);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new System.Drawing.Size(108, 20);
            this.txtIp.TabIndex = 0;
            this.txtIp.Click += new System.EventHandler(this.btnStart_Click);
            this.txtIp.TextChanged += new System.EventHandler(this.txtIp_TextChanged);
            // 
            // txtPort
            // 
            this.txtPort.AccessibleName = "";
            this.txtPort.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtPort.Location = new System.Drawing.Point(142, 39);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(45, 20);
            this.txtPort.TabIndex = 1;
            this.txtPort.TextChanged += new System.EventHandler(this.txtPort_TextChanged);
            // 
            // txtFile
            // 
            this.txtFile.AccessibleName = "";
            this.txtFile.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtFile.Location = new System.Drawing.Point(22, 87);
            this.txtFile.Name = "txtFile";
            this.txtFile.Size = new System.Drawing.Size(140, 20);
            this.txtFile.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AccessibleName = "";
            this.label1.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Ip Orban";
            // 
            // label2
            // 
            this.label2.AccessibleName = "";
            this.label2.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(143, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Porta";
            // 
            // label3
            // 
            this.label3.AccessibleName = "";
            this.label3.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(22, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Percorso File TXT";
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(177, 87);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(75, 23);
            this.btnBrowse.TabIndex = 6;
            this.btnBrowse.Text = "Sfoglia";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(22, 164);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(106, 23);
            this.btnStart.TabIndex = 7;
            this.btnStart.Text = "Conneti e Avvia";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(146, 164);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(106, 23);
            this.btnStop.TabIndex = 8;
            this.btnStop.Text = "Disconnetti";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // logBox
            // 
            this.logBox.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.logBox.Location = new System.Drawing.Point(22, 193);
            this.logBox.Name = "logBox";
            this.logBox.ReadOnly = true;
            this.logBox.Size = new System.Drawing.Size(230, 232);
            this.logBox.TabIndex = 9;
            this.logBox.Text = "";
            // 
            // timerMonitor
            // 
            this.timerMonitor.Interval = 2000;
            this.timerMonitor.Tick += new System.EventHandler(this.timerMonitor_Tick);
            // 
            // lblAllarme
            // 
            this.lblAllarme.AutoSize = true;
            this.lblAllarme.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAllarme.ForeColor = System.Drawing.Color.Red;
            this.lblAllarme.Location = new System.Drawing.Point(15, 430);
            this.lblAllarme.Name = "lblAllarme";
            this.lblAllarme.Size = new System.Drawing.Size(243, 12);
            this.lblAllarme.TabIndex = 10;
            this.lblAllarme.Text = "ALERT - La regia non aggiorna il file da 5 minuti";
            this.lblAllarme.Visible = false;
            this.lblAllarme.Click += new System.EventHandler(this.lblAllarme_Click);
            // 
            // txtFallbackText
            // 
            this.txtFallbackText.Location = new System.Drawing.Point(22, 132);
            this.txtFallbackText.Name = "txtFallbackText";
            this.txtFallbackText.Size = new System.Drawing.Size(230, 20);
            this.txtFallbackText.TabIndex = 11;
            this.txtFallbackText.Text = "RT testo di fallback";
            // 
            // label4
            // 
            this.label4.AccessibleName = "";
            this.label4.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(22, 116);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Testo RT statico";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(277, 458);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtFallbackText);
            this.Controls.Add(this.lblAllarme);
            this.Controls.Add(this.logBox);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtFile);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.txtIp);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "OrbanRT+";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtIp;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.TextBox txtFile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.RichTextBox logBox;
        private System.Windows.Forms.Timer timerMonitor;
        private System.Windows.Forms.Label lblAllarme;
        private System.Windows.Forms.TextBox txtFallbackText;
        private System.Windows.Forms.Label label4;
    }
}

