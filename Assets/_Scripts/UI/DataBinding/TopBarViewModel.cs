using UnityEngine.UIElements;

/// <summary>
/// View model for the TopBar UI, exposing bindable properties for UI Toolkit runtime data binding.
/// Each property implements INotifyValueChanged so the UI updates automatically when values change.
/// </summary>
public sealed class TopBarViewModel
{
    private readonly BindableString _turnText = new("Turn 0");
    private readonly BindableString _dayText = new("Day 1");
    private readonly BindableString _timeOfDayStageText = new();

    /// <summary>
    /// Bindable turn display text (e.g. "Turn 5").
    /// </summary>
    public BindableString TurnText => _turnText;

    /// <summary>
    /// Bindable day display text (e.g. "Day 3").
    /// </summary>
    public BindableString DayText => _dayText;

    /// <summary>
    /// Bindable time-of-day stage display text (e.g. "Noon", "Evening").
    /// </summary>
    public BindableString TimeOfDayStageText => _timeOfDayStageText;

    /// <summary>
    /// Updates all display values from a game time snapshot.
    /// </summary>
    public void UpdateFromSnapshot(GameTimeSnapshot snapshot)
    {
        _turnText.value = $"Turn {snapshot.Turn}";
        _dayText.value = $"Day {snapshot.Day}";
        _timeOfDayStageText.value = snapshot.TimeOfDayStage.ToString();
    }
}
