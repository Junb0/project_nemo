using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuteNamoList : MonoBehaviour
{
    [SerializeField]
    private GameObject quteNamoPrefab;
    [SerializeField] private Transform posLeftUp;
    [SerializeField] private Transform posRightDown;
    void Start()
    {
        UserDeckDB.DeckData data = DatabaseCenter.Get<UserDeckDB>().GetDeckData(UserDeckDB.DeckType.Stage_1);
        foreach (var i in data.nemoPosition)
        {
            GameObject quteNamo = Instantiate(quteNamoPrefab, transform);
            quteNamo.SetActive(true);
            quteNamo.transform.position = new Vector2(
                               Random.Range(posLeftUp.position.x, posRightDown.position.x),
                               Random.Range(posLeftUp.position.y, posRightDown.position.y));
            Debug.Log(i.Key);
            quteNamo.GetComponent<SpriteRenderer>().sprite =
                AddressableLoader.Load<GameObject>("Nemo/" + i.Key.ToString()).GetComponent<SpriteRenderer>().sprite;
            quteNamo.transform.Find("namo_hand").GetComponent<SpriteRenderer>().sprite =
                AddressableLoader.Load<GameObject>("Nemo/" + i.Key.ToString()).transform.Find("namo_hand").GetComponent<SpriteRenderer>().sprite;
            quteNamo.transform.Find("namo_hand (1)").GetComponent<SpriteRenderer>().sprite =
                AddressableLoader.Load<GameObject>("Nemo/" + i.Key.ToString()).transform.Find("namo_hand (1)").GetComponent<SpriteRenderer>().sprite;
        }
    }

}
