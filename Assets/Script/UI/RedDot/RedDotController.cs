using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System;

public static class RedDotController
{
    private class DotNode : IDisposable
    {
        private int _refCount = 0;
        public int RefCount
        {
            get{ return _refCount; }
        }
        private string _value;
        public string Value
        {
            get{ return _value; }
        }
        private List<DotNode> _childList = new List<DotNode>();
        public List<DotNode> ChildList
        {
            get{ return _childList; }
        }

        public DotNode(string value)
        {
            _value = value;
        }

        public void AddRefCount()
        {
            ++_refCount;
        }

        public void DiscountRefCount()
        {
            --_refCount;

            if(_refCount == 0)
            {
                Dispose();
            }
        }

        public void Dispose()
        {

        }
    }

    private static List<string[]> _activeList = new List<string[]>();
    private static DotNode _nodeParent = new DotNode("parent");

    public static Subject<string[]> onChangeRedDot = new Subject<string[]>();
    private static List<string> _activePathList = new List<string>();

    public static bool IsActivePath(string path)
    {
        string[] pathSplit = path.Split('/');

        DotNode parent = _nodeParent;
        DotNode child;

        for(int i = 0; i < pathSplit.Length; ++i)
        {
            child = parent.ChildList.Find((x) => { return x.Value == pathSplit[i]; });
            if(child == null)
            {
                return false;
            }
            parent = child;
        }

        return true;
    }

    private static DotNode[] FindNodes(string path)
    {
        string[] pathSplit = path.Split('/');

        DotNode parent = _nodeParent;
        DotNode child;
        DotNode[] nodes = new DotNode[pathSplit.Length];

        for(int i = 0; i < pathSplit.Length; ++i)
        {
            if(parent == null)
            {
                break;
            }
            child = parent.ChildList.Find((x) => { return x.Value == pathSplit[i]; });
            nodes[i] = child;
            parent = child;
        }

        return nodes;
    }

    public static void DisableRedDot(string path)
    {
        if(!_activePathList.Contains(path))
        {
            return;
        }
        _activePathList.Remove(path);
        DotNode[] dotNode = FindNodes(path);

        DotNode parent;
        DotNode child;
        for(int i = dotNode.Length - 1; i >= 0; --i)
        {
            child = dotNode[i];
            if(child == null)
            {
                continue;
            }
            if(i == 0)
            {
                parent = _nodeParent;
            }
            else
            {
                parent = dotNode[i - 1];
            }
            child.DiscountRefCount();
            if(child == null)
            {
                parent.ChildList.Remove(child);
            }
            else if(child.RefCount == 0)
            {
                parent.ChildList.Remove(child);
            }
        }
        onChangeRedDot.OnNext(path.Split('/'));
    }

    public static void ActiveRedDot(string path)
    {
        if(_activePathList.Contains(path))
        {
            return;
        }
        _activePathList.Add(path);
        int pathIndex = 0;
        string[] pathSplit = path.Split('/');
        
        DotNode parent = _nodeParent;
        DotNode child;
        for(int i = 0; i < pathSplit.Length; ++i)
        {
            child = parent.ChildList.Find((x) => { return x.Value == pathSplit[pathIndex]; });

            if(child == null)
            {
                for(int p = pathIndex; p < pathSplit.Length; ++p)
                {
                    child = new DotNode(pathSplit[p]);
                    parent.ChildList.Add(child);
                    parent = child;
                    child.AddRefCount();
                }
                break;
            }
            else
            {
                ++pathIndex;
                parent = child;
                child.AddRefCount();
            }
        }

        onChangeRedDot.OnNext(pathSplit);
    }
}
