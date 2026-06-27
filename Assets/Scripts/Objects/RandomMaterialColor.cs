using UnityEngine;

public class RandomMaterialColor : MonoBehaviour
{
    void Awake()
    {
        this.GetComponent<MeshRenderer>().material.color = Random.ColorHSV(0f, 1f, 0.75f, 1f, 0.5f, 1f);
    }
}
