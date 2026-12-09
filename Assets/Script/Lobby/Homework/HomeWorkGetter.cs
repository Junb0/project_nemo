using UnityEngine;
using System.Collections.Generic;
public class HomeWorkGetter
{
    public class HomeworkData
    {
        public string text;
    }

    public bool HasItem(int id)
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        return itemsDB.GetItem(id).value > 0;
    }

    public HomeworkData[] GetHomeWork()
    {
        List<HomeworkData> homeWorkList = new List<HomeworkData>();

        if(HasItem(40))
        {
            homeWorkList.Add(new HomeworkData() { text = "킹슬라임 토벌작전" });
        }
        if(HasItem(41))
        {
            homeWorkList.Add(new HomeworkData() { text = "파이터 군단의 습격" });
        }
        if(HasItem(42))
        {
            homeWorkList.Add(new HomeworkData() { text = "악마성 대탈출" });
        }
        return homeWorkList.ToArray();
    }
}
