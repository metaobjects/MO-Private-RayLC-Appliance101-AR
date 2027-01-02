using UnityEngine;

public class ButtonInteractor : MonoBehaviour
{
    public TextRenderController TextEn;
    public TextRenderController TextKo;

    public BoxSize Button;

    public BoxCollider Collider;

    public bool IsHover { get; private set; }
    public bool IsActive { get; private set; }

    private float InitialDepth;
    private float PressedDepth;
    private float Depth = 1;

    private float PressSpeed = 4;

    void Start()
    {
        InitialDepth = Button.Depth;
        PressedDepth = Button.Depth / 10f;
    }

    void Update()
    {
        if (IsHover && Depth > 0)
        {
            Depth -= Time.deltaTime * PressSpeed;
            if (Depth <= 0)
            {
                Depth = 0;
                IsActive = true;
            }
            Button.Depth = Mathf.Lerp(PressedDepth, InitialDepth, Depth);
        }
        if (!IsHover && Depth < 1)
        {
            Depth += Time.deltaTime * PressSpeed;
            if (Depth >= 1)
            {
                Depth = 1;
            }
            Button.Depth = Mathf.Lerp(PressedDepth, InitialDepth, Depth);
        }
    }

    public void HoverOver()
    {
        IsHover = true;
    }

    public void HoverOut()
    {
        IsHover = false;
        IsActive = false;
    }
}
