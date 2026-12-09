using UnityEngine;
using UniRx;
using UnityEngine.UI;
public class ExpansionEffectButton : MonoBehaviour
{
    private GraphicSystemDB graphicSystemDB;

    [SerializeField]
    private Toggle expansionEffectToggle;
    [SerializeField]
    private GraphicType graphicType = GraphicType.ExpansionEffect;

    private void Start()
    {
        graphicSystemDB = DatabaseCenter.Get<GraphicSystemDB>();
        expansionEffectToggle.isOn = graphicSystemDB.Get(graphicType);
        
    }

    public void UpdateButtonState()
    {
        bool isActive = expansionEffectToggle.isOn;
        graphicSystemDB.Set(graphicType, isActive);
    }
}