using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] protected string displayName = "Object";

    private void OnTriggerEnter(Collider other)
    {
        Developer dev = other.GetComponent<Developer>();

        if (dev != null)
        {
            Apply(dev);
            Destroy(gameObject);
        }
    }

    protected virtual void Apply(Developer dev)
    {
        Debug.Log("Developer touched " + displayName);
    }
}
