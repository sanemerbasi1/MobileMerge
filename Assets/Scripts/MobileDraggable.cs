using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;

public class MobileDraggable : MonoBehaviour
{
    private Vector3 startPosition;
    private readonly Vector3 originalScale = new Vector3(0.08f, 0.08f, 0.08f);
    private WorldGridManager gridManager;
    private Vector3 offset;
    private bool isDragging = false;
    private bool isMerging = false;

    private float pressStartTime;
    private Vector3 pressStartPosition;
    private const float tapThresholdTime = 0.2f;
    private const float tapThresholdDistance = 0.2f;

    public static Dictionary<Transform, MobileDraggable> occupiedCells = new Dictionary<Transform, MobileDraggable>();
    public Transform currentCell;

    void Start()
    {
        gridManager = Object.FindFirstObjectByType<WorldGridManager>();
        transform.localScale = originalScale;
        SnapToInitialCell();
    }

    void Update()
    {
        if (isMerging) return;

        Vector2 screenPos;
        bool started = false, released = false, isAnyTouch = false;

        if (Touchscreen.current != null && Touchscreen.current.touches.Count > 0)
        {
            var touch = Touchscreen.current.primaryTouch;
            screenPos = touch.position.ReadValue();
            started = touch.press.wasPressedThisFrame;
            released = touch.press.wasReleasedThisFrame;
            isAnyTouch = touch.press.isPressed;
        }
        else if (Mouse.current != null)
        {
            screenPos = Mouse.current.position.ReadValue();
            started = Mouse.current.leftButton.wasPressedThisFrame;
            released = Mouse.current.leftButton.wasReleasedThisFrame;
            isAnyTouch = Mouse.current.leftButton.isPressed;
        }
        else return;

        if (started) HandleDragStart(screenPos);
        
        if (isDragging)
        {
            Vector3 dragPoint = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
            transform.position = new Vector3(dragPoint.x + offset.x, dragPoint.y + offset.y, 0);
            if (released || !isAnyTouch) ExecuteDrop();
        }
    }

    void HandleDragStart(Vector2 screenPos)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);

        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            isDragging = true;
            pressStartTime = Time.time;
            pressStartPosition = transform.position;
            startPosition = transform.position; 

            Vector3 dragPoint = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
            offset = transform.position - new Vector3(dragPoint.x, dragPoint.y, 0);
            
            if (currentCell != null) occupiedCells.Remove(currentCell);
            GetComponent<SpriteRenderer>().sortingOrder = 10;
        }
    }

    void ExecuteDrop()
    {
        isDragging = false;
        GetComponent<SpriteRenderer>().sortingOrder = 1;

        if (Time.time - pressStartTime < tapThresholdTime && Vector3.Distance(transform.position, pressStartPosition) < tapThresholdDistance)
        {
            HandleTap();
            ReturnToStart();
            return;
        }

        Transform closestCell = FindClosestCell();
        if (closestCell != null)
        {
            if (occupiedCells.TryGetValue(closestCell, out MobileDraggable otherItem) && otherItem != null)
            {
                AttemptMerge(otherItem, closestCell);
            }
            else SnapToCell(closestCell);
        }
        else ReturnToStart();
    }

    void AttemptMerge(MobileDraggable other, Transform targetCell)
    {
        MergeItem myLogic = GetComponent<MergeItem>();
        MergeItem otherLogic = other.GetComponent<MergeItem>();

        if (myLogic.data.typeID == otherLogic.data.typeID && myLogic.data.level == otherLogic.data.level)
        {
            ItemData nextLevel = myLogic.data.nextLevelData;
            if (nextLevel != null && !myLogic.data.isProducer && !otherLogic.data.isProducer)
            {
                StartCoroutine(DelayedMergeSequence(other, otherLogic, nextLevel, targetCell));
                isMerging = true;
                GetComponent<SpriteRenderer>().enabled = false; 
                return;
            }
        }
        ReturnToStart();
    }

    IEnumerator DelayedMergeSequence(MobileDraggable other, MergeItem otherLogic, ItemData nextLevel, Transform targetCell)
    {
        gridManager.PlayStandardMergeEffects(other.transform.position);

        yield return new WaitForSeconds(0.15f);

        if (nextLevel.level == 4)
        {
            CollectionManager.Instance.CollectItem(nextLevel, other.transform.position);
            occupiedCells.Remove(targetCell);
            Destroy(other.gameObject);
        }
        else
        {
            otherLogic.Initialize(nextLevel);
        }

        Destroy(gameObject); 
    }

    void HandleTap()
    {
        if (TryGetComponent(out MergeItem logic) && logic.data.isProducer)
            gridManager.SpawnItemFromProducer(logic.data);
    }

    void SnapToCell(Transform cell)
    {
        transform.position = new Vector3(cell.position.x, cell.position.y, 0);
        currentCell = cell;
        occupiedCells[cell] = this;
    }

    void ReturnToStart()
    {
        transform.position = startPosition;
        foreach (Transform cell in gridManager.cellTransforms)
        {
            if (Vector2.Distance(startPosition, cell.position) < 0.1f)
            {
                SnapToCell(cell);
                return;
            }
        }
    }

   Transform FindClosestCell()
{
    float minDist = 5.0f; 
    Transform closest = null;
    
    if (gridManager == null || gridManager.cellTransforms == null) return null;

    foreach (Transform cell in gridManager.cellTransforms)
    {
        float dist = Vector2.Distance(transform.position, cell.position);
        if (dist < minDist) 
        { 
            minDist = dist; 
            closest = cell; 
        }
    }
    return closest;
}

    void SnapToInitialCell() { Transform c = FindClosestCell(); if (c) SnapToCell(c); }

    private void OnDestroy()
    {
        if (currentCell != null && occupiedCells.ContainsKey(currentCell) && occupiedCells[currentCell] == this)
            occupiedCells.Remove(currentCell);
    }
}