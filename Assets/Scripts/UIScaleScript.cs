using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonScale : MonoBehaviour,
    ISelectHandler, IDeselectHandler,
    IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] float selectedScale = 1.15f;
    [SerializeField] float scaleSpeed = 10f;

    [SerializeField] bool moveWhenSelected = false;
    [SerializeField] Vector2 selectedOffset = new Vector2(0f, 20f);

    // UI sounds
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip selectSound;
    [SerializeField] AudioClip confirmSound;

    RectTransform rectTransform;
    Vector3 originalScale;
    Vector2 originalPosition;

    Button button;


    bool isSelected = false;
    bool isHovered = false;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        originalScale = rectTransform.localScale;
        originalPosition = rectTransform.anchoredPosition;

        button = GetComponent<Button>();
    }

    void OnEnable()
    {
        CheckSelection();

        if (button != null)
        {
            button.onClick.AddListener(PlayConfirmSound);
        }
    }

    void Update()
    {
        CheckSelection();

        Vector3 targetScale;
        Vector2 targetPosition;

        if (isSelected || isHovered)
        {
            targetScale = originalScale * selectedScale;

            if (moveWhenSelected)
            {
                targetPosition = originalPosition + selectedOffset;
            }
            else
            {
                targetPosition = originalPosition;
            }
        }
        else
        {
            targetScale = originalScale;
            targetPosition = originalPosition;
        }

        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale,
            targetScale,
            Time.unscaledDeltaTime * scaleSpeed
        );

        rectTransform.anchoredPosition = Vector2.Lerp(
            rectTransform.anchoredPosition,
            targetPosition,
            Time.unscaledDeltaTime * scaleSpeed
        );
    }

    void CheckSelection()
    {
        if (EventSystem.current != null)
        {
            isSelected =
                EventSystem.current.currentSelectedGameObject == gameObject;
        }
        else
        {
            isSelected = false;
        }
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (!isSelected && !isHovered)
        {
            PlaySelectSound();
        }

        isSelected = true;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        isSelected = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isHovered && !isSelected)
        {
            PlaySelectSound();
        }

        isHovered = true;
    }

    void PlaySelectSound()
    {
        if (button != null && !button.IsInteractable())
            return;

        if (audioSource != null && selectSound != null)
        {
            audioSource.PlayOneShot(selectSound);
        }
    }

    void PlayConfirmSound()
    {
        if (audioSource != null && confirmSound != null)
        {
            audioSource.PlayOneShot(confirmSound);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }

    void OnDisable()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(PlayConfirmSound);
        }

        isSelected = false;
        isHovered = false;

        if (rectTransform != null)
        {
            rectTransform.localScale = originalScale;
            rectTransform.anchoredPosition = originalPosition;
        }
    }
}
