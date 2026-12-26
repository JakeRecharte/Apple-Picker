using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ApplePicker : MonoBehaviour {
    [Header("Inscribed")]
    public GameObject         basketPrefab;
    public int                numLives     = 4;
    public float              groundPixels = 67f; // height of the ground above the bottom of the view

    [Header("Dynamic")]
    public int                lives;
    public Basket             basket;

    public float GroundY { get { return PixelView.YFromBottom( groundPixels ); } }

    void Start () {
        lives = numLives;

        GameObject basketGO = Instantiate<GameObject>( basketPrefab );
        basketGO.transform.position = new Vector3( 0, GroundY, 0 );
        basket = basketGO.GetComponent<Basket>();
        basket.ShowLives( lives );
    }

    public void AppleMissed() {
        // Destroy all of the falling Apples
        GameObject[] appleArray=GameObject.FindGameObjectsWithTag("Apple");
        foreach ( GameObject tempGO in appleArray ) {
            Destroy( tempGO );
        }

        // Lose a life
        lives--;

        // If there are no lives left, restart the game
        if ( lives <= 0 ) {
            SceneManager.LoadScene( "_Scene_0" );
            return;
        }
        basket.ShowLives( lives );
    }

}
