
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// IDropHandler allows this object to detect
// when another UI object is dropped onto it.
public class RiceDropZone : MonoBehaviour, IDropHandler
{
    // The parent object that stores all the ingredients
    // that have been successfully placed on the rice.
    public RectTransform addedIngredients;

    // The size of each ingredient after placement.
    public float ingredientSize = 60f;
    public PolygonCollider2D riceCollider;//collider of the rice

    // The camera rendering the 2D game world.
    public Camera mainCamera;

    // The Sprite Renderer of the original rice.
    public SpriteRenderer riceRenderer;

    // Different versions of the rice sprite.
    public Sprite ricePlain;
    public Sprite riceMiso;
    public Sprite riceSoy;

    public AudioSource dropAudioSource;//audio source

    public GameObject mayoObject;//mayo game object

    // the current seasoning priority.
    // 0 = Plain rice
    // 1 = Miso rice
    // 2 = Soy sauce rice
    private int seasoningLevel = 0;

    [Header("Rice Growth Settings")]

    // Maximum number of times extra rice can be added.
    public int maxRiceAdditions = 4;

    // Increase by 10% of the original size each time.
    public float riceGrowthAmount = 0.1f;

    // Keep track of how many times rice has been added.
    private int riceCount = 0;

    // Remember the original scale of the rice.
    private Vector3 originalRiceScale;


    private void Start()
    {
        if (riceRenderer != null)
        {
            originalRiceScale =
                riceRenderer.transform.localScale;//remember the original rice size
        }
    }




    // Automatically called when the player releases
    // a draggable object over the RiceDropZone.
    public void OnDrop(PointerEventData eventData)
    {
        // Check whether the player was dragging anything.
        if (eventData.pointerDrag == null) return;

        // Find the DraggableIngredient script attached
        // to the original object being dragged.
        DraggableIngredient ingredient =
            eventData.pointerDrag
            .GetComponent<DraggableIngredient>();

        // If the dragged object is not an ingredient,
        // stop running this function.
        if (ingredient == null) return;

        if (riceCollider == null || mainCamera == null)
            return;

        // Convert the mouse position from screen space
        // into the 2D game world's coordinates.
        Vector2 worldPosition =
            mainCamera.ScreenToWorldPoint(eventData.position);

        // Check whether the mouse is inside the rice collider.
        // If it is outside, cancel the placement.
        if (!riceCollider.OverlapPoint(worldPosition))
        {
            Debug.Log("Ingredient must be placed on the rice!");
            return;
        }

        if (dropAudioSource != null && ingredient.dropSound != null)
        {
            dropAudioSource.PlayOneShot(ingredient.dropSound);//trigger sound, playOneShot allows multiple sound effects to overlap
        }

        // Different ingredients trigger different functions.
        switch (ingredient.ingredientType)
        {
            case IngredientType.Miso:

                // Miso has priority 1.
                ApplySeasoning(1);
                break;

            case IngredientType.SoySauce:

                // Soy sauce has priority 2.
                ApplySeasoning(2);
                break;

            case IngredientType.Topping:

                // Regular ingredients create food icons.
                AddTopping(ingredient, eventData);
                break;

            case IngredientType.ExtraRice:
                //increase the rice size
                AddRice();
                break;

            case IngredientType.Mayo:
                AddMayo();//make mayo visible
                break;
        }
    }

    private void AddMayo()
    {
        // Check if the mayo object has been assigned.
        if (mayoObject == null)
            return;

        // Activate the existing mayo GameObject.
        mayoObject.SetActive(true);
    }

    private void AddRice()
    {
        // Stop if the rice renderer is missing.
        if (riceRenderer == null)
            return;

        // Stop if exceeding the maximum amount of extra rice.
        if (riceCount >= maxRiceAdditions)
        {
            Debug.Log("Maximum rice size reached!");
            return;
        }

        // Increase the rice counter by one.
        riceCount++;

        // Calculate the new scale multiplier.
        // 1.0 = original size
        // 1.1 = 110% of original size
        // 1.2 = 120% of original size
        float scaleMultiplier =
            1f + riceCount * riceGrowthAmount;

        // Only increase the X and Y scale of the rice.
        // Keep the original Z scale unchanged.
        riceRenderer.transform.localScale = new Vector3(
            originalRiceScale.x * scaleMultiplier,
            originalRiceScale.y * scaleMultiplier,
            originalRiceScale.z
        );

        Debug.Log("Rice added: " + riceCount);
    }


    private void ApplySeasoning(int newLevel)
    {
        // If the new seasoning has a lower or equal
        // priority, stop the function.
        // This prevents miso from replacing soy sauce.
        if (newLevel <= seasoningLevel)
            return;

        // Make sure the rice renderer exists.
        if (riceRenderer == null) return;

        // Create a variable to store the new sprite.
        Sprite newSprite = null;

        // Choose the appropriate rice sprite.
        if (newLevel == 1)
        {
            newSprite = riceMiso;
        }
        else if (newLevel == 2)
        {
            newSprite = riceSoy;
        }

        // Stop if no sprite has been assigned.
        if (newSprite == null) return;

        // Replace the sprite of the original rice.
        // No new GameObject is created.
        riceRenderer.sprite = newSprite;

        // Save the new seasoning priority.
        seasoningLevel = newLevel;
    }


    private void AddTopping(
        DraggableIngredient ingredient,
        PointerEventData eventData)
    {
        // Get the sprite of the dragged ingredient.
        Sprite sprite = ingredient.GetFoodSprite();

        if (sprite == null || addedIngredients == null)
            return;

        // Create a new UI GameObject.
        GameObject newFood = new GameObject(
            sprite.name,
            typeof(RectTransform),
            typeof(Image)
        );

        // Place it inside AddedIngredients.
        newFood.transform.SetParent(
            addedIngredients, false
        );

        // Assign the ingredient sprite.
        Image image = newFood.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;

        // Prevent toppings from blocking future drops.
        image.raycastTarget = false;

        // Get the RectTransform.
        RectTransform rect =
            newFood.GetComponent<RectTransform>();

        // Set the size of the ingredient.
        rect.sizeDelta = new Vector2(
            ingredientSize,
            ingredientSize
        );

        // Convert mouse position into UI coordinates.
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            addedIngredients,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPosition
        );

        rect.anchorMin = addedIngredients.pivot;
        rect.anchorMax = addedIngredients.pivot;

        // Place the topping at the mouse position.
        rect.anchoredPosition = localPosition;
    }

    public void ResetRice()
    {
        // Change the rice sprite back to plain rice.
        if (riceRenderer != null && ricePlain != null)
        {
            riceRenderer.sprite = ricePlain;
        }

        // Reset the seasoning priority to zero.
        seasoningLevel = 0;

        // Delete all the toppings on the rice.
        if (addedIngredients != null)
        {
            foreach (Transform child in addedIngredients)
            {
                Destroy(child.gameObject);
            }
        }
        // Reset mayo visibility.
        if (mayoObject != null)
        {
            mayoObject.SetActive(false);
        }

        seasoningLevel = 0;//reset the numbers
        riceCount = 0;

        Debug.Log("Rice count reset to: " + riceCount);
    }
}
