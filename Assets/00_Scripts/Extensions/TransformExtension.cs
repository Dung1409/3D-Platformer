using UnityEngine;

public static class TransformExtension
{
    public static void RotateToward(
        this Transform transform,
        Vector3 direction,
        float speed
    )
    {
        if (direction.sqrMagnitude < 0.01f) return;

        Quaternion target =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            target,
            speed * Time.deltaTime
        );
    }
}