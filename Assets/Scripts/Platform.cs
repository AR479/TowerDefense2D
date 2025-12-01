using UnityEngine;
using UnityEngine.InputSystem;


public class Platform : MonoBehaviour
{
    [SerializeField] private LayerMask platformLayerMask;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {            
            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            RaycastHit2D raycastHit = Physics2D.Raycast(worldPoint, Vector2.zero,
                Mathf.Infinity, platformLayerMask);

            if (raycastHit.collider != null)
            {
                Platform platform = raycastHit.collider.GetComponent<Platform>();
                if (platform != null)
                {
                    UIManager.Instance.ShowTowerPanel(platform);
                }
            }
        }
    }
        
   /* public void OnMouseOver()
    {
        Debug.Log("Clicked");
    }*/

    public void TowerPlacement(TowerData data)
    {
        Instantiate(data.prefab, transform.position, Quaternion.identity);
    }
}
