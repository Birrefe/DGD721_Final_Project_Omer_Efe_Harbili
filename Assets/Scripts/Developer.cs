using UnityEngine;

// Main Character: the player-controlled devevloper
// Moves with WASD / arrow keys, holds the left mouse button to vauum up errors
public class Developer : MonoBehaviour
{

    // Values set in the Inspector (private but visible thanks to [SerializeField])
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float vacuumRange = 6f; // how far the vacuum reaches
    [SerializeField] private float vacuumSpeed = 8f; // how fast errors fly toward us

    // The real data hidden from other scripts
    private float energy;
    private bool isVacuuming;

    public float Energy
    {
        get { return energy; }
        set
        {
            // Guard: never below 0 never above maxEnergy
            energy = Mathf.Clamp(value, 0f, maxEnergy);
            Debug.Log("Energy: " + energy);
        }
    }

    // Calculated Property (get only); true when energy is 0
    public bool IsBurnedOut
    {
        get { return energy <= 0f; }
    }

    public bool IsVacuuming
    {
        get { return isVacuuming; }
    }

    public float VacuumRange
    {
        get { return vacuumRange; }
    }

    public float VacuumSpeed
    {
        get { return vacuumSpeed; }
    }

    void Start()
    {
        Energy = maxEnergy;
        isVacuuming = false;
    }

    void Update()
    {
        // A burned-out developer cannot move or vacuum
        if (IsBurnedOut)
        {
            isVacuuming = false;
            return;
        }

        // Movement
        float x = Input.GetAxis("Horizontal"); // A/D or left/right
        float z = Input.GetAxis("Vertical"); // W/S or up/down

        Vector3 move = new Vector3(x, 0f, z);
        transform.Translate(move * moveSpeed * Time.deltaTime);

        // Vacuum is on while the left mouse button is held down 
        isVacuuming = Input.GetMouseButton(0);
    }
}