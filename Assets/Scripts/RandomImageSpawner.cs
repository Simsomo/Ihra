using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RandomImageSpawner : MonoBehaviour
{
    [SerializeField] private Sprite[] imageSprites;
    [SerializeField] private GameObject imagePrefab;
    [SerializeField] private Canvas canvas;
    [SerializeField] private float minSpawnTime = 2f;
    [SerializeField] private float maxSpawnTime = 5f;
    [SerializeField] private float moveSpeed = 500f; // Pixels per second

    private void Start()
    {
        if (imagePrefab == null)
        {
            Debug.LogError("Image Prefab is not assigned!");
            return;
        }
        if (canvas == null)
        {
            Debug.LogError("Canvas is not assigned!");
            return;
        }
        if (imageSprites == null || imageSprites.Length == 0)
        {
            Debug.LogError("No sprites assigned!");
            return;
        }

        StartCoroutine(SpawnRandomImages());
    }

    private IEnumerator SpawnRandomImages()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(waitTime);

            SpawnImage();
        }
    }

    private void SpawnImage()
    {
        if (imagePrefab == null || canvas == null) return;

        GameObject newImage = Instantiate(imagePrefab, canvas.transform);

        Image imageComponent = newImage.GetComponent<Image>();
        if (imageComponent != null && imageSprites.Length > 0)
        {
            int randomIndex = Random.Range(0, imageSprites.Length);
            imageComponent.sprite = imageSprites[randomIndex];
        }

        RectTransform rectTransform = newImage.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            // Get canvas height
            RectTransform canvasRect = canvas.GetComponent<RectTransform>();
            float canvasHeight = canvasRect.rect.height;

            // Start position: bottom of screen
            Vector2 startPosition = new Vector2(0, -canvasHeight / 2f - 100f);
            rectTransform.anchoredPosition = startPosition;

            // Add animation component
            ImageMover mover = newImage.AddComponent<ImageMover>();
            mover.Initialize(Vector2.zero, moveSpeed); // Move to center (0, 0)
        }

        newImage.AddComponent<ClickableImage>();
    }
}

public class ImageMover : MonoBehaviour
{
    private Vector2 targetPosition;
    private float speed;
    private RectTransform rectTransform;
    private bool hasReachedTarget = false;

    public void Initialize(Vector2 target, float moveSpeed)
    {
        targetPosition = target;
        speed = moveSpeed;
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (hasReachedTarget || rectTransform == null) return;

        // Move towards target
        Vector2 currentPosition = rectTransform.anchoredPosition;
        Vector2 newPosition = Vector2.MoveTowards(currentPosition, targetPosition, speed * Time.deltaTime);
        rectTransform.anchoredPosition = newPosition;

        // Check if reached center
        if (Vector2.Distance(newPosition, targetPosition) < 0.1f)
        {
            rectTransform.anchoredPosition = targetPosition;
            hasReachedTarget = true;
        }
    }
}

public class ClickableImage : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Destroy(gameObject);
    }
}
