using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class CustomerSystem : MonoBehaviour
{
    [Header("3D World Renderers")]
    public SpriteRenderer bodyRenderer;   
    public SpriteRenderer headRenderer;   

    [Header("UI Canvas References")]
    public CanvasGroup bubbleCanvasGroup; 
    public Image requestDisplay;       
    public RectTransform coinTarget;   
    public TextMeshProUGUI coinText;   
    public Canvas mainCanvas;
    public Transform particleContainer;

    [Header("Coin & Face Prefabs")]
    public GameObject uiCoinPrefab;  
    public GameObject facePrefab;    
    
    [Header("Face Settings")]
    public int particleBurstCount = 4;
    public Sprite happyFace;
    public Sprite unhappyFace;
    public Sprite angryFace;

    [Header("Audio")]
    public AudioSource coinAudioSource; 

    [Header("Text Settings")]
    public string coinTextPrefix = ": "; 

    [Header("Customer Settings")]
    public CustomerVisuals[] customerVariants;
    public ItemData[] possibleItems; 

    [Header("Inventory & Stats (Inspector Editable)")]
    public int totalCoins = 0; 

    private ItemData currentWantedItem;
    private bool isOrderSatisfied = false;

    [System.Serializable]
    public struct CustomerVisuals {
        public Sprite body;
        public Sprite head;
    }

    void OnValidate() {
        UpdateCoinDisplay();
    }

    void OnEnable() {

        if (mainCanvas == null) mainCanvas = FindFirstObjectByType<Canvas>();

        SetCustomerAlpha(0);
        if(bubbleCanvasGroup != null) bubbleCanvasGroup.alpha = 0;
        
        StopAllCoroutines();
        StartCoroutine(CustomerLoop());
        
        totalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
        UpdateCoinDisplay(); 
    }

   
    void OnDisable() {
        StopAllCoroutines();
        if (particleContainer != null) {
            foreach (Transform child in particleContainer) {
                if (child != null) Destroy(child.gameObject);
            }
        }
    }

    [ContextMenu("Reset Total Coins")]
    public void ResetCoins() {
        totalCoins = 0;
        PlayerPrefs.SetInt("TotalCoins", 0);
        PlayerPrefs.Save();
        UpdateCoinDisplay();
    }

    IEnumerator CustomerLoop() {
        while (true) {
            isOrderSatisfied = false;
            SpawnNewCustomer();
            requestDisplay.color = Color.white;
            yield return StartCoroutine(FadeRoutine(true));
            
            float timer = 0;
            bool unhappyTriggered = false;

            while (timer < 10f && !isOrderSatisfied) {
                timer += Time.deltaTime;
                if (CheckStock() > 0) {
                    CompleteSale();
                    break;
                }
                if (timer >= 4f && !unhappyTriggered) {
                    SpawnParticleBurst(unhappyFace);
                    unhappyTriggered = true;
                }
                yield return null; 
            }

            if (!isOrderSatisfied) {
                SpawnParticleBurst(angryFace);
                yield return new WaitForSeconds(1.0f);
            }

            yield return new WaitForSeconds(0.5f); 
            yield return StartCoroutine(FadeRoutine(false));
            yield return new WaitForSeconds(2.0f); 
        }
    }

    void SpawnNewCustomer() {
        if (customerVariants.Length == 0) return;
        CustomerVisuals chosen = customerVariants[Random.Range(0, customerVariants.Length)];
        bodyRenderer.sprite = chosen.body;
        headRenderer.sprite = chosen.head;
        currentWantedItem = possibleItems[Random.Range(0, possibleItems.Length)];
        requestDisplay.sprite = currentWantedItem.itemSprite; 
    }

    int CheckStock() {
        return InventoryManager.Instance != null ? InventoryManager.Instance.GetItemCount(currentWantedItem.typeID) : 0;
    }

    void CompleteSale() {
        if (isOrderSatisfied) return;
        InventoryManager.Instance.RemoveItem(currentWantedItem.typeID, 1);
        SpawnParticleBurst(happyFace);
        StartCoroutine(FlyCoinRoutine());
        
        totalCoins += 10;
        UpdateCoinDisplay();
        PlayerPrefs.SetInt("TotalCoins", totalCoins);
        isOrderSatisfied = true;
    }

    void UpdateCoinDisplay() {
        if (coinText != null) {
            coinText.text = coinTextPrefix + totalCoins.ToString();
        }
    }

    IEnumerator FadeRoutine(bool fadeIn) {
        float duration = 0.4f;
        float elapsed = 0;
        while (elapsed < duration) {
            elapsed += Time.deltaTime;
            float alpha = fadeIn ? (elapsed / duration) : 1 - (elapsed / duration);
            SetCustomerAlpha(alpha);
            if(bubbleCanvasGroup != null) bubbleCanvasGroup.alpha = alpha;
            yield return null;
        }
        SetCustomerAlpha(fadeIn ? 1 : 0);
        if(bubbleCanvasGroup != null) bubbleCanvasGroup.alpha = (fadeIn ? 1 : 0);
    }

    void SetCustomerAlpha(float alpha) {
        bodyRenderer.color = new Color(1, 1, 1, alpha);
        headRenderer.color = new Color(1, 1, 1, alpha);
    }

    void SpawnParticleBurst(Sprite faceSprite) {
        if (facePrefab == null) return;

        Transform parent = (particleContainer != null) ? particleContainer : mainCanvas.transform;
        if (parent == null) return;

        Vector2 screenPos = Camera.main.WorldToScreenPoint(headRenderer.transform.position);

        for (int i = 0; i < particleBurstCount; i++) {
            GameObject go = Instantiate(facePrefab, parent);
            go.transform.position = screenPos;

            Image img = go.GetComponent<Image>();
            if (img != null) {
                img.sprite = faceSprite;
                img.raycastTarget = false; 
                img.color = Color.white;
            }

            Vector3 randomDrift = new Vector3(Random.Range(-150f, 150f), Random.Range(100f, 300f), 0);
            StartCoroutine(ParticleMovementUI(go, randomDrift));
        }
    }

    IEnumerator ParticleMovementUI(GameObject obj, Vector3 direction) {
        float elapsed = 0;
        float duration = 1.2f;
        Image img = obj.GetComponent<Image>();

        while (elapsed < duration) {
            if (obj == null) yield break;
            elapsed += Time.deltaTime;
            obj.transform.Translate(direction * Time.deltaTime);
            
            if (img != null) {
                Color c = img.color;
                c.a = 1 - (elapsed / duration);
                img.color = c;
            }
            yield return null;
        }
        Destroy(obj);
    }

    IEnumerator FlyCoinRoutine() {
        if (uiCoinPrefab == null) yield break;

        if (coinAudioSource != null && coinAudioSource.clip != null) {
            coinAudioSource.pitch = Random.Range(0.95f, 1.05f);
            coinAudioSource.PlayOneShot(coinAudioSource.clip);
        }

        Transform parent = (particleContainer != null) ? particleContainer : mainCanvas.transform;
        if (parent == null) yield break;

        Vector2 screenStart = Camera.main.WorldToScreenPoint(bodyRenderer.transform.position);
        GameObject coin = Instantiate(uiCoinPrefab, parent);
        coin.transform.position = screenStart;
        
        float t = 0;
        while (t < 1) {
            if (coin == null) yield break;
            t += Time.deltaTime * 2.5f;
            coin.transform.position = Vector3.Lerp(screenStart, coinTarget.position, t);
            yield return null;
        }
        Destroy(coin);
    }
}