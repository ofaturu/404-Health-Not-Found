
using UnityEngine;

public class WaterBottlePickup : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject pickupPrompt;

    [Header("Checkpoint")]
    [SerializeField] private PlayerRespawnSystem respawnSystem;

    private Collider2D nearbyBottle;

    private void Start()
    {
        if (pickupPrompt != null)
        {
            pickupPrompt.SetActive(false);
        }
        else
        {
            Debug.LogError("Pickup Prompt belum dihubungkan!", this);
        }

        if (respawnSystem == null)
        {
            Debug.LogError("Respawn System belum dihubungkan!", this);
        }
    }

    private void Update()
    {
        if (nearbyBottle == null)
            return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("TOMBOL F DITEKAN!");
            CollectBottle();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger terdeteksi: " + collision.name
            + " | Tag: " + collision.tag);

        if (collision.CompareTag("WaterBottle"))
        {
            nearbyBottle = collision;

            if (pickupPrompt != null)
            {
                pickupPrompt.SetActive(true);
                Debug.Log("UI PICKUP AKTIF!");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (nearbyBottle == collision)
        {
            nearbyBottle = null;

            if (pickupPrompt != null)
                pickupPrompt.SetActive(false);
        }
    }

    private void CollectBottle()
    {
        if (nearbyBottle == null || respawnSystem == null)
            return;

        Vector3 bottlePosition = nearbyBottle.transform.position;

        respawnSystem.SetCheckpointPosition(bottlePosition);

        if (pickupPrompt != null)
            pickupPrompt.SetActive(false);

        Destroy(nearbyBottle.gameObject);

        AudioManager.Instance?.PlayWaterCheckpoint();

        nearbyBottle = null;

        Debug.Log("WATER BOTTLE BERHASIL DIAMBIL!");
    }
}
