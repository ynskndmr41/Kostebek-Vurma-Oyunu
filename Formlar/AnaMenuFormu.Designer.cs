namespace KostebekVurmaca
{
    partial class AnaMenuFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuOyun = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSeviye1 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSeviye2 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuIstatistikler = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSkorlarim = new System.Windows.Forms.ToolStripMenuItem();
            this.menuYardim = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNasilOynanir = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCikis = new System.Windows.Forms.ToolStripMenuItem();
            this.menuKapat = new System.Windows.Forms.ToolStripMenuItem();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.btnSeviye1 = new System.Windows.Forms.Button();
            this.btnSeviye2 = new System.Windows.Forms.Button();
            this.btnIstatistikler = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuOyun,
                this.menuIstatistikler,
                this.menuYardim,
                this.menuCikis});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(344, 24);
            this.menuStrip1.TabIndex = 0;
            //
            // menuOyun
            //
            this.menuOyun.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuSeviye1,
                this.menuSeviye2});
            this.menuOyun.Name = "menuOyun";
            this.menuOyun.Text = "Oyun";
            //
            // menuSeviye1
            //
            this.menuSeviye1.Name = "menuSeviye1";
            this.menuSeviye1.Text = "Seviye 1 (Kolay)";
            this.menuSeviye1.Click += new System.EventHandler(this.btnSeviye1_Click);
            //
            // menuSeviye2
            //
            this.menuSeviye2.Name = "menuSeviye2";
            this.menuSeviye2.Text = "Seviye 2 (Zor)";
            this.menuSeviye2.Click += new System.EventHandler(this.btnSeviye2_Click);
            //
            // menuIstatistikler
            //
            this.menuIstatistikler.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuSkorlarim});
            this.menuIstatistikler.Name = "menuIstatistikler";
            this.menuIstatistikler.Text = "İstatistikler";
            //
            // menuSkorlarim
            //
            this.menuSkorlarim.Name = "menuSkorlarim";
            this.menuSkorlarim.Text = "Skorlarım ve Grafik";
            this.menuSkorlarim.Click += new System.EventHandler(this.btnIstatistikler_Click);
            //
            // menuYardim
            //
            this.menuYardim.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuNasilOynanir});
            this.menuYardim.Name = "menuYardim";
            this.menuYardim.Text = "Yardım";
            //
            // menuNasilOynanir
            //
            this.menuNasilOynanir.Name = "menuNasilOynanir";
            this.menuNasilOynanir.Text = "Nasıl Oynanır?";
            this.menuNasilOynanir.Click += new System.EventHandler(this.menuNasilOynanir_Click);
            //
            // menuCikis
            //
            this.menuCikis.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuKapat});
            this.menuCikis.Name = "menuCikis";
            this.menuCikis.Text = "Çıkış";
            //
            // menuKapat
            //
            this.menuKapat.Name = "menuKapat";
            this.menuKapat.Text = "Uygulamayı Kapat";
            this.menuKapat.Click += new System.EventHandler(this.btnCikis_Click);
            //
            // lblHosgeldin
            //
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.BackColor = System.Drawing.Color.Transparent;
            this.lblHosgeldin.Location = new System.Drawing.Point(60, 48);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(320, 35);
            this.lblHosgeldin.TabIndex = 1;
            this.lblHosgeldin.Text = "Hoş geldin!";
            this.lblHosgeldin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnSeviye1
            //
            this.btnSeviye1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSeviye1.Location = new System.Drawing.Point(120, 100);
            this.btnSeviye1.Name = "btnSeviye1";
            this.btnSeviye1.Size = new System.Drawing.Size(200, 38);
            this.btnSeviye1.TabIndex = 2;
            this.btnSeviye1.Text = "Seviye 1 (Kolay)";
            this.btnSeviye1.BackColor = System.Drawing.Color.LightGreen;
            this.btnSeviye1.UseVisualStyleBackColor = false;
            this.btnSeviye1.Click += new System.EventHandler(this.btnSeviye1_Click);
            //
            // btnSeviye2
            //
            this.btnSeviye2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSeviye2.Location = new System.Drawing.Point(120, 146);
            this.btnSeviye2.Name = "btnSeviye2";
            this.btnSeviye2.Size = new System.Drawing.Size(200, 38);
            this.btnSeviye2.TabIndex = 3;
            this.btnSeviye2.Text = "Seviye 2 (Zor)";
            this.btnSeviye2.BackColor = System.Drawing.Color.Red;
            this.btnSeviye2.UseVisualStyleBackColor = false;
            this.btnSeviye2.Click += new System.EventHandler(this.btnSeviye2_Click);
            //
            // btnIstatistikler
            //
            this.btnIstatistikler.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnIstatistikler.Location = new System.Drawing.Point(120, 192);
            this.btnIstatistikler.Name = "btnIstatistikler";
            this.btnIstatistikler.Size = new System.Drawing.Size(200, 38);
            this.btnIstatistikler.TabIndex = 4;
            this.btnIstatistikler.Text = "İstatistikler";
            this.btnIstatistikler.UseVisualStyleBackColor = true;
            this.btnIstatistikler.Click += new System.EventHandler(this.btnIstatistikler_Click);
            //
            // btnCikis
            //
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCikis.Location = new System.Drawing.Point(120, 238);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(200, 38);
            this.btnCikis.TabIndex = 5;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            //
            // AnaMenuFormu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 440);
            this.Controls.Add(this.lblHosgeldin);
            this.Controls.Add(this.btnSeviye1);
            this.Controls.Add(this.btnSeviye2);
            this.Controls.Add(this.btnIstatistikler);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "AnaMenuFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ana Menü";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuOyun;
        private System.Windows.Forms.ToolStripMenuItem menuSeviye1;
        private System.Windows.Forms.ToolStripMenuItem menuSeviye2;
        private System.Windows.Forms.ToolStripMenuItem menuIstatistikler;
        private System.Windows.Forms.ToolStripMenuItem menuSkorlarim;
        private System.Windows.Forms.ToolStripMenuItem menuYardim;
        private System.Windows.Forms.ToolStripMenuItem menuNasilOynanir;
        private System.Windows.Forms.ToolStripMenuItem menuCikis;
        private System.Windows.Forms.ToolStripMenuItem menuKapat;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Button btnSeviye1;
        private System.Windows.Forms.Button btnSeviye2;
        private System.Windows.Forms.Button btnIstatistikler;
        private System.Windows.Forms.Button btnCikis;
    }
}
