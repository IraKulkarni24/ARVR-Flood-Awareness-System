using UnityEngine;

public class GoatDisappear : MonoBehaviour
{
    void OnMouseDown()
    {
        Debug.Log("Goat Clicked");

        gameObject.SetActive(false);
    }
}