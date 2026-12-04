using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Queues short narrative messages and exposes UnityEvent-friendly methods.</summary>
public sealed class NarrativeMessageSystem : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField, Min(0.1f)] private float defaultDuration = 3f;
    private readonly Queue<Message> queue = new Queue<Message>();
    private Coroutine routine;

    public void SetLabel(TMP_Text value) { label = value; Hide(); }
    public void ShowMessage(string text) => ShowMessageForDuration(text, defaultDuration);
    public void ShowMessageForDuration(string text, float duration)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        queue.Enqueue(new Message(text, Mathf.Max(0.1f, duration)));
        if (routine == null) routine = StartCoroutine(ProcessQueue());
    }

    private IEnumerator ProcessQueue()
    {
        while (queue.Count > 0)
        {
            Message message = queue.Dequeue();
            if (label != null) { label.gameObject.SetActive(true); label.text = message.Text; }
            yield return new WaitForSeconds(message.Duration);
        }
        Hide();
        routine = null;
    }

    private void Hide() { if (label != null) label.gameObject.SetActive(false); }
    private readonly struct Message { public readonly string Text; public readonly float Duration; public Message(string text, float duration) { Text = text; Duration = duration; } }
}
