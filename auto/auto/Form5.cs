using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Windows.Forms;

namespace auto
{
    public partial class Form5 : Form
    {
        private Dictionary<DateTime, decimal> incomeHistory;
        private Random random = new Random();

        public Form5()
        {
            InitializeComponent();
            GenerateDemoData();
            UpdateStatistics();
        }

        private void GenerateDemoData()
        {
            incomeHistory = new Dictionary<DateTime, decimal>();

            // Генерация данных за последние 365 дней
            for (int i = 0; i < 365; i++)
            {
                DateTime date = DateTime.Today.AddDays(-i);
                // Случайный доход от 3000 до 25000 рублей
                decimal dailyIncome = random.Next(3000, 25000);
                incomeHistory[date] = dailyIncome;
            }
        }

        private void UpdateStatistics()
        {
            lstStats.Items.Clear();
            string period = cmbPeriod.SelectedItem.ToString();

            if (period == "День")
            {
                ShowDailyStats();
            }
            else if (period == "Неделя")
            {
                ShowWeeklyStats();
            }
            else if (period == "Месяц")
            {
                ShowMonthlyStats();
            }
            else if (period == "Год")
            {
                ShowYearlyStats();
            }
        }

        private void ShowDailyStats()
        {
            DateTime selectedDate = dtpDate.Value.Date;
            decimal income = incomeHistory.ContainsKey(selectedDate) ? incomeHistory[selectedDate] : 0;

            lstStats.Items.Add("═══════════════════════════════════");
            lstStats.Items.Add($"📅 ДАТА: {selectedDate:dd.MM.yyyy}");
            lstStats.Items.Add($"💰 ДОХОД: {income:N2} руб.");
            lstStats.Items.Add("═══════════════════════════════════");

            // Показываем последние 7 дней для сравнения
            lstStats.Items.Add("");
            lstStats.Items.Add("📊 ДИНАМИКА ЗА ПОСЛЕДНИЕ 7 ДНЕЙ:");
            lstStats.Items.Add("───────────────────────────────────");

            for (int i = 6; i >= 0; i--)
            {
                DateTime date = selectedDate.AddDays(-i);
                decimal dayIncome = incomeHistory.ContainsKey(date) ? incomeHistory[date] : 0;
                string bar = new string('█', (int)(dayIncome / 1000));
                lstStats.Items.Add($"{date:dd.MM}: {dayIncome:N0} руб. {bar}");
            }
        }

        private void ShowWeeklyStats()
        {
            DateTime startDate = dtpDate.Value.Date;
            DateTime endDate = startDate.AddDays(6);

            decimal totalWeek = 0;
            var dailyStats = new List<string>();

            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                decimal income = incomeHistory.ContainsKey(date) ? incomeHistory[date] : 0;
                totalWeek += income;
                dailyStats.Add($"{date:ddd dd.MM}: {income:N0} руб.");
            }

            lstStats.Items.Add("═══════════════════════════════════");
            lstStats.Items.Add($"📅 НЕДЕЛЯ: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}");
            lstStats.Items.Add($"💰 ИТОГО ЗА НЕДЕЛЮ: {totalWeek:N2} руб.");
            lstStats.Items.Add($"📊 СРЕДНИЙ ДОХОД В ДЕНЬ: {totalWeek / 7:N2} руб.");
            lstStats.Items.Add("═══════════════════════════════════");
            lstStats.Items.Add("");
            lstStats.Items.Add("📊 ПО ДНЯМ:");
            lstStats.Items.Add("───────────────────────────────────");

            foreach (var day in dailyStats)
            {
                lstStats.Items.Add(day);
            }
        }

        private void ShowMonthlyStats()
        {
            int year = dtpDate.Value.Year;
            int month = dtpDate.Value.Month;

            var monthlyData = new Dictionary<int, decimal>();
            decimal totalMonth = 0;
            int daysInMonth = DateTime.DaysInMonth(year, month);

            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime date = new DateTime(year, month, day);
                decimal income = incomeHistory.ContainsKey(date) ? incomeHistory[date] : 0;
                totalMonth += income;
            }

