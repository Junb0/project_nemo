using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UniRx;
using Cysharp.Threading.Tasks;

public interface IDatabaseLoad
{
    Subject<Unit> OnTaskDone { get; }
    float Progress { get; set; }
}

public interface INotLoadDatabase
{

}

public class DatabaseLoader
{
    public Subject<Unit> OnTaskDone = new Subject<Unit>();
    private List<IDatabaseLoad> tasks = new List<IDatabaseLoad>();

    private int defendencyTryCount = 0;
    private CompositeDisposable disposables = new CompositeDisposable();
    public void StartTask()
    {
        defendencyTryCount = 0;
        var assembly = Assembly.GetAssembly(typeof(DatabaseCenter));
        var databaseType = typeof(Database);

        var databaseTypes = new List<Type>();
        
        var types = assembly.GetTypes();
        foreach (var type in types)
        {
            if(typeof(INotLoadDatabase).IsAssignableFrom(type))
            {
                continue;
            }

            if(type.IsClass && type.IsSubclassOf(databaseType) && !type.IsAbstract)
            {
                databaseTypes.Add(type);
            }
        }
        DatabaseCenter.Clear();

        RegistRoutine(databaseTypes);
    }

    public async UniTask RegistRoutine(List<Type> databaseTypes)
    {
        while (databaseTypes.Count > 0)
        {
            Debug.Log("Try to register database: " + databaseTypes[0].Name);
            var dbType = databaseTypes[0];
            databaseTypes.RemoveAt(0);
            if (RegisterDatabase(dbType) == false)
            {
                databaseTypes.Add(dbType);
            }

            await UniTask.Yield();
        }   
        disposables?.Clear();

        OnTaskDone.OnNext(Unit.Default);
    }

    private bool RegisterDatabase(Type t)
    {
        if(t == null)
        {
            return true;
        }
        var typeInfo = t.GetTypeInfo();
        var databaseDependency = typeInfo.GetCustomAttribute<DatabaseDependencyAttribute>();
        if (databaseDependency != null)
        {
            var dependencies = databaseDependency.dependencies;
            foreach (var dependency in dependencies)
            {
                if (DatabaseCenter.IsRegistered(dependency) == false) 
                {
                    return false;
                }
            }
        }

        Database database = Activator.CreateInstance(t) as Database;
        DatabaseCenter.Register(database);
        return true;
    }
}
