using System.ComponentModel;

namespace Forethought.Tools
{
    public static class FinancialTools
    {

        // Calculates compound investment growth based on an initial investment, assumed annual return and number of years.

        [Description("Calculate the estimated growth of an investment over a specified number of years.")]
        public static double CalculateGrowth(
            [Description("Initial investment amount")] double initialInvestment,
            [Description("Expected annual return as a percentage")] double annualReturn,
            [Description("Number of years invested")] int years)
        {

            // Prevent invalid investment parameters and excessive calculation periods.
            if (initialInvestment <= 0 || initialInvestment > 1000000000 ||
                annualReturn < -100 || annualReturn > 100 ||
                years <= 0 || years > 500)               // Allow for investments passed down through multiple generations.
            {
                throw new ArgumentException("Invalid investment parameters.");
            }

            // Convert the annual return percentage to a decimal.
            double rate = annualReturn / 100;           // Breakpoint for testing financial tool execution.

            // Calculate the future value using compound interest.
            double futureValue = initialInvestment * Math.Pow(1 + rate, years);

            return Math.Round(futureValue, 2);
        }
    }
}