            lstStats.Items.Add("═══════════════════════════════════");
            lstStats.Items.Add($"📅 МЕСЯЦ: {month:00}.{year}");
            lstStats.Items.Add($"💰 ДОХОД ЗА МЕСЯЦ: {totalMonth:N2} руб.");
            lstStats.Items.Add($"📊 СРЕДНИЙ ДОХОД В ДЕНЬ: {totalMonth / daysInMonth:N2} руб.");
            lstStats.Items.Add("═══════════════════════════════════");

            // Сравнение с предыдущими месяцами
            lstStats.Items.Add("");
            lstStats.Items.Add("📊 СРАВНЕНИЕ С ПРЕДЫДУЩИМИ МЕСЯЦАМИ:");
            lstStats.Items.Add("───────────────────────────────────");

            for (int i = 2; i >= 0; i--)
            {
                DateTime prevDate = new DateTime(year, month, 1).AddMonths(-i);
                decimal prevTotal = 0;
                int prevDays = DateTime.DaysInMonth(prevDate.Year, prevDate.Month);

                for (int day = 1; day <= prevDays; day++)
                {
                    DateTime date = new DateTime(prevDate.Year, prevDate.Month, day);
                    decimal income = incomeHistory.ContainsKey(date) ? incomeHistory[date] : 0;
                    prevTotal += income;
                }

                string prefix = i == 0 ? "Текущий" : $"{i} мес. назад";
                lstStats.Items.Add($"{prefix} ({prevDate:MMMM yyyy}): {prevTotal:N0} руб.");
            }
        }

        private void ShowYearlyStats()
        {
            int year = (int)nudYear.Value;
            var monthlyTotals = new Dictionary<int, decimal>();
            decimal totalYear = 0;

            for (int month = 1; month <= 12; month++)
            {
                int daysInMonth = DateTime.DaysInMonth(year, month);
                decimal monthTotal = 0;

                for (int day = 1; day <= daysInMonth; day++)
                {
                    DateTime date = new DateTime(year, month, day);
                    decimal income = incomeHistory.ContainsKey(date) ? incomeHistory[date] : 0;
                    monthTotal += income;
                }

                monthlyTotals[month] = monthTotal;
                totalYear += monthTotal;
            }

            lstStats.Items.Add("═══════════════════════════════════");
            lstStats.Items.Add($"📅 ГОД: {year}");
            lstStats.Items.Add($"💰 ИТОГО ЗА ГОД: {totalYear:N2} руб.");
            lstStats.Items.Add($"📊 СРЕДНИЙ ДОХОД В МЕСЯЦ: {totalYear / 12:N2} руб.");
            lstStats.Items.Add("═══════════════════════════════════");
            lstStats.Items.Add("");
            lstStats.Items.Add("📊 ПО МЕСЯЦАМ:");
            lstStats.Items.Add("───────────────────────────────────");

            string[] monthNames = { "Янв", "Фев", "Мар", "Апр", "Май", "Июн", "Июл", "Авг", "Сен", "Окт", "Ноя", "Дек" };

            for (int month = 1; month <= 12; month++)
            {
                decimal monthTotal = monthlyTotals[month];
                int barLength = (int)(monthTotal / 10000);
                string bar = new string('█', barLength > 30 ? 30 : barLength);
                lstStats.Items.Add($"{monthNames[month - 1]}: {monthTotal,10:N0} руб. {bar}");
            }
        }

        private void cmbPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isYear = cmbPeriod.SelectedItem.ToString() == "Год";
            dtpDate.Visible = !isYear;
            nudYear.Visible = isYear;
            lblOr.Visible = isYear;

            UpdateStatistics();
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateStatistics();
        }

        private void nudYear_ValueChanged(object sender, EventArgs e)
        {
            UpdateStatistics();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция экспорта в разработке.\nДанные можно скопировать вручную.",
                "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}