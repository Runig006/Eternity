using UnityEngine;

public class DeathFloor : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private float fixedHeight = -10f;

    private void Start()
    {
        Vector3 pos = this.transform.position;
        pos.y = this.fixedHeight;
        this.transform.position = pos;
    }

    private void Update()
    {
        this.transform.position = new Vector3(
            this.player.position.x,
            this.fixedHeight,
            this.player.position.z
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            this.gameManager.GameOver();
        }
    }
}

