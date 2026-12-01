using UnityEngine;
[CreateAssetMenu(fileName = "New Log Command", menuName = "Developer/Commands/LogCommand")]
public class LogCommand : ConsoleCommand
{
    public override bool Process(string[] args)
    {
        string logText = string.Join(" ", args);

        Debug.Log(logText);


        return true;
    }
}
