using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml.Linq;

namespace auto
{
    public partial class Form3 : Form
    {
        private List<Employee> employees = new List<Employee>();

        public Form3()
        {
            InitializeComponent();
            LoadSampleEmployees();
            RefreshList();
        }

        private void LoadSampleEmployees()
        {
            employees.Add(new Employee { Name = "Иван", Rating = 4.5m, ExperienceYears = 5 });
            employees.Add(new Employee { Name = "Петр", Rating = 3.8m, ExperienceYears = 2 });
            employees.Add(new Employee { Name = "Мария", Rating = 5.0m, ExperienceYears = 8 });
            employees.Add(new Employee { Name = "Алексей", Rating = 4.2m, ExperienceYears = 3 });
            employees.Add(new Employee { Name = "Елена", Rating = 4.9m, ExperienceYears = 6 });
        }

        private void RefreshList()
        {
            lstEmployees.DataSource = null;
            lstEmployees.DataSource = employees;
            lstEmployees.DisplayMember = "DisplayInfo";
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtRating.Clear();
            txtExperience.Clear();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtName.Text) &&
                decimal.TryParse(txtRating.Text, out decimal rating) &&
                int.TryParse(txtExperience.Text, out int exp))
            {
                if (rating >= 0 && rating <= 5)
                {
                    employees.Add(new Employee { Name = txtName.Text, Rating = rating, ExperienceYears = exp });
                    RefreshList();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Рейтинг должен быть от 0 до 5!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Проверьте ввод данных!\nИмя - текст\nРейтинг - число от 0 до 5\nОпыт - целое число",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (lstEmployees.SelectedItem is Employee selected)
            {
                if (!string.IsNullOrWhiteSpace(txtName.Text) &&
                    decimal.TryParse(txtRating.Text, out decimal rating) &&
                    int.TryParse(txtExperience.Text, out int exp))
                {
                    if (rating >= 0 && rating <= 5)
                    {
                        selected.Name = txtName.Text;
                        selected.Rating = rating;
                        selected.ExperienceYears = exp;
                        RefreshList();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Рейтинг должен быть от 0 до 5!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Проверьте ввод данных!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для редактирования!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (lstEmployees.SelectedItem is Employee selected)
            {
                DialogResult result = MessageBox.Show($"Удалить сотрудника {selected.Name}?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    employees.Remove(selected);
                    RefreshList();
                    ClearFields();
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void lstEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstEmployees.SelectedItem is Employee selected)
            {
                txtName.Text = selected.Name;
                txtRating.Text = selected.Rating.ToString();
                txtExperience.Text = selected.ExperienceYears.ToString();
            }
        }
    }

    public class Employee
    {
        public string Name { get; set; }
        public decimal Rating { get; set; }
        public int ExperienceYears { get; set; }
        public string DisplayInfo => $"{Name} | Рейтинг: {Rating:F1} | Опыт: {ExperienceYears} лет";
    }
}