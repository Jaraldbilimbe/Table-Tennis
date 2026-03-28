// using UnityEngine;
// using UnityEngine.InputSystem;

// public class PlayerBatController : MonoBehaviour
// {
//     public float moveSpeed = 8f;
//     public float minX = -2.2f;
//     public float maxX = 2.2f;
//     public BallController ball; // 👈 add this
//     void Update()
//     {
//         float move = 0f;

//         if (Keyboard.current == null)
//         {
//             Debug.Log("Keyboard not detected");
//             return;
//         }

//         if (Keyboard.current.aKey.isPressed)
//             move = -1f;

//         if (Keyboard.current.dKey.isPressed)
//             move = 1f;

//         Debug.Log("Moving: " + move);

//                 // SPACE → hit ball
//         if (Keyboard.current.spaceKey.wasPressedThisFrame)
//         {
//             Debug.Log("SPACE pressed");

//             if (ball != null)
//                 ball.HitFromPlayer();
//             else
//                 Debug.Log("Ball NOT assigned");
//         }

//         Vector3 pos = transform.localPosition;
//         pos.z += move * moveSpeed * Time.deltaTime;
//         pos.x = Mathf.Clamp(pos.x, minX, maxX);
//         transform.localPosition = pos;
//     }
// }
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBatController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float minX = -2.2f;
    public float maxX = 2.2f;
    public BallController ball;

    private bool firstServeDone = false;   // only first time SPACE
    public float autoHitDistance = 0.6f;   // ball close distance

    void Update()
    {
        float move = 0f;

        if (Keyboard.current == null)
        {
            Debug.Log("Keyboard not detected");
            return;
        }

        if (Keyboard.current.aKey.isPressed)
            move = -1f;

        if (Keyboard.current.dKey.isPressed)
            move = 1f;

        Debug.Log("Moving: " + move);

        // SPACE → only first serve
        if (!firstServeDone && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("SPACE pressed - first serve");

            if (ball != null)
            {
                ball.HitFromPlayer();
                firstServeDone = true;
            }
            else
            {
                Debug.Log("Ball NOT assigned");
            }
        }

        Vector3 pos = transform.localPosition;

        // keep your existing movement style, only change this if you really want X movement
        pos.z += move * moveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);

        transform.localPosition = pos;

        // AUTO HIT after first serve
        if (firstServeDone && ball != null)
        {
            float dist = Vector3.Distance(transform.position, ball.transform.position);

            if (dist <= autoHitDistance && ball.IsComingToPlayer())
            {
                Debug.Log("Auto Hit to Opponent");
                ball.HitFromPlayer();
            }
        }
    }
}