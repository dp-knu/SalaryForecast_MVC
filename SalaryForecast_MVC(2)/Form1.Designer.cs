namespace SalaryForecast_MVC_2_
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblCurrentSalary = new System.Windows.Forms.Label();
            this.txtCurrentSalary = new System.Windows.Forms.MaskedTextBox();
            this.txtInflation = new System.Windows.Forms.MaskedTextBox();
            this.lblInflation = new System.Windows.Forms.Label();
            this.txtYears = new System.Windows.Forms.MaskedTextBox();
            this.lblYears = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblCurrentSalary
            // 
            this.lblCurrentSalary.AutoSize = true;
            this.lblCurrentSalary.Location = new System.Drawing.Point(20, 20);
            this.lblCurrentSalary.Name = "lblCurrentSalary";
            this.lblCurrentSalary.Size = new System.Drawing.Size(128, 13);
            this.lblCurrentSalary.TabIndex = 0;
            this.lblCurrentSalary.Text = "Поточна зарплата (грн):";
            // 
            // txtCurrentSalary
            // 
            this.txtCurrentSalary.Location = new System.Drawing.Point(170, 20);
            this.txtCurrentSalary.Name = "txtCurrentSalary";
            this.txtCurrentSalary.Size = new System.Drawing.Size(100, 20);
            this.txtCurrentSalary.TabIndex = 1;
            this.txtCurrentSalary.Text = "50000";
            // 
            // txtInflation
            // 
            this.txtInflation.Location = new System.Drawing.Point(170, 60);
            this.txtInflation.Name = "txtInflation";
            this.txtInflation.Size = new System.Drawing.Size(100, 20);
            this.txtInflation.TabIndex = 3;
            this.txtInflation.Text = "7";
            // 
            // lblInflation
            // 
            this.lblInflation.AutoSize = true;
            this.lblInflation.Location = new System.Drawing.Point(20, 60);
            this.lblInflation.Name = "lblInflation";
            this.lblInflation.Size = new System.Drawing.Size(102, 13);
            this.lblInflation.TabIndex = 2;
            this.lblInflation.Text = "Інфляція (% на рік):";
            // 
            // txtYears
            // 
            this.txtYears.Location = new System.Drawing.Point(170, 100);
            this.txtYears.Name = "txtYears";
            this.txtYears.Size = new System.Drawing.Size(100, 20);
            this.txtYears.TabIndex = 5;
            this.txtYears.Text = "5";
            // 
            // lblYears
            // 
            this.lblYears.AutoSize = true;
            this.lblYears.Location = new System.Drawing.Point(20, 100);
            this.lblYears.Name = "lblYears";
            this.lblYears.Size = new System.Drawing.Size(85, 13);
            this.lblYears.TabIndex = 4;
            this.lblYears.Text = "Кількість років:";
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(170, 140);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(75, 23);
            this.btnCalculate.TabIndex = 6;
            this.btnCalculate.Text = "Розрахувати";
            this.btnCalculate.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(280, 140);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(20, 180);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(62, 13);
            this.lblResult.TabIndex = 8;
            this.lblResult.Text = "Результат:";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(20, 210);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(125, 13);
            this.lblInfo.TabIndex = 9;
            this.lblInfo.Text = "Додаткова інформація:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(438, 389);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtYears);
            this.Controls.Add(this.lblYears);
            this.Controls.Add(this.txtInflation);
            this.Controls.Add(this.lblInflation);
            this.Controls.Add(this.txtCurrentSalary);
            this.Controls.Add(this.lblCurrentSalary);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCurrentSalary;
        private System.Windows.Forms.MaskedTextBox txtCurrentSalary;
        private System.Windows.Forms.MaskedTextBox txtInflation;
        private System.Windows.Forms.Label lblInflation;
        private System.Windows.Forms.MaskedTextBox txtYears;
        private System.Windows.Forms.Label lblYears;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblInfo;
    }
}

