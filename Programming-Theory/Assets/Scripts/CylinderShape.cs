using UnityEngine;

// INHERITANCE: Shape ana sınıfından miras alır
public class CylinderShape : Shape
{
    private bool isElevated;

    private void Awake()
    {
        ShapeName = "Silindir";
    }

    // POLYMORPHISM: Aynı metot silindir için dikey hareket uygular
    protected override void PerformAction()
    {
        isElevated = !isElevated;
        float targetY = isElevated ? 1.8f : 1.0f;
        transform.position = new Vector3(transform.position.x, targetY, transform.position.z);
    }

    public override string GetDescription()
    {
        string state = isElevated ? "Yukarı kalktı" : "Zemine indi";
        return $"{base.GetDescription()} — Konum: {state}.";
    }
}
