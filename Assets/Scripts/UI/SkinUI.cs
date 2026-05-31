using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using CyberpunkAction.Systems;

namespace CyberpunkAction.UI
{
    public class SkinUI : MonoBehaviour
    {
        [Header("当前皮肤显示")]
        public Image currentSkinPreview;
        public Text currentSkinName;
        public Text currentSkinDescription;
        public Image currentSkinRarity;

        [Header("皮肤列表")]
        public GameObject skinItemPrefab;
        public Transform skinListContainer;
        private List<GameObject> skinItems = new List<GameObject>();

        [Header("皮肤预览")]
        public Image previewImage;
        public Text previewName;
        public Text previewDescription;
        public Text unlockCondition;
        public Button equipButton;
        public Button unlockButton;

        private SkinData selectedSkin;

        private void OnEnable()
        {
            RefreshUI();
        }

        public void RefreshUI()
        {
            UpdateCurrentSkin();
            UpdateSkinList();
        }

        private void UpdateCurrentSkin()
        {
            if (SkinSystem.Instance == null) return;

            SkinData currentSkin = SkinSystem.Instance.GetCurrentSkin();
            if (currentSkin != null)
            {
                if (currentSkinName != null) currentSkinName.text = currentSkin.name;
                if (currentSkinDescription != null) currentSkinDescription.text = currentSkin.description;
                if (currentSkinPreview != null && currentSkin.previewSprite != null)
                {
                    currentSkinPreview.sprite = currentSkin.previewSprite;
                }

                UpdateRarityColor(currentSkinRarity, currentSkin.rarity);
            }
        }

        private void UpdateSkinList()
        {
            foreach (var item in skinItems)
            {
                Destroy(item);
            }
            skinItems.Clear();

            if (SkinSystem.Instance == null || skinItemPrefab == null || skinListContainer == null) return;

            foreach (var skin in SkinSystem.Instance.GetAllSkins())
            {
                GameObject item = Instantiate(skinItemPrefab, skinListContainer);
                skinItems.Add(item);

                SkinItemUI itemUI = item.GetComponent<SkinItemUI>();
                if (itemUI != null)
                {
                    itemUI.SetSkin(skin, this);
                }
            }
        }

        public void SelectSkin(SkinData skin)
        {
            selectedSkin = skin;
            ShowSkinPreview(skin);
        }

        private void ShowSkinPreview(SkinData skin)
        {
            if (previewName != null) previewName.text = skin.name;
            if (previewDescription != null) previewDescription.text = skin.description;
            if (previewImage != null && skin.previewSprite != null)
            {
                previewImage.sprite = skin.previewSprite;
            }

            if (skin.unlocked)
            {
                if (unlockCondition != null) unlockCondition.text = "已解锁";
                if (equipButton != null) equipButton.gameObject.SetActive(true);
                if (unlockButton != null) unlockButton.gameObject.SetActive(false);
            }
            else
            {
                if (unlockCondition != null) unlockCondition.text = $"解锁条件: {skin.unlockCondition}";
                if (equipButton != null) equipButton.gameObject.SetActive(false);
                if (unlockButton != null) unlockButton.gameObject.SetActive(true);
            }
        }

        public void OnEquipButton()
        {
            if (selectedSkin != null && SkinSystem.Instance != null)
            {
                SkinSystem.Instance.EquipSkin(selectedSkin.id);
                UpdateCurrentSkin();
            }
        }

        public void OnUnlockButton()
        {
        }

        public void OnCloseButton()
        {
            gameObject.SetActive(false);
            GameManager.Instance?.ResumeGame();
        }

        private void UpdateRarityColor(Image image, int rarity)
        {
            if (image == null) return;

            switch (rarity)
            {
                case 0: image.color = Color.gray; break;
                case 1: image.color = Color.green; break;
                case 2: image.color = Color.blue; break;
                case 3: image.color = new Color(0.5f, 0f, 0.5f); break;
                case 4: image.color = Color.yellow; break;
            }
        }
    }

    public class SkinItemUI : MonoBehaviour
    {
        public Image icon;
        public Text skinName;
        public Image rarityBackground;
        public Image lockIcon;

        private SkinData skin;
        private SkinUI parentUI;

        public void SetSkin(SkinData data, SkinUI parent)
        {
            skin = data;
            parentUI = parent;

            if (skinName != null) skinName.text = data.name;
            if (lockIcon != null) lockIcon.gameObject.SetActive(!data.unlocked);

            if (icon != null && data.previewSprite != null)
            {
                icon.sprite = data.previewSprite;
            }

            if (rarityBackground != null)
            {
                switch (data.rarity)
                {
                    case 0: rarityBackground.color = Color.gray; break;
                    case 1: rarityBackground.color = Color.green; break;
                    case 2: rarityBackground.color = Color.blue; break;
                    case 3: rarityBackground.color = new Color(0.5f, 0f, 0.5f); break;
                    case 4: rarityBackground.color = Color.yellow; break;
                }
            }

            Button button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(OnClick);
            }
        }

        private void OnClick()
        {
            parentUI.SelectSkin(skin);
        }
    }
}
