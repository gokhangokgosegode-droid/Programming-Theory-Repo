using UnityEngine;

// INHERITANCE: Shape ana sınıfından miras alır
public class CubeShape : Shape
{
    private void Awake()
    {
        ShapeName = "Küp";
    }

    // POLYMORPHISM: Ana sınıftaki PerformAction metodunu kendi davranışıyla ezer (override)
    protected override void PerformAction()
    {
        transform.Rotate(0f, 45f, 0f);
    }

    public override string GetDescription()
    {
        return $"{base.GetDescription()} — Y ekseninde 45° döndü.";
    }
}
