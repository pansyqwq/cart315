
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EndSceneManager : MonoBehaviour
{
    [Header("Onigiri Objects")]

    // The original rice GameObject.
    public Transform riceBase;

    // The parent containing all the topping icons.
    public RectTransform addedIngredients;

    // The camera rendering the game.
    public Camera mainCamera;

    public GameObject onigiriWrap;// the onigiri wrap
	public GameObject halo;//the halo
    public GameObject endButton;


    [Header("Objects to Hide")]

    public GameObject cuttingBoard;
    public GameObject plate;
    public GameObject ingredientGrid;
    public GameObject doneButton;


    [Header("Animation Settings")]

    // How much bigger the finished onigiri becomes.
    public float finalScale = 1.6f;

    // How long the transition takes, in seconds.
    public float animationDuration = 1.5f;


    // Prevent the transition from running twice.
    private bool isFinished = false;


    // Called when the player clicks Done.
    public void FinishOnigiri()
    {
        if (isFinished) return;

        isFinished = true;

        Debug.Log("Done button clicked!");

        // Hide unnecessary objects.
        cuttingBoard.SetActive(false);
        plate.SetActive(false);
        ingredientGrid.SetActive(false);
        doneButton.SetActive(false);

        if (onigiriWrap != null)
        {
            onigiriWrap.SetActive(true);//make the onigiri wrap visible
        }
        if (halo != null)
        {
            halo.SetActive(true);//make the halo visible
        }
        if (endButton != null)
        {
            endButton.SetActive(true);//make the endbutton visible
        }
        // Start the movement and scaling animation.
        StartCoroutine(AnimateOnigiri());
    }


    private IEnumerator AnimateOnigiri()
    {
        // Remember the current position and size of the rice.
        Vector3 startRicePosition = riceBase.position;
        Vector3 startRiceScale = riceBase.localScale;

        // Find the centre of the camera view.
        float depth = mainCamera.WorldToScreenPoint(
            startRicePosition
        ).z;

        Vector3 targetRicePosition =
            mainCamera.ViewportToWorldPoint(
                new Vector3(0.5f, 0.5f, depth)
            );

        // Keep the rice on its original Z plane.
        targetRicePosition.z = startRicePosition.z;

        // Calculate the final rice size. It should be in the same place if I just multiply the scale?
        Vector3 targetRiceScale = new Vector3(
            startRiceScale.x * finalScale,
            startRiceScale.y * finalScale,
            startRiceScale.z
        );


        // Get the Canvas containing the toppings.
        Canvas canvas =
            addedIngredients.GetComponentInParent<Canvas>()
            .rootCanvas;

        // Overlay Canvas uses null as its UI camera.
        Camera uiCamera =
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;


        // Get the screen position of the rice.
        Vector2 startScreenPosition =
            mainCamera.WorldToScreenPoint(startRicePosition);


        // Remember every topping's original position and size.
        int toppingCount = addedIngredients.childCount;

        RectTransform[] toppings =
            new RectTransform[toppingCount];

        Vector2[] toppingOffsets =
            new Vector2[toppingCount];

        Vector3[] toppingScales =
            new Vector3[toppingCount];


        for (int i = 0; i < toppingCount; i++)
        {
            toppings[i] =
                addedIngredients.GetChild(i) as RectTransform;

            // Get the topping's screen position.
            Vector2 toppingScreenPosition =
                RectTransformUtility.WorldToScreenPoint(
                    uiCamera,
                    toppings[i].position
                );

            // Remember its position relative to the rice.
            toppingOffsets[i] =
                toppingScreenPosition - startScreenPosition;

            // Remember its original scale.
            toppingScales[i] = toppings[i].localScale;
        }


        float elapsedTime = 0f;

        // Animate the rice and toppings every frame.
        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsedTime / animationDuration
            );

            // Smooth acceleration and deceleration.
            float smoothT = Mathf.SmoothStep(0f, 1f, t);


            // Move the rice towards the screen centre.
            riceBase.position = Vector3.Lerp(
                startRicePosition,
                targetRicePosition,
                smoothT
            );

            // Gradually enlarge the rice.
            riceBase.localScale = Vector3.Lerp(
                startRiceScale,
                targetRiceScale,
                smoothT
            );


            // Calculate the current enlargement multiplier.
            float currentScale = Mathf.Lerp(
                1f,
                finalScale,
                smoothT
            );

            // Get the rice's new screen position.
            Vector2 riceScreenPosition =
                mainCamera.WorldToScreenPoint(
                    riceBase.position
                );


            // Move and enlarge every topping.
            for (int i = 0; i < toppingCount; i++)
            {
                // Keep each topping in the correct position
                // relative to the growing rice.
                Vector2 newScreenPosition =
                    riceScreenPosition
                    + toppingOffsets[i] * currentScale;

                // Convert screen coordinates into UI coordinates.
                RectTransformUtility
                    .ScreenPointToWorldPointInRectangle(
                        addedIngredients,
                        newScreenPosition,
                        uiCamera,
                        out Vector3 newPosition
                    );

                toppings[i].position = newPosition;

                // Enlarge the topping along with the rice.
                toppings[i].localScale =
                    toppingScales[i] * currentScale;
            }

            // Wait until the next frame.
            yield return null;
        }
    }
}
