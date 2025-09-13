using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager current;
    public GameObject canvas;

    public void Awake() {
        current = this;
    }

    public void getEXP(int amount) {
        XPAddedGameEvent info = new XPAddedGameEvent(amount);
        EventManager.Instance.QueueEvent(info);
    }

    public void getGold(int amount) {
        //todo - need to check if it will result in debt!!!! if so call and edit on not enough
        CurrencyChangeGameEvent info = new CurrencyChangeGameEvent(amount);
        EventManager.Instance.QueueEvent(info);
    }

    public void addSteps(int amount) {
        AddStepsGameEvent info = new AddStepsGameEvent(amount);
        EventManager.Instance.QueueEvent(info);
    }
}
