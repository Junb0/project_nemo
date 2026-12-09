using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class ButtonAnimImage : MonoBehaviour
{
    [SerializeField] private Animator buttonAnim;
    [SerializeField] private Button button;

    public void Start()
    {
        button.ObserveEveryValueChanged(x => x.interactable).Subscribe(interactable =>
        {
            buttonAnim.SetBool("IsInteractable", interactable);
        }).AddTo(this);
        buttonAnim.SetBool("IsInteractable", button.interactable);
    } 
}
