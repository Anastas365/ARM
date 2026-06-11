namespace auto
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnServices, btnEmployees, btnCalculator, btnStatistics, btnExit;
        private Label lblWelcome, lblSubtitle, lblVersion;
        private Panel pnlHeader, pnlButtons;
        private PictureBox pbxIcon;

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
            this.btnServices = new Button();
            this.btnEmployees = new Button();
            this.btnCalculator = new Button();
            this.btnStatistics = new Button();
            this.btnExit = new Button();
            this.lblWelcome = new Label();
            this.lblSubtitle = new Label();
            this.lblVersion = new Label();
            this.pnlHeader = new Panel();
            this.pbxIcon = new PictureBox();
            this.pnlButtons = new Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxIcon)).BeginInit();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.pnlHeader.Controls.Add(this.pbxIcon);
            this.pnlHeader.Controls.Add(this.lblWelcome);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(550, 120);
            this.pnlHeader.TabIndex = 0;
            // 
            // pbxIcon
            // 
            this.pbxIcon.BackColor = System.Drawing.Color.Transparent;
            this.pbxIcon.Location = new System.Drawing.Point(30, 20);
            this.pbxIcon.Name = "pbxIcon";
            this.pbxIcon.Size = new System.Drawing.Size(80, 80);
            this.pbxIcon.TabIndex = 2;
            this.pbxIcon.TabStop = false;
            // Рисуем иконку автомойки
            this.pbxIcon.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Рисуем машину
                g.FillRectangle(new SolidBrush(Color.FromArgb(241, 196, 15)), 15, 35, 50, 25);
                g.FillRectangle(new SolidBrush(Color.FromArgb(241, 196, 15)), 25, 25, 30, 15);
                // Колеса
                g.FillEllipse(new SolidBrush(Color.FromArgb(52, 73, 94)), 20, 55, 15, 15);
                g.FillEllipse(new SolidBrush(Color.FromArgb(52, 73, 94)), 45, 55, 15, 15);
                // Вода
                g.DrawLine(new Pen(Color.FromArgb(52, 152, 219), 3), 5, 40, 75, 40);
                g.DrawLine(new Pen(Color.FromArgb(52, 152, 219), 3), 10, 30, 70, 30);
            };
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(130, 25);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(180, 41);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "AUTO WASH";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(189, 195, 199);
            this.lblSubtitle.Location = new System.Drawing.Point(135, 70);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(210, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Профессиональная автомойка";
            // 
            // pnlButtons
            // 
            this.pnlButtons.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.pnlButtons.Controls.Add(this.btnServices);
            this.pnlButtons.Controls.Add(this.btnEmployees);
            this.pnlButtons.Controls.Add(this.btnCalculator);
            this.pnlButtons.Controls.Add(this.btnStatistics);
            this.pnlButtons.Controls.Add(this.btnExit);
            this.pnlButtons.Controls.Add(this.lblVersion);
            this.pnlButtons.Dock = DockStyle.Fill;
            this.pnlButtons.Location = new System.Drawing.Point(0, 120);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(550, 330);
            this.pnlButtons.TabIndex = 1;
            // 
            // btnServices
            // 
            this.btnServices.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnServices.FlatAppearance.BorderSize = 0;
            this.btnServices.FlatStyle = FlatStyle.Flat;
            this.btnServices.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnServices.ForeColor = System.Drawing.Color.White;
            this.btnServices.Location = new System.Drawing.Point(50, 30);
            this.btnServices.Name = "btnServices";
            this.btnServices.Size = new System.Drawing.Size(200, 50);
            this.btnServices.TabIndex = 0;
            this.btnServices.Text = "🚗 Услуги";
            this.btnServices.UseVisualStyleBackColor = false;
            this.btnServices.Click += new EventHandler(BtnServices_Click);
            // Эффект при наведении
            this.btnServices.MouseEnter += (s, e) => { this.btnServices.BackColor = System.Drawing.Color.FromArgb(41, 128, 185); };
            this.btnServices.MouseLeave += (s, e) => { this.btnServices.BackColor = System.Drawing.Color.FromArgb(52, 152, 219); };
            // 
            // btnEmployees
            // 
            this.btnEmployees.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnEmployees.FlatAppearance.BorderSize = 0;
            this.btnEmployees.FlatStyle = FlatStyle.Flat;
            this.btnEmployees.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnEmployees.ForeColor = System.Drawing.Color.White;
            this.btnEmployees.Location = new System.Drawing.Point(300, 30);
            this.btnEmployees.Name = "btnEmployees";
            this.btnEmployees.Size = new System.Drawing.Size(200, 50);
            this.btnEmployees.TabIndex = 1;
            this.btnEmployees.Text = "👨‍🔧 Сотрудники";
            this.btnEmployees.UseVisualStyleBackColor = false;
            this.btnEmployees.Click += new EventHandler(BtnEmployees_Click);
            this.btnEmployees.MouseEnter += (s, e) => { this.btnEmployees.BackColor = System.Drawing.Color.FromArgb(39, 174, 96); };
            this.btnEmployees.MouseLeave += (s, e) => { this.btnEmployees.BackColor = System.Drawing.Color.FromArgb(46, 204, 113); };
            // 
            // btnCalculator
            // 
            this.btnCalculator.BackColor = System.Drawing.Color.FromArgb(155, 89, 182);
            this.btnCalculator.FlatAppearance.BorderSize = 0;
            this.btnCalculator.FlatStyle = FlatStyle.Flat;
            this.btnCalculator.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculator.ForeColor = System.Drawing.Color.White;
            this.btnCalculator.Location = new System.Drawing.Point(50, 100);
            this.btnCalculator.Name = "btnCalculator";
            this.btnCalculator.Size = new System.Drawing.Size(200, 50);
            this.btnCalculator.TabIndex = 2;
            this.btnCalculator.Text = "💰 Калькулятор";
            this.btnCalculator.UseVisualStyleBackColor = false;
            this.btnCalculator.Click += new EventHandler(BtnCalculator_Click);
            this.btnCalculator.MouseEnter += (s, e) => { this.btnCalculator.BackColor = System.Drawing.Color.FromArgb(142, 68, 173); };
            this.btnCalculator.MouseLeave += (s, e) => { this.btnCalculator.BackColor = System.Drawing.Color.FromArgb(155, 89, 182); };
            // 
            // btnStatistics
            // 
            this.btnStatistics.BackColor = System.Drawing.Color.FromArgb(241, 196, 15);
            this.btnStatistics.FlatAppearance.BorderSize = 0;
            this.btnStatistics.FlatStyle = FlatStyle.Flat;
            this.btnStatistics.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnStatistics.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnStatistics.Location = new System.Drawing.Point(300, 100);
            this.btnStatistics.Name = "btnStatistics";
            this.btnStatistics.Size = new System.Drawing.Size(200, 50);
            this.btnStatistics.TabIndex = 3;
            this.btnStatistics.Text = "📊 Статистика";
            this.btnStatistics.UseVisualStyleBackColor = false;
            this.btnStatistics.Click += new EventHandler(BtnStatistics_Click);
            this.btnStatistics.MouseEnter += (s, e) => { this.btnStatistics.BackColor = System.Drawing.Color.FromArgb(243, 156, 18); };
            this.btnStatistics.MouseLeave += (s, e) => { this.btnStatistics.BackColor = System.Drawing.Color.FromArgb(241, 196, 15); };
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(50, 180);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(450, 40);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "🚪 Выход";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new EventHandler(BtnExit_Click);
            this.btnExit.MouseEnter += (s, e) => { this.btnExit.BackColor = System.Drawing.Color.FromArgb(192, 57, 43); };
            this.btnExit.MouseLeave += (s, e) => { this.btnExit.BackColor = System.Drawing.Color.FromArgb(231, 76, 60); };
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.lblVersion.Location = new System.Drawing.Point(430, 300);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(94, 13);
            this.lblVersion.TabIndex = 5;
            this.lblVersion.Text = "Версия 2.0 | 2026";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 450);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Auto Wash - Автомойка";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxIcon)).EndInit();
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}