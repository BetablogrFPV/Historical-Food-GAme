using UnityEngine;

public class FalseSetter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Awake()
    {
        this.gameObject.SetActive(false);
    }

    void setFalse()
    {
        this.gameObject.SetActive(false);
    }
}
