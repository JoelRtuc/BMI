namespace BMI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double weight, height;

            Console.WriteLine("This is a BMI calculator, enter your height in meters");
            height = double.Parse(Console.ReadLine());
            Console.WriteLine("enter your weight");
            weight = double.Parse(Console.ReadLine());
            Console.WriteLine("Is your input in metric or imperial?");
            string metricImperial = Console.ReadLine();

            Console.WriteLine("Your BMI is: " + CalculateBMI(weight, height, metricImperial));
        }

        static double CalculateBMI(double weightInKg, double heightInMeters, string metricImperial)
        {
            string metImpToUpper = metricImperial.ToUpper();

            if (metImpToUpper == "METRIC")
            {
                return weightInKg / (heightInMeters * heightInMeters);
            }
            else if (metImpToUpper == "IMPERIAL")
            {
                return 703 * (weightInKg / (heightInMeters * heightInMeters));
            }
            else
            {
                Console.WriteLine("Invalid input, please enter either 'metric' or 'imperial'");
                return 0;
            }
        }
    }   
}
