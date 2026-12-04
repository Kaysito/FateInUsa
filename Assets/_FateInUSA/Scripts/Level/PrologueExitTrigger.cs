using UnityEngine;

public sealed class PrologueExitTrigger : MonoBehaviour
{
    [SerializeField] private PrologueDirector director;
    private bool activated;

    public void Bind(PrologueDirector value) => director = value;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || other.GetComponent<PrologueCharacterController>() == null) return;
        activated = true;
        director.BeginFinalSequence();
    }
}
