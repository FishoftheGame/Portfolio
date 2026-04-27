using System.Collections.Generic;
using MainScripts.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MainScripts.UI.Customization
{
    public class CustomizationButtonControl : MonoBehaviour
    {

        [Header("Button Control")]
        public Button closeBtn;

        public List<Button> chooseButtons;
        public List<Button> chooseButtonsShopkeeper;
        public List<Button> chooseButtonsWitch;
        public List<Button> chooseButtonsRune;
    
        public List<Button> buttonUnlocks;
        public List<Button> buttonUnlocksShopkeeper;
        public List<Button> buttonUnlocksWitch;
        public List<Button> buttonUnlocksRune;

        public Button defaultButton;
        public Button defaultButtonShopkeeper;
        public Button defaultButtonWitch;
        public Button defaultButtonRune;
        private readonly bool[] _unlockedSkins = new bool[13];
        private readonly bool[] _unlockedShopkeeperskins = new bool[5];
        private readonly bool[] _unlockedWitchskins = new bool[4];
        private readonly bool[] _unlockedRuneSkins = new bool[4];
    
        private readonly int[] _unlockCost = new int[12];
        private readonly int[] _unlockCostShopkeeper = new int[4];
        private readonly int[] _unlockCostWitch = new int[3];
        private readonly int[] _unlockCostRune = new int[3];

        /// <summary>
        /// Reads all unlocked skins from the saved data.
        /// </summary>
        private void Start()
        {
            SavedData savedData = SaveGameManager.Instance.savedData1;
            for (var i = 1; i < _unlockedSkins.Length; i++)
            {
                _unlockedSkins[i] = savedData.unlockedSkins.Contains(i);
            }

            for (var i = 0; i < _unlockedShopkeeperskins.Length; i++)
            {
                _unlockedShopkeeperskins[i] = savedData.unlockedShopkeeperSkins.Contains(i);
            }

            for (var i = 0; i < _unlockedWitchskins.Length; i++)
            {
                _unlockedWitchskins[i] = savedData.unlockedWitchSkins.Contains(i);
            }

            for (var i = 0; i < _unlockedRuneSkins.Length; i++)
            {
                _unlockedRuneSkins[i] = savedData.unlockedRuneSkins.Contains(i);
            }
        
            UpdateButtonInteractivity();
        }

        /// <summary>
        /// Sets the prices of the skins and adds listeners to all buttons.
        /// </summary>
        private void Awake()
        {
            _unlockCost[0] = 20;
            _unlockCost[1] = 20;
            _unlockCost[2] = 20;
            _unlockCost[3] = 20;
            _unlockCost[4] = 20;
            _unlockCost[5] = 20;
            _unlockCost[6] = 20;
            _unlockCost[7] = 20;
            _unlockCost[8] = 10;
            _unlockCost[9] = 10;
            _unlockCost[10] = 10;
            _unlockCost[11] = 30;
        
            _unlockCostShopkeeper[0] = 50;
            _unlockCostShopkeeper[1] = 50;
            _unlockCostShopkeeper[2] = 50;
            _unlockCostShopkeeper[3] = 50;
        
            _unlockCostWitch[0] = 50;
            _unlockCostWitch[1] = 50;
            _unlockCostWitch[2] = 50;
        
            _unlockCostRune[0] = 60;
            _unlockCostRune[1] = 60;
            _unlockCostRune[2] = 60;
        
            closeBtn.onClick.AddListener(() => Helper(99));
            defaultButton.onClick.AddListener(() => Helper(0));
            defaultButtonShopkeeper.onClick.AddListener(() => HelperShopkeeper(0));
            defaultButtonWitch.onClick.AddListener(() => HelperWitch(0));
            defaultButtonRune.onClick.AddListener(() => HelperRune(0));
        
            for (var i = 0; i < chooseButtons.Count; i++)
            {
                var i1 = i;
                chooseButtons[i].onClick.AddListener(() => Helper(i1+1));
                buttonUnlocks[i].onClick.AddListener(() => UnlockSkin(i1+1));
                buttonUnlocks[i].GetComponentInChildren<TextMeshProUGUI>().text = _unlockCost[i].ToString();
            }

            for (var i = 0; i < chooseButtonsShopkeeper.Count; i++)
            {
                var i1 = i;
                chooseButtonsShopkeeper[i].onClick.AddListener(() => HelperShopkeeper(i1+1));
                buttonUnlocksShopkeeper[i].onClick.AddListener(() => UnlockShopkeeperSkin(i1+1));
                buttonUnlocksShopkeeper[i].GetComponentInChildren<TextMeshProUGUI>().text = _unlockCostShopkeeper[i].ToString();
            }

            for (var i = 0; i < chooseButtonsWitch.Count; i++)
            {
                var i1 = i;
                chooseButtonsWitch[i].onClick.AddListener(() => HelperWitch(i1+1));
                buttonUnlocksWitch[i].onClick.AddListener(() => UnlockWitchSkin(i1+1));
                buttonUnlocksWitch[i].GetComponentInChildren<TextMeshProUGUI>().text = _unlockCostWitch[i].ToString();
            }

            for (var i = 0; i < chooseButtonsRune.Count; i++)
            {
                var i1 = i;
                chooseButtonsRune[i].onClick.AddListener(() => HelperRune(i1+1));
                buttonUnlocksRune[i].onClick.AddListener(() => UnlockRuneSkin(i1+1));
                buttonUnlocksRune[i].GetComponentInChildren<TextMeshProUGUI>().text = _unlockCostRune[i].ToString();
            }
        
            UpdateButtonInteractivity();
        
        }

        /// <summary>
        /// Changes the player skin and closes the menu.
        /// </summary>
        /// <param name="skinIndex">The player skin to change into</param>
        private void Helper(int skinIndex)
        {
            if(skinIndex == 99)
            {
                CustomizationManager.Instance.ToggleCustomization();
                return;
            }
            if (skinIndex < 0 || (skinIndex > _unlockedSkins.Length ))
            {
                Debug.LogError($"Invalid skin index: {skinIndex}. Valid range is 0 to {_unlockedSkins.Length}.");
                return;
            }

            CustomizationManager.Instance.SetSkin(skinIndex);
            CustomizationManager.Instance.ToggleCustomization();
        }

        /// <summary>
        /// Changes the shopkeeper skin and closes the menu.
        /// </summary>
        /// <param name="skinIndex">The shopkeeper skin to change into</param>
        private void HelperShopkeeper(int skinIndex)
        {
            if(skinIndex == 99)
            {
                CustomizationManager.Instance.ToggleCustomization();
                return;
            }
            if (skinIndex < 0 || skinIndex > _unlockedShopkeeperskins.Length )
            {
                Debug.LogError($"Invalid skin index: {skinIndex}. Valid range is 0 to {_unlockedShopkeeperskins.Length}.");
                return;
            }

            CustomizationManager.Instance.SetShopkeeperSkin(skinIndex);
            CustomizationManager.Instance.ToggleCustomization();
        }
    
        /// <summary>
        /// Changes the witch skin and closes the menu.
        /// </summary>
        /// <param name="skinIndex">The witch skin to change into</param>
        private void HelperWitch(int skinIndex)
        {
            if(skinIndex == 99)
            {
                CustomizationManager.Instance.ToggleCustomization();
                return;
            }
            if (skinIndex < 0 || skinIndex > _unlockedWitchskins.Length )
            {
                Debug.LogError($"Invalid skin index: {skinIndex}. Valid range is 0 to {_unlockedWitchskins.Length}.");
                return;
            }

            CustomizationManager.Instance.SetWitchSkin(skinIndex);
            CustomizationManager.Instance.ToggleCustomization();
        }
    
        /// <summary>
        /// Changes the rune skin and closes the menu.
        /// </summary>
        /// <param name="skinIndex">The rune skin to change into</param>
        private void HelperRune(int skinIndex)
        {
            if(skinIndex == 99)
            {
                CustomizationManager.Instance.ToggleCustomization();
                return;
            }
            if (skinIndex < 0 || skinIndex > _unlockedRuneSkins.Length )
            {
                Debug.LogError($"Invalid skin index: {skinIndex}. Valid range is 0 to {_unlockedRuneSkins.Length}.");
                return;
            }

            CustomizationManager.Instance.SetRuneSkin(skinIndex);
            CustomizationManager.Instance.ToggleCustomization();
        }

        /// <summary>
        /// Unlocks the player skin.
        /// </summary>
        /// <param name="skinIndex">The player skin to unlock</param>
        private void UnlockSkin(int skinIndex)
        {
            if (skinIndex < 1 || skinIndex > _unlockedSkins.Length)
            {
                Debug.LogError($"Invalid skin index for unlocking: {skinIndex}. Valid range is 1 to {_unlockedSkins.Length}.");
                return;
            }

            if (CustomizationManager.Instance.cusData.Gold >= _unlockCost[skinIndex-1])
            {
                CustomizationManager.Instance.cusData.Gold -= _unlockCost[skinIndex-1];
                CustomizationManager.Instance.UnlockSkin(skinIndex);
                _unlockedSkins[skinIndex] = true;
                UpdateButtonInteractivity();
            }
            else
            {
                Debug.LogWarning("Not enough gold to unlock the skin.");
            }
        }
    
        /// <summary>
        /// Unlocks the shopkeeper skin.
        /// </summary>
        /// <param name="skinIndex">The shopkeeper skin to unlock</param>
        private void UnlockShopkeeperSkin(int skinIndex)
        {
            if (skinIndex < 1 || skinIndex > _unlockedShopkeeperskins.Length)
            {
                Debug.LogError($"Invalid skin index for unlocking: {skinIndex}. Valid range is 1 to {_unlockedShopkeeperskins.Length}.");
                return;
            }

            if (CustomizationManager.Instance.cusData.Gold >= _unlockCostShopkeeper[skinIndex-1])
            {
                CustomizationManager.Instance.cusData.Gold -= _unlockCostShopkeeper[skinIndex-1];
                CustomizationManager.Instance.UnlockShopkeeperSkin(skinIndex);
                _unlockedShopkeeperskins[skinIndex] = true;
                UpdateButtonInteractivity();
            }
            else
            {
                Debug.LogWarning("Not enough gold to unlock the skin.");
            }
        }
    
        /// <summary>
        /// Unlocks the witch skin.
        /// </summary>
        /// <param name="skinIndex">The witch skin to unlock</param>
        private void UnlockWitchSkin(int skinIndex)
        {
            if (skinIndex < 1 || skinIndex > _unlockedWitchskins.Length)
            {
                Debug.LogError($"Invalid skin index for unlocking: {skinIndex}. Valid range is 1 to {_unlockedWitchskins.Length}.");
                return;
            }

            if (CustomizationManager.Instance.cusData.Gold >= _unlockCostWitch[skinIndex-1])
            {
                CustomizationManager.Instance.cusData.Gold -= _unlockCostWitch[skinIndex-1];
                CustomizationManager.Instance.UnlockWitchSkin(skinIndex);
                _unlockedWitchskins[skinIndex] = true;
                UpdateButtonInteractivity();
            }
            else
            {
                Debug.LogWarning("Not enough gold to unlock the skin.");
            }
        }
    
        /// <summary>
        /// Unlocks the rune skin.
        /// </summary>
        /// <param name="skinIndex">The rune skin to unlock</param>
        private void UnlockRuneSkin(int skinIndex)
        {
            if (skinIndex < 1 || skinIndex > _unlockedRuneSkins.Length)
            {
                Debug.LogError($"Invalid skin index for unlocking: {skinIndex}. Valid range is 1 to {_unlockedRuneSkins.Length}.");
                return;
            }

            if (CustomizationManager.Instance.cusData.Gold >= _unlockCostRune[skinIndex-1])
            {
                CustomizationManager.Instance.cusData.Gold -= _unlockCostRune[skinIndex-1];
                CustomizationManager.Instance.UnlockRuneSkin(skinIndex);
                _unlockedRuneSkins[skinIndex] = true;
                UpdateButtonInteractivity();
            }
            else
            {
                Debug.LogWarning("Not enough gold to unlock the skin.");
            }
        }

        /// <summary>
        /// Disables the unlock button and enables the choose button of every skin.
        /// </summary>
        private void UpdateButtonInteractivity()
        {
            for (var i = 0; i < chooseButtons.Count; i++)
            {
                chooseButtons[i].interactable = _unlockedSkins[i+1];
                buttonUnlocks[i].interactable = !_unlockedSkins[i+1];
            }

            for (var i = 0; i < chooseButtonsShopkeeper.Count; i++)
            {
                chooseButtonsShopkeeper[i].interactable = _unlockedShopkeeperskins[i+1];
                buttonUnlocksShopkeeper[i].interactable = !_unlockedShopkeeperskins[i+1];
            }

            for (var i = 0; i < chooseButtonsWitch.Count; i++)
            {
                chooseButtonsWitch[i].interactable = _unlockedWitchskins[i+1];
                buttonUnlocksWitch[i].interactable = !_unlockedWitchskins[i+1];
            }

            for (var i = 0; i < chooseButtonsRune.Count; i++)
            {
                chooseButtonsRune[i].interactable = _unlockedRuneSkins[i+1];
                buttonUnlocksRune[i].interactable = !_unlockedRuneSkins[i+1];
            }
            
        }
    }
}
