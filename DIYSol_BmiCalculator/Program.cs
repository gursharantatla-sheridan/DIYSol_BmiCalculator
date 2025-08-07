namespace DIYSol_BmiCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // get inputs
            Console.Write("Enter weight in Kgs: ");
            double weight = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter height in Meters: ");
            double height = Convert.ToDouble(Console.ReadLine());

            // calculate BMI
            double bmi = weight / (height * height);
            Console.WriteLine("\nBMI = " + bmi.ToString("F1"));

            // find BMI category
            if (bmi >= 40.0)
                Console.WriteLine("You fall under BMI Category - Obese class III");
            else if (bmi >= 35.0)
                Console.WriteLine("You fall under BMI Category - Obese class II");
            else if (bmi >= 30.0)
                Console.WriteLine("You fall under BMI Category - Obese class I");
            else if (bmi >= 25.0)
                Console.WriteLine("You fall under BMI Category - Overweight");
            else if (bmi >= 18.5)
                Console.WriteLine("You fall under BMI Category - Normal weight");
            else
                Console.WriteLine("You fall under BMI Category - Underweight");
        }
    }
}
