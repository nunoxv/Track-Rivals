using TMPro;
using UnityEngine;

public class ItemController : MonoBehaviour
{
    public CarController car;
    public int counter = 0;
    public TextMeshProUGUI points;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
       Destroy(gameObject);
        counter++;
        points.text = "Points: " + counter;
    }
}
