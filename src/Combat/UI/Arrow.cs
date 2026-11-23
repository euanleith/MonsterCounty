using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MonsterCounty.Actor.Combat;
using static MonsterCounty.Utilities.EnumerableUtilities;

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
		
		public int SelectedIndex;
		public CombatActor SelectedActor => _actors[SelectedIndex];
		public CombatActor Get(int index) => _actors[index];
		
		private List<CombatActor> _actors;
		private readonly CombatPosition[] _selectionPriority =
		[
			CombatPosition.Left,
			CombatPosition.Back, 
			CombatPosition.Front, 
			CombatPosition.Right
		];

		// todo how to generalise this wrt static/dynamic uielement?
		public void Load()
		{
		}

		public int Bind(List<CombatActor> actors)
		{
			_actors = actors;
			return Reset(actors[0].CombatController.Party); // defaulting to first element's party
		}

		public int LoadAndBind(List<CombatActor> actors)
		{
			Load();
			return Bind(actors);
		}

		public int Reset(Party party)
		{
			int step = party.IsPlayerParty() ? 1 : -1; // invert for enemy party
			foreach (CombatPosition combatPosition in Iterate(_selectionPriority, step))
			{
				int index = Rebind(combatPosition, party);
				if (index != -1) return index;
			}
			return -1;
		}
		
		public int Rebind(CombatPosition combatPosition, Party party)
		{
			CombatActor actor = party.Get(combatPosition);
			if (actor == null || !actor.CombatController.IsAlive) return -1;
			return Rebind(actor);
		}

		public int Rebind(CombatActor actor)
		{
			float offsetY = _offsetY + actor.VisualController.GetSize().Y/2;
			if (_arrowPosition == ArrowPosition.Above) offsetY *= -1;
			GlobalPosition = actor.GlobalPosition + new Vector2(0, offsetY);
			if (_actors == null || !_actors.Contains(actor)) return -1;
			int index = _actors.IndexOf(actor);
			SelectedIndex = index;
			return index;
		}
		
		private int Navigate(Party party, int step)
		{
			if (!party.IsPlayerParty()) step *= -1; // invert for enemy party
			CombatPosition selectedPosition = _actors[SelectedIndex].CombatController.CombatPosition;
			int startIndex = Array.IndexOf(_selectionPriority, selectedPosition) + step;
			foreach (CombatPosition position in Iterate(_selectionPriority, startIndex, step))
			{
				CombatActor actor = _actors.FirstOrDefault(actor =>
					actor.CombatController.IsAlive &&
					actor.CombatController.CombatPosition == position &&
					actor.CombatController.Party == party);
				if (actor != null) return Rebind(actor);
			}
			return SelectedIndex;
		}

		public int Next(Party party) => Navigate(party, 1);
		public int Prev(Party party) => Navigate(party, -1);
	}
}
