using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Base class for modular behaviors (traits) that can be attached to GridThingDefinitions.
/// This allows composition over inheritance for defining object properties.
/// </summary>
public abstract class GridThingTrait : ScriptableObject
{
    [Tooltip("Unique identifier for this trait type (e.g. 'Lockable', 'Container')")]
    public string TraitId;

    /// <summary>
    /// Called when the GridThingInstance is created.
    /// Use this to initialize counters or specific state on the instance.
    /// </summary>
    public virtual void OnInitialize(GridThingInstance instance) { }

    // --- Interaction ---
    public virtual bool CanInteract(GridThingInstance instance, InteractionContext ctx) => false;
    public virtual void OnInteract(GridThingInstance instance, InteractionContext ctx) { }

    // --- Locking ---
    public virtual bool IsLocked(GridThingInstance instance) => false;
    public virtual bool TryUnlock(GridThingInstance instance, KeyContext ctx) => false;

    // --- Damage ---
    public virtual bool CanTakeDamage(GridThingInstance instance, DamageContext ctx) => false;
    public virtual int OnApplyDamage(GridThingInstance instance, DamageContext ctx) => 0;

    // --- Blocking ---
    // Return null if this trait doesn't care, or a bool if it has an opinion.
    // The Definition will OR/AND these together or prioritize them.
    public virtual bool? BlocksMovement(GridThingInstance instance) => null;
    public virtual bool? BlocksLOS(GridThingInstance instance) => null;
    public virtual bool? BlocksJump(GridThingInstance instance) => null;

    // --- Contents ---
    public virtual bool HasContents(GridThingInstance instance) => false;
    public virtual List<object> GetContents(GridThingInstance instance) => null;
}
