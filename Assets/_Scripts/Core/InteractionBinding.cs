using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Base class for Interaction Bindings.
/// A Binding links an Interaction Option (Verb) to Conditions and Effects.
/// Subclasses define the specific logic in code to avoid Inspector complexity.
/// </summary>
public abstract class InteractionBinding : ScriptableObject
{
    [Tooltip("The interaction option (e.g., Open, Close)")]
    public InteractionOptionDefinition Option;

    // These lists are populated by subclasses in SetupBinding
    protected List<InteractionCondition> Conditions = new List<InteractionCondition>();
    protected List<InteractionEffect> Effects = new List<InteractionEffect>();
    
    private bool _isInitialized = false;

    private void InitializeIfNeeded()
    {
        if (!_isInitialized)
        {
            Conditions.Clear();
            Effects.Clear();
            SetupBinding();
            _isInitialized = true;
        }
    }

    protected virtual void OnEnable()
    {
        _isInitialized = false;
    }

    /// <summary>
    /// Implement this method to add Conditions and Effects to the lists.
    /// </summary>
    protected abstract void SetupBinding();

    public virtual bool CanInteract(GridThingInstance instance, InteractionContext ctx)
    {
        InitializeIfNeeded();
        
        // Check Conditions
        foreach (var condition in Conditions)
        {
            if (condition != null && !condition.IsMet(instance, ctx)) return false;
        }
        
        // Check Effects
        foreach (var effect in Effects)
        {
            if (effect != null && !effect.CanExecute(instance, ctx)) return false;
        }
        
        return true;
    }

    public virtual void Interact(GridThingInstance instance, InteractionContext ctx)
    {
        InitializeIfNeeded();
        
        if (!CanInteract(instance, ctx)) return;

        foreach (var effect in Effects)
        {
            effect?.Execute(instance, ctx);
        }
    }
}
