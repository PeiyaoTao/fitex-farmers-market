using UnityEngine;

public class Orders_UI : MonoBehaviour
{
    public GameObject DailyOrdersPannel;
    public GameObject WeeklyOrdersPannel;
    // Start is called before the first frame update
    void Start()
    {
        DailyOrdersPannel.SetActive(true);
        WeeklyOrdersPannel.SetActive(false);
    }

    public void ToggleDailyOrders(){
        if(!DailyOrdersPannel.activeSelf){
            DailyOrdersPannel.SetActive(true);
            }  
        else
        {
          DailyOrdersPannel.SetActive(false);   
        }      
    }

     public void ToggleWeeklyOrders(){
        if(!WeeklyOrdersPannel.activeSelf){
            WeeklyOrdersPannel.SetActive(true);
            }  
        else
        {
          WeeklyOrdersPannel.SetActive(false);   
        }      
    }
}
