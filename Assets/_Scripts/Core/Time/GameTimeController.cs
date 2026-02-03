using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Centralised tracker for the game's abstract time.
/// Keeps the current turn number plus the in-world clock (time-of-day/day/month/year).
/// </summary>
public sealed class GameTimeController : MonoBehaviour
{
    private const int MinutesPerHour = 60;

    [Header("Clock Settings")]
    [SerializeField] [Min(1)] private int minutesPerTurn = 10;
    [SerializeField] [Min(1)] private int hoursPerDay = 24;
    [SerializeField] [Min(1)] private int daysPerMonth = 30;
    [SerializeField] [Min(1)] private int monthsPerYear = 12;

    [Header("Starting Values")]
    [SerializeField] [Range(0, 23)] private int startingHour = 6;
    [SerializeField] [Range(0, 59)] private int startingMinute;
    [SerializeField] [Min(1)] private int startingDay = 1;
    [SerializeField] [Min(1)] private int startingMonth = 1;
    [SerializeField] [Min(1)] private int startingYear = 1;

    [Header("Events")]
    [SerializeField] private GameTimeChangedEvent onTimeChanged = new GameTimeChangedEvent();

    private int _currentTurn;
    private int _minutesIntoDay;
    private int _currentDay;
    private int _currentMonth;
    private int _currentYear;

    public int CurrentTurn => _currentTurn;
    public int CurrentHour => _minutesIntoDay / MinutesPerHour;
    public int CurrentMinute => _minutesIntoDay % MinutesPerHour;
    public int CurrentDay => _currentDay;
    public int CurrentMonth => _currentMonth;
    public int CurrentYear => _currentYear;
    public float NormalizedTimeOfDay => (float)_minutesIntoDay / TotalMinutesPerDay;
    private int TotalMinutesPerDay => hoursPerDay * MinutesPerHour;

    private void Awake()
    {
        SetStartingValues();
    }

    /// <summary>
    /// Resets the controller to the configured starting values.
    /// </summary>
    public void SetStartingValues()
    {
        _currentTurn = 0;
        _minutesIntoDay = Mathf.Clamp(startingHour * MinutesPerHour + startingMinute, 0, TotalMinutesPerDay - 1);
        _currentDay = Mathf.Max(1, startingDay);
        _currentMonth = Mathf.Max(1, startingMonth);
        _currentYear = Mathf.Max(1, startingYear);

        RaiseTimeChanged();
    }

    /// <summary>
    /// Advances the simulation by the given amount of turns.
    /// </summary>
    public void AdvanceTurns(int turns = 1)
    {
        if (turns <= 0) return;

        _currentTurn += turns;
        AdvanceMinutes(turns * minutesPerTurn);
    }

       public void AdvanceTurns()
    {
        _currentTurn++;
        AdvanceMinutes(minutesPerTurn);
        string v = ToString();
        Debug.Log(v);
    }

    /// <summary>
    /// Adjusts the in-world time directly, useful for scripted events.
    /// </summary>
    public void AdvanceMinutes(int minutes)
    {
        if (minutes == 0) return;

        int totalMinutes = _minutesIntoDay + minutes;
        int daysDelta = totalMinutes / TotalMinutesPerDay;
        int newMinutesIntoDay = totalMinutes % TotalMinutesPerDay;

        if (newMinutesIntoDay < 0)
        {
            newMinutesIntoDay += TotalMinutesPerDay;
            daysDelta--;
        }

        _minutesIntoDay = newMinutesIntoDay;

        if (daysDelta != 0)
            AdvanceDays(daysDelta);
        else
            RaiseTimeChanged();
    }

    /// <summary>
    /// Returns the current snapshot (turn + calendar + clock).
    /// </summary>
    public GameTimeSnapshot GetSnapshot()
    {
        return new GameTimeSnapshot(
            _currentTurn,
            CurrentHour,
            CurrentMinute,
            _currentDay,
            _currentMonth,
            _currentYear);
    }

    private void AdvanceDays(int days)
    {
        if (days == 0)
        {
            RaiseTimeChanged();
            return;
        }

        int totalDays = (_currentDay - 1) + days;
        int monthsDelta = Mathf.FloorToInt((float)totalDays / daysPerMonth);

        // Handle modulo manually to support negative advancement.
        _currentDay = ((totalDays % daysPerMonth) + daysPerMonth) % daysPerMonth + 1;

        if (monthsDelta != 0)
            AdvanceMonths(monthsDelta);
        else
            RaiseTimeChanged();
    }

    private void AdvanceMonths(int months)
    {
        if (months == 0)
        {
            RaiseTimeChanged();
            return;
        }

        int totalMonths = (_currentMonth - 1) + months;
        int yearsDelta = Mathf.FloorToInt((float)totalMonths / monthsPerYear);

        _currentMonth = ((totalMonths % monthsPerYear) + monthsPerYear) % monthsPerYear + 1;

        if (yearsDelta != 0)
            AdvanceYears(yearsDelta);
        else
            RaiseTimeChanged();
    }

    private void AdvanceYears(int years)
    {
        if (years == 0)
        {
            RaiseTimeChanged();
            return;
        }

        _currentYear = Mathf.Max(1, _currentYear + years);
       // RaiseTimeChanged();

       Debug.Log(ToString());
    }

    private void RaiseTimeChanged()
    {
        onTimeChanged?.Invoke(GetSnapshot());
    }

    public override string ToString()
    {
        return $"Turn {_currentTurn} - {CurrentHour:00}:{CurrentMinute:00}, Day {_currentDay}, Month {_currentMonth}, Year {_currentYear}";
    }
}

/// <summary>
/// Lightweight data package for broadcasting time updates.
/// </summary>
[Serializable]
public readonly struct GameTimeSnapshot
{
    public readonly int Turn;
    public readonly int Hour;
    public readonly int Minute;
    public readonly int Day;
    public readonly int Month;
    public readonly int Year;

    public GameTimeSnapshot(int turn, int hour, int minute, int day, int month, int year)
    {
        Turn = turn;
        Hour = hour;
        Minute = minute;
        Day = day;
        Month = month;
        Year = year;
    }

    public override string ToString()
    {
        return $"Turn {Turn} - {Hour:00}:{Minute:00}, Day {Day}, Month {Month}, Year {Year}";
    }
}

/// <summary>
/// UnityEvent that dispatches the current GameTimeSnapshot whenever time changes.
/// </summary>
[Serializable]
public sealed class GameTimeChangedEvent : UnityEvent<GameTimeSnapshot> { }
