using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Reusable timed narrative sequence with optional messaging and player-control lock.</summary>
public sealed class NarrativeSequence2D : MonoBehaviour
{
    [Serializable] public struct Message { [TextArea] public string text; [Min(0.1f)] public float duration; }
    [SerializeField] private Message[] messages = Array.Empty<Message>();
    [SerializeField] private NarrativeMessageSystem narrativeMessages;
    [SerializeField] private bool restoreControlWhenFinished = true;
    [SerializeField] private UnityEvent onSequenceStarted;
    [SerializeField] private UnityEvent onSequenceFinished;
    private bool running;

    public event Action<NarrativeSequence2D> Completed;
    public bool IsRunning => running;
    public void SetNarrativeMessageSystem(NarrativeMessageSystem value) => narrativeMessages = value;
    public void ConfigureMessages(params string[] text)
    {
        messages = new Message[text.Length];
        for (int i = 0; i < text.Length; i++) messages[i] = new Message { text = text[i], duration = 2.5f };
    }
    public void StartSequence(Component player) { if (!running) StartCoroutine(Run(player)); }

    private IEnumerator Run(Component player)
    {
        running = true;
        PlayerActor2D.SetControlEnabled(player, false);
        onSequenceStarted.Invoke();
        foreach (Message message in messages)
        {
            float duration = Mathf.Max(0.1f, message.duration);
            if (narrativeMessages != null && !string.IsNullOrWhiteSpace(message.text))
                narrativeMessages.ShowMessageForDuration(message.text, duration);
            yield return new WaitForSeconds(duration);
        }
        if (restoreControlWhenFinished) PlayerActor2D.SetControlEnabled(player, true);
        running = false;
        onSequenceFinished.Invoke();
        Completed?.Invoke(this);
    }
}
