using Godot;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Actor.World;
using static MonsterCounty.Utilities.InputManager;
using static MonsterCounty.Utilities.VectorUtilities;

namespace MonsterCounty.Actor.Actions.Movement
{
	[GlobalClass]
	public partial class PlayerMovementAction : MovementAction
	{
		public override Vector2 Do(WorldActor actor, double delta)
		{
			MovementController movementController = actor.MovementController;
			Vector2 velocity = ClampDirection(GetMovementInput());
			if (GetRunInput())
			{
				movementController.IsRunning = true;
				velocity *= movementController.RunSpeed;
			}
			else
			{
				movementController.IsRunning = false;
				velocity *= movementController.Speed;
			}
			return actor.Position + velocity * (float)delta;
		}
	}
}
