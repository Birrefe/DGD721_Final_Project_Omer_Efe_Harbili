using UnityEngine;

// Decreases the protected value: a red error block that drains energy
public class Error : MonoBehaviour
{
    [SerializeField] private string errorName = "NullReferenceException";
    [SerializeField] private int errorDamage = 20;

    private ErrorType errorType;
    private Developer developer;

    void Start()
    {
        // Create an object from the data class with "new"
        errorType = new ErrorType(errorName, errorDamage);
        developer = FindAnyObjectByType<Developer>();
    }

    void Update()
    {
        // Do nothing if there is no player or the vacuum is off
        if (developer == null || !developer.IsVacuuming)
        {
            return;
        }

        // How far are we from the developer
        float distance = Vector3.Distance(transform.position, developer.transform.position);

        // Inside the vacuum range move toward the developer
        if (distance <= developer.VacuumRange)
        {
            transform.position = Vector3.MoveTowards(
               transform.position,
               developer.transform.position,
               developer.VacuumSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Is the object that touched us the player?
        Developer dev = other.GetComponent<Developer>();

        if (dev != null)
        {
            Debug.Log("Hit " + errorType.Name + "! -" + errorType.Damage + " energy");
            dev.Energy -= errorType.Damage; // goes through the guard in the setter
            Destroy(gameObject);            // the error is "cleaned"
        }
    }

}