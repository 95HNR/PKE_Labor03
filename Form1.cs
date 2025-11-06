using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PKE_Labor03
{
    public partial class Form1 : Form
    {
        //Elore blokkolt kulcsszavak listaja
        private List<string> blockedKeywords = new List<string>
        {
            "facebook.com",
            "instagram.com",
            "porn",
            "youtube.com",
            "olx.ro",
            "tiktok",
            "reddit",
            "netflix",
            "gaming",
            "steam",
            "spotify",
            "twitter",
            "chatgpt",
            "discord",
            "whatsapp",
            "messenger",
            "snapchat",
            "twitch",
            "pinterest",
            "microsoft teams"
        };

        public Form1()
        {
            InitializeComponent();
            txtUrl.Text = "https://github.com/95HNR"; // Kezdo lap
            webBrowser1.Navigate(txtUrl.Text);

            txtUrl.KeyDown += TxtUrl_KeyDown;
            webBrowser1.Navigating += WebBrowser1_Navigating;

            UpdateComboBox();
        }

        // Enter lenyomasara navigal
        private void TxtUrl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                webBrowser1.Navigate(txtUrl.Text);
            }
        }

        // Gombok es esemenykezelok(navigalas, visszalepes, elolepes, home)
        private void btnNavigate_Click(object sender, EventArgs e)
        {
            _ = Trace.WriteAsync("Navigálás gomb megnyomva: " + txtUrl.Text);
            webBrowser1.Navigate(txtUrl.Text);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (webBrowser1.CanGoBack)
            {
                _ = Trace.WriteAsync("Visszalépés történt (Back)");
                webBrowser1.GoBack();
            }
        }

        private void btnForward_Click(object sender, EventArgs e)
        {
            if (webBrowser1.CanGoForward)
            {
                _ = Trace.WriteAsync("Előrelépés történt (Forward)");
                webBrowser1.GoForward();
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            _ = Trace.WriteAsync("Home gomb megnyomva");
            webBrowser1.GoHome();
        }

        // WebBrowser esemenyek
        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            txtUrl.Text = webBrowser1.Url.ToString();
            _ = Trace.WriteAsync("Sikeres betöltés: " + txtUrl.Text);
        }

        // Navigalas elott ellenorzes, async taskal
        private async void WebBrowser1_Navigating(object sender, WebBrowserNavigatingEventArgs e)
        {
            string url = e.Url.ToString().ToLower();

            bool isBlocked = await IsBlockedUrlAsync(url);

            if (isBlocked)
            {
                MessageBox.Show("Az oldal blokkolva lett, mert tiltott kulcsszót tartalmaz!", "Blokkolva", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
                _ = Trace.WriteAsync("Blokkolt URL próbálkozás: " + url);
            }
            else
            {
                _ = Trace.WriteAsync("Navigálás: " + url);
            }
        }

        // LINQ es AsyncTask alapu kereses
        private Task<bool> IsBlockedUrlAsync(string url)
        {
            return Task.Run(() =>
            {
                return blockedKeywords.Any(k => url.Contains(k.ToLower()));
            });
        }

        //  Uj kulcsszo hozzaadasa LINQval
        private void btnAddKeyword_Click(object sender, EventArgs e)
        {
            string newWord = txtAddKeyword.Text.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(newWord))
            {
                MessageBox.Show("Adj meg egy kulcsszót!");
                return;
            }

            bool exists = blockedKeywords.Any(k => k.Equals(newWord, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                MessageBox.Show("Ez a kulcsszó már létezik a listában!");
                return;
            }

            blockedKeywords.Add(newWord);
            _ = Trace.WriteAsync("Új kulcsszó hozzáadva: " + newWord);
            UpdateComboBox();

            txtAddKeyword.Clear();
        }

        // ComboBox frissitese
        private void UpdateComboBox()
        {
            cmbBlockedWords.Items.Clear();
            foreach (var word in blockedKeywords)
            {
                cmbBlockedWords.Items.Add(word);
            }
            if (cmbBlockedWords.Items.Count > 0)
                cmbBlockedWords.SelectedIndex = 0;
        }
    }
}
