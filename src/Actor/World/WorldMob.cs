using Godot;
using MonsterCounty.Actor.Actions.Movement;

namespace MonsterCounty.Actor.World
{
	public partial class WorldMob : WorldEnemy
	{
		public void Start(PathFollow2D spawnLocation)
		{
			(MovementController.Actions[0] as MobMovementAction).CustomInit(this, spawnLocation);
		}
	
		private void OnVisibleOnScreenNotifier2DScreenExited()
		{
			QueueFree();
		}
	}
}
