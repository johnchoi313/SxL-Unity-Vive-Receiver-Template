using UnityEngine;

[System.Serializable]
public class SteamDeviceData {
    public string name = "None";
    public Vector3 position = new Vector3(0,0,0);
    public Quaternion rotation = Quaternion.identity;
}

[System.Serializable]
public class MultiplayerSteamDeviceData {
    public SteamDeviceData player1 = new SteamDeviceData();
    public SteamDeviceData player2 = new SteamDeviceData();
    public SteamDeviceData player3 = new SteamDeviceData();
    public SteamDeviceData player4 = new SteamDeviceData();
}
