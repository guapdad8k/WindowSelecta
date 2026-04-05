using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowSwitcher
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int HOTKEY_ID = 9000;
        private const int WM_HOTKEY = 0x0312;
        private uint _currentModifier = 0x0000;
        private uint _currentKey = 0x73;

        private ScreenJumper _switcher;

        public Form1()
        {
            InitializeComponent();

            _switcher = new ScreenJumper();
            ToggleSwitch1.Checked = true;
            ToggleSwitch2.Checked = true;

            RegisterCurrentHotKey();
        }

        private void RegisterCurrentHotKey()
        {
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            RegisterHotKey(this.Handle, HOTKEY_ID, _currentModifier, _currentKey);
        }


        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                bool jumpWindow = ToggleSwitch1.Checked;
                bool jumpMouse = ToggleSwitch2.Checked;

                if (jumpWindow || jumpMouse)
                {
                    _switcher.SwitchToOtherScreen(jumpWindow, jumpMouse);
                }
            }
        }
        private void setBinds_Click(object sender, EventArgs e)
        {
            using (FormBinds formBinds = new FormBinds())
            {
                if (formBinds.ShowDialog() == DialogResult.OK)
                {
                    if (formBinds.SelectedKey > 0)
                    {
                        _currentModifier = formBinds.SelectedModifier;
                        _currentKey = formBinds.SelectedKey;

                        RegisterCurrentHotKey();
                    }
                }
            }
        }

        private void setAbout_Click(object sender, EventArgs e)
        {
            using (FormAbout formAbout = new FormAbout())
            {
                formAbout.ShowDialog();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            base.OnFormClosing(e);
        }
    }
}