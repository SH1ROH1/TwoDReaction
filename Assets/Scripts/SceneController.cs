using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SceneController : MonoBehaviour
{
    public const int gridRows = 2;
    public const int gridCols = 4;
    public const float offsetX = 2f;
    public const float offsetY = 2.5f;

    [SerializeField] private MemoryCard originalCard;
    [SerializeField] private Sprite[] images;
    [SerializeField] private TextMesh scoreLabel;

    private MemoryCard _firstRevealed;
    private MemoryCard _secondRevealed;
    private int _score;

    public bool canReveal
    {
        get { return _secondRevealed == null; }
    }

    private void Start()
    {
        if (!ValidateSetup())
        {
            enabled = false;
            return;
        }

        Vector3 startPosition = originalCard.transform.position;
        int[] cardIds = new int[gridRows * gridCols];

        for (int i = 0; i < cardIds.Length; i++)
        {
            cardIds[i] = i / 2;
        }

        ShuffleArray(cardIds);
        _score = 0;
        scoreLabel.text = "Score: 0";

        for (int column = 0; column < gridCols; column++)
        {
            for (int row = 0; row < gridRows; row++)
            {
                MemoryCard card = column == 0 && row == 0
                    ? originalCard
                    : Instantiate(originalCard);

                int index = row * gridCols + column;
                int id = cardIds[index];
                card.SetCard(id, images[id]);

                float x = startPosition.x + offsetX * column;
                float y = startPosition.y + offsetY * row;
                card.transform.position = new Vector3(x, y, startPosition.z);
            }
        }
    }

    private bool ValidateSetup()
    {
        if (originalCard == null)
        {
            Debug.LogError("Assign the original card in the SceneController Inspector.", this);
            return false;
        }

        if (scoreLabel == null)
        {
            Debug.LogError("Assign the score label in the SceneController Inspector.", this);
            return false;
        }

        int expectedImageCount = gridRows * gridCols / 2;
        if (images == null || images.Length != expectedImageCount)
        {
            Debug.LogError("Assign exactly four card images in the SceneController Inspector.", this);
            return false;
        }

        for (int i = 0; i < images.Length; i++)
        {
            if (images[i] == null)
            {
                Debug.LogError("All four card image slots must be assigned.", this);
                return false;
            }
        }

        return true;
    }

    private static void ShuffleArray(int[] numbers)
    {
        for (int i = numbers.Length - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            int value = numbers[i];
            numbers[i] = numbers[randomIndex];
            numbers[randomIndex] = value;
        }
    }

    public void CardRevealed(MemoryCard card)
    {
        if (card == null || !canReveal)
        {
            return;
        }

        if (_firstRevealed == null)
        {
            _firstRevealed = card;
            return;
        }

        _secondRevealed = card;
        StartCoroutine(CheckMatch());
    }

    private IEnumerator CheckMatch()
    {
        if (_firstRevealed.id == _secondRevealed.id)
        {
            _score++;
            scoreLabel.text = "Score: " + _score;
        }
        else
        {
            yield return new WaitForSeconds(0.5f);
            _firstRevealed.Unreveal();
            _secondRevealed.Unreveal();
        }

        _firstRevealed = null;
        _secondRevealed = null;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
