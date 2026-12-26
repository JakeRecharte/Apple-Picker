using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// A falling water droplet
public class Apple : MonoBehaviour
{
    [Header("Inscribed")]
    public float halfHeight = 0.75f; // from the droplet's center to its bottom edge
    public string impactTag = "Impact";
    public int splashSortingOrder = 30; // in front of the pot

    private ApplePicker picker;
    private bool passedPot = false;
    private bool splashed = false;

    void Start()
    {
        picker = Camera.main.GetComponent<ApplePicker>();
    }

    // Update is called once per frame
    void Update()
    {
        if (splashed) return;

        float bottom = transform.position.y - halfHeight;
        Basket basket = picker.basket;

        // The droplet gets one chance to land in the pot: the moment it reaches the catch height
        if (!passedPot && bottom <= basket.CatchY)
        {
            passedPot = true;
            float halfWidth = GetComponent<SphereCollider>().radius;
            if (basket.IsUnder(transform.position.x, halfWidth))
            {
                Splash(basket.CatchY, basket.transform);
                basket.CatchWater();
                return;
            }
        }

        if (bottom <= picker.GroundY)
        {
            Splash(picker.GroundY, null);
            picker.AppleMissed();
        }
    }

    // Stop at this height, play the impact animation, then disappear
    void Splash(float surfaceY, Transform surface)
    {
        splashed = true;
        gameObject.tag = "Untagged"; // so AppleMissed doesn't clear the splash away

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;

        Vector3 pos = transform.position;
        pos.y = surfaceY + halfHeight;
        transform.position = pos;
        transform.SetParent(surface, true); // a splash in the pot moves with the pot

        GetComponentInChildren<SpriteRenderer>().sortingOrder = splashSortingOrder;

        Animator animator = GetComponentInChildren<Animator>();
        animator.Play(impactTag);
        float duration = 0f;
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == impactTag) duration = clip.length;
        }
        Destroy(this.gameObject, duration);
    }
}
