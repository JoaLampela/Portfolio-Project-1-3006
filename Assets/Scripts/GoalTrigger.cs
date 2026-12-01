using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public sealed class GoalTrigger : MonoBehaviour
{
    [SerializeField] private UnityEvent _onGoalReached = new();
    private bool _reached;

    private void OnTriggerEnter(Collider other)
    {
        if (_reached
            || other.attachedRigidbody == null
            || !other.attachedRigidbody.TryGetComponent<PlayerController>(out _)
            || !other.CompareTag("Player"))
            return;

        _reached = true;
        _onGoalReached.Invoke();
    }
}
