
namespace BulanikMantik
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            txtKirlilik = new Label();
            txtMiktar = new Label();
            txtHassaslik = new Label();
            button1 = new Button();
            listBoxGiris = new ListBox();
            listBoxMamdani = new ListBox();
            lblDeterjan = new TextBox();
            lblSure = new Label();
            label5 = new Label();
            lblHiz = new Label();
            nudKirlilik = new NumericUpDown();
            nudHassaslik = new NumericUpDown();
            nudMiktar = new NumericUpDown();
            chartHassaslik = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartMiktar = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartSure = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartDevirHizi = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartKirlilik = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartDeterjan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudKirlilik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHassaslik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMiktar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartHassaslik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartMiktar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartSure).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartDevirHizi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartKirlilik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartDeterjan).BeginInit();
            SuspendLayout();
            // 
            // txtKirlilik
            // 
            txtKirlilik.AutoSize = true;
            txtKirlilik.Location = new Point(25, 53);
            txtKirlilik.Name = "txtKirlilik";
            txtKirlilik.Size = new Size(50, 20);
            txtKirlilik.TabIndex = 1;
            txtKirlilik.Text = "Kirlilik";
            // 
            // txtMiktar
            // 
            txtMiktar.AutoSize = true;
            txtMiktar.Location = new Point(11, 98);
            txtMiktar.Name = "txtMiktar";
            txtMiktar.Size = new Size(51, 20);
            txtMiktar.TabIndex = 2;
            txtMiktar.Text = "Miktar";
            // 
            // txtHassaslik
            // 
            txtHassaslik.AutoSize = true;
            txtHassaslik.Location = new Point(12, 177);
            txtHassaslik.Name = "txtHassaslik";
            txtHassaslik.Size = new Size(63, 20);
            txtHassaslik.TabIndex = 5;
            txtHassaslik.Text = "Hasaslık";
            // 
            // button1
            // 
            button1.Location = new Point(48, 214);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 6;
            button1.Text = "Hesapla";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listBoxGiris
            // 
            listBoxGiris.BackColor = SystemColors.MenuHighlight;
            listBoxGiris.FormattingEnabled = true;
            listBoxGiris.Location = new Point(11, 266);
            listBoxGiris.Name = "listBoxGiris";
            listBoxGiris.Size = new Size(328, 144);
            listBoxGiris.TabIndex = 7;
            // 
            // listBoxMamdani
            // 
            listBoxMamdani.BackColor = SystemColors.MenuHighlight;
            listBoxMamdani.ForeColor = SystemColors.Menu;
            listBoxMamdani.FormattingEnabled = true;
            listBoxMamdani.Location = new Point(11, 432);
            listBoxMamdani.Name = "listBoxMamdani";
            listBoxMamdani.Size = new Size(560, 304);
            listBoxMamdani.TabIndex = 8;
            listBoxMamdani.SelectedIndexChanged += listBoxMamdani_SelectedIndexChanged;
            // 
            // lblDeterjan
            // 
            lblDeterjan.Location = new Point(290, 53);
            lblDeterjan.Name = "lblDeterjan";
            lblDeterjan.Size = new Size(107, 27);
            lblDeterjan.TabIndex = 10;
            // 
            // lblSure
            // 
            lblSure.AutoSize = true;
            lblSure.Location = new Point(301, 103);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(38, 20);
            lblSure.TabIndex = 12;
            lblSure.Text = "Süre";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(206, 53);
            label5.Name = "label5";
            label5.Size = new Size(66, 20);
            label5.TabIndex = 13;
            label5.Text = "Detarjan";
            // 
            // lblHiz
            // 
            lblHiz.AutoSize = true;
            lblHiz.Location = new Point(308, 141);
            lblHiz.Name = "lblHiz";
            lblHiz.Size = new Size(31, 20);
            lblHiz.TabIndex = 14;
            lblHiz.Text = "Hız";
            // 
            // nudKirlilik
            // 
            nudKirlilik.Location = new Point(101, 46);
            nudKirlilik.Name = "nudKirlilik";
            nudKirlilik.Size = new Size(75, 27);
            nudKirlilik.TabIndex = 15;
            // 
            // nudHassaslik
            // 
            nudHassaslik.Location = new Point(101, 170);
            nudHassaslik.Name = "nudHassaslik";
            nudHassaslik.Size = new Size(75, 27);
            nudHassaslik.TabIndex = 16;
            // 
            // nudMiktar
            // 
            nudMiktar.Location = new Point(101, 96);
            nudMiktar.Name = "nudMiktar";
            nudMiktar.Size = new Size(76, 27);
            nudMiktar.TabIndex = 17;
            nudMiktar.ValueChanged += numericUpDown3_ValueChanged;
            // 
            // chartHassaslik
            // 
            chartHassaslik.BackColor = Color.SlateGray;
            chartArea1.Name = "ChartArea1";
            chartHassaslik.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartHassaslik.Legends.Add(legend1);
            chartHassaslik.Location = new Point(421, 47);
            chartHassaslik.Name = "chartHassaslik";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartHassaslik.Series.Add(series1);
            chartHassaslik.Size = new Size(359, 298);
            chartHassaslik.TabIndex = 18;
            chartHassaslik.Text = "chart1";
            // 
            // chartMiktar
            // 
            chartMiktar.BackColor = Color.SlateGray;
            chartArea2.Name = "ChartArea1";
            chartMiktar.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartMiktar.Legends.Add(legend2);
            chartMiktar.Location = new Point(786, 47);
            chartMiktar.Name = "chartMiktar";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartMiktar.Series.Add(series2);
            chartMiktar.Size = new Size(321, 299);
            chartMiktar.TabIndex = 19;
            chartMiktar.Text = "chart1";
            // 
            // chartSure
            // 
            chartSure.BackColor = Color.SlateGray;
            chartArea3.Name = "ChartArea1";
            chartSure.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            chartSure.Legends.Add(legend3);
            chartSure.Location = new Point(595, 403);
            chartSure.Name = "chartSure";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            chartSure.Series.Add(series3);
            chartSure.Size = new Size(304, 310);
            chartSure.TabIndex = 20;
            chartSure.Text = "chart1";
            // 
            // chartDevirHizi
            // 
            chartDevirHizi.BackColor = Color.SlateGray;
            chartArea4.Name = "ChartArea1";
            chartDevirHizi.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            chartDevirHizi.Legends.Add(legend4);
            chartDevirHizi.Location = new Point(905, 403);
            chartDevirHizi.Name = "chartDevirHizi";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            chartDevirHizi.Series.Add(series4);
            chartDevirHizi.Size = new Size(343, 310);
            chartDevirHizi.TabIndex = 21;
            chartDevirHizi.Text = "chart1";
            // 
            // chartKirlilik
            // 
            chartKirlilik.BackColor = Color.SlateGray;
            chartArea5.Name = "ChartArea1";
            chartKirlilik.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            chartKirlilik.Legends.Add(legend5);
            chartKirlilik.Location = new Point(1113, 47);
            chartKirlilik.Name = "chartKirlilik";
            series5.ChartArea = "ChartArea1";
            series5.Legend = "Legend1";
            series5.Name = "Series1";
            chartKirlilik.Series.Add(series5);
            chartKirlilik.Size = new Size(347, 298);
            chartKirlilik.TabIndex = 22;
            chartKirlilik.Text = "chart1";
            // 
            // chartDeterjan
            // 
            chartDeterjan.BackColor = Color.SlateGray;
            chartArea6.Name = "ChartArea1";
            chartDeterjan.ChartAreas.Add(chartArea6);
            legend6.Name = "Legend1";
            chartDeterjan.Legends.Add(legend6);
            chartDeterjan.Location = new Point(1263, 380);
            chartDeterjan.Name = "chartDeterjan";
            series6.ChartArea = "ChartArea1";
            series6.Legend = "Legend1";
            series6.Name = "Series1";
            chartDeterjan.Series.Add(series6);
            chartDeterjan.Size = new Size(409, 333);
            chartDeterjan.TabIndex = 23;
            chartDeterjan.Text = "chart1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.InactiveCaption;
            label1.Location = new Point(524, 16);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 24;
            label1.Text = "Hassaslik";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.InactiveCaption;
            label2.Location = new Point(882, 16);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 25;
            label2.Text = "Miktar";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.InactiveCaption;
            label3.Location = new Point(1278, 16);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 26;
            label3.Text = "Kirlilik";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.InactiveCaption;
            label4.Location = new Point(1301, 380);
            label4.Name = "label4";
            label4.Size = new Size(66, 20);
            label4.TabIndex = 27;
            label4.Text = "Detarjan";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.InactiveCaption;
            label6.Location = new Point(694, 380);
            label6.Name = "label6";
            label6.Size = new Size(38, 20);
            label6.TabIndex = 28;
            label6.Text = "Süre";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.InactiveCaption;
            label7.Location = new Point(995, 380);
            label7.Name = "label7";
            label7.Size = new Size(31, 20);
            label7.TabIndex = 29;
            label7.Text = "Hız";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(206, 98);
            label8.Name = "label8";
            label8.Size = new Size(38, 20);
            label8.TabIndex = 30;
            label8.Text = "Süre";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(206, 141);
            label9.Name = "label9";
            label9.Size = new Size(31, 20);
            label9.TabIndex = 31;
            label9.Text = "Hız";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(1472, 848);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(chartDeterjan);
            Controls.Add(chartKirlilik);
            Controls.Add(chartDevirHizi);
            Controls.Add(chartSure);
            Controls.Add(chartMiktar);
            Controls.Add(chartHassaslik);
            Controls.Add(nudMiktar);
            Controls.Add(nudHassaslik);
            Controls.Add(nudKirlilik);
            Controls.Add(lblHiz);
            Controls.Add(label5);
            Controls.Add(lblSure);
            Controls.Add(lblDeterjan);
            Controls.Add(listBoxMamdani);
            Controls.Add(listBoxGiris);
            Controls.Add(button1);
            Controls.Add(txtHassaslik);
            Controls.Add(txtMiktar);
            Controls.Add(txtKirlilik);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)nudKirlilik).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHassaslik).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMiktar).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartHassaslik).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartMiktar).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartSure).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartDevirHizi).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartKirlilik).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartDeterjan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {
           
        }

        private void listBoxMamdani_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        #endregion
        private Label txtKirlilik;
        private Label txtMiktar;
        private Label txtHassaslik;
        private Button button1;
        private ListBox listBox1;
        private ListBox listBox2;
        private TextBox lblDeterjan;
        private Label lblSure;
        private Label label5;
        private Label lblHiz;
        private NumericUpDown nudKirlilik;
        private NumericUpDown nudHassaslik;
        private NumericUpDown nudMiktar;
        private ListBox listBoxGiris;
        private ListBox listBoxMamdani;
        
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHassaslik;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMiktar;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSure;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDevirHizi;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartKirlilik;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDeterjan;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
    }
}
