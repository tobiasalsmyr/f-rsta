using UnityEngine;
using TMPro;

public class BucketCollector : MonoBehaviour
{
    public int drops = 0;
    public TextMeshProUGUI dropText;
    public int maxDrops = 10;
    public KeyCode emptyKey = KeyCode.N;

    void Start()
    {
        UpdateDropText();
    }

    void Update()
    {
        if (drops >= maxDrops && Input.GetKeyDown(emptyKey))
        {
            EmptyBucket();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        CollectDrop(other.gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        CollectDrop(collision.gameObject);
    }

    void CollectDrop(GameObject drop)
    {
        if (!drop.activeInHierarchy || !drop.name.ToLower().Contains("raindrop"))
            return;

        drops = Mathf.Min(drops + 1, maxDrops);
        UpdateDropText();

        drop.SetActive(false);
        Destroy(drop);
    }

    void EmptyBucket()
    {
        drops = 0;
        UpdateDropText();
    }

    void UpdateDropText()
    {
        if (dropText != null)
        {
            dropText.text = "Droppar: " + drops + "/" + maxDrops;
        }
    }
}
