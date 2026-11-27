// Source: https://blog.devgenius.io/game-dev-unity-c-what-is-the-command-pattern-e774f07b70f5
using System.Collections.Generic;
using UnityEngine;

public class CommandManager : MonoBehaviour
{
    private Stack<ICommand> _undoStack = new();
    private Stack<ICommand> _redoStack = new();

    private void Awake()
    {
		if (GameManager.commandManager == null)
			GameManager.commandManager = this;
		else 
		{
			Debug.LogError($"A CommandManager already exists, deleting self: {name}");
			Destroy(gameObject);
		}
    }

    public void AddCommand(ICommand command)
    {
        // When adding a command, overwrite/clear all redos
        if (_redoStack.Count > 0)
        {
            _redoStack.Clear();
        }

        _undoStack.Push(command);

        command.Execute();
    }

    public void UndoCommand()
    {
        if (_undoStack.Count <= 0)
        {
            Debug.Log("Undo Stack is empty");
            return;
        }

        _redoStack.Push(_undoStack.Peek());

        _undoStack.Pop().Undo();
    }

    public void RedoCommand()
    {
        if (_redoStack.Count <= 0)
        {
            Debug.Log("Redo Stack is empty");
            return;
        }

        _undoStack.Push(_redoStack.Peek());

        _redoStack.Pop().Execute();
    }

    public void ClearCommands()
    {
        _undoStack.Clear();
        _redoStack.Clear();
    }
}
