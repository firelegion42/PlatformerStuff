using UnityEngine;

public class Parallax : MonoBehaviour
{
    [SerializeField] private Transform[] layers;
    [SerializeField] private float[] coeff;

    private int layersCount;


    private void Start()
    {
        layersCount = layers.Length;
    }

    private void Update()
    {
        for(int i = 0; i < layers.Length; i++)
        {
            layers[i].position = transform.position * coeff[i];
        }        
    }
}
