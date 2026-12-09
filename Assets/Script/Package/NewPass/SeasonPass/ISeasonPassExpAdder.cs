using UniRx;

public interface ISeasonPassExpAdder
{
    Subject<int> OnGetSeasonPassExp { get; }
}
