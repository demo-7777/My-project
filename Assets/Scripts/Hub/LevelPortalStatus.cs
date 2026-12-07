using UnityEngine;
using TMPro;

public class LevelPortalStatus : MonoBehaviour
{
    public string levelName = "Level 01";
    public string completionKey = "Level01Complete";

    public TMP_Text statusText;

    void Start()
    {
        UpdateStatus();
    }

    void UpdateStatus()
    {
        bool completed =
            PlayerPrefs.GetInt(completionKey, 0) == 1;

        if (completed)
        {
            statusText.text =
                levelName + "\nLevel Complete";
        }
        else
        {
            statusText.text =
                levelName + "\nLevel Incomplete";
        }
    }
}
