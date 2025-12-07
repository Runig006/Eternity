using UnityEngine;

public class BillboardToCamera : MonoBehaviour
{
    private static Camera cam;
    private Enemy enemy;
    private Renderer renderer;
    private MaterialPropertyBlock propertyBlock;
    
    [SerializeField] Vector2 fpsRange = new Vector2(30.0f, 60.0f);

    void Awake()
    {
        this.enemy = GetComponentInParent<Enemy>();
        if (cam == null){
            cam = Camera.main;
        }
        
        this.renderer = GetComponent<Renderer>();

        this.propertyBlock = new MaterialPropertyBlock();
        this.renderer.GetPropertyBlock(this.propertyBlock);
        this.propertyBlock.SetFloat("_RandomOffset", Random.Range(0f, 1f));
        this.propertyBlock.SetFloat("_FPS", Random.Range(this.fpsRange.x, this.fpsRange.y));
        
        this.renderer.SetPropertyBlock(this.propertyBlock);
    }

    void LateUpdate()
    {   
        if(this.enemy.GetDead)
        {
            return;
        }

        Vector3 dir = cam.transform.position - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.0001f){
            return;
        }
        Quaternion lookRot = Quaternion.LookRotation(-dir, Vector3.up);
        transform.rotation = lookRot;
    }
}
