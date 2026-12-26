using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class Basket : MonoBehaviour
{
    [Header("Inscribed")]
    // Water is caught where it reaches the top of this box
    public BoxCollider catchArea;

    private ScoreCounter scoreCounter;
    private DirectionAnimator directionAnimator;

    public float CatchY { get { return catchArea.bounds.max.y; } }

    void Awake()
    {
        directionAnimator = GetComponent<DirectionAnimator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject scoreGO = GameObject.Find("ScoreCounter");
        scoreCounter = scoreGO.GetComponent<ScoreCounter>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePos2D = Input.mousePosition;
        mousePos2D.z = -Camera.main.transform.position.z;
        Vector3 mousePos3D = Camera.main.ScreenToWorldPoint(mousePos2D);
        MoveTo(mousePos3D.x);
    }

    public void MoveTo(float x)
    {
        Vector3 pos = this.transform.position;
        pos.x = PixelView.ClampX(x, catchArea.size.x / 2f);
        this.transform.position = pos;
    }

    // Is something at x, with this half width, above the pot?
    public bool IsUnder(float x, float halfWidth)
    {
        float reach = catchArea.size.x / 2f + halfWidth;
        return Mathf.Abs(x - transform.position.x) <= reach;
    }

    public void CatchWater()
    {
        scoreCounter.score += 100;
        directionAnimator.PlayHit();
    }

    // Layers whose name starts or ends with a number ("1 Life" or "Life 1") show while
    // at least that many lives are left. Layers without a number always show.
    public void ShowLives(int lives)
    {
        foreach (SpriteRenderer layer in GetComponentsInChildren<SpriteRenderer>(true))
        {
            Match number = Regex.Match(layer.name, @"^\s*\d+|\d+\s*$");
            if (number.Success)
            {
                layer.gameObject.SetActive(int.Parse(number.Value) <= lives);
            }
        }
    }
}
