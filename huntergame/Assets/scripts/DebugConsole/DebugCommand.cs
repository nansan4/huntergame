using System;
using UnityEngine;

public class DebugCommandBase
{
    private string _commandId;
    private string _commandDescription;
    private string _commandFormat;

    public string commandId { get { return _commandId; } }
    public string commandDescription { get { return _commandDescription; } }
    public string commandFormat {  get { return _commandFormat; } }

    public DebugCommandBase(string id, string desc, string format)
    {
        _commandId = id;
        _commandDescription = desc;
        _commandFormat = format;
    }
}


public class DebugCommand<T1> : DebugCommandBase
{
    //for commands that require a value to be input
    private Action<T1> command;
    public DebugCommand(string id, string desc, string format, Action<T1> command) : base(id, desc, format)
    {
        this.command = command;
    }

   public void Invoke(T1 value)
    {
        command.Invoke(value);
    }
}

public class DebugCommand : DebugCommandBase
{
    //for commands that do not require a value to be input
    private Action command;
    public DebugCommand(string id, string desc, string format, Action command) : base(id, desc, format)
    {
        this.command = command;
    }

    public void Invoke()
    {
        command.Invoke();
    }
}
