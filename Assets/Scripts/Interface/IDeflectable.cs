using UnityEngine;

public interface IDeflectable
{
    public float ReturnSpeed { get; set; }
    public void Deflect(Vector2 direction);

    public bool IsDeflecting { get; set; }

}