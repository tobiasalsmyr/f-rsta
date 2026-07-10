using UnityEngine;
using TMPro;

public class BucketCollector : MonoBehaviour
{
    public int drops = 0;
    public TextMeshProUGUI dropText;

    void Start()
    {
        dropText.text = "Droppar: 0/10";
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.Contains("Raindrop"))
        {
            drops++;

            if (drops > 10)
                drops = 10;

            dropText.text = "Droppar: " + drops + "/10";

            Destroy(other.gameObject);
        }
    }
}