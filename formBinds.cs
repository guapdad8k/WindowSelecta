using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowSwitcher
{
    public class FormBinds : Form
    {
        public uint SelectedModifier { get; private set; } = 0;
        public uint SelectedKey { get; private set; } = 0;

        private TextBox txtShortcut;

        public FormBinds()
        {
            this.Text = "Ustaw skrót klawiszowy";
            this.Size = new Size(350, 180);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.KeyPreview = true;

            Label lblInstruction = new Label();
            lblInstruction.Text = "Wciśnij dowolną kombinację klawiszy (np. Ctrl + X):";
            lblInstruction.Location = new Point(20, 20);
            lblInstruction.AutoSize = true;
            this.Controls.Add(lblInstruction);
            txtShortcut = new TextBox();
            txtShortcut.Location = new Point(20, 50);
            txtShortcut.Width = 290;
            txtShortcut.ReadOnly = true;
            txtShortcut.TextAlign = HorizontalAlignment.Center;
            txtShortcut.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.Controls.Add(txtShortcut);

            Button btnSave = new Button();
            btnSave.Text = "Zapisz bind";
            btnSave.Location = new Point(120, 95);
            btnSave.Size = new Size(100, 30);
            btnSave.DialogResult = DialogResult.OK;
            this.Controls.Add(btnSave);
            this.KeyDown += FormBinds_KeyDown;
        }

        private void FormBinds_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu)
                return;

            e.SuppressKeyPress = true; 

            uint mod = 0;
            if (e.Control) mod |= 0x0002; // MOD_CONTROL
            if (e.Alt) mod |= 0x0001;     // MOD_ALT
            if (e.Shift) mod |= 0x0004;   // MOD_SHIFT

            SelectedModifier = mod;
            SelectedKey = (uint)e.KeyCode;

            txtShortcut.Text = "";
            if (e.Control) txtShortcut.Text += "Ctrl + ";
            if (e.Shift) txtShortcut.Text += "Shift + ";
            if (e.Alt) txtShortcut.Text += "Alt + ";

            txtShortcut.Text += e.KeyCode.ToString();
        }
    }
}