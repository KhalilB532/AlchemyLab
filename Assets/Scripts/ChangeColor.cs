using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    public Color newColor = Color.blue;
    private Renderer objectRenderer;

    // Start is called before the first frame update
    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
    }

    public void changeColor()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            objectRenderer.material.color = newColor;
        }
    }
}
