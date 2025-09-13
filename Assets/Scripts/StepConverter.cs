using System.Collections.Generic;

public class StepConverter
{

    private readonly Dictionary<string, int> conversion;


    public StepConverter()
    {
        // Conversion data collected from: https://getfit.mit.edu/sites/default/files/resource/Convert_activities_to_steps.pdf
        conversion = new Dictionary<string, int> 
        {
            {"Aerobics", 150},
            {"Baseball", 110},
            {"Basketball", 240},
            {"Bicycling", 170},
            {"Calisthenics", 100},
            {"Climbing", 270},
            {"Dancing", 110},
            {"Football", 200},
            {"Frisbee", 90},
            {"Hiking", 170},
            {"Hockey", 260},
            {"Martial Arts", 230},
            {"Running", 350},
            {"Soccer", 170},
            {"Softball", 140},
            {"Swimming", 180},
            {"Tennis", 230},
            {"Walking", 120},
            {"Weight Lifting", 100},
            {"Yoga", 50}
        };
    }

    public int ConvertActivity(string activity) 
    {
        if (activity == null || activity.Length == 0 || !conversion.TryGetValue(activity, out int steps))
        {
            return 0;
        }
        else
        {
            return steps;
        }
    }
}
