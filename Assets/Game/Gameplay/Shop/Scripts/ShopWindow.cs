using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StrangeGame.Shop
{
    public sealed class ShopWindow : MonoBehaviour
    {
        [SerializeField] private Transform _content;
        [SerializeField] private ShopItemCardView _itemPrefab;
        [SerializeField] private Button _closeButton;
        [SerializeField] private TMP_Text _statusText;
        [SerializeField] private ScrollRect _scrollRect;

        public event Action<ShopItemDefinition> PurchaseRequested;
        public event Action CloseRequested;

        public void Initialize(IReadOnlyList<ShopItemDefinition> items)
        {
            foreach (ShopItemDefinition item in items)
            {
                ShopItemCardView view = Instantiate(_itemPrefab, _content);

                view.gameObject.SetActive(true);
                view.Bind(item, OnPurchaseRequested);
            }
            _closeButton.onClick.AddListener(OnCloseClicked);
        }

        public void Show()
        {
            gameObject.SetActive(true);
            _statusText.text = string.Empty;

            Canvas.ForceUpdateCanvases();
            _scrollRect.verticalNormalizedPosition = 1f;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void ShowResult(PurchaseResult result)
        {
            switch (result)
            {
                case PurchaseResult.Success:
                    _statusText.text = "Покупка в рюкзаке";
                    break;

                case PurchaseResult.NotEnoughResources:
                    _statusText.text = "Недостаточно золота";
                    break;

                case PurchaseResult.InventoryFull:
                    _statusText.text = "В рюкзаке нет места";
                    break;

                default:
                    _statusText.text = "Товар недоступен";
                    break;
            }
        }

        private void OnPurchaseRequested(ShopItemDefinition item)
        {
            PurchaseRequested?.Invoke(item);
        }

        private void OnCloseClicked()
        {
            CloseRequested?.Invoke();
        }

        private void OnDestroy()
        {
            _closeButton.onClick.RemoveListener(OnCloseClicked);
        }
    }
}