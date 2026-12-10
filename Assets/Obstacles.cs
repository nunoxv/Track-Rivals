using UnityEngine;
using System.Collections;

public class Obstacles : MonoBehaviour
{
    public enum ObstacleType
    {
        Slow,
        Boost
    }
   
    public ObstacleType type = ObstacleType.Slow;
    public float effectDuration = 2f;
    public float slowFactor = 0.5f; 
    public float boostFactor = 2f; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        CarController carController = other.GetComponent<CarController>();

        if (carController != null)
        {
            if (type == ObstacleType.Slow)
            {
                StartCoroutine(ApplySlowEffect(carController));
            }
            else if (type == ObstacleType.Boost)
            {
                StartCoroutine(ApplyBoostEffect(carController));
            }
        }
    }

    IEnumerator ApplySlowEffect(CarController carController)
    {
        float originalSpeed = carController.throttleForce;
        carController.throttleForce *= slowFactor;

        Debug.Log("Car slowed down!");

        yield return new WaitForSeconds(effectDuration);

        carController.throttleForce = originalSpeed;
        Debug.Log("Car speed restored.");
    }

    IEnumerator ApplyBoostEffect(CarController carController)
    {
        float originalSpeed = carController.throttleForce;
        carController.throttleForce *= boostFactor;

        Debug.Log("Car boosted!");

        yield return new WaitForSeconds(effectDuration);

        carController.throttleForce = originalSpeed;
        Debug.Log("Car speed restored.");
    }
}