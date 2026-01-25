using UnityEngine;
using System.Collections;
using System;

public class ViveInput : MonoBehaviour {
	
    public UDPReceiver receiver;
    
    // Direct transform references for each player
    public Transform player1Transform;
    public Transform player2Transform;
    public Transform player3Transform;
    public Transform player4Transform;

    public MultiplayerSteamDeviceData multiplayerData; 
	
	void Awake(){
        receiver.onDataReceived += parseData;
	}

    void parseData(String data) {
        multiplayerData = JsonUtility.FromJson<MultiplayerSteamDeviceData>(data);
    }

	// Update is called once per frame
	void FixedUpdate () {
        // Update player 1
        if(multiplayerData.player1.name != "None" && player1Transform != null) {
            player1Transform.position = multiplayerData.player1.position;
            player1Transform.rotation = multiplayerData.player1.rotation;
        }
        
        // Update player 2
        if(multiplayerData.player2.name != "None" && player2Transform != null) {
            player2Transform.position = multiplayerData.player2.position;
            player2Transform.rotation = multiplayerData.player2.rotation;
        }
        
        // Update player 3
        if(multiplayerData.player3.name != "None" && player3Transform != null) {
            player3Transform.position = multiplayerData.player3.position;
            player3Transform.rotation = multiplayerData.player3.rotation;
        }
        
        // Update player 4
        if(multiplayerData.player4.name != "None" && player4Transform != null) {
            player4Transform.position = multiplayerData.player4.position;
            player4Transform.rotation = multiplayerData.player4.rotation;
        }
    }
	
	
}
