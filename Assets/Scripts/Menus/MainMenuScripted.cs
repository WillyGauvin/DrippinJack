using System.Collections;
using UnityEngine;

public class MainMenuScripted : MonoBehaviour
{
    [SerializeField] private Transform[] leftDestinations, rightDestinations;

    [SerializeField] private Transform character;
    [SerializeField] private MainMenuDriver driver;
    [SerializeField] private GameObject vase;

    private float speed = 7.0f;

    private bool goingLeft = true;

    private void Start()
    {
        StartCoroutine(WalkAround());
    }

    private IEnumerator WalkAround()
    {
        while (true)
        {
            int randomLeft = Random.Range(0, leftDestinations.Length);
            int randomRight = Random.Range(0, leftDestinations.Length);

            Vector3 toLocation = goingLeft ? leftDestinations[randomLeft].position : rightDestinations[randomRight].position;
            Vector3 fromLocation = goingLeft ? rightDestinations[randomRight].position : leftDestinations[randomLeft].position;

            character.position = fromLocation;

            Vector3 direction = toLocation - fromLocation;
            direction.y = 0f;

            character.rotation = Quaternion.LookRotation(direction);

            bool isSlipping = Random.Range(0.0f, 10.0f) < 5.0f;
            bool isCarrying = Random.Range(0.0f, 10.0f) < 5.0f;

            vase.SetActive(isCarrying);

            driver.SetVelocity(direction.normalized * speed);
            driver.SetCarry(isCarrying);
            driver.SetSlipping(isSlipping);

            float distance = Vector3.Distance(fromLocation, toLocation);
            float travelled = 0.0f;

            while (travelled < distance)
            {
                travelled += speed * Time.deltaTime;
                float t = travelled / distance;
                character.transform.position = Vector3.Lerp(fromLocation, toLocation, t);
                yield return null;
            }
            goingLeft = !goingLeft;
        }
    }
}
