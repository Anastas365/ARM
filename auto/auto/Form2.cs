using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml.Linq;

namespace auto
{
    public partial class Form2 : Form
    {
        private List<Service> services = new List<Service>();

        public Form2()
        {
            InitializeComponent();
            LoadSampleData();
            RefreshList();
        }

        private void LoadSampleData()
        {
            services.Add(new Service { Name = "Мойка кузова", Price = 500 });
            services.Add(new Service { Name = "Химчистка салона", Price = 1500 });
            services.Add(new Service { Name = "Полировка", Price = 2000 });
        }

        private void RefreshList()
        {
            lstServices.DataSource = null;
            lstServices.DataSource = services;
            lstServices.DisplayMember = "DisplayName";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtName.Text) && decimal.TryParse(txtPrice.Text, out decimal price))
            {
                services.Add(new Service { Name = txtName.Text, Price = price });
                RefreshList();
                txtName.Clear();
                txtPrice.Clear();
            }
            else
            {
                MessageBox.Show("Введите корректные данные!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (lstServices.SelectedItem is Service selected)
            {
                if (!string.IsNullOrWhiteSpace(txtName.Text) && decimal.TryParse(txtPrice.Text, out decimal price))
                {
                    selected.Name = txtName.Text;
                    selected.Price = price;
                    RefreshList();
                }
                else
                {
                    MessageBox.Show("Введите корректные данные!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Выберите услугу для редактирования!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (lstServices.SelectedItem is Service selected)
            {
                services.Remove(selected);
                RefreshList();
            }
            else
            {
                MessageBox.Show("Выберите услугу для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    public class Service
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string DisplayName => $"{Name} - {Price} руб.";
    }
}