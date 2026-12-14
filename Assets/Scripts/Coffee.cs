using UnityEngine;

public class Coffee : Interactable
{
    [SerializeField] private float energyAmount = 30f;

    void Start()
    {
        displayName = "Coffee";
    }

    protected override void Apply(Developer dev)
    {
        base.Apply(dev);
        dev.Energy += energyAmount;
    }
}
