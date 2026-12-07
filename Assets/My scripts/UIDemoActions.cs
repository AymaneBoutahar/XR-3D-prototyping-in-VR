using TMPro;
using UnityEngine;

public class UIDemoActions : MonoBehaviour
{
    [SerializeField] TMP_Text clickLabel; // click count text label
    [SerializeField] TMP_Text sliderLabel; // slider percentage text label
    int count; // counts how many times the button was clicked

    public void Click()
    {
        count++; // adds 1 to the button press count
        clickLabel.text = "Clicks: " + count; // text labels shows the button press count
    }

    public void SetSlider(float value)
    {
        sliderLabel.text = Mathf.RoundToInt(value * 100) + "%"; // makes the slider percentage change depending on the slider value
    }
}