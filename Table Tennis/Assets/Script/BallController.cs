using UnityEngine;

public class BallController : MonoBehaviour
{
    public float speed = 6f;
    private Vector3 direction = Vector3.zero;
    private bool isMoving = false;

    void Update()
    {
        if (isMoving)
        {
            transform.position += direction * speed * Time.deltaTime;
        }
    }

    public void HitFromPlayer()
    {
        Debug.Log("Ball moving to opponent");
        direction = Vector3.left;
        isMoving = true;
    }

    public void HitFromOpponent()
    {
        Debug.Log("Ball moving to player");
        direction = Vector3.right;
        isMoving = true;
    }
        // ✅ ADD THIS FUNCTION HERE
    public bool IsComingToPlayer()
    {
        return direction == Vector3.right;
    }
}