using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public sealed class MemoryCard : MonoBehaviour
{
    [SerializeField] private GameObject cardBack;
    [SerializeField] private SceneController controller;

    private SpriteRenderer _cardFace;
    private int _id;

    public int id
    {
        get { return _id; }
    }

    private void Awake()
    {
        _cardFace = GetComponent<SpriteRenderer>();
    }

    public void SetCard(int id, Sprite image)
    {
        _id = id;
        _cardFace.sprite = image;
    }

    private void OnMouseDown()
    {
        if (cardBack == null || controller == null)
        {
            Debug.LogError("Assign the card back and scene controller in the Inspector.", this);
            return;
        }

        if (cardBack.activeSelf && controller.canReveal)
        {
            cardBack.SetActive(false);
            controller.CardRevealed(this);
        }
    }

    public void Unreveal()
    {
        if (cardBack != null)
        {
            cardBack.SetActive(true);
        }
    }
}
