using System;
using UnityEngine;

[ExecuteInEditMode]
public class BoxSize : MonoBehaviour
{
    [Header("Setup")]
    public float BoneScale;
    public Transform RootBone;
    public Transform TopLeftBone;
    public Transform TopRightBone;
    public Transform BottomLeftBone;
    public Transform BottomRightBone;
    public float MinWidth;
    public float MinHeight;



    [Header("Dynamic")]
    [SerializeField]
    private float _Width;
    [SerializeField]
    private float _Height;
    [SerializeField]
    private float _Depth;
    [SerializeField]
    private bool _AlwaysUpdate;
    private bool _Updated;

    public float Width
    {
        get
        {
            return _Width;
        }
        set
        {
            _Width = value;
            _Updated = true;
        }
    }
    public float Height
    {
        get
        {
            return _Height;
        }
        set
        {
            _Height = value;
            _Updated = true;
        }
    }
    public float Depth
    {
        get
        {
            return _Depth;
        }
        set
        {
            _Depth = value;
            _Updated = true;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (_Updated || _AlwaysUpdate)
        {
            _Updated = false;

            RootBone.localScale = new Vector3(1, Depth, 1);

            var s = 2f * BoneScale;
            var w = Mathf.Max(MinWidth, Width) / s;
            var h = Mathf.Max(MinHeight, Height) / s;

            BottomLeftBone.localPosition = new Vector3(w, 0, h);
            BottomRightBone.localPosition = new Vector3(-w, 0, h);
            TopLeftBone.localPosition = new Vector3(w, 0, -h);
            TopRightBone.localPosition = new Vector3(-w, 0, -h);
        }
    }
}
