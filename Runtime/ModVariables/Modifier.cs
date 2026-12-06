using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Modifier
{
    private Event changedEvent = new Event();
    public EventBroadcaster ChangedEvent => changedEvent;
    protected void MarkChanged()
    {
        changedEvent.Trigger();
    }
    public float Priority => useSpecifiedPriority ? specifiedPriority : basePriority;
    protected virtual float basePriority => 0f;
    private float specifiedPriority = 0f;
    bool useSpecifiedPriority = false;
    private bool removeMe = false;
    public virtual bool RemoveMe => removeMe; // when true, this modifier will be removed from mod variables
    public void RemoveFromAllModifiables() { removeMe = true; }
    public bool skip { get; private set; } = false;
    public void SetSkip(bool shouldSkip) { skip = shouldSkip; }
    public void SetPriority(float newPriority)
    {
        specifiedPriority = newPriority;
        useSpecifiedPriority = true;
        MarkChanged();
    }
}
public abstract class Modifier<Data, Mode> : Modifier
{
    public abstract void Modify(ref Data data, in Mode mode);
}

public abstract class Modifier<Data> : Modifier<Data, bool> { }