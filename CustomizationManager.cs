using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace MainScripts.Manager
{
    public class CustomizationManager : Singleton<CustomizationManager>
    {
        [Header("Inventory Data")]
        public InventoryData_SO cusData;
        public TextMeshProUGUI money;
        [Header("Panel Object")]
        public GameObject customizationPanel;
        [Header("Hint")]
        public bool customizationUIOpened;
        public GameObject[] skins;
        public GameObject[] shopkeeperSkins;
        public GameObject[] witchSkins;
        public Material[] runeSkins;
        public GameObject[] runeStones;
        public GameObject hair;
        public int currentSkinIndex;
        public GameObject moneyIcon;
        public List<int> unlockedSkin;
        public List<int> unlockedShopkeeperSkins;
        public List<int> unlockedWitchSkins;
        public List<int> unlockedRuneSkins;
        public int currentShopkeeperSkin;
        public int currentWitchSkin;
        public int currentRuneSkin;

        /// <summary>
        /// Reads all the skin data from the saved data.
        /// </summary>
        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(this);
            cusData.Gold = SaveGameManager.Instance.savedData1.gold;
            unlockedSkin = SaveGameManager.Instance.savedData1.unlockedSkins;
            unlockedShopkeeperSkins = SaveGameManager.Instance.savedData1.unlockedShopkeeperSkins;
            unlockedWitchSkins = SaveGameManager.Instance.savedData1.unlockedWitchSkins;
            unlockedRuneSkins = SaveGameManager.Instance.savedData1.unlockedRuneSkins;
            currentSkinIndex = SaveGameManager.Instance.savedData1.currentSkin;
            currentShopkeeperSkin = SaveGameManager.Instance.savedData1.currentShopkeeperSkin;
            currentWitchSkin = SaveGameManager.Instance.savedData1.currentWitchSkin;
            currentRuneSkin = SaveGameManager.Instance.savedData1.currentRuneSkin;
        }
        /// <summary>
        /// Updates all skins to be the one from the saved data.
        /// </summary>
        private void Start()
        {
            UpdateSkin();
            UpdateShopkeeperSkin();
            UpdateWitchSkin();
            UpdateRuneSkin();
        }
        
        /// <summary>
        /// Updates the money counter in the UI
        /// </summary>
        private void Update()
        {
            money.text = cusData.Gold.ToString();
            if (customizationUIOpened)
            {
                money.text = cusData.Gold.ToString();

                if (Input.GetKeyDown(KeyCode.M)) //For developer testing. 
                {
                    cusData.Gold += 500;
                }
            }
        }
        
        /// <summary>
        /// Opens and closes the customization UI.
        /// </summary>
        public void ToggleCustomization()
        {
            moneyIcon.SetActive(!customizationUIOpened);
            customizationPanel.SetActive(!customizationUIOpened);
            customizationUIOpened = !customizationUIOpened;
        }

        /// <summary>
        /// Unlocks a player skin.
        /// </summary>
        /// <param name="skinIndex">The player skin to unlock</param>
        public void UnlockSkin(int skinIndex)
        {
            unlockedSkin.Add(skinIndex);
        }

        /// <summary>
        /// Changes the player skin to the value in currentSkinIndex.
        /// </summary>
        private void UpdateSkin()
        {
            if (skins == null || skins.Length == 0)
            {
                Debug.LogError("No skins available in the skins array.");
                return;
            }

            if (currentSkinIndex < 0 || currentSkinIndex >= skins.Length)
            {
                Debug.LogError("Current skin index is out of range: " + currentSkinIndex);
                return;
            }

            hair.SetActive(true);

            foreach (var skin in skins)
            {
                if (skin != null)
                {
                    skin.SetActive(false);
                }
            }
            if (currentSkinIndex is 1 or 4 or 6)
            {
                hair.SetActive(false);
            }

            // Enable the current skin
            skins[currentSkinIndex].SetActive(true);
        }
        
        /// <summary>
        /// Changes the value of currentSkinIndex
        /// </summary>
        /// <param name="index">The new value of currentSkinIndex</param>
        public void SetSkin(int index)
        {
            if (index >= 0 && index < skins.Length)
            {
                currentSkinIndex = index;
                UpdateSkin();
            }
            else
            {
                Debug.LogError("Invalid skin index: " + index);
            }
        }

        /// <summary>
        /// Changes the value of currentShopkeeperSkin
        /// </summary>
        /// <param name="index">The new value of currentShopkeeperSkin</param>
        public void SetShopkeeperSkin(int index)
        {
            if (index >= 0 && index < shopkeeperSkins.Length)
            {
                currentShopkeeperSkin = index;
                UpdateShopkeeperSkin();
            }
            else
            {
                Debug.LogError("Invalid skin index: " + index);
            }
        }

        /// <summary>
        /// Changes the shopkeeper skin to the value in currentShopkeeperSkin.
        /// </summary>
        private void UpdateShopkeeperSkin()
        {
            if (shopkeeperSkins == null || shopkeeperSkins.Length == 0)
            {
                Debug.LogError("No skins available in the skins array.");
                return;
            }

            if (currentShopkeeperSkin < 0 || currentShopkeeperSkin >= shopkeeperSkins.Length)
            {
                Debug.LogError("Current skin index is out of range: " + currentShopkeeperSkin);
                return;
            }

            foreach (var skin in shopkeeperSkins)
            {
                if (skin != null)
                {
                    skin.SetActive(false);
                }
            }

            // Enable the current skin
            shopkeeperSkins[currentShopkeeperSkin].SetActive(true);
        }
        
        /// <summary>
        /// Unlocks a shopkeeper skin.
        /// </summary>
        /// <param name="skinIndex">The shopkeeper skin to unlock</param>
        public void UnlockShopkeeperSkin(int skinIndex)
        {
            unlockedShopkeeperSkins.Add(skinIndex);
        }

        /// <summary>
        /// Changes the value of currentWitchSkin
        /// </summary>
        /// <param name="index">The new value of currentWitchSkin</param>
        public void SetWitchSkin(int index)
        {
            if (index >= 0 && index < witchSkins.Length)
            {
                currentWitchSkin = index;
                UpdateWitchSkin();
            }
            else
            {
                Debug.LogError("Invalid skin index: " + index);
            }
        }

        /// <summary>
        /// Changes the witch skin to the value in currentWitchSkin.
        /// </summary>
        private void UpdateWitchSkin()
        {
            if (witchSkins == null || witchSkins.Length == 0)
            {
                Debug.LogError("No skins available in the skins array.");
                return;
            }

            if (currentWitchSkin < 0 || currentWitchSkin >= witchSkins.Length)
            {
                Debug.LogError("Current skin index is out of range: " + currentWitchSkin);
                return;
            }

            foreach (var skin in witchSkins)
            {
                if (skin != null)
                {
                    skin.SetActive(false);
                }
            }

            // Enable the current skin
            witchSkins[currentWitchSkin].SetActive(true);
        }

        /// <summary>
        /// Unlocks a witch skin.
        /// </summary>
        /// <param name="skinIndex">The witch skin to unlock</param>
        public void UnlockWitchSkin(int skinIndex)
        {
            unlockedWitchSkins.Add(skinIndex);
        }

        /// <summary>
        /// Changes the value of currentRuneSkin
        /// </summary>
        /// <param name="index">The new value of currentRuneSkin</param>
        public void SetRuneSkin(int index)
        {
            if (index >= 0 && index < runeSkins.Length)
            {
                currentRuneSkin = index;
                UpdateRuneSkin();
            }
            else
            {
                Debug.LogError("Invalid skin index: " + index);
            }
        }

        /// <summary>
        /// Changes the rune skin to the value in currentRuneSkin.
        /// </summary>
        private void UpdateRuneSkin()
        {
            if (runeSkins == null || runeSkins.Length == 0)
            {
                Debug.LogError("No skins available in the skins array.");
                return;
            }

            if (currentRuneSkin < 0 || currentRuneSkin >= runeSkins.Length)
            {
                Debug.LogError("Current skin index is out of range: " + currentRuneSkin);
                return;
            }

            foreach (var runeStone in runeStones)
            {
                runeStone.GetComponent<Renderer>().material = runeSkins[currentRuneSkin];
            }
        
        
        }
        
        /// <summary>
        /// Unlocks a rune skin.
        /// </summary>
        /// <param name="skinIndex">The rune skin to unlock</param>
        public void UnlockRuneSkin(int skinIndex)
        {
            unlockedRuneSkins.Add(skinIndex);
        }
    }
}
