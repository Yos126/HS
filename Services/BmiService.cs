namespace HS.Services;

public static class BmiService
{
    public static double? CalculateBmi(double weightKg, double heightCm)
    {
        if (heightCm <= 0) return null;
        var heightM = heightCm / 100;
        return Math.Round(weightKg / (heightM * heightM), 1);
    }

    public static string GetBmiCategory(double bmi)
    {
        if (bmi < 18.5) return "Underweight";
        if (bmi < 25) return "Normal";
        if (bmi < 30) return "Overweight";
        return "Obese";
    }
}
