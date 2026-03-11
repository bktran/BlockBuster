using TMPro;
using UnityEngine;

public class ClickToDestroy2D : MonoBehaviour
{
    [Header("Only blocks on this Layer will be destroyed")] 
    public LayerMask blockLayer;

    public static bool godModeActive = false;
    public TextMeshProUGUI godModeText;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mouseScreenPosition = Input.mousePosition;
            Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
            Vector2 mouseWorld2D = new Vector2(mouseWorldPosition.x, mouseWorldPosition.y);

            RaycastHit2D hit = Physics2D.Raycast(mouseWorld2D, Vector2.zero, 0f, blockLayer);

            if (hit.collider != null)
            {
                Destroy(hit.collider.gameObject);
            }
            Debug.Log(mouseWorldPosition);
        }
    }

    public void ToggleGodMode()
    {
        godModeActive = !godModeActive;
        godModeText.text = godModeActive ? "God Mode: ON" : "God Mode: OFF";
    }
}