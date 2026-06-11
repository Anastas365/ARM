namespace auto
{
    partial class Form5
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cmbPeriod;
        private Button btnShow, btnExport;
        private ListBox lstStats;
        private Label lblPeriod, lblDate, lblOr;
        private DateTimePicker dtpDate;
        private NumericUpDown nudYear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbPeriod = new ComboBox();
            this.btnShow = new Button();
            this.lstStats = new ListBox();
            this.lblPeriod = new Label();
            this.lblDate = new Label();
            this.dtpDate = new DateTimePicker();
            this.btnExport = new Button();
            this.nudYear = new NumericUpDown();
            this.lblOr = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPeriod.Location = new System.Drawing.Point(20, 25);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(51, 15);
            this.lblPeriod.TabIndex = 0;
            this.lblPeriod.Text = "Период:";
            // 
            // cmbPeriod
            // 
            this.cmbPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPeriod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPeriod.Location = new System.Drawing.Point(80, 22);
            this.cmbPeriod.Name = "cmbPeriod";
            this.cmbPeriod.Size = new System.Drawing.Size(120, 23);
            this.cmbPeriod.TabIndex = 1;
            this.cmbPeriod.Items.AddRange(new object[] { "День", "Неделя", "Месяц", "Год" });
            this.cmbPeriod.SelectedIndex = 1;
            this.cmbPeriod.SelectedIndexChanged += new System.EventHandler(this.cmbPeriod_SelectedIndexChanged);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDate.Location = new System.Drawing.Point(220, 25);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(41, 15);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "Дата:";
            // 
            // dtpDate
            // 
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDate.Format = DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(270, 21);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(130, 23);
            this.dtpDate.TabIndex = 3;
            this.dtpDate.Value = new System.DateTime(2026, 4, 25, 0, 0, 0, 0);
            this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);
            // 
            // nudYear
            // 
            this.nudYear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudYear.Location = new System.Drawing.Point(310, 21);
            this.nudYear.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
            this.nudYear.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            this.nudYear.Name = "nudYear";
            this.nudYear.Size = new System.Drawing.Size(80, 23);
            this.nudYear.TabIndex = 4;
            this.nudYear.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            this.nudYear.Visible = false;
            this.nudYear.ValueChanged += new System.EventHandler(this.nudYear_ValueChanged);
            // 
            // lblOr
            // 
            this.lblOr.AutoSize = true;
            this.lblOr.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOr.Location = new System.Drawing.Point(270, 25);
            this.lblOr.Name = "lblOr";
            this.lblOr.Size = new System.Drawing.Size(31, 15);
            this.lblOr.TabIndex = 5;
            this.lblOr.Text = "Год:";
            this.lblOr.Visible = false;
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.LightBlue;
            this.btnShow.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShow.Location = new System.Drawing.Point(430, 20);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(100, 30);
            this.btnShow.TabIndex = 6;
            this.btnShow.Text = "Показать";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.cmbPeriod_SelectedIndexChanged);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.LightGreen;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExport.Location = new System.Drawing.Point(540, 20);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(80, 30);
            this.btnExport.TabIndex = 7;
            this.btnExport.Text = "Экспорт";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // lstStats
            // 
            this.lstStats.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular);
            this.lstStats.FormattingEnabled = true;
            this.lstStats.ItemHeight = 15;
            this.lstStats.Location = new System.Drawing.Point(20, 60);
            this.lstStats.Name = "lstStats";
            this.lstStats.Size = new System.Drawing.Size(600, 394);
            this.lstStats.TabIndex = 8;
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(644, 481);
            this.Controls.Add(this.lstStats);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.lblOr);
            this.Controls.Add(this.nudYear);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.cmbPeriod);
            this.Controls.Add(this.lblPeriod);
            this.Name = "Form5";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Статистика доходов автомойки";
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}