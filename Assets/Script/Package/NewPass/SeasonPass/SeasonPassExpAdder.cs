using UniRx;

public class SeasonPassExpAdder : ISeasonPassExpAdder
{
    public Subject<int> OnGetSeasonPassExp { get; }
    
    public SeasonPassExpAdder()
    {
        OnGetSeasonPassExp = new Subject<int>();
    }
    
    public void AddSeasonPassExp(int exp)
    {
        OnGetSeasonPassExp.OnNext(exp);
    }
}