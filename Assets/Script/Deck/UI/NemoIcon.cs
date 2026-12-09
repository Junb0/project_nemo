using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class NemoIcon : MonoBehaviour
{
    [SerializeField] protected Image backgroundImage;
    [SerializeField] protected Image iconImage;
    public Image IconImage
    {
        get{ return iconImage; }
    }
    protected int id;
    public int Id
    {
        get{ return id; }
    }    

    [Header("Nullable")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] protected Star star;

    public Subject<int> OnClickSubject = new Subject<int>();
    public Subject<int> OnChangeId = new Subject<int>();

    private CompositeDisposable disposableList = new CompositeDisposable();
    public static Dictionary<int, Sprite> ICON = new Dictionary<int, Sprite>();

    public Sprite GetIcon(int id, string imagePath)
    {
        if(ICON.ContainsKey(id))
        {
            return ICON[id];
        }
        else
        {
            return AddressableLoader.GetSprite(imagePath);
        }
    }

    public Color GetBackgroundColor(int grade)
    {
        switch(grade)
        {
            case 1:
                return new Color(180/255f, 180/255f, 180/255f, 1);
            case 2:
                return new Color(171/255f, 224/255f, 145/255f, 1);
            case 3:
                return new Color(101/255f, 156/255f, 241/255f, 1);
            case 4:
                return new Color(246/255f, 228/255f, 127/255f, 1);
        }

        return Color.gray;
    }

    public virtual void SetId(int id, bool isCallEvent = true, bool isUpdate = true)
    {
        disposableList.Clear();

        NemoInfoDatabase.NemoInfoData nemoInfoData = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(id);
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int grade = userNemoDB.GetNemoGrade(id);

        this.id = id;
        if(iconImage != null)
        {
            iconImage.gameObject.SetActive(id != 0);
            iconImage.sprite = GetIcon(id, nemoInfoData.image);
        }
        if (backgroundImage != null)
        {
            // backgroundImage.color = GetBackgroundColor(nemoInfoData.grade);
            if (grade - 1 < 0)
            {
                grade = 1;
            }
            int backgroundId = grade - 1 >= 5 ? 4 : grade - 1;
            backgroundImage.sprite = AddressableLoader.GetSprite("Nemo/Grade/" + backgroundId);
        }
        if (isCallEvent)
        {
            OnChangeId.OnNext(id);
        }

        if(star != null)
        {
            star.SetNemo(id);
        }

        if (nameText != null)
        {
            if (id == 0)
            {
                nameText.text = string.Empty;
            }
            else
            {
                nameText.text = nemoInfoData.name;
            }
        }
        LevelUpdate();
        if (isUpdate)
        {
            disposableList.Add(
                userNemoDB.OnChangeLevelData.Subscribe((id) =>             
                {
                    if(id == this.id)
                        LevelUpdate();
                }).AddTo(this)
            );
        }
    }

    public void SetLevel(int level)
    {
        if (levelText != null)
        {
            levelText.text = "LV." + level.ToString();
        }
    }

    public void SetGrade(int grade)
    {
        if (backgroundImage != null)
        {
            if (grade - 1 < 0)
            {
                grade = 1;
            }
            backgroundImage.sprite = AddressableLoader.GetSprite("Nemo/Grade/" + (grade - 1));
        }
    
        if(star != null)
        {
            NemoInfoDatabase.NemoInfoData nemoInfoData = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(id);
            int defaultGrade = nemoInfoData.grade;
            
            star.SetStar(defaultGrade, defaultGrade - grade);
        }
    }

    public void OnDestroy()
    {
        disposableList.Clear();
    }

    public void LevelUpdate()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        if(levelText != null)
        {
            if (id == 0)
            {
                levelText.text = string.Empty;
            }
            else
            {
                int level = userNemoDB.GetLevel(id);
                levelText.text = "LV." + level.ToString();

                if(userNemoDB.IsSuccessionNemo(id))
                {
                    levelText.color = new Color(1f, 0.8f, 0.2f, 1f); // 승계 네모는 노란색
                }
                else
                {
                    levelText.color = Color.white; // 일반 네모는 흰색
                }
            }
        }
    }

    public virtual void SetColor(Color color)
    {
        iconImage.color = color;
    }

    public void OnClick()
    {
        OnClickSubject.OnNext(id);
    }
}
