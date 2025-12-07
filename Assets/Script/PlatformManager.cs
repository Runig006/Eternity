using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlatformManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private GameObject platformPrefab;

    [Header("Configuración de Generación (Tiempo)")]
    [SerializeField] private float generationInterval = 2f; 
    [SerializeField] private float cleanupInterval = 3f;
    [SerializeField] private int platformsToRemovePerCleanup = 3;

    [Header("Tamaños de Plataforma")]
    [SerializeField] private Vector3 minPlatformSize = new Vector3(2f, 0.8f, 2f);
    [SerializeField] private Vector3 maxPlatformSize = new Vector3(5f, 2f, 5f);
    

    [Header("Variación - Relativa a Plataforma Anterior")]
    [SerializeField] private float maxVariantHeight = 5f;
    [SerializeField] private float maxLateralOffset = 8f;
    [SerializeField] private float minPlatformDistance = 2f;
    [SerializeField] private float maxPlatformDistance = 12f;
    [SerializeField] [Range(0f, 1f)] private float lateralOffsetReductionAtMaxDistance = 0.5f; 

    [Header("Límites Absolutos")]
    [SerializeField] private float maxWidth = 15f;
    [SerializeField] private float maxHeight = 20f;


    private List<GameObject> generatedPlatforms = new List<GameObject>();
    private Transform playerTransform;
    private Vector3 worldCenter;
    private Vector3 worldForward;
    private Vector3 worldRight;
    private Transform platformsParent;

    private void Awake()
    {
        this.playerTransform = this.playerMovement.transform;
        
        this.worldCenter = this.playerTransform.position;
        this.worldCenter.y = 0f;
        this.worldForward = this.playerTransform.forward;
        this.worldRight = this.playerTransform.right;
    }

    public void StopGame()
    {
        Destroy(this.platformsParent?.gameObject);
        this.generatedPlatforms.Clear();
        this.StopAllCoroutines();
        
        GameObject parentObj = new GameObject("Platforms");
        this.platformsParent = parentObj.transform;
        
        this.GenerateInitialPlatforms();
    }

    public void StartGame(){
        StartCoroutine(this.GenerationCoroutine());
        StartCoroutine(this.CleanupCoroutine());
    }

    private IEnumerator GenerationCoroutine()
    {   
        while (true)
        {
            yield return new WaitForSeconds(this.generationInterval);
            
            if (this.playerTransform != null && this.playerMovement != null)
            {
                this.GenerateNextPlatform();
            }
        }
    }

    private IEnumerator CleanupCoroutine()
    {
        yield return new WaitForSeconds(this.cleanupInterval * 5f);
        
        while (true)
        {
            yield return new WaitForSeconds(this.cleanupInterval);
            
            if (this.playerTransform != null)
            {
                this.CleanupOldPlatforms();
            }
        }
    }

    private void GenerateInitialPlatforms()
    {
        //Generate the floor platform
        Vector3 startPos = this.worldCenter;
        startPos.y = -2f;
        this.CreatePlatform(startPos);

        // Generate first platforms
        for (int i = 1; i <= 10; i++)
        {
            this.GenerateNextPlatform();
        }
    }

    private void GenerateNextPlatform()
    {
        GameObject lastPlatform = this.generatedPlatforms[this.generatedPlatforms.Count - 1];
        Vector3 lastPos = lastPlatform.transform.position;

        //Distance
        float distance = Random.Range(this.minPlatformDistance, this.maxPlatformDistance);

        //Height
        float heightChange = Random.Range(-this.maxVariantHeight, this.maxVariantHeight);
        float targetHeight = lastPos.y + heightChange;

        //Lateral
        float distanceNormalized = (distance - this.minPlatformDistance) / (this.maxPlatformDistance - this.minPlatformDistance); // 0 a 1
        float currentMaxLateralOffset = this.maxLateralOffset * (1f - distanceNormalized * this.lateralOffsetReductionAtMaxDistance);
        float lateralOffsetChange = Random.Range(-currentMaxLateralOffset, currentMaxLateralOffset);
        
        //Create position from last one
        Vector3 newPos = lastPos + this.worldForward * distance + this.worldRight * lateralOffsetChange;
        newPos.y = targetHeight;

        //Check Limits
        Vector3 posRelativeToCenter = newPos - this.worldCenter;
        float lateralPosition = Vector3.Dot(posRelativeToCenter, this.worldRight);
        float heightPosition = newPos.y;
        if (Mathf.Abs(lateralPosition) > this.maxWidth)
        {
            lateralPosition = Mathf.Sign(lateralPosition) * this.maxWidth;
        }
        if (Mathf.Abs(heightPosition) > this.maxHeight)
        {
            heightPosition = Mathf.Sign(heightPosition) * this.maxHeight;
        }

        //Build with limits
        newPos = this.worldCenter + this.worldForward * Vector3.Dot(posRelativeToCenter, this.worldForward) + this.worldRight * lateralPosition;
        newPos.y = heightPosition;

        //Create
        this.CreatePlatform(newPos);
    }

    private void CreatePlatform(Vector3 position)
    {
        GameObject platform;

        platform = Instantiate(this.platformPrefab, position, Quaternion.identity);
        platform.name = "Platform";
        platform.transform.position = position;
        Vector3 finalSize = new Vector3(
            Random.Range(this.minPlatformSize.x, this.maxPlatformSize.x),
            Random.Range(this.minPlatformSize.y, this.maxPlatformSize.y),
            Random.Range(this.minPlatformSize.z, this.maxPlatformSize.z)
        );
        platform.transform.localScale = finalSize;
        platform.transform.SetParent(this.platformsParent);
        this.generatedPlatforms.Add(platform);
    }

    private void CleanupOldPlatforms()
    {
        if (this.generatedPlatforms.Count == 0)
        {
            return;
        }
        int platformsToRemove = Mathf.Min(this.platformsToRemovePerCleanup, this.generatedPlatforms.Count);
        
        for (int i = 0; i < platformsToRemove; i++)
        {
            GameObject platform = this.generatedPlatforms[0];
            
            if (platform != null)
            {
                this.generatedPlatforms.RemoveAt(0);
                Destroy(platform);
            }
            else
            {
                this.generatedPlatforms.RemoveAt(0);
            }
        }
    }
}

