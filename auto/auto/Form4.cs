using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace auto
{
    public partial class Form4 : Form
    {
        private List<Service> services = new List<Service>();
        private List<Employee> employees = new List<Employee>();
        private List<SelectedService> selectedServices = new List<SelectedService>();

        public Form4()
        {
            InitializeComponent();
            LoadData();
            UpdateSelectedServicesList();
        }

        private void LoadData()
        {
            // Загрузка услуг
            services.Add(new Service { Name = "Мойка кузова", Price = 500 });
            services.Add(new Service { Name = "Химчистка салона", Price = 1500 });
            services.Add(new Service { Name = "Полировка", Price = 2000 });
            services.Add(new Service { Name = "Чернение резины", Price = 300 });
            services.Add(new Service { Name = "Мойка двигателя", Price = 1000 });
            services.Add(new Service { Name = "Озонирование", Price = 800 });
            services.Add(new Service { Name = "Нано-керамика", Price = 5000 });
            services.Add(new Service { Name = "Антидождь", Price = 600 });

            // Привязка к комбобоксу
            cmbAvailableServices.DataSource = null;
            cmbAvailableServices.DataSource = services;
            cmbAvailableServices.DisplayMember = "DisplayName";

            // Загрузка сотрудников
            employees.Add(new Employee { Name = "Иван", Rating = 4.5m, ExperienceYears = 5 });
            employees.Add(new Employee { Name = "Петр", Rating = 3.8m, ExperienceYears = 2 });
            employees.Add(new Employee { Name = "Мария", Rating = 5.0m, ExperienceYears = 8 });
            employees.Add(new Employee { Name = "Алексей", Rating = 4.2m, ExperienceYears = 3 });
            employees.Add(new Employee { Name = "Елена", Rating = 4.9m, ExperienceYears = 6 });

            cmbEmployees.DataSource = null;
            cmbEmployees.DataSource = employees;
            cmbEmployees.DisplayMember = "DisplayInfo";
            cmbEmployees.SelectedIndex = 0;
        }

        private void BtnAddService_Click(object sender, EventArgs e)
        {
            if (cmbAvailableServices.SelectedItem is Service service)
            {
                int quantity = (int)nudQuantity.Value;

                // Проверяем, не добавлена ли уже эта услуга
                var existing = selectedServices.FirstOrDefault(s => s.Service.Name == service.Name);
                if (existing != null)
                {
                    existing.Quantity += quantity;
                }
                else
                {
                    selectedServices.Add(new SelectedService { Service = service, Quantity = quantity });
                }

                UpdateSelectedServicesList();

                if (chkAutoCalculate.Checked)
                {
                    CalculateTotal();
                }
            }
        }

        private void BtnRemoveService_Click(object sender, EventArgs e)
        {
            if (lstSelectedServices.SelectedItem is SelectedService selected)
            {
                selectedServices.Remove(selected);
                UpdateSelectedServicesList();

                if (chkAutoCalculate.Checked)
                {
                    CalculateTotal();
                }
            }
        }

        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            selectedServices.Clear();
            UpdateSelectedServicesList();

            if (chkAutoCalculate.Checked)
            {
                CalculateTotal();
            }
        }

        private void UpdateSelectedServicesList()
        {
            lstSelectedServices.DataSource = null;
            lstSelectedServices.DataSource = selectedServices;
            lstSelectedServices.DisplayMember = "DisplayName";

            // Обновляем общую сумму
            decimal total = selectedServices.Sum(s => s.Service.Price * s.Quantity);
            lblTotalAmount.Text = $"{total:N0} руб.";

            if (total > 0)
            {
                lblTotalAmount.ForeColor = Color.FromArgb(46, 204, 113);
            }
            else
            {
                lblTotalAmount.ForeColor = Color.FromArgb(231, 76, 60);
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            if (selectedServices.Count == 0)
            {
                lblResult.Text = "⚠️ Пожалуйста, добавьте хотя бы одну услугу!";
                return;
            }

            if (cmbEmployees.SelectedItem is Employee emp)
            {
                decimal totalForClient = selectedServices.Sum(s => s.Service.Price * s.Quantity);

                // Расчет доли сотрудника
                decimal percent = 0.30m + (emp.ExperienceYears * 0.01m) + (emp.Rating * 0.02m);
                if (percent > 0.70m) percent = 0.70m;
                if (percent < 0.20m) percent = 0.20m;

                decimal employeeShare = totalForClient * percent;
                decimal companyShare = totalForClient - employeeShare;

                // Формируем детализированный вывод
                string servicesList = "";
                foreach (var item in selectedServices)
                {
                    servicesList += $"   • {item.Service.Name} x {item.Quantity} = {item.Service.Price * item.Quantity:N0} руб.\r\n";
                }

                lblResult.Text = $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\r\n" +
                                $"📋 ВЫБРАННЫЕ УСЛУГИ:\r\n" +
                                $"{servicesList}" +
                                $"────────────────────────────────────────\r\n" +
                                $"💰 ИТОГО К ОПЛАТЕ: {totalForClient:N2} руб.\r\n" +
                                $"\r\n" +
                                $"👨‍🔧 СОТРУДНИК: {emp.Name}\r\n" +
                                $"⭐ Рейтинг: {emp.Rating:F1} ★\r\n" +
                                $"📅 Опыт: {emp.ExperienceYears} лет\r\n" +
                                $"📊 Процент сотруднику: {percent * 100:F1}%\r\n" +
                                $"────────────────────────────────────────\r\n" +
                                $"👤 Доля сотрудника: {employeeShare:F2} руб.\r\n" +
                                $"🏢 Доля компании: {companyShare:F2} руб.\r\n" +
                                $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
            }
        }

        private void nudQuantity_ValueChanged(object sender, EventArgs e)
        {
            // Ничего не делаем, ждем нажатия кнопки "Добавить"
        }

        private void cmbEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chkAutoCalculate.Checked && selectedServices.Count > 0)
            {
                CalculateTotal();
            }
        }
    }

    public class SelectedService
    {
        public Service Service { get; set; }
        public int Quantity { get; set; }
        public string DisplayName => $"{Service.Name} x{Quantity} = {Service.Price * Quantity:N0} руб.";
    }
}