using System;
using UnityEngine.UIElements;

/// <summary>
/// Observable string value for Unity UI Toolkit runtime data binding.
/// Implements INotifyValueChanged so bound Label elements update when the value changes.
/// </summary>
public sealed class BindableString : INotifyValueChanged<string>
{
    private string _value = string.Empty;

    public string value
    {
        get => _value;
        set
        {
            if (_value == value) return;
            _value = value ?? string.Empty;
            OnValueChanged?.Invoke(_value);
        }
    }

    public event Action<string> OnValueChanged;

    public BindableString() { }

    public BindableString(string initial)
    {
        _value = initial ?? string.Empty;
    }

    public void SetValueWithoutNotify(string newValue)
    {
        _value = newValue ?? string.Empty;
    }
}
