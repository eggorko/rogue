using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionManager : MonoBehaviour
{
    public static ActionManager Instance;

    private Queue<GameAction> _actionQueue = new Queue<GameAction>();
    private bool _isProcessing;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Schedule(GameAction action)
    {
        _actionQueue.Enqueue(action);
    }

    private void Update()
    {
        if (!_isProcessing && _actionQueue.Count > 0)
        {
            StartCoroutine(ProcessQueue());
        }
    }

    private IEnumerator ProcessQueue()
    {
        _isProcessing = true;

        while (_actionQueue.Count > 0)
        {
            GameAction action = _actionQueue.Dequeue();
            yield return action.Execute();
        }

        _isProcessing = false;
    }
}
