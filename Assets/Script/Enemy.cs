using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] Vector2 speedRange = new Vector2(20.0f, 25.0f);
    [SerializeField] float aimTime = 1.0f;
    [SerializeField] float destroyDistance = 10.0f;
    [SerializeField] AudioClip[] launchAudios;
    [SerializeField] Vector2 pitchRange = new Vector2(0.8f, 1.2f);
    
    static private GameManager gameManager;
    static Transform player;
    
    float speed;
    bool isDead = false;
    public bool GetDead => isDead;

    bool isLaunched = false;
    float aimTimer = 0f;
    Vector3 launchDirection;
    Vector3 launchPosition;
    float initialDistanceToPlayer;
    AudioSource audioSource;

    void Awake()
    {
        if(gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
        if(player == null){
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }
        this.speed = Random.Range(this.speedRange.x, this.speedRange.y);
        audioSource = GetComponent<AudioSource>();

        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        audioSource.PlayOneShot(launchAudios[Random.Range(0, launchAudios.Length)]);
    }

    void Update()
    {
        if (this.isDead)
        {
            return;
        }

        if (!isLaunched)
        {
            Vector3 directionToPlayer = (player.position - transform.position).normalized;

            aimTimer += Time.deltaTime;
            if (aimTimer >= aimTime)
            {
                isLaunched = true;
                launchDirection = directionToPlayer;
                launchPosition = transform.position;
                initialDistanceToPlayer = Vector3.Distance(transform.position, player.position);
            }
        }
        else
        {
            transform.position += launchDirection * speed * Time.deltaTime;

            float currentDistanceToPlayer = Vector3.Distance(transform.position, player.position);
            if (currentDistanceToPlayer > initialDistanceToPlayer + destroyDistance)
            {
                Destroy(gameObject);
            }
        }
    }

    void OnTriggerEnter(Collider collider)
    {   
        if (collider.gameObject.CompareTag("Player"))
        {
            gameManager.GameOver();
            return;
        }else
        {
            Destroy(gameObject);
        }
    }
}
