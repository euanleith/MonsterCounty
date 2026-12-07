using Godot;
using MonsterCounty.Actor.World;
using MonsterCounty.Model;
using MonsterCounty.Utilities;
using static MonsterCounty.Utilities.InputManager;

namespace MonsterCounty.Actor.Actions.Interaction
{
	[GlobalClass]
	public partial class PlayerTransmissionAction : TransmissionAction
	{
		public override bool WantsToDo() => GetInteractInput();

		protected override uint GetCollisionMask() => Layers.ToLayerMask(Layers.NPC, Layers.INTERACTABLE);

		public override CustomVoid Do(WorldActor actor, CustomVoid context)
		{
			actor.GetTree().Paused = true;
			Responder.Respond();
			return null;
		}
	}
}
