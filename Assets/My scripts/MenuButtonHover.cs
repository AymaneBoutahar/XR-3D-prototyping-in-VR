using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButtonHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    public float hoverScale = 1.15f;
    public float animationSpeed = 10f;

    public Color normalColor = Color.white;
    public Color hoverColor = new Color(0.78f, 0.65f, 0.25f);

    private Vector3 originalScale;
    private Image buttonImage;
    private bool isHovered;

    void Start()
    {
        originalScale = transform.localScale;
        buttonImage = GetComponent<Image>();
    }

    void Update()
    {
        Vector3 targetScale = isHovered
            ? originalScale * hoverScale
            : originalScale;

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * animationSpeed
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;

        if (buttonImage != null)
            buttonImage.color = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;

        if (buttonImage != null)
            buttonImage.color = normalColor;
    }
}