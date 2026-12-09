using UnityEngine;
public class BigMagicEffect : MonoBehaviour
{
    public BigMagicNamo myNamo;
    private float timer = 0f;
    public void Init(BigMagicNamo namo)
    {
        myNamo = namo;
        timer = 0f;
    }

    public void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1.5f)
        {
            myNamo.BigExplode(transform.position);
            gameObject.SetActive(false);
        }

    }
}