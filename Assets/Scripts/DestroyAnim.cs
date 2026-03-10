using UnityEngine;
public class DestroyAnim : MonoBehaviour {
    public float delay = 0.5f;
    void Start() => Destroy(gameObject, delay);
}