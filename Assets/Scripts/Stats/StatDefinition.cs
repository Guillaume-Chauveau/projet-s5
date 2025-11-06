using UnityEngine;

public abstract class StatDefinition : ScriptableObject
{
    [SerializeField]
    private string identifier;

    [SerializeField]
    private string displayName;

    [SerializeField, TextArea]
    private string notes;

    public string Id => string.IsNullOrEmpty(identifier) ? name : identifier;

    public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;

    public string Notes => notes;

    protected virtual void OnValidate()
    {
        if (string.IsNullOrEmpty(identifier))
        {
            identifier = name;
        }
    }
}
