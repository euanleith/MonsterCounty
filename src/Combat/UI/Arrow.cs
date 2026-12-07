using Godot;
using MonsterCounty.Actor.Combat;

namespace MonsterCounty.Combat.UI
{
	/// <summary>
	/// Contains a list of actors which it can move between.
	/// These actors can be from different parties.
	/// Can move within a party by navigating left/right,
	/// and between parties by navigating up/down.
	/// </summary>
	public partial class Arrow : Sprite2D
	{
		[Export] private ArrowPosition _arrowPosition;
		[Export] private float _offsetY = 10;
		
		public enum ArrowPosition
		{
			Above,
			Below
		}
		
		public CombatActor SelectedActor;

		public void Load() { }

		public void Bind(CombatActor actor)
		{
			SelectedActor = actor;
			float offsetY = _offsetY + actor.VisualController.GetSize().Y/2;
			if (_arrowPosition == ArrowPosition.Above) offsetY *= -1;
			GlobalPosition = actor.GlobalPosition + new Vector2(0, offsetY);
		}

		public void LoadAndBind(CombatActor actor)
		{
			Load();
			Bind(actor);
		}
		
		public void Rebind(CombatPosition combatPosition, Party party)
		{
			CombatActor actor = party.Get(combatPosition);
			if (actor == null || !actor.CombatController.IsAlive) return;
			Rebind(actor);
		}

		public void Rebind(CombatActor actor)
		{
			Bind(actor);
		}
	}
}
