
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


// Define the different types of ingredients.
public enum IngredientType
{
    Topping,
    Miso,
    SoySauce,
    ExtraRice,
    Mayo
}



// These three interfaces allow Unity to detect
// when the player starts, continues, and ends dragging.
public class DraggableIngredient : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // The original food image inside the button.
    public Image foodImage;

    // The size of the food icon while being dragged.
    public float dragSize = 100f;

    // Stores a reference to the main Canvas.
    private Canvas canvas;

    // Stores the temporary icon that follows the mouse.
    private RectTransform dragIcon;

    // Determines how this ingredient behaves when dropped.
    public IngredientType ingredientType = IngredientType.Topping;

    public AudioClip dropSound;


    private void Awake()
    {
        // Find the Canvas that contains this button.
        // rootCanvas finds the top-level Canvas.
        canvas = GetComponentInParent<Canvas>().rootCanvas;
    }


    // Called once when the player starts dragging.
    public void OnBeginDrag(PointerEventData eventData)
    {
        // Stop if no food image has been assigned.
        if (foodImage == null) return;

        // Create a new temporary GameObject.
        // Give it a RectTransform and an Image component so that it can function as a UI image.
        GameObject icon = new GameObject(
            "DraggingFood",
            typeof(RectTransform),
            typeof(Image)
        );

        // Make the temporary icon a child of the Canvas.
        // False means it uses the parent's local coordinates.
        icon.transform.SetParent(canvas.transform, false);

        // Move it to the end of the Canvas hierarchy
        // so it appears above other UI elements.
        icon.transform.SetAsLastSibling();

        // Get the Image component of the new object.
        Image image = icon.GetComponent<Image>();

        // Copy the original food sprite.
        image.sprite = foodImage.sprite;

        // Prevent the image from being stretched.
        image.preserveAspect = true;

        // Allow mouse events to pass through this icon.
        // Otherwise, it could block the rice drop zone.
        image.raycastTarget = false;

        // Get the RectTransform so we can control
        // the icon's size and position.
        dragIcon = icon.GetComponent<RectTransform>();

        // Set the width and height of the temporary icon.
        dragIcon.sizeDelta = new Vector2(dragSize, dragSize);

        // Immediately move the icon to the mouse position.
        OnDrag(eventData);
    }


    // Called repeatedly while the player is dragging.
    public void OnDrag(PointerEventData eventData)
    {
        // Stop if the temporary icon does not exist.
        if (dragIcon == null) return;

        // Convert the mouse's screen position into
        // a world position on the Canvas.
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvas.transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector3 position
        );

        // Move the temporary icon to the converted position.
        // This makes the icon follow the mouse.
        dragIcon.position = position;
    }


    // Called when the player releases the mouse
    // and finishes dragging.
    public void OnEndDrag(PointerEventData eventData)
    {
        // Check whether the temporary icon still exists.
        if (dragIcon != null)
        {
            // Delete the temporary dragging icon.
            Destroy(dragIcon.gameObject);

            // Clear the reference.
            dragIcon = null;
        }
    }


    // A public function that allows other scripts
    // to access this ingredient's sprite.
    public Sprite GetFoodSprite()
    {
        // Return the food sprite if foodImage exists.
        // Otherwise, return null.
        return foodImage != null ? foodImage.sprite : null;
    }
}


//the OnBeginDrag creates a temporary icon
//OnDrag Move it with the mouse
//OnEndDrag Destroy the temporary icon