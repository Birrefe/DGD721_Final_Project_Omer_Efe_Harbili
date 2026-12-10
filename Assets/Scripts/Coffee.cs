using UnityEngine;

public class Coffee : MonoBehaviour
{
    [SerializeField] private float energyAmount = 30f;

    private void OnTriggerEnter(Collider other)
    {
        Developer dev = other.GetComponent<Developer>();

        if (dev != null )
        {
            Debug.Log("Coffee! +" + energyAmount + "energy");
            dev.Energy += energyAmount; 
            Destroy(gameObject);
        }
    }
}
