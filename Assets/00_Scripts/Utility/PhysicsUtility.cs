using UnityEngine;

public class PhysicsUtility
{
    public static bool IsGrounded(Transform transform, float groundCheckDistance, LayerMask groundLayer)
    {
        Vector3 origin = transform.position + Vector3.up * 0.15f; 
        return Physics.Raycast(origin, Vector3.down, groundCheckDistance, groundLayer);
    }
}