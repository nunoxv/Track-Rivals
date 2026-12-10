using UnityEngine;

public class DynamicSplitScreen : MonoBehaviour
{
    public Transform player1;
    public Transform player2;

    public Camera camera1; 
    public Camera camera2; 

    public float splitDistance = 5f; // Distance before splitting
    public float mergeSpeed = 3f; 
    private bool isSplit = false;
    private float targetSplitValue = 1f; 
    public GameObject splitBorder;

    void Update()
    {
        isSplit = false;
        splitBorder.SetActive(false);
        float distance = Vector2.Distance(player1.position, player2.position);

        if (distance > splitDistance && !isSplit)
        {
            isSplit = true;
            camera2.gameObject.SetActive(true);
            splitBorder.SetActive(true); 
        }
        else if (distance <= splitDistance && isSplit)
        {
            isSplit = false;
            splitBorder.SetActive(false); 
        }

        SmoothTransition();
    }

    void SmoothTransition()
    {
        float targetWidth = isSplit ? 0.5f : 1f;
        targetSplitValue = Mathf.Lerp(targetSplitValue, targetWidth, Time.deltaTime * mergeSpeed);

        camera1.rect = new Rect(0, 0, targetSplitValue, 1);
        camera2.rect = new Rect(1 - targetSplitValue, 0, targetSplitValue, 1);

        if (!isSplit && targetSplitValue > 0.99f)
        {
            camera2.gameObject.SetActive(false); 
        }
    }

    void LateUpdate()
    {
        if (!isSplit)
        {
            Vector3 midPoint = (player1.position + player2.position) / 2;
            transform.position = Vector3.Lerp(transform.position, new Vector3(midPoint.x, midPoint.y, -10f), Time.deltaTime * mergeSpeed);
        }
        else
        {
            camera1.transform.position = Vector3.Lerp(camera1.transform.position, new Vector3(player1.position.x, player1.position.y, -10f), Time.deltaTime * mergeSpeed);
            camera2.transform.position = Vector3.Lerp(camera2.transform.position, new Vector3(player2.position.x, player2.position.y, -10f), Time.deltaTime * mergeSpeed);
        }
    }
}
