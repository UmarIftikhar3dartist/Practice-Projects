using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class PlayerFollow : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset = new Vector3(0.58f, 10f, -11.1f);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = player.transform.position + offset;
    }
}
