using UnityEngine;

public class RaindropCleanup : MonoBehaviour
{
    public float secondsAfterLanding = 3f;

    private bool cleanupStarted = false;

    void OnCollisionEnter(Collision collision)
    {
        if (!cleanupStarted && collision.gameObject.name == "Plane")
        {
            cleanupStarted = true;
            Destroy(gameObject, secondsAfterLanding);
        }
    }
}
