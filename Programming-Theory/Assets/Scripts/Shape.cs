using UnityEngine;

// ABSTRACTION: Doğrudan sahneye eklenemeyen, alt sınıflara ortak şablon sunan soyut sınıf
public abstract class Shape : MonoBehaviour
{
    // ENCAPSULATION: Veriler private tutulur, dış erişim kontrollü property üzerinden sağlanır
    [SerializeField] private string shapeName;
    public string ShapeName
    {
        get { return shapeName; }
        protected set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                shapeName = value;
            }
        }
    }

    private int clickCount;
    public int ClickCount
    {
        get { return clickCount; }
        private set { clickCount = Mathf.Max(0, value); }
    }

    // ABSTRACTION: Tıklama sonrası gerçekleşen tüm adımlar tek bir yüksek seviyeli metotta gizlenir
    public void Interact()
    {
        IncrementClick();
        PerformAction();
        DisplayInfo();
    }

    private void IncrementClick()
    {
        ClickCount++;
    }

    // Alt sınıfların kendi davranışlarını yazması zorunlu olan soyut metot
    protected abstract void PerformAction();

    // Alt sınıfların isterse genişletebileceği (virtual) metot
    public virtual string GetDescription()
    {
        return $"{ShapeName} seçildi. Tıklama sayısı: {ClickCount}";
    }

    private void DisplayInfo()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateInfoText(GetDescription());
        }
    }
}
