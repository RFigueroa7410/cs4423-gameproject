using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DevConsole : MonoBehaviour
{
    [Header("UI")]
    public GameObject consolePanel;
    public TMP_InputField inputField;
    public Creature player;

    public bool isOpen = false;
    public PlayerInputHandler playerInputHandler;
    private Dictionary<string, Action<string[]>> commands =
        new Dictionary<string, Action<string[]>>();

    private void Start()
    {
        consolePanel.SetActive(false);
        
        RegisterCommands();
    }

    private void Update()
    {
        if (Keyboard.current.backquoteKey.wasPressedThisFrame)
        {
            ToggleConsole();
        }
  
        if (isOpen && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            SubmitCommand();
        }
            
        
    }

    public void ToggleConsole()
    {
        isOpen = !isOpen;

        consolePanel.SetActive(isOpen);
        playerInputHandler.isEnabled = !isOpen;
        if (isOpen)
        {
            inputField.ActivateInputField();
        }
        
    }

    public void SubmitCommand()
    {
        string input = inputField.text;

        ParseCommand(input);

        inputField.text = "";

        inputField.ActivateInputField();
    }

    private void ParseCommand(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return;

        string[] parts = input.Split(' ');

        string commandName =
            parts[0].ToLower();

        if (commands.TryGetValue(
            commandName,
            out Action<string[]> command))
        {
            command.Invoke(parts);
        }
        else
        {
            Debug.Log(
                $"Unknown command: {commandName}");
        }
    }

    private void RegisterCommands()
    {
        commands.Add("explode", ExplodeCommand);

        commands.Add("spawn", SpawnCommand);

        commands.Add("killall", KillAllCommand);

        commands.Add("noclip", ToggleNoClip);
        commands.Add("godmode", ToggleGodmode);
    }

    private void ExplodeCommand(string[] args)
    {
        Debug.Log("Explosion command triggered");
    }

    private void SpawnCommand(string[] args)
    {
        Debug.Log("Spawn command triggered");
    }

    private void KillAllCommand(string[] args)
    {
        Debug.Log("Kill all zombies");
    }
    
    void ToggleNoClip(string[] args)
    {
        player.ToggleNoClip();
    }
    void ToggleGodmode(string[] args)
    {
        Health playerHealth = player.GetComponentInChildren<Health>();
        if (playerHealth == null)
        {
            return;
        }
        playerHealth.enabled = !playerHealth.enabled;
    }
}
