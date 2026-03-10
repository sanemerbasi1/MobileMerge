using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;

public class CollectionManager : MonoBehaviour
{
    public static CollectionManager Instance;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip level4MergeSound;

    [Header("UI Target Points")]
    public Transform[] level4Targets; 
    public TextMeshProUGUI[] countTexts; 

    [Header("Animation Settings")]
    public GameObject flyPrefab; 
    public float flySpeed = 12f;
    public Canvas mainCanvas;
    public Vector2 flyerSize = new Vector2(100f, 100f);

    private Dictionary<string, int> collectionCounts = new Dictionary<string, int>();

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void CollectItem(ItemData data, Vector3 worldStartPos)
    {

        if (audioSource != null && level4MergeSound != null)
            audioSource.PlayOneShot(level4MergeSound);

        if (!collectionCounts.ContainsKey(data.typeID))
        {
            collectionCounts[data.typeID] = 0;
        }
        collectionCounts[data.typeID]++;

       
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(data.typeID, 1);
        }
        else
        {
            Debug.LogWarning("InventoryManager not found in scene! Make sure it's on an active GameObject.");
        }

     
        int slotIndex = GetSlotIndex(data.typeID);
        countTexts[slotIndex].text = "x" + collectionCounts[data.typeID].ToString();

        Vector2 screenPoint = Camera.main.WorldToScreenPoint(worldStartPos);
        StartCoroutine(FlyRoutine(screenPoint, level4Targets[slotIndex], data));
    }

    IEnumerator FlyRoutine(Vector2 startPos, Transform target, ItemData data)
    {
        GameObject flyer = Instantiate(flyPrefab, mainCanvas.transform);
        flyer.transform.position = startPos;

        if (flyer.TryGetComponent<Image>(out Image img))
        {
            img.sprite = data.itemSprite; 
            img.preserveAspect = true;
            RectTransform rt = flyer.GetComponent<RectTransform>();
            rt.sizeDelta = flyerSize; 
        }

        flyer.transform.localScale = Vector3.one;

        while (Vector3.Distance(flyer.transform.position, target.position) > 10f)
        {
            flyer.transform.position = Vector3.MoveTowards(flyer.transform.position, target.position, flySpeed * 100f * Time.deltaTime);
            yield return null;
        }

        Destroy(flyer);
        StartCoroutine(JuiceEffect(target));
    }

    IEnumerator JuiceEffect(Transform target)
    {
        target.localScale = Vector3.one * 1.4f;
        yield return new WaitForSeconds(0.05f);
        target.localScale = Vector3.one;
    }

    public void ResetCollection()
    {
        collectionCounts.Clear();
        foreach (var text in countTexts) 
        {
            text.text = "x0";
        }
    }

    int GetSlotIndex(string typeID)
    {
        if (typeID == "Coffee") return 0;
        if (typeID == "CoolLime") return 1;
        if (typeID == "Cake") return 2;
        if (typeID == "Sandwich") return 3;
        return 0; 
    }
}