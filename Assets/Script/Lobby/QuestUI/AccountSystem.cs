
using Zenject;
using UniRx;

public class AccountSystem : IInitializable
{
    [Inject] private PeriodicResetHandler _periodicResetHandler;
    
    public void Initialize()
    {
        Observable.Timer(System.TimeSpan.FromSeconds(1)).Subscribe(_ =>
        {
            _periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "account_system", OnDailyReset);
        });
    }
    
    private void OnDailyReset()
    {
        // EventBus.Broadcast(new EVLogin());
        EventBroadcaster.Broadcast<FlowDot.Events.MissionEvent>(new FlowDot.Events.MissionEvent(MissionType.Login, 1));
    }
}