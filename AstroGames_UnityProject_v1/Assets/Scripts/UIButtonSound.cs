using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Plays the menu hover and click sounds for the button it is attached to.
/// </summary>
/// <remarks>
/// Works with the mouse and with keyboard navigation. The sounds play through <see cref="MenuAudio"/>,
/// so nothing plays if there is no MenuAudio in the scene, and a click is not cut off when the button loads a new scene.
/// </remarks>
/// <seealso cref="MenuAudio"/>
[RequireComponent(typeof(Selectable))]
public class UIButtonSound : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IPointerClickHandler, ISubmitHandler
{
    /// <summary>
    /// Whether this button plays the hover sound.
    /// </summary>
    public bool playHover = true;
    /// <summary>
    /// Whether this button plays the click sound.
    /// </summary>
    public bool playClick = true;

    /// <summary>
    /// The button (or other UI control) on this object.
    /// </summary>
    Selectable selectable;
    /// <summary>
    /// Time this button appeared, used to stay silent when a screen first opens and selects a button automatically.
    /// </summary>
    float enabledAt;

    /// <summary>
    /// Finds the button on this object.
    /// </summary>
    void Awake()
    {
        selectable = GetComponent<Selectable>();
    }

    /// <summary>
    /// Records when the button appeared.
    /// </summary>
    void OnEnable()
    {
        enabledAt = Time.unscaledTime;
    }

    /// <summary>
    /// Plays the hover sound when the mouse moves onto the button.
    /// </summary>
    /// <param name="eventData">Pointer event from the EventSystem.</param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        Hover();
    }

    /// <summary>
    /// Plays the hover sound when the keyboard moves to the button. Ignored for mouse clicks,
    /// which also select the button, so the click does not play two sounds.
    /// </summary>
    /// <param name="eventData">Event from the EventSystem.</param>
    public void OnSelect(BaseEventData eventData)
    {
        if (eventData is PointerEventData)
            return;

        Hover();
    }

    /// <summary>
    /// Plays the click sound when the button is clicked with the mouse.
    /// </summary>
    /// <param name="eventData">Pointer event from the EventSystem.</param>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            Click();
    }

    /// <summary>
    /// Plays the click sound when the button is pressed with Enter or Space.
    /// </summary>
    /// <param name="eventData">Event from the EventSystem.</param>
    public void OnSubmit(BaseEventData eventData)
    {
        Click();
    }

    /// <summary>
    /// Plays the hover sound if allowed, the button can be used, and the screen did not just open.
    /// </summary>
    void Hover()
    {
        if (!playHover || !selectable.IsInteractable() || MenuAudio.Instance == null)
            return;

        if (Time.unscaledTime - enabledAt < 0.1f)
            return;

        MenuAudio.Instance.PlayHover();
    }

    /// <summary>
    /// Plays the click sound if allowed and the button can be used.
    /// </summary>
    void Click()
    {
        if (!playClick || !selectable.IsInteractable() || MenuAudio.Instance == null)
            return;

        MenuAudio.Instance.PlayClick();
    }
}
