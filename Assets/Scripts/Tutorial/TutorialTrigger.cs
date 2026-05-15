using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    [SerializeField] TutorialPopup popupPrefab;
    [SerializeField] string message;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered) return;
        if (!collision.CompareTag("Player")) return;

        triggered = true;

        TutorialPopup popup = Instantiate(popupPrefab, FindFirstObjectByType<Canvas>().transform);
        popup.Show(message);
    }
}