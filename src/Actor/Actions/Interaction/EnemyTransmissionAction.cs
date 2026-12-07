using Godot;
using MonsterCounty.Actor.World;
using MonsterCounty.Model;
using MonsterCounty.Scene;
using MonsterCounty.Utilities;

namespace MonsterCounty.Actor.Actions.Interaction
{
    [GlobalClass]
    public partial class EnemyTransmissionAction : TransmissionAction
    {
        public override CustomVoid Do(WorldActor actor, CustomVoid context)
        {
            SceneManager.Instance.Get().ChangeToCombatScene(actor.GetTree(), actor);
            return null;
        }

        protected override uint GetCollisionMask() => Layers.ToLayerMask(Layers.PLAYER);
    }
}