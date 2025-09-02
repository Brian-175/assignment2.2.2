public class Maths
{
    public static int Num1 { get; set; }
    public static int Num2 { get; set; }
    public static int Num3 { get; set; }

    public static int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    public static decimal Add(decimal num1, decimal num2, decimal num3)
    {
        return num1 + num2 + num3;
    }

    public static float Multiply(float num1, float num2)
    {
        return num1 * num2;
    }

    public static float Multiply(float num1, float num2, float num3)
    {
        return num1 * num2 * num3;
    }
}
class Program
{
    void Menu()
    {
        Console.WriteLine("Choose a menu option:");
        int menuChoice = Convert.ToInt32(Console.ReadLine());
        switch (menuChoice)
                   
        }

    }
}
