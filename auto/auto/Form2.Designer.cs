namespace auto
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private ListBox lstServices;
        private TextBox txtName, txtPrice;
        private Button btnAdd, btnEdit, btnDelete;
        private Label lblName, lblPrice;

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
            this.lstServices = new ListBox();
            this.txtName = new TextBox();
            this.txtPrice = new TextBox();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            this.lblName = new Label();
            this.lblPrice = new Label();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, 20);
            this.lblName.Text = "Название:";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(20, 60);
            this.lblPrice.Text = "Цена:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(120, 17);
            this.txtName.Size = new System.Drawing.Size(150, 23);
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(120, 57);
            this.txtPrice.Size = new System.Drawing.Size(150, 23);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(20, 100);
            this.btnAdd.Size = new System.Drawing.Size(100, 35);
            this.btnAdd.Text = "Добавить";
            this.btnAdd.Click += new EventHandler(BtnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(130, 100);
            this.btnEdit.Size = new System.Drawing.Size(100, 35);
            this.btnEdit.Text = "Редактировать";
            this.btnEdit.Click += new EventHandler(BtnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(240, 100);
            this.btnDelete.Size = new System.Drawing.Size(100, 35);
            this.btnDelete.Text = "Удалить";
            this.btnDelete.Click += new EventHandler(BtnDelete_Click);
            // 
            // lstServices
            // 
            this.lstServices.FormattingEnabled = true;
            this.lstServices.Location = new System.Drawing.Point(20, 150);
            this.lstServices.Size = new System.Drawing.Size(360, 244);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(410, 420);
            this.Controls.Add(this.lstServices);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblName);
            this.Text = "Услуги автомойки";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}