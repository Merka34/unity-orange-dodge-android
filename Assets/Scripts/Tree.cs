using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tree : MonoBehaviour
{
    /*[SerializeField]*/ private Transform transform;
    public float valueX;
    // Start is called before the first frame update
    void Start()
    {
        transform = GetComponent<Transform>();
        float randomX = Random.Range(-valueX, valueX);
        transform.position = new Vector3(randomX, transform.position.y, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
