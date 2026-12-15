using TMPro;
using UnityEngine;

namespace Сurrency
{
    public class CurrencyBalanceView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private CurrencyType _type;
        public CurrencyType Type { get { return _type; } }

        private void OnEnable()
        {
            WalletService.ApplyCurrencyView(this);
        }

        public void ChangeValue(int value)
        {
            _text.text = value.ToString();
        }
    }
}