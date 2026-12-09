using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class DeckFieldAlignment
{
    private readonly IEnumerable<GameObject> deckFieldIcons;
    private RectTransform fieldRectTransform;

    public DeckFieldAlignment(IEnumerable<GameObject> deckFieldIcons, RectTransform fieldRectTransform)
    {
        this.deckFieldIcons = deckFieldIcons;
        this.fieldRectTransform = fieldRectTransform;
    }

    public bool HasOverlapIcon(GameObject deckFieldIcon)
    {
        Vector2 size = deckFieldIcon.GetComponent<NemoIcon>().IconImage.rectTransform.sizeDelta / 2f;

        foreach (GameObject obj in deckFieldIcons)
        {
            if(obj == deckFieldIcon)
            {
                continue;
            }

            if(obj.activeSelf)
            {
                Vector2 iconSize = size;

                if(Mathf.Abs(deckFieldIcon.transform.position.x - obj.transform.position.x) < size.x / 2f + iconSize.x / 2f &&
                    Mathf.Abs(deckFieldIcon.transform.position.y - obj.transform.position.y) < size.y / 2f + iconSize.y / 2f)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public bool OnDropFieldIcon(GameObject deckFieldIcon)
    {
        if(!HasOverlapIcon(deckFieldIcon))
        {
            return false;
        }
        Vector2 size = deckFieldIcon.GetComponent<NemoIcon>().IconImage.rectTransform.sizeDelta / 2f;

        List<Vector2> fillXPos = new List<Vector2>();
        List<Vector2> fillYPos = new List<Vector2>();

        foreach (GameObject obj in deckFieldIcons)
        {
            if(obj == deckFieldIcon)
            {
                continue;
            }

            if(obj.activeSelf)
            {
                fillXPos.Add(new Vector2(obj.transform.position.x - size.x / 2f,
                    obj.transform.position.x + size.x / 2f));

                fillYPos.Add(new Vector2(obj.transform.position.y - size.y / 2f,
                    obj.transform.position.y + size.y / 2f));
            }
        }

        fillXPos = fillXPos.OrderBy(pos => pos.x).ToList();
        fillYPos = fillYPos.OrderBy(pos => pos.x).ToList();

        float minX = GetMovePoint(fillXPos, size, deckFieldIcon,
            fieldRectTransform.position.x - fieldRectTransform.sizeDelta.x / 2f + size.x / 2f,
            fieldRectTransform.position.x + fieldRectTransform.sizeDelta.x / 2f - size.x / 2f);

        float minY = GetMovePoint(fillYPos, size, deckFieldIcon,
            fieldRectTransform.position.y - fieldRectTransform.sizeDelta.y / 2f + size.y / 2f,
            fieldRectTransform.position.y + fieldRectTransform.sizeDelta.y / 2f - size.y / 2f);
        
        float xDistance = Mathf.Abs(deckFieldIcon.transform.position.x - minX);
        float yDistance = Mathf.Abs(deckFieldIcon.transform.position.y - minY);

        if(xDistance < yDistance)
        {
            if(minX == float.MaxValue)
            {
                deckFieldIcon.transform.position = new Vector2(deckFieldIcon.transform.position.x, minY);
            }
            else
            {
                deckFieldIcon.transform.position = new Vector2(minX, deckFieldIcon.transform.position.y);
            }
        }
        else
        {
            if(minY == float.MaxValue)
            {
                deckFieldIcon.transform.position = new Vector2(minX, deckFieldIcon.transform.position.y);
            }
            else
            {
                deckFieldIcon.transform.position = new Vector2(deckFieldIcon.transform.position.x, minY);
            }
        }

        return true;
    }

    public float GetMovePoint(List<Vector2> fillPos, Vector2 size, GameObject moveDeckFieldIcon, float min, float max)
    {
        float minXDistance = float.MaxValue;
        float minX = float.MaxValue;

        for(int i = -1; i < fillPos.Count; i++)
        {
            float deltaStartX;
            float deltaEndX;
            
            if(i == -1)
            {
                deltaStartX = min;
            }
            else
            {
                deltaStartX = fillPos[i].y;
            }

            if(i == fillPos.Count - 1)
            {
                deltaEndX = max;
            }
            else
            {
                deltaEndX = fillPos[i + 1].x;
            }

            float delta = Mathf.Abs(deltaEndX - deltaStartX);
            
            if(delta > size.x)
            {
                if(Mathf.Abs(moveDeckFieldIcon.transform.position.x - deltaStartX) < minXDistance)
                {
                    minX = deltaStartX + size.x / 2f;
                    minXDistance = Mathf.Abs(moveDeckFieldIcon.transform.position.x - deltaStartX);
                }
                if(Mathf.Abs(moveDeckFieldIcon.transform.position.x - deltaEndX) < minXDistance)
                {
                    minX = deltaEndX - size.x / 2f;
                    minXDistance = Mathf.Abs(moveDeckFieldIcon.transform.position.x - deltaEndX);
                }
            }
        }

        return minX;
    }

}
