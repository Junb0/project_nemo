using UniRx;

public abstract class TutorialBase
{
    protected int _tutorialId = 0;
    public int TutorialId
    {
        get { return _tutorialId; }
    }
    protected int _beforeTutorialId = 0;
    public int BeforeTutorialId
    {
        get { return _beforeTutorialId; }
    }
    public readonly Subject<int> OnTutorialStart = new Subject<int>();
    public readonly Subject<int> OnTutorialEnd = new Subject<int>();

    private TutorialDB _tutorialDB;

    protected TutorialUnmask _tutorialUnmask;
    
    public TutorialUnmask TutorialUnmask { get => _tutorialUnmask; }
    
    protected bool _isTutorial = false;
    public bool IsTutorial
    {
        get { return _isTutorial; }
    }

    public void Inject(TutorialCanvas tutorialCanvas, TutorialUnmask unmask)
    {
        _tutorialUnmask = unmask;
    }

    public TutorialBase(int beforeTutorialId, int tutorialId)
    {
        _beforeTutorialId = beforeTutorialId;
        _tutorialId = tutorialId;
    }

    public abstract void EndTutorial();
    public abstract void StartTutorial();
    public abstract void WaitTutorial();
    public virtual void DisableWait()
    {

    }
}