using DG.Tweening;
using UnityEngine;
public class BigMagicOrb : MonoBehaviour
{
    public BigMagicNamo myNamo;
    private float rotateSpeed = 100f;
    private float orbitRadius = 0.5f;

    private int mode = 0;
    private float angle;

    public void Init(BigMagicNamo namo)
    {
        mode = 0;
        myNamo = namo;
        angle = 0f;
    }

    public void Update()
    {



        if (myNamo != null && mode == 0)
        {
            int siblingIndex = transform.GetSiblingIndex() - 5;
            int totalSiblings = transform.parent.childCount - 5;
            angle = Time.time * rotateSpeed + (360f / totalSiblings) * siblingIndex;
            float x = myNamo.transform.position.x + Mathf.Cos(angle * Mathf.Deg2Rad) * orbitRadius * myNamo.GetSize();
            float y = myNamo.transform.position.y + Mathf.Sin(angle * Mathf.Deg2Rad) * orbitRadius * myNamo.GetSize();
            Vector3 newPosition = new Vector3(x, y, myNamo.transform.position.z);
            transform.position = newPosition;
        }
    }
    public void AttackStart()
    {
        transform.SetParent(null);
        mode = 1;
        float x = myNamo.transform.position.x + Mathf.Cos(angle * Mathf.Deg2Rad) * (orbitRadius + 0.5f) * myNamo.GetSize();
        float y = myNamo.transform.position.y + Mathf.Sin(angle * Mathf.Deg2Rad) * (orbitRadius + 0.5f) * myNamo.GetSize();
        transform.DOMove(new Vector3(x, y, myNamo.transform.position.z), 1f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            myNamo.CreateSkill1(transform);
            gameObject.SetActive(false);
        });
    }
}