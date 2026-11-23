using UnityEngine;

[CreateAssetMenu(menuName = "Dialouge/New Dialouge Container")]
public class DialougeText: ScriptableObject
{
    public string speakerName;

    [TextArea(5,10)]
    public string[] paragraphs;
}