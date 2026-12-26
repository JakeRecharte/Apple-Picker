using UnityEngine;

// Plays the Aseprite tags for left, right and idle based on how the object moves.
public class DirectionAnimator : MonoBehaviour
{
    [Header("Inscribed")]
    // Tag names, in order of preference. Upper/lower case doesn't matter.
    public string[] idleTags = { "Idle" };
    public string[] leftTags = { "Left" };
    public string[] rightTags = { "Right" };
    public string[] hitTags = { "Water-Hit" };

    public float idleDelay = 0.1f;    // seconds without movement before going idle
    public float hitDuration = 0.25f; // seconds the hit frame stays up

    private Animator animator;
    private string idle, left, right, hit, current;
    private float lastX;
    private float lastMoveTime;
    private float hitUntil;
    private string direction;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        idle = FindTag(idleTags);
        left = FindTag(leftTags) ?? idle;
        right = FindTag(rightTags) ?? idle;
        hit = FindTag(hitTags) ?? idle;
        direction = idle;
    }

    void Start()
    {
        lastX = transform.position.x;
    }

    // Runs after every Update, so the object has finished moving this frame
    void LateUpdate()
    {
        float moved = transform.position.x - lastX;
        lastX = transform.position.x;

        if (Mathf.Abs(moved) > 0.001f)
        {
            direction = moved < 0f ? left : right;
            lastMoveTime = Time.time;
        }
        else if (Time.time - lastMoveTime > idleDelay)
        {
            direction = idle;
        }

        Play(Time.time < hitUntil ? hit : direction);
    }

    public void PlayHit()
    {
        hitUntil = Time.time + hitDuration;
    }

    void Play(string state)
    {
        if (state == null || state == current) return;
        current = state;
        animator.Play(state);
    }

    // Aseprite tags are imported as animation clips with the same name
    string FindTag(string[] names)
    {
        foreach (string wanted in names)
        {
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (string.Equals(clip.name, wanted, System.StringComparison.OrdinalIgnoreCase)) return clip.name;
            }
        }
        return null;
    }
}
