using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnboxingInput : MonoBehaviour
{
    [SerializeField] private UnboxingShooter unboxingShooter;
    [SerializeField] private UnboxingProjectile unboxingProjectile;

    [SerializeField] private GameObject reinforcePopup;

    [SerializeField] private float minX;
    [SerializeField] private float maxX;

    private float projectileCool = 0.33f;

    private void Update()
    {
        if(reinforcePopup.activeSelf)
        {
            return;
        }
        if (Input.GetMouseButton(0))
        {
            DoMove();

            projectileCool -= Time.deltaTime;

            UnboxingDatabase unboxingDatabase = DatabaseCenter.Get<UnboxingDatabase>();
            if(unboxingDatabase.GetPower() > 0)
            {
                if (projectileCool <= 0)
                {
                    UnboxingProjectile projectile = ObjectPool.Spawn(unboxingProjectile);
                    projectile.transform.position = unboxingShooter.transform.position;
                    projectileCool = 0.33f;

                    unboxingDatabase.UsePower();
                }
            }
        }
    }

    public void DoMove()
    {
        float xRatio = Input.mousePosition.x / (float)Screen.width;

        float targetX = Mathf.Lerp(minX, maxX, xRatio);

        Vector3 direction = new Vector3(targetX, 0, 0) - unboxingShooter.transform.localPosition;
        direction.y = 0;
        unboxingShooter.transform.localPosition += direction.normalized * Time.deltaTime;
    }
}
