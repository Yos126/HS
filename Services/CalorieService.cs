namespace HS.Services;

public static class CalorieService
{
    public static int EstimateDailyCalories(double weightKg, double heightCm, int ageYears, bool isMale, string exerciseFrequency)
    {
        double bmr = isMale
            ? 10 * weightKg + 6.25 * heightCm - 5 * ageYears + 5
            : 10 * weightKg + 6.25 * heightCm - 5 * ageYears - 161;

        double factor = exerciseFrequency switch
        {
            var x when x?.Contains("Rarely") == true => 1.2,
            var x when x?.Contains("Sometimes") == true => 1.375,
            var x when x?.Contains("Often") == true => 1.55,
            var x when x?.Contains("Very active") == true => 1.725,
            _ => 1.375
        };

        return (int)(bmr * factor);
    }
}
