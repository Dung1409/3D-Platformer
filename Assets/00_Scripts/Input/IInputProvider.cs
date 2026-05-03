using UnityEngine;

public interface IInputProvider
{

    Vector2 MoveInput { get; }
    bool Jump { get; }

    void Init(PlayerController player);

    void SubcribeListener();
}