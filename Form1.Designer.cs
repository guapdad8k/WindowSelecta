namespace WindowSwitcher
{
    partial class Form1
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.setSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.setBinds = new System.Windows.Forms.ToolStripMenuItem();
            this.setAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.lblWindow = new System.Windows.Forms.Label();
            this.lblMouse = new System.Windows.Forms.Label();
            this.ToggleSwitch2 = new ToggleSwitch();
            this.ToggleSwitch1 = new ToggleSwitch();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.setSettings});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(404, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // setSettings
            // 
            this.setSettings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.setBinds,
            this.setAbout});
            this.setSettings.Name = "setSettings";
            this.setSettings.Size = new System.Drawing.Size(61, 20);
            this.setSettings.Text = "Settings";
            // 
            // setBinds
            // 
            this.setBinds.Name = "setBinds";
            this.setBinds.Size = new System.Drawing.Size(180, 22);
            this.setBinds.Text = "Binds";
            this.setBinds.Click += new System.EventHandler(this.setBinds_Click);
            // 
            // setAbout
            // 
            this.setAbout.Name = "setAbout";
            this.setAbout.Size = new System.Drawing.Size(180, 22);
            this.setAbout.Text = "About";
            this.setAbout.Click += new System.EventHandler(this.setAbout_Click);
            // 
            // lblWindow
            // 
            this.lblWindow.AutoSize = true;
            this.lblWindow.Location = new System.Drawing.Point(69, 59);
            this.lblWindow.Name = "lblWindow";
            this.lblWindow.Size = new System.Drawing.Size(67, 13);
            this.lblWindow.TabIndex = 3;
            this.lblWindow.Text = "Toggle Tabs";
            // 
            // lblMouse
            // 
            this.lblMouse.AutoSize = true;
            this.lblMouse.Location = new System.Drawing.Point(254, 59);
            this.lblMouse.Name = "lblMouse";
            this.lblMouse.Size = new System.Drawing.Size(75, 13);
            this.lblMouse.TabIndex = 4;
            this.lblMouse.Text = "Toggle Mouse";
            // 
            // ToggleSwitch2
            // 
            this.ToggleSwitch2.AutoSize = true;
            this.ToggleSwitch2.Location = new System.Drawing.Point(245, 120);
            this.ToggleSwitch2.Name = "ToggleSwitch2";
            this.ToggleSwitch2.Size = new System.Drawing.Size(97, 17);
            this.ToggleSwitch2.TabIndex = 2;
            this.ToggleSwitch2.Text = "ToggleSwitch2";
            this.ToggleSwitch2.UseVisualStyleBackColor = true;
            // 
            // ToggleSwitch1
            // 
            this.ToggleSwitch1.AutoSize = true;
            this.ToggleSwitch1.Location = new System.Drawing.Point(55, 120);
            this.ToggleSwitch1.Name = "ToggleSwitch1";
            this.ToggleSwitch1.Size = new System.Drawing.Size(97, 17);
            this.ToggleSwitch1.TabIndex = 1;
            this.ToggleSwitch1.Text = "ToggleSwitch1";
            this.ToggleSwitch1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(404, 161);
            this.Controls.Add(this.lblMouse);
            this.Controls.Add(this.lblWindow);
            this.Controls.Add(this.ToggleSwitch2);
            this.Controls.Add(this.ToggleSwitch1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem setSettings;
        private System.Windows.Forms.ToolStripMenuItem setBinds;
        private System.Windows.Forms.ToolStripMenuItem setAbout;
        private System.Windows.Forms.Label lblWindow;
        private System.Windows.Forms.Label lblMouse;
        private ToggleSwitch ToggleSwitch2;
        private ToggleSwitch ToggleSwitch1;
    }
}

