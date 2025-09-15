namespace BMI
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("This is a BMI calculator, enter your height");

        }

        static double CalculateBMI(double weightInKg, double heightInMeters)
        {
            if (heightInMeters <= 0)
            {
                throw new ArgumentException("Height must be greater than zero.");
            }
            return weightInKg / (heightInMeters * heightInMeters);
        }
    }
}
