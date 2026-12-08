using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public sealed class UIButton : MonoBehaviour
{
    [SerializeField] private GameObject targetObject;
    [SerializeField] private string targetMessage;

    public Color highlightColor = Color.cyan;

    private SpriteRenderer _spriteRenderer;
    private Vector3 _originalScale;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalScale = transform.localScale;
    }

    private void OnMouseOver()
    {
        _spriteRenderer.color = highlightColor;
    }

    private void OnMouseExit()
    {
        _spriteRenderer.color = Color.white;
        transform.localScale = _originalScale;
    }

    private void OnMouseDown()
    {
        transform.localScale = _originalScale * 1.1f;
    }

    private void OnMouseUp()
    {
        transform.localScale = _originalScale;

        if (targetObject == null || string.IsNullOrWhiteSpace(targetMessage))
        {
            Debug.LogError("Assign a target object and message in the UIButton Inspector.", this);
            return;
        }

        targetObject.SendMessage(targetMessage);
    }
}
