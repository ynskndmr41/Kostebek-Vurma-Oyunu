namespace KostebekVurmaca
{
    partial class OyunFormu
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
            this.components = new System.ComponentModel.Container();
            this.lblOyuncu = new System.Windows.Forms.Label();
            this.lblSeviye = new System.Windows.Forms.Label();
            this.lblPuan = new System.Windows.Forms.Label();
            this.lblCan = new System.Windows.Forms.Label();
            this.lblSure = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.oyunSuresiTimer = new System.Windows.Forms.Timer(this.components);
            this.hedefTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            //
            // lblOyuncu
            //
            this.lblOyuncu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOyuncu.BackColor = System.Drawing.Color.Transparent;
            this.lblOyuncu.Location = new System.Drawing.Point(12, 12);
            this.lblOyuncu.Name = "lblOyuncu";
            this.lblOyuncu.Size = new System.Drawing.Size(180, 25);
            this.lblOyuncu.TabIndex = 0;
            this.lblOyuncu.Text = "Oyuncu:";
            //
            // lblSeviye
            //
            this.lblSeviye.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSeviye.BackColor = System.Drawing.Color.Transparent;
            this.lblSeviye.Location = new System.Drawing.Point(200, 12);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(140, 25);
            this.lblSeviye.TabIndex = 1;
            this.lblSeviye.Text = "Seviye:";
            //
            // lblPuan
            //
            this.lblPuan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPuan.BackColor = System.Drawing.Color.Transparent;
            this.lblPuan.Location = new System.Drawing.Point(12, 40);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(100, 25);
            this.lblPuan.TabIndex = 2;
            this.lblPuan.Text = "Puan: 0";
            //
            // lblCan
            //
            this.lblCan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCan.BackColor = System.Drawing.Color.Transparent;
            this.lblCan.Location = new System.Drawing.Point(125, 40);
            this.lblCan.Name = "lblCan";
            this.lblCan.Size = new System.Drawing.Size(100, 25);
            this.lblCan.TabIndex = 3;
            this.lblCan.Text = "Can: 3";
            //
            // lblSure
            //
            this.lblSure.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSure.BackColor = System.Drawing.Color.Transparent;
            this.lblSure.Location = new System.Drawing.Point(238, 40);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(100, 25);
            this.lblSure.TabIndex = 4;
            this.lblSure.Text = "Süre: 30";
            //
            // button1
            //
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button1.Location = new System.Drawing.Point(12, 75);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 90);
            this.button1.TabIndex = 6;
            this.button1.TabStop = false;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.HedefButon_Click);
            //
            // button2
            //
            this.button2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button2.Location = new System.Drawing.Point(122, 75);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 90);
            this.button2.TabIndex = 7;
            this.button2.TabStop = false;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.HedefButon_Click);
            //
            // button3
            //
            this.button3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button3.Location = new System.Drawing.Point(232, 75);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(100, 90);
            this.button3.TabIndex = 8;
            this.button3.TabStop = false;
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.HedefButon_Click);
            //
            // button4
            //
            this.button4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button4.Location = new System.Drawing.Point(12, 175);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(100, 90);
            this.button4.TabIndex = 9;
            this.button4.TabStop = false;
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.HedefButon_Click);
            //
            // button5
            //
            this.button5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button5.Location = new System.Drawing.Point(122, 175);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(100, 90);
            this.button5.TabIndex = 10;
            this.button5.TabStop = false;
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.HedefButon_Click);
            //
            // button6
            //
            this.button6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button6.Location = new System.Drawing.Point(232, 175);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(100, 90);
            this.button6.TabIndex = 11;
            this.button6.TabStop = false;
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.HedefButon_Click);
            //
            // button7
            //
            this.button7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button7.Location = new System.Drawing.Point(12, 275);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(100, 90);
            this.button7.TabIndex = 12;
            this.button7.TabStop = false;
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.HedefButon_Click);
            //
            // button8
            //
            this.button8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button8.Location = new System.Drawing.Point(122, 275);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(100, 90);
            this.button8.TabIndex = 13;
            this.button8.TabStop = false;
            this.button8.UseVisualStyleBackColor = false;
            this.button8.Click += new System.EventHandler(this.HedefButon_Click);
            //
            // button9
            //
            this.button9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button9.Location = new System.Drawing.Point(232, 275);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(100, 90);
            this.button9.TabIndex = 14;
            this.button9.TabStop = false;
            this.button9.UseVisualStyleBackColor = false;
            this.button9.Click += new System.EventHandler(this.HedefButon_Click);
            //
            // btnBaslat
            //
            this.btnBaslat.Location = new System.Drawing.Point(12, 385);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(320, 40);
            this.btnBaslat.TabIndex = 5;
            this.btnBaslat.Text = "Başlat";
            this.btnBaslat.UseVisualStyleBackColor = true;
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
            //
            // oyunSuresiTimer
            //
            this.oyunSuresiTimer.Interval = 1000;
            this.oyunSuresiTimer.Tick += new System.EventHandler(this.oyunSuresiTimer_Tick);
            //
            // hedefTimer
            //
            this.hedefTimer.Interval = 1000;
            this.hedefTimer.Tick += new System.EventHandler(this.hedefTimer_Tick);
            //
            // OyunFormu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(344, 460);
            this.Controls.Add(this.lblOyuncu);
            this.Controls.Add(this.lblSeviye);
            this.Controls.Add(this.lblPuan);
            this.Controls.Add(this.lblCan);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.btnBaslat);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "OyunFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Köstebek Vurmaca";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OyunFormu_FormClosing);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblOyuncu;
        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Label lblCan;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Timer oyunSuresiTimer;
        private System.Windows.Forms.Timer hedefTimer;
    }
}
