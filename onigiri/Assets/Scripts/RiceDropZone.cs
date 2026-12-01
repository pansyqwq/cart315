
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

        // Ask the DraggableIngredient script
        // to return its food sprite.
        Sprite sprite = ingredient.GetFoodSprite();

        // Stop if the sprite or parent object is missing.
        if (sprite == null || addedIngredients == null)
            return;

        // Create a new UI GameObject for the ingredient.
        // Unlike the dragging icon, this one will remain.
        GameObject newFood = new GameObject(
            sprite.name,
            typeof(RectTransform),
            typeof(Image)
        );

        // Put the new food inside AddedIngredients.
        newFood.transform.SetParent(addedIngredients, false);

        // Get its Image component.
        Image image = newFood.GetComponent<Image>();

        // Display the food sprite.
        image.sprite = sprite;

        // Maintain the original proportions of the image.
        image.preserveAspect = true;

        // Prevent placed ingredients from blocking
        // future mouse events on the rice.
        image.raycastTarget = false;

        // Get the RectTransform of the new food icon.
        RectTransform rect = newFood.GetComponent<RectTransform>();

        // Set the size of the ingredient on the rice.
        rect.sizeDelta = new Vector2(
            ingredientSize,
            ingredientSize
        );

        // Convert the mouse's screen position into
        // a local position relative to AddedIngredients.
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            addedIngredients,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPosition
        );

        // Set the anchor point to match the parent's pivot.
        // This makes the local coordinates work correctly.
        rect.anchorMin = addedIngredients.pivot;
        rect.anchorMax = addedIngredients.pivot;

        // Place the food exactly where the player
        // released the mouse.
        rect.anchoredPosition = localPosition;
    }
}
