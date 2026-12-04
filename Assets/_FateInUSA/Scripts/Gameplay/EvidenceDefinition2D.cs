using UnityEngine;

[CreateAssetMenu(menuName = "Fate in USA/Gameplay/Evidence Definition 2D", fileName = "EvidenceDefinition")]
public sealed class EvidenceDefinition2D : ScriptableObject
{
    [SerializeField] private string evidenceId;
    [SerializeField] private string displayName;
    [TextArea(1, 3)] [SerializeField] private string description;
    [SerializeField] private Sprite sprite;

    public string EvidenceId => evidenceId;
    public string DisplayName => displayName;
    public string Description => description;
    public Sprite Sprite => sprite;

    public void Configure(string id, string title, string text, Sprite icon)
    {
        evidenceId = id;
        displayName = title;
        description = text;
        sprite = icon;
    }
}
