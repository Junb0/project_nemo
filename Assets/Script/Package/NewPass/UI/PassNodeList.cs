using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;
using UnityEngine.UI;

public class PassNodeList : MonoBehaviour
{
    [SerializeField] private PassNodeUI passNodePrefab;
    [SerializeField] private Transform content;
    [SerializeField] private PopupAgent popupAgent;
    [SerializeField] private ScrollRect scrollRect;
    
    private List<PassNodeUI> _passNodeList = new List<PassNodeUI>();

    private Pass _currentPass;
    private CompositeDisposable _passNodeDisposable = new CompositeDisposable();

    public void SetPass(Pass pass)
    {
        _passNodeDisposable.Clear();
        
        _currentPass = pass;
        
        ClearPassNodeList();
        for(int i = 0; i < pass.Nodes.Count; ++i)
        {
            PassNodeUI passNodeUI = ObjectPool.Spawn(passNodePrefab, content);
            passNodeUI.transform.localScale = Vector3.one;
            PassNode nextPass = (i + 1) < pass.Nodes.Count ? pass.Nodes[i + 1] : null;
            passNodeUI.SetPassNode(pass, pass.Nodes[i], nextPass, popupAgent);
            _passNodeList.Add(passNodeUI);
        }

        _passNodeDisposable.Add(_currentPass.OnPassUpdated.Subscribe(_ =>
        {
            for(int i = 0; i < _passNodeList.Count; ++i)
            {
                _passNodeList[i].SetPassNode(_currentPass,
                    _currentPass.Nodes[i],
                    i + 1 < _currentPass.Nodes.Count ? _currentPass.Nodes[i + 1] : null, popupAgent);
            }
        }).AddTo(this));

        float targetProgress = 0f;

        for(int i = 0; i < _passNodeList.Count; ++i)
        {
            if(_passNodeList[i].PassNode.PassLevel <= _currentPass.CurrentLevel)
            {
                targetProgress = (float)i / (_passNodeList.Count - 1);
            }
        }

        scrollRect.normalizedPosition = new Vector2(0f, 1f - targetProgress);
    }

    public void ClearPassNodeList()
    {
        foreach (var passNode in _passNodeList)
        {
            ObjectPool.Recycle(passNode);
        }
        _passNodeList.Clear();
    }
}
