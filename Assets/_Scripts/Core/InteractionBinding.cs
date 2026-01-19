using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Binds an interaction option (verb) to a set of effects (action).
/// </summary>
[Serializable]
public class InteractionBinding
{
    [Tooltip("The interaction option (e.g., Open, Close)")]
    public InteractionOptionDefinition Option;

    [Tooltip("Conditions that must be met for this interaction to be valid/visible")]
    public List<InteractionCondition> Conditions = new List<InteractionCondition>();

    [Tooltip("List of effects to execute when this interaction is triggered")]
    public List<InteractionEffect> Effects = new List<InteractionEffect>();
}
