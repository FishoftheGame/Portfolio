using DefaultNamespace.Network;
using TMPro;
//using Unity.Tutorials.Core.Editor;
using UnityEngine;
using UnityEngine.UI;

namespace Network
{
    public class DlmClient : MonoBehaviour
    {
        #region UnitySingleton

        public static DlmClient instance { get; private set; }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(this);
            }
            else
            {
                instance = this;
            }
        }

        #endregion

        /// <summary>
        /// Indicator if the client has the lock or not.
        /// </summary>
        public bool hasLock;

        /// <summary>
        /// Remaining time on the timer.
        /// </summary>
        public float timeRemaining;

        /// <summary>
        /// Timer in the UI.
        /// </summary>
        private TextMeshProUGUI _timeText;

        /// <summary>
        /// Lock information in the UI.
        /// </summary>

        private TextMeshProUGUI _lockInfo;

        /// <summary>
        /// Boolean toggle in the UI.
        /// </summary>
        private Toggle _toggle;
        
        public bool ShouldSendMessage = true;


        private void Start()
        {
            _timeText = GameObject.FindWithTag("DLMTimeText").GetComponent<TextMeshProUGUI>();
            _lockInfo = GameObject.FindWithTag("DLMLockInfo").GetComponent<TextMeshProUGUI>();
            _toggle = GameObject.FindWithTag("DLMLockToggle").GetComponent<Toggle>();
        }

        /// <summary>
        /// Updates the timer every frame. Automatically sends a lock release when the timer reaches 0.
        /// </summary>
        public void Update()
        {
            switch (hasLock)
            {
                case true:
                {
                    if (timeRemaining > 0)
                    {
                        timeRemaining -= Time.deltaTime;
                        _timeText.text = timeRemaining.ToString("0.00");
                    }

                    break;
                }
                case false when !(_timeText.text == null || _timeText.text == ""):
                    _timeText.text = "";
                    break;
            }

            UpdateLockInfo();
        }

        /// <summary>
        /// Sends a lock acquire when the client has no lock. Sends a lock release when the client has the lock.
        /// </summary>
        public void LockChange()
        {
            if (NetworkRunner.instance.connectionState != NetworkRunner.ConnectionState.Connected)
                return;
            if (!ShouldSendMessage)
            {
                ShouldSendMessage = true;
                return;
            }

            if (hasLock)
            {
                ReleaseLock();
            }
            else
            {
                AcquireLock();
            }
        }

        /// <summary>
        /// Sends a message to acquire the lock.
        /// </summary>
        private void AcquireLock()
        {
            NetworkRunner.instance.EnqueueSendMessage(
                MessageManager.CreateDLMMessage(MessageManager.DLMType.Acquire,
                    NetworkRunner.instance.Client.Client.LocalEndPoint.ToString()),
                NetworkRunner.instance.Client.GetStream());
            //look what is sent here to fake it in test
        }

        /// <summary>
        /// Sends a message to release the lock.
        /// </summary>
        private void ReleaseLock()
        {
            NetworkRunner.instance.EnqueueSendMessage(
                MessageManager.CreateDLMMessage(MessageManager.DLMType.Release,
                    NetworkRunner.instance.Client.Client.LocalEndPoint.ToString()),
                NetworkRunner.instance.Client.GetStream());
        }

        /// <summary>
        /// Sets the value of hasLock. Resets the timer to the starting value when value = true. Changes the toggle depending on value.
        /// </summary>
        /// <param name="value">Value for hasLock to be set to.</param>
        public void SetLock(bool value)
        {
            hasLock = value;
            if (value)
            {
                timeRemaining = 300;
            }

            MainThreadQueue.Queue.Enqueue(() =>
            {
                if (_toggle.isOn == value)
                {
                    ShouldSendMessage = true;
                }
                _toggle.isOn = value;
            });
        }

        /// <summary>
        /// Updates the text in the UI depending on the connection state.
        /// </summary>
        private void UpdateLockInfo()
        {
            if (NetworkRunner.instance.messageHandler == null) return;
            if (NetworkRunner.instance.connectionState != NetworkRunner.ConnectionState.Connected)
            {
                _lockInfo.text = "Not connected";
            }
            else if (NetworkRunner.instance.messageHandler.lockOwner == null || NetworkRunner.instance.messageHandler.lockOwner == "")
            {
                _lockInfo.text = "Lock is available";
            }
            else 
            {
                _lockInfo.text = NetworkRunner.instance.messageHandler.lockOwner + " has the lock";
            }
        }

        public TextMeshProUGUI GetLockInfo()
        {
            return _lockInfo;
        }
    }
}