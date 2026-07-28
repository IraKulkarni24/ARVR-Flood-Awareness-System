using UnityEngine;
using System.Collections;

public class SafeHouseTap : MonoBehaviour
{
    public GameObject savedObjectsHolder;
    public GameObject missionText;

    private bool isDone = false;

    void OnMouseDown()
    {
        if (!isDone)
        {
            ActivateSavedObjects();
            StartCoroutine(ShowMissionWithDelay());
            isDone = true;
        }
    }

    void ActivateSavedObjects()
    {
        foreach (Transform child in savedObjectsHolder.transform)
        {
            child.gameObject.SetActive(true);
        }
    }

    IEnumerator ShowMissionWithDelay()
    {
        yield return new WaitForSeconds(2f); // ⏳ delay
        missionText.SetActive(true);
    }
}
