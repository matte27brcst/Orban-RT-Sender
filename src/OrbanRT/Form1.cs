using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrbanRT
{
    public partial class Form1 : Form
    {
        private string configFile;
        private string lastContent = "";
        private bool fallbackSent = false; // Traccia se abbiamo già inviato il testo statico

        public Form1()
        {
            InitializeComponent();
            configFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "orbanRT-config.ini");

            // Collega gli eventi al form
            this.Shown += Form1_Shown;
            this.FormClosing += Form1_FormClosing;
        }

        private void AddLog(string msg, Color color)
        {
            if (logBox.InvokeRequired)
            {
                logBox.Invoke(new Action(() => AddLog(msg, color)));
                return;
            }

            if (logBox.Lines.Length > 150) logBox.Clear();

            logBox.SelectionStart = logBox.TextLength;
            logBox.SelectionColor = Color.Gray;
            logBox.AppendText($"[{DateTime.Now:HH:mm:ss}] ");
            logBox.SelectionColor = color;
            logBox.AppendText(msg + "\n");
            logBox.ScrollToCaret();
        }

        private void LoadIni()
        {
            try
            {
                string currentDir = AppDomain.CurrentDomain.BaseDirectory;
                string configFile = Path.Combine(currentDir, "orbanRT-config.ini");

                if (File.Exists(configFile))
                {
                    string[] righe = File.ReadAllLines(configFile);

                    foreach (string riga in righe)
                    {
                        // Controlla come inizia la riga e assegna il valore al campo corretto
                        if (riga.StartsWith("IP="))
                        {
                            txtIp.Text = riga.Substring(3); // Prende tutto quello che c'è dopo "IP="
                        }
                        else if (riga.StartsWith("Port="))
                        {
                            txtPort.Text = riga.Substring(5); // Prende tutto quello che c'è dopo "Port="
                        }
                        else if (riga.StartsWith("File="))
                        {
                            txtFile.Text = riga.Substring(5); // Prende tutto quello che c'è dopo "File="
                        }
                        else if (riga.StartsWith("Fallback="))
                        {
                            txtFallbackText.Text = riga.Substring(9); // <-- LA NUOVA LETTURA AGGIUNTA
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AddLog("ERRORE nel caricamento INI: " + ex.Message, Color.Red);
            }
        }

        private void SaveIni()
        {
            try
            {
                string currentDir = AppDomain.CurrentDomain.BaseDirectory;
                string configFile = Path.Combine(currentDir, "orbanRT-config.ini");

                // Prepariamo le righe da scrivere nel file
                List<string> righe = new List<string>
        {
            "IP=" + txtIp.Text,
            "Port=" + txtPort.Text,
            "File=" + txtFile.Text,
            "Fallback=" + txtFallbackText.Text // <-- LA NUOVA RIGA AGGIUNTA
        };

                // Scrive tutto nel file INI sovrascrivendolo in modo sicuro
                File.WriteAllLines(configFile, righe, System.Text.Encoding.UTF8);
            }
            catch (Exception ex)
            {
                AddLog("ERRORE nel salvataggio INI: " + ex.Message, Color.Red);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            SaveIni();
            if (string.IsNullOrWhiteSpace(txtIp.Text) || string.IsNullOrWhiteSpace(txtPort.Text) || string.IsNullOrWhiteSpace(txtFile.Text))
            {
                AddLog("ERRORE: Parametri incompleti!", Color.Red);
                return;
            }

            if (!System.Net.IPAddress.TryParse(txtIp.Text, out _))
            {
                AddLog("ERRORE: Inserisci un indirizzo IPv4 valido!", Color.Red);
                return;
            }

            // Niente più connessioni lunghe: avvia semplicemente il monitoraggio!
            lastContent = ""; // Reset per forzare il primo invio
            timerMonitor.Start();

            btnStart.Enabled = false;
            btnStop.Enabled = true;
            btnStart.BackColor = Color.LightGreen;
            AddLog("Servizio di monitoraggio AVVIATO.", Color.Lime);
        }

       

        // 2. Il bottone fisico ora si limita a richiamare il metodo sicuro
        private void btnStop_Click(object sender, EventArgs e)
        {
            timerMonitor.Stop();

            btnStart.Enabled = true;
            btnStop.Enabled = false;
            btnStart.BackColor = Color.LightGray;
            AddLog("Servizio interrotto.", Color.Yellow);
        }

        private async void timerMonitor_Tick(object sender, EventArgs e)
        {
            bool isInactive = false;

            // --- 1. CONTROLLO TIMEOUT DELLA REGIA (5 MINUTI) ---
            try
            {
                if (File.Exists(txtFile.Text))
                {
                    DateTime ultimaModifica = File.GetLastWriteTime(txtFile.Text);
                    TimeSpan inattivita = DateTime.Now - ultimaModifica;

                    if (inattivita.TotalMinutes >= 5)
                    {
                        isInactive = true; // Attiva lo stato di inattività

                        if (lblAllarme != null && !lblAllarme.Visible)
                        {
                            lblAllarme.Visible = true;
                            AddLog("ALLARME: Il file TXT non viene aggiornato da 5 minuti!", Color.Orange);
                        }

                        // NUOVO: Invio del testo statico di Fallback (solo una volta all'inizio dell'allarme)
                        if (!fallbackSent && !string.IsNullOrWhiteSpace(txtFallbackText.Text))
                        {
                            string fallbackText = txtFallbackText.Text.Trim();
                            bool sendFallbackSuccess = false;

                            await Task.Run(() =>
                            {
                                try
                                {
                                    using (var tempClient = new System.Net.Sockets.TcpClient())
                                    {
                                        var task = tempClient.ConnectAsync(txtIp.Text, int.Parse(txtPort.Text));
                                        if (task.Wait(2000))
                                        {
                                            using (var stream = tempClient.GetStream())
                                            using (var writer = new StreamWriter(stream))
                                            {
                                                writer.AutoFlush = true;
                                                writer.WriteLine("RT=" + fallbackText);
                                                writer.WriteLine("QUIT");
                                            }
                                            sendFallbackSuccess = true;
                                        }
                                    }
                                }
                                catch { }
                            });

                            if (sendFallbackSuccess)
                            {
                                fallbackSent = true; // Blocca invii ripetuti
                                lastContent = "";    // Forziamo il reset così quando la regia riparte reinvierà subito il brano corretto
                                AddLog("Inviato testo statico di Fallback: " + fallbackText, Color.Yellow);
                            }
                            else
                            {
                                AddLog("ERRORE: Impossibile inviare il testo di Fallback.", Color.Red);
                            }
                        }
                    }
                    else
                    {
                        // Se la regia torna a scrivere, nascondiamo l'allarme e resettiamo l'interruttore
                        if (lblAllarme != null && lblAllarme.Visible)
                        {
                            lblAllarme.Visible = false;
                            fallbackSent = false; // Pronto per un futuro allarme
                            AddLog("Allarme rientrato: la regia ha ripreso ad aggiornare il file.", Color.Lime);
                        }
                    }
                }
            }
            catch { }

            // Se la regia è bloccata, interrompiamo qui il metodo (non andiamo a leggere il vecchio titolo)
            if (isInactive) return;


            // --- 2. LETTURA ANTIPROIETTILE (Se la regia funziona normalmente) ---
            string currentContent = "";
            try
            {
                using (var fs = new FileStream(txtFile.Text, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var sr = new StreamReader(fs, System.Text.Encoding.Default))
                {
                    currentContent = sr.ReadToEnd();
                }
            }
            catch
            {
                return;
            }

            // --- 3. CONTROLLO TESTO E INVIO "HIT & RUN" REGOLARE ---
            if (!string.IsNullOrWhiteSpace(currentContent) && currentContent.Trim() != lastContent)
            {
                string text = currentContent.Trim();
                bool sendSuccess = false;

                await Task.Run(() =>
                {
                    try
                    {
                        using (var tempClient = new System.Net.Sockets.TcpClient())
                        {
                            var task = tempClient.ConnectAsync(txtIp.Text, int.Parse(txtPort.Text));
                            if (task.Wait(2000))
                            {
                                using (var stream = tempClient.GetStream())
                                using (var writer = new StreamWriter(stream))
                                {
                                    writer.AutoFlush = true;
                                    writer.WriteLine("RT=" + text);
                                    writer.WriteLine("QUIT");
                                }
                                sendSuccess = true;
                            }
                        }
                    }
                    catch { }
                });

                // --- 4. AGGIORNAMENTO LOG ---
                if (sendSuccess)
                {
                    lastContent = text;
                    AddLog("Inviato: " + text, Color.Lime);
                }
                else
                {
                    AddLog("ERRORE: Impossibile inviare. Orban irraggiungibile.", Color.Red);
                }
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fd = new OpenFileDialog())
            {
                if (fd.ShowDialog() == DialogResult.OK) txtFile.Text = fd.FileName;
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            LoadIni();
            AddLog("Software pronto.", Color.Yellow);
            if (!string.IsNullOrWhiteSpace(txtIp.Text) && !string.IsNullOrWhiteSpace(txtFile.Text))
            {
                btnStart_Click(null, null); // Avvio automatico
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerMonitor.Stop();
            SaveIni();
        }

        private void txtIp_TextChanged(object sender, EventArgs e)
        {
            // Rimuove all'istante qualsiasi carattere che non sia un numero o un punto
            string testoFiltrato = "";
            foreach (char c in txtIp.Text)
            {
                if (char.IsDigit(c) || c == '.')
                {
                    testoFiltrato += c;
                }
            }

            if (txtIp.Text != testoFiltrato)
            {
                int posizioneCursore = txtIp.SelectionStart;
                txtIp.Text = testoFiltrato;
                // Riposiziona il cursore correttamente per non farlo saltare all'inizio
                txtIp.SelectionStart = Math.Max(0, posizioneCursore - 1);
            }
        }

        private void txtPort_TextChanged(object sender, EventArgs e)
        {
            // Rimuove all'istante qualsiasi carattere che non sia un numero
            string testoFiltrato = "";
            foreach (char c in txtPort.Text)
            {
                if (char.IsDigit(c))
                {
                    testoFiltrato += c;
                }
            }

            if (txtPort.Text != testoFiltrato)
            {
                int posizioneCursore = txtPort.SelectionStart;
                txtPort.Text = testoFiltrato;
                txtPort.SelectionStart = Math.Max(0, posizioneCursore - 1);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    

      // Blocca tutto ciò che non è un numero o un punto (.) nel campo IP
        private void txtIp_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Consente solo numeri, il punto, e il tasto Backspace per cancellare
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true; // Ignora il carattere
            }
        }

        // Blocca tutto ciò che non è un numero nel campo Porta
        private void txtPort_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Consente solo numeri e il tasto Backspace per cancellare
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ignora il carattere
            }
        }

        private void lblAllarme_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
    }