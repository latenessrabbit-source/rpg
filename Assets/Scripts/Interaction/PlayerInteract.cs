using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private float interactRadius = 3f;
    [SerializeField] private Key interactKey = Key.E;
    [SerializeField] private TextMeshProUGUI interactPrompt;

    private IInteractable nearest;

    private void Update()
    {
        DetectNearest();

        if (nearest != null && Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame)
            nearest.Interact();
    }

    private void DetectNearest()
    {
        var hits = Physics.OverlapSphere(transform.position, interactRadius);
        IInteractable best  = null;
        float bestDist = float.MaxValue;

        foreach (var hit in hits)
        {
            var interactable = hit.GetComponent<IInteractable>();
            if (interactable == null) continue;

            float dist = Vector3.Distance(transform.position, hit.transform.position);
            if (dist < bestDist) { bestDist = dist; best = interactable; }
        }

        nearest = best;

        if (interactPrompt != null)
        {
            interactPrompt.gameObject.SetActive(nearest != null);
            if (nearest != null)
                interactPrompt.text = $"[{interactKey}] {nearest.InteractLabel}";
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}
