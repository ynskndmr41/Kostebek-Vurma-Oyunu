namespace KostebekVurmaca
{
    partial class IstatistikFormu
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dgvSkorlar = new System.Windows.Forms.DataGridView();
            this.chartSkorlar = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnDosyayaKaydet = new System.Windows.Forms.Button();
            this.btnGeriDon = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSkorlar)).BeginInit();
            this.SuspendLayout();
            //
            // dgvSkorlar
            //
            this.dgvSkorlar.AllowUserToAddRows = false;
            this.dgvSkorlar.AllowUserToDeleteRows = false;
            this.dgvSkorlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSkorlar.Location = new System.Drawing.Point(60, 46);
            this.dgvSkorlar.Name = "dgvSkorlar";
            this.dgvSkorlar.ReadOnly = true;
            this.dgvSkorlar.RowHeadersVisible = false;
            this.dgvSkorlar.Size = new System.Drawing.Size(560, 150);
            this.dgvSkorlar.TabIndex = 0;
            //
            // chartSkorlar
            //
            chartArea1.Name = "ChartArea1";
            chartArea1.AxisX.Title = "Oyun";
            chartArea1.AxisY.Title = "Puan";
            chartArea1.AxisX.MajorGrid.Enabled = false;
            this.chartSkorlar.ChartAreas.Add(chartArea1);
            this.chartSkorlar.Location = new System.Drawing.Point(60, 204);
            this.chartSkorlar.Name = "chartSkorlar";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series1.IsValueShownAsLabel = true;
            series1.IsXValueIndexed = true;
            series1.Name = "Puan";
            this.chartSkorlar.Series.Add(series1);
            this.chartSkorlar.Size = new System.Drawing.Size(560, 208);
            this.chartSkorlar.TabIndex = 1;
            //
            // btnDosyayaKaydet
            //
            this.btnDosyayaKaydet.Location = new System.Drawing.Point(60, 426);
            this.btnDosyayaKaydet.Name = "btnDosyayaKaydet";
            this.btnDosyayaKaydet.Size = new System.Drawing.Size(150, 32);
            this.btnDosyayaKaydet.TabIndex = 2;
            this.btnDosyayaKaydet.Text = "Dosyaya Kaydet";
            this.btnDosyayaKaydet.UseVisualStyleBackColor = true;
            this.btnDosyayaKaydet.Click += new System.EventHandler(this.btnDosyayaKaydet_Click);
            //
            // btnGeriDon
            //
            this.btnGeriDon.Location = new System.Drawing.Point(440, 426);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(100, 32);
            this.btnGeriDon.TabIndex = 3;
            this.btnGeriDon.Text = "Geri Dön";
            this.btnGeriDon.UseVisualStyleBackColor = true;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            //
            // IstatistikFormu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 510);
            this.Controls.Add(this.dgvSkorlar);
            this.Controls.Add(this.chartSkorlar);
            this.Controls.Add(this.btnDosyayaKaydet);
            this.Controls.Add(this.btnGeriDon);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "IstatistikFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İstatistikler";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSkorlar)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSkorlar;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSkorlar;
        private System.Windows.Forms.Button btnDosyayaKaydet;
        private System.Windows.Forms.Button btnGeriDon;
    }
}
