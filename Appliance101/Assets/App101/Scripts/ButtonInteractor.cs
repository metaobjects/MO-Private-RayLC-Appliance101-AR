using UnityEngine;

public class ButtonInteractor : MonoBehaviour
{
    public TextRenderController TextEn;
    public TextRenderController TextKo;

    public BoxSize Button;

    public BoxCollider Collider;

    public bool IsHover { get; private set; }

    private float InitialDepth;

    void Start()
    {
        InitialDepth = Button.Depth;
    }

    public void HoverOver()
    {
        Button.Depth = InitialDepth / 10f;
        IsHover = true;
    }

    public void HoverOut()
    {
        Button.Depth = InitialDepth;
        IsHover = false;
    }
}
