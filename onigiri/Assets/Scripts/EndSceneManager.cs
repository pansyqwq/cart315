
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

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

    [Header("Day Counter")]

    public TMP_Text dayText;
    public int currentDay = 1;

    [Header("Reset Cooking")]

    public RiceDropZone riceDropZone;

    // Optional: Rainbow light effect.
    public GameObject orbitLight;

    // Time before starting the next day.
    public float nextDayDelay = 1f;

    // Remember the original rice position.
    private Vector3 originalRicePosition;
    private Vector3 originalRiceScale;


    [Header("Objects to Hide")]

    public GameObject cuttingBoard;
    public GameObject plate;
    public GameObject ingredientGrid;
    public GameObject doneButton;


    [Header("Eating Animation")]

    public AudioSource eatingAudioSource;
    public AudioClip eatingSound;

    // Time it takes for the onigiri to leave the screen.
    public float eatingDuration = 0.8f;

    // Prevent the player from triggering eating twice.
    private bool isEating = false;


    [Header("Animation Settings")]

    // How much bigger the finished onigiri becomes.
    public float finalScale = 1.6f;

    // How long the transition takes, in seconds.
    public float animationDuration = 1.5f;


    // Prevent the transition from running twice.
    private bool isFinished = false;


    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        // Unload the cooking scene and return to the menu.
        SceneManager.LoadScene("StartScene", LoadSceneMode.Single);
    }


    private void Start()
    {
        originalRicePosition = riceBase.position;
        originalRiceScale = riceBase.localScale;

        // Initialize the day counter.
        if (dayText != null)
        {
            dayText.text = "Day " + currentDay;
        }
    }

    // Advance to the next day
    private void NextDay()
    {
        currentDay++;

        if (dayText != null)
        {
            dayText.text = "Day " + currentDay;
        }
    }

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

    public void EatOnigiri()
    {
        // Only allow eating after finishing the onigiri.
        if (!isFinished || isEating) return;

        isEating = true;

        // Hide the end button.
        if (endButton != null)
        {
            endButton.SetActive(false);
        }

        // Start the eating animation.
        StartCoroutine(AnimateEating());
    }

    private void ResetCooking()// when the player enter a new day, reset everything 
    {
        // Reset the rice position and scale.
        riceBase.position = originalRicePosition;
        riceBase.localScale = originalRiceScale;

        // Make the rice visible again.
        riceBase.gameObject.SetActive(true);

        // Make the ingredient container visible again.
        addedIngredients.gameObject.SetActive(true);

        // Reset rice appearance and remove toppings.
        if (riceDropZone != null)
        {
            riceDropZone.ResetRice();
        }

        // Hide the seaweed wrap.
        if (onigiriWrap != null)
        {
            onigiriWrap.SetActive(false);
        }

        // Hide the rainbow light.
        if (orbitLight != null)
        {
            orbitLight.SetActive(false);
        }

        // Restore the cooking interface.
        cuttingBoard.SetActive(true);
        plate.SetActive(true);
        ingredientGrid.SetActive(true);
        doneButton.SetActive(true);

        // Hide the Eat button.
        if (endButton != null)
        {
            endButton.SetActive(false);
        }

        // Allow the player to cook and eat again.
        isFinished = false;
        isEating = false;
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


    // ========================================
    //  Move onigiri off screen
    // ========================================

    private IEnumerator AnimateEating()
    {
        // Remember the current rice position.
        Vector3 startPosition = riceBase.position;

        // Get the distance between the rice and camera.
        float depth = mainCamera.WorldToScreenPoint(
            startPosition
        ).z;

        // Find a position outside the left side
        // of the camera view.
        Vector3 targetPosition =
            mainCamera.ViewportToWorldPoint(
                new Vector3(-0.6f, 0.5f, depth)
            );

        // Keep the original Y and Z positions.
        // The onigiri should only move horizontally.
        targetPosition.y = startPosition.y;
        targetPosition.z = startPosition.z;


        // Get the Canvas containing the toppings.
        Canvas canvas =
            addedIngredients.GetComponentInParent<Canvas>()
            .rootCanvas;

        Camera uiCamera =
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;


        // Remember the original screen position of the rice.
        Vector2 startRiceScreenPosition =
            mainCamera.WorldToScreenPoint(startPosition);


        // Remember every topping's position.
        int toppingCount = addedIngredients.childCount;

        RectTransform[] toppings =
            new RectTransform[toppingCount];

        Vector2[] toppingOffsets =
            new Vector2[toppingCount];


        for (int i = 0; i < toppingCount; i++)
        {
            toppings[i] =
                addedIngredients.GetChild(i) as RectTransform;

            Vector2 toppingScreenPosition =
                RectTransformUtility.WorldToScreenPoint(
                    uiCamera,
                    toppings[i].position
                );

            // Remember each topping's position
            // relative to the rice.
            toppingOffsets[i] =
                toppingScreenPosition - startRiceScreenPosition;
        }


        float elapsedTime = 0f;
        float duration = Mathf.Max(0.01f, eatingDuration);

        // Move the onigiri over multiple frames.
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsedTime / duration
            );

            // Smooth movement.
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            // Move the rice towards the left.
            riceBase.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                smoothT
            );

            // Get the rice's updated screen position.
            Vector2 riceScreenPosition =
                mainCamera.WorldToScreenPoint(
                    riceBase.position
                );


            // Move all the toppings with the rice.
            for (int i = 0; i < toppingCount; i++)
            {
                Vector2 newScreenPosition =
                    riceScreenPosition + toppingOffsets[i];

                RectTransformUtility
                    .ScreenPointToWorldPointInRectangle(
                        addedIngredients,
                        newScreenPosition,
                        uiCamera,
                        out Vector3 newPosition
                    );

                toppings[i].position = newPosition;
            }

            yield return null;
        }


        // Hide the entire onigiri after it leaves the screen.
        riceBase.gameObject.SetActive(false);

        // Hide all the UI toppings.
        addedIngredients.gameObject.SetActive(false);


        // Play the eating sound.
        if (eatingAudioSource != null && eatingSound != null)
        {
            eatingAudioSource.PlayOneShot(eatingSound);
            yield return new WaitForSeconds(eatingSound.length);
        }

        NextDay();// change to the next day
        ResetCooking();
    }

}
