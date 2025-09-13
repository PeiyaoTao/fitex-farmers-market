using UnityEngine;

public class PopUpManager: MonoBehaviour
{
    public void ClosePopUp()
    {
        Destroy(gameObject.transform.parent.gameObject);
    }
}
