using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalaryForecast_MVC_2_
{
    public class SalaryController
    {
        private SalaryModel model;
        private Form1 view;

        public SalaryController(Form1 view)
        {
            this.view = view;
        }

        public void Calculate()
        {
            try
            {
                double currentSalary = double.Parse(view.CurrentSalaryText);
                double inflationPercent = double.Parse(view.InflationText);
                int years = int.Parse(view.YearsText);

                model = new SalaryModel(currentSalary, inflationPercent, years);

                double forecastSalary = model.CalculateForecast();

                view.ResultText = $"Прогнозована зарплата: {forecastSalary:F2} грн";

                double totalInflation = Math.Pow(1 + model.InflationRate, model.Years) - 1;
                view.InfoText = $"Загальне зростання через інфляцію: {totalInflation:P2}";
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Помилка введення даних!\n\n" +
                    "• Зарплата та інфляція - числа з крапкою\n" +
                    "• Кількість років - ціле число\n" +
                    "• Усі поля обов'язкові для заповнення",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Несподівана помилка: {ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Clear()
        {
            view.ClearForm();
        }
    }
}
