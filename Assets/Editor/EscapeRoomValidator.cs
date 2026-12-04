#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class EscapeRoomValidator
{
    [MenuItem("Tools/Mini Escape 3D/Validate Escape Room Scene")]
    public static void Validate()
    {
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/EscapeRoom.unity", OpenSceneMode.Single);
        List<string> errors = new List<string>();

        MiniEscapeGame game = Object.FindObjectOfType<MiniEscapeGame>();
        if (game == null) errors.Add("Missing MiniEscapeGame");
        else
        {
            if (game.player == null) errors.Add("Game.player is null");
            if (game.playerCamera == null) errors.Add("Game.playerCamera is null");
            if (game.firstPersonController == null) errors.Add("Game.firstPersonController is null");
            if (game.objectiveText == null) errors.Add("Game.objectiveText is null");
            if (game.promptText == null) errors.Add("Game.promptText is null");
            if (game.messageText == null) errors.Add("Game.messageText is null");
            if (game.timerText == null) errors.Add("Game.timerText is null");
            if (game.keypadDisplayText == null) errors.Add("Game.keypadDisplayText is null");
            if (game.winTimeText == null) errors.Add("Game.winTimeText is null");
            if (game.keypadPanel == null) errors.Add("Game.keypadPanel is null");
            if (game.winPanel == null) errors.Add("Game.winPanel is null");
            if (game.keypadPanel != null && game.keypadPanel.GetComponentsInChildren<Button>(true).Length < 13)
                errors.Add("Keypad buttons missing");
        }

        if (Object.FindObjectOfType<FirstPersonController>() == null) errors.Add("Missing FirstPersonController");
        if (Object.FindObjectOfType<ExitZone>() == null) errors.Add("Missing ExitZone");
        if (Object.FindObjectsOfType<KeyPickup>().Length != 1) errors.Add("KeyPickup count != 1");
        if (Object.FindObjectsOfType<NotePickup>().Length != 1) errors.Add("NotePickup count != 1");
        if (Object.FindObjectsOfType<OrbPickup>().Length != 3) errors.Add("OrbPickup count != 3");

        DoorController[] doors = Object.FindObjectsOfType<DoorController>();
        int keyDoors = 0, keypadDoors = 0, exitDoors = 0;
        foreach (DoorController door in doors)
        {
            if (door.kind == DoorKind.KeyDoor) keyDoors++;
            else if (door.kind == DoorKind.KeypadDoor) keypadDoors++;
            else if (door.kind == DoorKind.ExitDoor) exitDoors++;
        }
        if (keyDoors != 1) errors.Add("KeyDoor count != 1");
        if (keypadDoors != 1) errors.Add("KeypadDoor count != 1");
        if (exitDoors != 1) errors.Add("ExitDoor count != 1");

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject) > 0)
                    errors.Add("Missing script on " + child.name);
            }
        }

        if (errors.Count == 0)
            Debug.Log("VALIDATE_OK scene=" + scene.path + " doors=" + doors.Length);
        else
            Debug.LogError("VALIDATE_FAILED: " + string.Join(" | ", errors));
    }
}
#endif
