using UnityEngine;

// INHERITANCE: Shape ana sınıfından miras alır
public class SphereShape : Shape
{
    private bool isExpanded;

    private void Awake()
    {
        ShapeName = "Küre";
    }

    // POLYMORPHISM: Aynı metot küre için boyut değişimi uygular
    protected override void PerformAction()
    {
        isExpanded = !isExpanded;
        transform.localScale = isExpanded ? Vector3.one * 1.4f : Vector3.one;
    }

    public override string GetDescription()
    {
        string state = isExpanded ? "Büyütüldü" : "Normal boyuta döndü";
        return $"{base.GetDescription()} — Durum: {state}.";
    }
}
