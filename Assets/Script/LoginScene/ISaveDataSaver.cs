using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UniRx;

public interface ISaveDataSaver
{
    Task<JObject> LoadAsync();
    void Save(JObject jObject);
    void Delete();

    public Subject<Unit> OnSaveSuccess { get; }
    public Subject<Unit> OnSaveFailed { get; }
}