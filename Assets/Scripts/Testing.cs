using UnityEngine;

public class Testing : MonoBehaviour
{
    [SerializeField] private Transform NumberDamagePopUpTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instantiate(NumberDamagePopUpTransform, Vector2.zero, Quaternion.identity);
    }
}
