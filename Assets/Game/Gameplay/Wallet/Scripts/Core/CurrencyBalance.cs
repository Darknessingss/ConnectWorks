using System;

namespace Сurrency
{
    public class CurrencyBalance
    {
        private int _value;
        public int Value { get => _value;}
        
        public Action<int> OnChange;

        public CurrencyBalance(int value)
        {
            _value = value;
        }

        public CurrencyBalance()
        {
            _value = 0;
        }

        public void AddValue(int value)
        {
            _value += value;
            OnChange?.Invoke(_value);
        }

        public bool TrySpend(int amount)
        {
            if (amount >= 0 && amount <= _value)
            {
                _value -= amount;
                
                OnChange?.Invoke(_value);
                return true;
            }
            
            return false;
        }
    }
}