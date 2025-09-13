using UnityEngine;

public class GroupUIManager : MonoBehaviour
{
    public static GroupUIManager instance;

    public GameObject listChallegesUI;
    public GameObject challengeUI;
    public GameObject searchGroupUI;
    public GameObject createGroupUI;
    public GameObject challengeDetailsUI;
    public GameObject challengeFinishedUI;

    public GameObject mainGroupUI;
    public GameObject activeUI;


    private void Awake()
    {
        if (instance == null)
        {
            GameObject[] screens = new GameObject[] { listChallegesUI, challengeUI, searchGroupUI, createGroupUI, challengeDetailsUI, challengeFinishedUI };
            foreach (GameObject screen in screens)
                screen.SetActive(false);

            instance = this;
        }
        else
        {
            Debug.Log("Instance already exists, destroying object");
            Destroy(this);
        }
    }

    public void ListChallengeScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        if (mainGroupUI != null)
            mainGroupUI.SetActive(false);

        listChallegesUI.SetActive(true);
        mainGroupUI = listChallegesUI;
    }

    public void ChallengeScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        if (mainGroupUI != null)
            mainGroupUI.SetActive(false);

        challengeUI.SetActive(true);
        mainGroupUI = challengeUI;
    }

    public void SearchGroupScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        searchGroupUI.SetActive(true);
        activeUI = searchGroupUI;
    }

    public void CreateGroupScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        createGroupUI.SetActive(true);
        activeUI = createGroupUI;
    }

    public void ChallengeDetailsScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        if (mainGroupUI != null)
            mainGroupUI.SetActive(false);

        challengeDetailsUI.SetActive(true);
        mainGroupUI = challengeDetailsUI;
    }

    public void ChallengeFinishedScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        if (mainGroupUI != null)
            mainGroupUI.SetActive(false);

        challengeFinishedUI.SetActive(true);
        mainGroupUI = challengeFinishedUI;
    }
}
