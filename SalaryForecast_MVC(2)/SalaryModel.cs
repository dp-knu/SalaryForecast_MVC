using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalaryForecast_MVC_2_
{
    public class SalaryModel
    {
        public double CurrentSalary { get; set; }
        public double InflationRate { get; set; }
        public int Years { get; set; }

        public SalaryModel(double currentSalary, double inflationRate, int years)
        {
            CurrentSalary = currentSalary;
            InflationRate = inflationRate / 100; 
            Years = years;
        }

        public double CalculateForecast()
        {
            return CurrentSalary * Math.Pow(1 + InflationRate, Years);
        }
    }
}
