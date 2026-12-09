using Zenject;
using UniRx;
using System;

public class LobbyAutoSaver : IInitializable, IDisposable
{
    [Inject] private SaveDataManager _saveDataManager;
    private CompositeDisposable saveDispose = new CompositeDisposable();

    public void Initialize()
    {
        saveDispose.Add(Observable.Timer(System.TimeSpan.FromSeconds(40f)).Repeat().Subscribe(_ =>
        {
            Save();
        }));
    }

    public void Dispose()
    {
        saveDispose.Clear();
    }

    public void Save()
    {
        _saveDataManager.Save();
    }
}
