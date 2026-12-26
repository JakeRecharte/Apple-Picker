using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppleTree : MonoBehaviour
{
    [Header("Inscribed")]
    public GameObject applePrefab;

    public float speed = 1f;

    public float halfWidth = 1.125f; // half the width of the hose, so its edges stay on screen

    public float changeDirChance = 0.1f;

    public float appleDropDelay = 1f;

    [Header("Difficulty Ramp")]
    public float treeSpeedRampRate = 0.05f; // fractional speed increase per second
    public float gravityRampRate = 0.2f; // added downward gravity per second


    private Vector3 startGravity;

    void Awake()
    {
        startGravity = Physics.gravity;
    }

    // Gravity is shared by the whole game and survives a scene reload,
    // so undo the difficulty ramp when this round ends
    void OnDestroy()
    {
        Physics.gravity = startGravity;
    }

    void Start()
    {
        //Start Dropping Apples
        Invoke ("DropApple", 2f);

        
    }
    void DropApple(){
            GameObject apple  = Instantiate<GameObject>(applePrefab);
            apple.transform.position = transform.position;

            Invoke("DropApple", appleDropDelay);
        }

    void Update()
    {
        // Difficulty Ramp: gradually speed up the tree and apple falling
        speed *= 1f + treeSpeedRampRate * Time.deltaTime;
        Physics.gravity += Vector3.down * gravityRampRate * Time.deltaTime;

        // Basic Movement
        Vector3 pos = transform.position;
        float targetX = pos.x + speed * Time.deltaTime;
        pos.x = PixelView.ClampX(targetX, halfWidth);
        transform.position = pos;

        // Changing Direction at the edges of the screen
        if (targetX < pos.x){
            speed = Mathf.Abs(speed);
        } else if (targetX > pos.x){
            speed = -Mathf.Abs(speed);
        }/*
        else if (Random.value < changeDirChance){
            speed *= -1;
        }*/
    }

    void FixedUpdate(){
        if ( Random.value < changeDirChance ){
            speed *= -1;
        }
    }
}
