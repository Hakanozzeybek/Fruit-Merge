using UnityEngine;

public class InputController : MonoBehaviour
{
    private FruitManager manager;

    public float minX = -2f;
    public float maxX = 2f;

    private void Start()
    {
        manager = FindAnyObjectByType<FruitManager>();
    }

    private void Update()
    {
        MoveLauncher();

        if (Input.GetMouseButtonUp(0))
        {
            manager.DropFruit();
         
        }
    }

    void MoveLauncher()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        float clampedX = Mathf.Clamp(mousePos.x, minX, maxX);

        transform.position = new Vector2(clampedX, transform.position.y);
    }
}