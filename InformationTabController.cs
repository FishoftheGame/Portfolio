using System;
using System.Threading;
using DefaultNamespace.Network;
using TMPro;
using UnityEngine;

namespace Network
{
    public class InformationTabController : MonoBehaviour
    {
        /// <summary>
        /// Menu that opens when the player presses the tab key
        /// </summary>
        public GameObject informationTabObject;
        /// <summary>
        /// List of players
        /// </summary>
        public TextMeshProUGUI playerList;
        /// <summary>
        /// List of objects
        /// </summary>
        public TextMeshProUGUI objectList;
        /// <summary>
        /// ObjectSpawner object to get the list of objects
        /// </summary>
        public ObjectSpawner objectSpawner;

        private int _everyTenthFixedUpdate;
        /// <summary>
        /// Checks for the tab key being pressed and updates the lists when the menu is open.
        /// </summary>
        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                ChangeInformationTabVisibility();
            }
        }

        public void FixedUpdate()
        {
            _everyTenthFixedUpdate = (_everyTenthFixedUpdate + 1) % 10;
            if (!informationTabObject.activeSelf || _everyTenthFixedUpdate != 0) return;
            UpdatePlayerList();
            UpdateObjectList();
        }

        public void ChangeInformationTabVisibility()
        {
            informationTabObject.SetActive(!informationTabObject.activeSelf);
        }

        /// <summary>
        /// Sends a request to the server to get a list of all players.
        /// </summary>
        private void UpdatePlayerList()
        {
            if (NetworkRunner.instance.connectionState == NetworkRunner.ConnectionState.Connected)
            {
                var test1 = MessageManager.CreatePlayerListMessage();
                var test2 = NetworkRunner.instance.CancellationTokenSource.Token;
                Debug.Log(test1);
                //NetworkRunner.instance.EnqueueSendMessage(test1, NetworkRunner.instance.Client.GetStream());
                //_ = NetworkRunner.instance.Client.GetStream().WriteStringAsync(MessageManager.CreatePlayerListMessage(), NetworkRunner.instance.CancellationTokenSource.Token);
                _ = NetworkRunner.instance.Client.GetStream().WriteStringAsync(test1, test2);
            }
            else
            {
                playerList.text = "You";
            }
        }

        /// <summary>
        /// Updates the UI of the player list.
        /// </summary>
        /// <param name="text"> The text the UI will be updated to.</param>
        public void SetPlayerList(string text)
        {
            MainThreadQueue.Queue.Enqueue(delegate { playerList.text = text; });
        }

        /// <summary>
        /// Updates the list of objects
        /// </summary>
        private void UpdateObjectList()
        {
            objectList.text = $"{GameObject.FindWithTag("robot").name}\n";
            foreach (var obj in objectSpawner.SpawnedObjectsWithID.Values)
            {
                objectList.text += $"{obj.name}\n";
            }
        }
    }
}