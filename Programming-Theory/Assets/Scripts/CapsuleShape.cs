using UnityEngine;

// INHERITANCE: Shape ana sınıfından miras alır
public class CapsuleShape : Shape
{
    private void Awake()
    {
        ShapeName = "Kapsül";
    }

    // POLYMORPHISM: Ana sınıftaki PerformAction metodunu kendi davranışıyla ezer (override)
    protected override void PerformAction()
    {
        transform.Rotate(0f, 0f, 30f);
    }

    public override string GetDescription()
    {
        return $"{base.GetDescription()} — Z ekseninde 30° döndü.";
    }
}
