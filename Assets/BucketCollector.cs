using UnityEngine;
using TMPro;

public class BucketCollector : MonoBehaviour
{
    public int drops = 0;
    public TextMeshProUGUI dropText;
    public int maxDrops = 10;

    void Start()
    {
        UpdateDropText();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.ToLower().Contains("raindrop"))
        {
            drops = Mathf.Min(drops + 1, maxDrops);
            UpdateDropText();

            Destroy(other.gameObject);
        }
    }

    void UpdateDropText()
    {
        if (dropText != null)
        {
            dropText.text = "Droppar: " + drops + "/" + maxDrops;
        }
    }
}
