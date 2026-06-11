namespace auto
{
    partial class Form4
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cmbAvailableServices, cmbEmployees;
        private NumericUpDown nudQuantity;
        private Button btnCalculate, btnAddService, btnRemoveService, btnClearAll;
        private Label lblResult, lblTotalAmount, lblService, lblEmployee, lblQty, lblSelectedServices, lblTotal;
        private CheckBox chkAutoCalculate;
        private GroupBox grpServices, grpEmployee, grpResult;
        private ListBox lstSelectedServices;
        private Panel pnlTop;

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
            this.cmbAvailableServices = new ComboBox();
            this.cmbEmployees = new ComboBox();
            this.nudQuantity = new NumericUpDown();
            this.btnCalculate = new Button();
            this.btnAddService = new Button();
            this.btnRemoveService = new Button();
            this.btnClearAll = new Button();
            this.lblResult = new Label();
            this.lblTotalAmount = new Label();
            this.lblService = new Label();
            this.lblEmployee = new Label();
            this.lblQty = new Label();
            this.lblSelectedServices = new Label();
            this.lblTotal = new Label();
            this.chkAutoCalculate = new CheckBox();
            this.grpServices = new GroupBox();
            this.lstSelectedServices = new ListBox();
            this.grpEmployee = new GroupBox();
            this.grpResult = new GroupBox();
            this.pnlTop = new Panel();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            this.grpServices.SuspendLayout();
            this.grpEmployee.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.pnlTop.Controls.Add(this.lblTotal);
            this.pnlTop.Controls.Add(this.lblTotalAmount);
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(850, 60);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.White;
            this.lblTotal.Location = new System.Drawing.Point(520, 18);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(124, 25);
            this.lblTotal.TabIndex = 1;
            this.lblTotal.Text = "Общая сумма:";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.lblTotalAmount.Location = new System.Drawing.Point(680, 12);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(70, 32);
            this.lblTotalAmount.TabIndex = 0;
            this.lblTotalAmount.Text = "0 руб";
            // 
            // grpServices
            // 
            this.grpServices.Controls.Add(this.lstSelectedServices);
            this.grpServices.Controls.Add(this.btnClearAll);
            this.grpServices.Controls.Add(this.btnRemoveService);
            this.grpServices.Controls.Add(this.btnAddService);
            this.grpServices.Controls.Add(this.nudQuantity);
            this.grpServices.Controls.Add(this.lblQty);
            this.grpServices.Controls.Add(this.cmbAvailableServices);
            this.grpServices.Controls.Add(this.lblService);
            this.grpServices.Controls.Add(this.lblSelectedServices);
            this.grpServices.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpServices.Location = new System.Drawing.Point(12, 70);
            this.grpServices.Name = "grpServices";
            this.grpServices.Size = new System.Drawing.Size(400, 420);
            this.grpServices.TabIndex = 1;
            this.grpServices.TabStop = false;
            this.grpServices.Text = "📋 Выбор услуг";
            // 
            // lblService
            // 
            this.lblService.AutoSize = true;
            this.lblService.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblService.Location = new System.Drawing.Point(20, 30);
            this.lblService.Name = "lblService";
            this.lblService.Size = new System.Drawing.Size(48, 15);
            this.lblService.TabIndex = 0;
            this.lblService.Text = "Услуга:";
            // 
            // cmbAvailableServices
            // 
            this.cmbAvailableServices.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbAvailableServices.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbAvailableServices.Location = new System.Drawing.Point(80, 27);
            this.cmbAvailableServices.Name = "cmbAvailableServices";
            this.cmbAvailableServices.Size = new System.Drawing.Size(300, 23);
            this.cmbAvailableServices.TabIndex = 1;
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQty.Location = new System.Drawing.Point(20, 65);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(69, 15);
            this.lblQty.TabIndex = 2;
            this.lblQty.Text = "Количество:";
            // 
            // nudQuantity
            // 
            this.nudQuantity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudQuantity.Location = new System.Drawing.Point(95, 63);
            this.nudQuantity.Minimum = 1;
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(80, 23);
            this.nudQuantity.TabIndex = 3;
            this.nudQuantity.Value = 1;
            this.nudQuantity.ValueChanged += new System.EventHandler(this.nudQuantity_ValueChanged);
            // 
            // btnAddService
            // 
            this.btnAddService.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnAddService.FlatStyle = FlatStyle.Flat;
            this.btnAddService.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddService.ForeColor = System.Drawing.Color.White;
            this.btnAddService.Location = new System.Drawing.Point(190, 60);
            this.btnAddService.Name = "btnAddService";
            this.btnAddService.Size = new System.Drawing.Size(100, 30);
            this.btnAddService.TabIndex = 4;
            this.btnAddService.Text = "+ Добавить";
            this.btnAddService.UseVisualStyleBackColor = false;
            this.btnAddService.Click += new System.EventHandler(this.BtnAddService_Click);
            // 
            // lblSelectedServices
            // 
            this.lblSelectedServices.AutoSize = true;
            this.lblSelectedServices.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSelectedServices.Location = new System.Drawing.Point(20, 105);
            this.lblSelectedServices.Name = "lblSelectedServices";
            this.lblSelectedServices.Size = new System.Drawing.Size(112, 15);
            this.lblSelectedServices.TabIndex = 5;
            this.lblSelectedServices.Text = "Выбранные услуги:";
            // 
            // lstSelectedServices
            // 
            this.lstSelectedServices.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstSelectedServices.FormattingEnabled = true;
            this.lstSelectedServices.ItemHeight = 15;
            this.lstSelectedServices.Location = new System.Drawing.Point(20, 125);
            this.lstSelectedServices.Name = "lstSelectedServices";
            this.lstSelectedServices.Size = new System.Drawing.Size(360, 199);
            this.lstSelectedServices.TabIndex = 6;
            // 
            // btnRemoveService
            // 
            this.btnRemoveService.BackColor = System.Drawing.Color.FromArgb(241, 196, 15);
            this.btnRemoveService.FlatStyle = FlatStyle.Flat;
            this.btnRemoveService.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemoveService.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnRemoveService.Location = new System.Drawing.Point(20, 340);
            this.btnRemoveService.Name = "btnRemoveService";
            this.btnRemoveService.Size = new System.Drawing.Size(170, 35);
            this.btnRemoveService.TabIndex = 7;
            this.btnRemoveService.Text = "− Удалить выбранную";
            this.btnRemoveService.UseVisualStyleBackColor = false;
            this.btnRemoveService.Click += new System.EventHandler(this.BtnRemoveService_Click);
            // 
            // btnClearAll
            // 
            this.btnClearAll.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnClearAll.FlatStyle = FlatStyle.Flat;
            this.btnClearAll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearAll.ForeColor = System.Drawing.Color.White;
            this.btnClearAll.Location = new System.Drawing.Point(210, 340);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(170, 35);
            this.btnClearAll.TabIndex = 8;
            this.btnClearAll.Text = "🗑 Очистить все";
            this.btnClearAll.UseVisualStyleBackColor = false;
            this.btnClearAll.Click += new System.EventHandler(this.BtnClearAll_Click);
            // 
            // grpEmployee
            // 
            this.grpEmployee.Controls.Add(this.chkAutoCalculate);
            this.grpEmployee.Controls.Add(this.lblEmployee);
            this.grpEmployee.Controls.Add(this.cmbEmployees);
            this.grpEmployee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpEmployee.Location = new System.Drawing.Point(420, 70);
            this.grpEmployee.Name = "grpEmployee";
            this.grpEmployee.Size = new System.Drawing.Size(410, 100);
            this.grpEmployee.TabIndex = 2;
            this.grpEmployee.TabStop = false;
            this.grpEmployee.Text = "👨‍🔧 Выбор сотрудника";
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmployee.Location = new System.Drawing.Point(20, 35);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(69, 15);
            this.lblEmployee.TabIndex = 0;
            this.lblEmployee.Text = "Сотрудник:";
            // 
            // cmbEmployees
            // 
            this.cmbEmployees.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEmployees.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbEmployees.Location = new System.Drawing.Point(100, 32);
            this.cmbEmployees.Name = "cmbEmployees";
            this.cmbEmployees.Size = new System.Drawing.Size(290, 23);
            this.cmbEmployees.TabIndex = 1;
            this.cmbEmployees.SelectedIndexChanged += new System.EventHandler(this.cmbEmployees_SelectedIndexChanged);
            // 
            // chkAutoCalculate
            // 
            this.chkAutoCalculate.AutoSize = true;
            this.chkAutoCalculate.Checked = true;
            this.chkAutoCalculate.CheckState = CheckState.Checked;
            this.chkAutoCalculate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkAutoCalculate.Location = new System.Drawing.Point(100, 65);
            this.chkAutoCalculate.Name = "chkAutoCalculate";
            this.chkAutoCalculate.Size = new System.Drawing.Size(152, 19);
            this.chkAutoCalculate.TabIndex = 2;
            this.chkAutoCalculate.Text = "Автоматический расчет";
            this.chkAutoCalculate.UseVisualStyleBackColor = true;
            // 
            // grpResult
            // 
            this.grpResult.Controls.Add(this.lblResult);
            this.grpResult.Controls.Add(this.btnCalculate);
            this.grpResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpResult.Location = new System.Drawing.Point(420, 180);
            this.grpResult.Name = "grpResult";
            this.grpResult.Size = new System.Drawing.Size(410, 310);
            this.grpResult.TabIndex = 3;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "💰 Результат расчета";
            // 
            // lblResult
            // 
            this.lblResult.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.lblResult.BorderStyle = BorderStyle.FixedSingle;
            this.lblResult.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular);
            this.lblResult.Location = new System.Drawing.Point(20, 25);
            this.lblResult.Name = "lblResult";
            this.lblResult.Padding = new System.Windows.Forms.Padding(10);
            this.lblResult.Size = new System.Drawing.Size(370, 220);
            this.lblResult.TabIndex = 1;
            this.lblResult.Text = "Добавьте услуги для расчета";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnCalculate.FlatStyle = FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(20, 255);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(370, 45);
            this.btnCalculate.TabIndex = 0;
            this.btnCalculate.Text = "РАССЧИТАТЬ";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.BtnCalculate_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(850, 510);
            this.Controls.Add(this.grpResult);
            this.Controls.Add(this.grpEmployee);
            this.Controls.Add(this.grpServices);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form4";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Калькулятор услуг - Auto Wash";
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            this.grpServices.ResumeLayout(false);
            this.grpServices.PerformLayout();
            this.grpEmployee.ResumeLayout(false);
            this.grpEmployee.PerformLayout();
            this.grpResult.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}