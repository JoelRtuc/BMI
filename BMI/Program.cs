namespace BMI
{
    internal class Program
    {
        static void Main()
        {
            double weight, height;

            Console.WriteLine("This is a BMI calculator, enter your height in meters");
            height = double.Parse(Console.ReadLine());
            Console.WriteLine("enter your weight");
            weight = double.Parse(Console.ReadLine());
            Console.WriteLine("Is your input in metric or imperial?");
            string metricImperial = Console.ReadLine();

            Console.WriteLine("Your BMI is: " + CalculateBMI(weight, height, metricImperial));
            //man kan också göra såhär: Console.WriteLine("Your BMI is: " + CalculateBMI(heightInMeters: height, weightInKg: weight, metricImperial: metricImperial))
        }

        static double CalculateBMI(double weightInKg, double heightInMeters, string metricImperial)
        {
            if(weightInKg <= 0 || heightInMeters <= 0)
            {
                Console.WriteLine("Weight and height must be greater than zero.");
                Main();
                return 0;
            }

            string metImpToUpper = metricImperial.ToUpper();

            if (metImpToUpper == "METRIC")
            {
                return Math.Round(weightInKg / (heightInMeters * heightInMeters), 2);
            }
            else if (metImpToUpper == "IMPERIAL")
            {
                return Math.Round(703 * (weightInKg / (heightInMeters * heightInMeters)), 2);
            }
            else
            {
                Console.WriteLine("Invalid input, please enter either 'metric' or 'imperial'");
                return 0;
            }
        }
    }   
}
