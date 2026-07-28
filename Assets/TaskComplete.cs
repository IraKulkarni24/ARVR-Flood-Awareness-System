using UnityEngine;

public class TaskComplete : MonoBehaviour
{
    public GameObject nextArrow;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            transform.Find("arrow").gameObject.SetActive(false);

            nextArrow.SetActive(true);

            gameObject.SetActive(false);
        }
    }
}
