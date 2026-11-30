using UnityEngine;
using UnityEngine.InputSystem;

public class InputActionScript : MonoBehaviour
{
    public UI_Inventory inventory;
    public bool open;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenInv(InputAction.CallbackContext context)
    {
        if (context.started && !open)
        {
            Debug.Log("Pressed!");
            inventory.gameObject.SetActive(true);
            open = true;
            return;
        }
        if (context.started && open)
        {
            inventory.gameObject.SetActive(false);
            open = false;
            return;
        }
    }

    public bool GetOpen()
    {
        return open;
    }
}
