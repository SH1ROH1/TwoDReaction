using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class MemoryCard : MonoBehaviour
{
    [SerializeField] private GameObject cardBack;

    public void OnMouseDown()
    {
        if (cardBack == null)
        {
            Debug.LogError("Assign the card back object in the Inspector.", this);
            return;
        }

        if (cardBack.activeSelf)
        {
            cardBack.SetActive(false);
        }
    }
}
