namespace HS.Services;

public interface IStepService
{
    bool IsSupported { get; }
    bool IsMonitoring { get; }
    int TodaySteps { get; }
    double TodayCaloriesBurned { get; }
    int GetTotalStepsInRange(DateTime startDate, DateTime endDate);
    double GetTotalCaloriesBurnedInRange(DateTime startDate, DateTime endDate);
    event EventHandler? StepsUpdated;
    void Start();
    void Stop();
}
