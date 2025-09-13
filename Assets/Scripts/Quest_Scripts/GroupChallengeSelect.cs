using UnityEngine;
using System;
using TMPro;

public class GroupChallengeSelect : MonoBehaviour
{
    public int Quest_Level;
    public GameObject List_Challenges;
    public GameObject ChallangeDetails;

    public OverviewGroupChallenges overviewGroupChallenges;

    public TMP_Text remainingTimeValue;


    void OnEnable()
    {
        DateTime now = DateTime.Now;
        DateTime nextSunday = now.AddDays((7 - (int)now.DayOfWeek) % 7).Date.AddHours(23).AddMinutes(59).AddSeconds(59);
        TimeSpan remaining_time = nextSunday - now;
        string remaining = string.Format("{0:%d}", remaining_time);

        remainingTimeValue.text = remaining;
    }

    public void ChooseChallenge(int level)
    {
        overviewGroupChallenges.UpdateQuests(level);
    }
}
