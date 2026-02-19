using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StunPictureOffset : MonoBehaviour
{
    [SerializeField]
    private Renderer rend;

    // Start is called before the first frame update
    void Start()
    {
        rend = GetComponent<Renderer>();
        SetOffset(new Vector2(0, 0.07f));
    }

    public void SetOffset(Vector2 offset)
    {
        rend.material.SetTextureOffset("stunspritesheet", offset);
    }

    public void SetOffset(float offsetX, float offsetY)
    {
        rend.material.SetTextureOffset("stunspritesheet", new Vector2(offsetX, offsetY));
    }

    public void ManualSetOffSet1()
    {
        SetOffset(0, 0.07f);
    }

    public void ManualSetOffSet2()
    {
        SetOffset(0, 0.57f);
    }
}
