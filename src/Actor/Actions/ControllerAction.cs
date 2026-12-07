using Godot;

namespace MonsterCounty.Actor.Actions
{
    // todo reorder like TActor, TContext, TResult
    public abstract partial class ControllerAction<TResult, TActor, TContext> : Resource
    {
        public virtual void CustomInit(TActor actor) { }
        
        public virtual void Reactivate(Actor actor) {}
        
        public virtual bool CanDo() => true;

        public virtual bool WantsToDo() => true;

        public bool ShouldDo() => WantsToDo() && CanDo();

        public abstract TResult Do(TActor actor, TContext context);
    }
}