using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DebugController : MonoBehaviour
{
    bool showConsole;
    bool showHelp;
    string input;

    public static DebugCommand TEST_COMMAND;
    public static DebugCommand<int> OUTPUT_INT;
    public static DebugCommand HELP;

    public List<object> commandList;


    public void OnToggleDebug(InputAction.CallbackContext context)
    {
        showConsole = !showConsole;
    }

    public void OnReturn(InputAction.CallbackContext context)
    {
        if (showConsole)
        {
            HandleInput();
            input = "";
        }
    }

    private void Awake()
    {
        TEST_COMMAND = new DebugCommand("test", "This is to test if commands work","test",() =>{
            Debug.Log("command administered");
        });

        OUTPUT_INT = new DebugCommand<int>("output_int", "outputs the input int", "output_int <int>", (x) => {
            Debug.Log(x);
        });
        HELP = new DebugCommand("help", "Shows a list of commands", "help", () =>
        {
            showHelp = true;
        });

        commandList = new List<object>
        {
            TEST_COMMAND,
            OUTPUT_INT,
            HELP
        };
    }

    Vector2 scroll;
    private void OnGUI()
    {
        if (!showConsole) { return; }

        float y = 0f;

        if (showHelp)
        {
            GUI.Box(new Rect(0, y, Screen.width, 100), "");

            Rect viewport = new Rect(0,0, Screen.width - 30, 20* commandList.Count);

            scroll = GUI.BeginScrollView(new Rect(0, y + 5f, Screen.width, 90), scroll, viewport);

            for (int i = 0; i < commandList.Count; i++) {

                DebugCommandBase command = commandList[i] as DebugCommandBase;

                string label = $"{command.commandFormat} - {command.commandDescription}";

                Rect labelRect = new Rect(5, 20 * i, viewport.width - 100, 20);

                GUI.Label(labelRect, label);
            }

            GUI.EndScrollView();


            y += 100;

        }

        GUI.Box(new Rect(0, y, Screen.width,30), "");
        GUI.backgroundColor = new Color(0, 0, 0, 0);
        GUI.SetNextControlName("console");
        input = GUI.TextField(new Rect(10f, y + 5f, Screen.width - 20f, 20f), input);
        GUI.FocusControl("console");
    }

    private void HandleInput()
    {
        string[] properties = input.Split(' ');


        for (int i = 0; i < commandList.Count; i++) {

            DebugCommandBase commandBase = commandList[i] as DebugCommandBase;

            if (input.Contains(commandBase.commandId))
            {
                if (commandList[i] as DebugCommand != null)
                {
                    (commandList[i] as DebugCommand).Invoke();
                }else if (commandList[i] as DebugCommand<int> != null)
                {
                    (commandList[i] as DebugCommand<int>).Invoke(int.Parse(properties[1]));
                }
            }
        }



    }
}
