using UnityEngine;

public enum InteractableKind
{
    Laptop,
    Trader,
    Mechanic,
    Hunter,
    Guide,
    Bed,
    RaidDoor,
    Generic
}

public class Interactable : MonoBehaviour
{
    public InteractableKind kind = InteractableKind.Generic;
    public string title = "Объект";
    public string action = "Взаимодействовать";
    [TextArea(2, 6)] public string description = "";
    public float maxDistance = 2.6f;
}
