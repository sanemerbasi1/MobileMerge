using UnityEngine;
using System.Collections;

public class MergeItem : MonoBehaviour
{
    public ItemData data;
    private SpriteRenderer spriteRenderer;


    private Vector3 originalScale = new Vector3(0.08f, 0.08f, 0.08f);

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(ItemData newData)
    {
        if (newData == null) return;
        
        data = newData;
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        
        spriteRenderer.sprite = data.itemSprite;
        
        spriteRenderer.sortingOrder = 1;
    }

    public void PlaySpawnEffects()
    {
        StopAllCoroutines();
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        transform.localScale = Vector3.zero;
        
        float duration = 0.2f;
        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float percent = elapsed / duration;
            
            float curve = Mathf.Sin(percent * Mathf.PI * 0.75f) * 1.2f; 
            transform.localScale = originalScale * curve;
            
            yield return null;
        }

        transform.localScale = originalScale;
    }
}