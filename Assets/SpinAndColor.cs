using UnityEngine;

public class SpinAndColor : MonoBehaviour
{
    public bool canSpin = true;
    public bool canChangeColor = true;
    public float rotationSpeed = 100f;

    private Renderer objRenderer;

    void Start()
    {
        objRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        if (canSpin)
        {
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }

        if (canChangeColor && Input.GetKeyDown(KeyCode.Space))
        {
            objRenderer.material.color = Random.ColorHSV();
        }
    }
}