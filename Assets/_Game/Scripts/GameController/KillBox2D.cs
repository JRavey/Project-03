using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class KillBox2D : MonoBehaviour
{
    [Header("Optional Filtering")]
    [Tooltip("Leave empty to destroy everything, or specify a tag like 'Ball' to only destroy specific objects.")]
    [SerializeField] private string targetTag = "";

    private void Awake()
    {
        // Automatically ensure the attached Collider2D acts as a trigger
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // If a tag is specified, ignore objects that don't match
        if (!string.IsNullOrEmpty(targetTag) && !other.CompareTag(targetTag))
        {
            return;
        }

        Destroy(other.gameObject);
    }
}
