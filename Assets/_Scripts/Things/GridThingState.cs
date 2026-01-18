using System;

/// <summary>
/// Bitflags enum for GridThing states. Objects can have multiple states simultaneously.
/// Not all objects use all states - they can ignore what they don't need.
/// </summary>
[System.Flags]
public enum GridThingState
{
    None = 0,
    Open = 1 << 0,
    Closed = 1 << 1,
    Locked = 1 << 2,
    Destroyed = 1 << 3,
    Active = 1 << 4,
    Inactive = 1 << 5,
    Triggered = 1 << 6,
    OnCooldown = 1 << 7,
    Powered = 1 << 8,
    Hidden = 1 << 9,
    Revealed = 1 << 10
}
