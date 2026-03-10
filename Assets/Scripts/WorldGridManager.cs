using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class WorldGridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int columns = 5;
    public int rows = 5;
    public float spacing = 1.1f;
    public GameObject cellPrefab;

    [Header("Item Settings")]
    public GameObject itemPrefab;
    public ItemData producerData; 
    public List<ItemData> possibleLevel1Items = new List<ItemData>();

    [Header("Internal Tracking")]
    public List<Transform> cellTransforms = new List<Transform>();

    [Header("Audio & Effects")]
    public AudioSource audioSource;
    public AudioClip[] standardMergeSounds;
    public GameObject mergeExplosionPrefab;

    private void Awake() => GenerateWorldGrid();

    private void Start()
    {
        SpawnPermanentProducer();
        StartCoroutine(SpawnInitialItemsRoutine(8)); 
    }

    void GenerateWorldGrid()
    {
        cellTransforms.Clear();
        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Vector3 pos = new Vector3(x * spacing, y * spacing, 0);
                GameObject newCell = Instantiate(cellPrefab, pos, Quaternion.identity, transform);
                cellTransforms.Add(newCell.transform);
            }
        }
        CenterGrid();
    }

    void SpawnPermanentProducer()
    {
        if (producerData == null || cellTransforms.Count == 0) return;
        Transform targetCell = cellTransforms[0]; 
        GameObject newItemObj = Instantiate(itemPrefab, targetCell.position, Quaternion.identity);
        
        if (newItemObj.TryGetComponent(out MergeItem itemScript)) itemScript.Initialize(producerData);
        if (newItemObj.TryGetComponent(out MobileDraggable dragScript)) 
        {
            dragScript.currentCell = targetCell;
            MobileDraggable.occupiedCells[targetCell] = dragScript;
        }
    }

    public void SpawnItemFromProducer(ItemData data)
    {
        if (data == null || data.possibleSpawns == null || data.possibleSpawns.Count == 0) return;

        List<Transform> shuffledCells = new List<Transform>(cellTransforms);
        for (int i = 0; i < shuffledCells.Count; i++)
        {
            Transform temp = shuffledCells[i];
            int randomIndex = Random.Range(i, shuffledCells.Count);
            shuffledCells[i] = shuffledCells[randomIndex];
            shuffledCells[randomIndex] = temp;
        }

        Transform emptyCell = null;
        foreach (Transform cell in shuffledCells)
        {
            if (MobileDraggable.occupiedCells.ContainsKey(cell))
            {
                if (MobileDraggable.occupiedCells[cell] == null) MobileDraggable.occupiedCells.Remove(cell);
                else continue;
            }
            if (Physics2D.OverlapCircle(cell.position, 0.3f) == null)
            {
                emptyCell = cell;
                break; 
            }
        }

        if (emptyCell != null)
        {
            ItemData selectedItem = data.possibleSpawns[Random.Range(0, data.possibleSpawns.Count)];
            GameObject newItemObj = Instantiate(itemPrefab, emptyCell.position, Quaternion.identity);
            if (newItemObj.TryGetComponent(out MobileDraggable newDrag)) 
            {
                newDrag.currentCell = emptyCell;
                MobileDraggable.occupiedCells[emptyCell] = newDrag;
            }
            if (newItemObj.TryGetComponent(out MergeItem itemScript))
            {
                itemScript.Initialize(selectedItem);
                itemScript.PlaySpawnEffects();
            }
        }
    }

    public void PlayStandardMergeEffects(Vector3 position)
    {
        if (mergeExplosionPrefab != null)
        {
            Vector3 spawnPos = new Vector3(position.x, position.y, -1f);
            Instantiate(mergeExplosionPrefab, spawnPos, Quaternion.identity);
        }

        StartCoroutine(DelayedAudioAndHaptic());
    }

    private IEnumerator DelayedAudioAndHaptic()
    {
        yield return new WaitForSeconds(0.15f);

        if (audioSource != null && standardMergeSounds.Length > 0)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(standardMergeSounds[Random.Range(0, standardMergeSounds.Length)]);
        }

    }

    private IEnumerator SpawnInitialItemsRoutine(int count)
    {
        yield return new WaitForSeconds(0.1f);
        int spawned = 0;
        List<Transform> available = new List<Transform>(cellTransforms);
        while (spawned < count && available.Count > 0)
        {
            int idx = Random.Range(0, available.Count);
            Transform cell = available[idx];
            available.RemoveAt(idx);
            if (MobileDraggable.occupiedCells.ContainsKey(cell)) continue;

            GameObject newItemObj = Instantiate(itemPrefab, cell.position, Quaternion.identity);
            ItemData randomData = possibleLevel1Items[Random.Range(0, possibleLevel1Items.Count)];
            if (newItemObj.TryGetComponent(out MobileDraggable dragScript)) 
            {
                dragScript.currentCell = cell;
                MobileDraggable.occupiedCells[cell] = dragScript;
            }
            newItemObj.GetComponent<MergeItem>().Initialize(randomData);
            spawned++;
            yield return new WaitForSeconds(0.01f);
        }
    }

    void CenterGrid()
    {
        float totalWidth = (columns - 1) * spacing;
        float totalHeight = (rows - 1) * spacing;
        transform.position = new Vector3(-totalWidth / 2f, -totalHeight / 2f, 0);
    }

    private void OnDisable() => MobileDraggable.occupiedCells.Clear();
}