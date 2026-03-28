// using UnityEngine;

// public class OpponentAI : MonoBehaviour
// {
//     public Transform ball;

//     public float moveSpeed = 5f;
//     public float minX = -2.2f;
//     public float maxX = 2.2f;

//     public float fixedx = 1.5f;
//     public float fixedy = 3.2f; // keep opponent on its side

//     void Update()
//     {
//         if (ball == null) return;

//         Vector3 pos = transform.position;

//         // Follow ball Z (left/right) only
//         float targetx = Mathf.Clamp(ball.position.z, minX, maxX);

//         pos.z = Mathf.Lerp(pos.z, targetx, moveSpeed * Time.deltaTime);

//         // Lock Depth (X) and Height (Y)
//         pos.x = fixedx;
//         pos.y = fixedy;

//         transform.position = pos;
//     }
// }
using UnityEngine;

public class OpponentAI : MonoBehaviour
{
    public Transform ball;
    public BallController ballController;

    public float moveSpeed = 6f;

    public float homeX = -2f;      // normal opponent X
    public float homeZ = 0f;       // normal opponent Z
    public float hitZ = -0.8f;     // move forward/back in Z to hit

    public float reactXDistance = 1.2f;   // when ball gets near opponent side
    public float hitDistance = 0.45f;

    private bool hasHit = false;

    void Update()
    {
        if (ball == null || ballController == null) return;

        Vector3 pos = transform.position;

        // Ball going to opponent
        if (!ballController.IsComingToPlayer())
        {
            float xDist = Mathf.Abs(ball.position.x - transform.position.x);

            // If ball comes close, move in Z to hit
            if (xDist <= reactXDistance)
            {
                pos.z = Mathf.Lerp(pos.z, hitZ, moveSpeed * Time.deltaTime);

                float dist = Vector3.Distance(transform.position, ball.position);

                if (dist <= hitDistance && !hasHit)
                {
                    hasHit = true;
                    ballController.HitFromOpponent();
                }
            }
            else
            {
                // stay in normal place before ball comes near
                pos.z = Mathf.Lerp(pos.z, homeZ, moveSpeed * Time.deltaTime);
                hasHit = false;
            }

            pos.x = homeX;
            transform.position = pos;
        }
        else
        {
            // Ball already returned to player, go back to home position
            pos.x = homeX;
            pos.z = Mathf.Lerp(pos.z, homeZ, moveSpeed * Time.deltaTime);
            transform.position = pos;
            hasHit = false;
        }
    }
}