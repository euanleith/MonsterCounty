using Godot;
using MonsterCounty.Actor.World;

namespace MonsterCounty.Actor.Actions.Movement
{
	[GlobalClass]
	public partial class MobMovementAction : MovementAction
	{
		private Vector2 _velocity;
		public void CustomInit(WorldActor actor, PathFollow2D spawnLocation)
		{
			base.CustomInit(actor);
			
			spawnLocation.ProgressRatio = GD.Randf();
			float direction = spawnLocation.Rotation + Mathf.Pi / 2;

			actor.Position = spawnLocation.Position;

			direction += (float)GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);
			var velocity = new Vector2(actor.MovementController.Speed, 0);
			_velocity = velocity.Rotated(direction);
		}
		
		public override Vector2 Do(WorldActor actor, double delta)
		{
			return actor.Position + _velocity * (float)delta;
		}
	}
}
