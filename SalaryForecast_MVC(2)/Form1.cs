using System;
using System.Windows.Forms;

namespace SalaryForecast_MVC_2_
{
    public partial class Form1 : Form
    {
        private SalaryController controller;

        public Form1()
        {
            InitializeComponent();
            controller = new SalaryController(this);

            btnCalculate.Click += btnCalculate_Click;
            btnClear.Click += btnClear_Click;
            txtCurrentSalary.KeyDown += TextBox_KeyDown;
            txtInflation.KeyDown += TextBox_KeyDown;
            txtYears.KeyDown += TextBox_KeyDown;
        }

        public string CurrentSalaryText => txtCurrentSalary.Text;
        public string InflationText => txtInflation.Text;
        public string YearsText => txtYears.Text;

        public string ResultText
        {
            set => lblResult.Text = value;
        }

        public string InfoText
        {
            set => lblInfo.Text = value;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
                controller.Calculate();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            controller.Clear();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtCurrentSalary.Text) ||
                string.IsNullOrWhiteSpace(txtInflation.Text) ||
                string.IsNullOrWhiteSpace(txtYears.Text))
            {
                MessageBox.Show("Усі поля повинні бути заповнені!", "Попередження",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!double.TryParse(txtCurrentSalary.Text, out _) ||
                !double.TryParse(txtInflation.Text, out _) ||
                !int.TryParse(txtYears.Text, out int years) || years <= 0)
            {
                MessageBox.Show("Перевірте правильність введених даних:\n" +
                    "• Зарплата та інфляція — дійсні числа\n" +
                    "• Кількість років — додатне ціле число", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        public void ClearForm()
        {
            txtCurrentSalary.Clear();
            txtInflation.Clear();
            txtYears.Clear();
            lblResult.Text = "Результат:";
            lblInfo.Text = "Додаткова інформація:";
            txtCurrentSalary.Focus();
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnCalculate_Click(sender, e);
        }
    }
}