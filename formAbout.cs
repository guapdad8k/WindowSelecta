using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace WindowSwitcher
{
    public class FormAbout : Form
    {
        public FormAbout()
        {
            this.Text = "O programie";
            this.Size = new Size(320, 180);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblInfo = new Label();
            lblInfo.Text = "DualScreen Jumper\nWersja: 1.0\nTwórca: [Twój Nick]\n\nNarzędzie do błyskawicznego przełączania\nmiędzy ekranami w trakcie pracy.";
            lblInfo.Location = new Point(20, 20);
            lblInfo.AutoSize = true;
            this.Controls.Add(lblInfo);

            LinkLabel linkGithub = new LinkLabel();
            linkGithub.Text = "Odwiedź mój profil na GitHubie";
            linkGithub.Location = new Point(20, 100);
            linkGithub.AutoSize = true;
            linkGithub.LinkClicked += (s, e) =>
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com/guapdad8k",
                    UseShellExecute = true
                });
            };
            this.Controls.Add(linkGithub);
        }
    }
}