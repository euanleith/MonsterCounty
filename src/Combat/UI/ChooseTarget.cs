using System.Collections.Generic;
using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Combat.Targeting;
using MonsterCounty.Model;

namespace MonsterCounty.Combat.UI
{
	public partial class ChooseTarget : Control, CombatUiPhase
	{
		[Export] private Button _button;
		[Export] private PackedScene _arrowScene;
		
		private readonly Arrows _arrows = new();
		private CombatUiContext _context;
		
		public void Load(CombatUiContext context)
		{
			_context = context;
			
			_button.Pressed += () =>
			{
				_arrows.Clear();
				_context.Ui.OnActionSelected(_context.SelectedAction);
			};
			_button.GrabFocus();
			
			List<CombatActor> selectedTargets = _arrows.LoadAndBind(_arrowScene, _context.PossibleTargets, _context.SelectedAction.TargetingPolicy);
			if (selectedTargets is not null) _context.SelectedTargets = new Targets { CombatActors = selectedTargets };
		}

		private void TargetSelectionInput(InputEvent inputEvent)
		{
			List<CombatActor> selectedActors = _arrows.SelectedActors;
			Party selectedParty = selectedActors[0].CombatController.Party; 
			if (ShouldTargetEnemies(inputEvent, selectedParty)) selectedActors = _arrows.SwitchParty(_context.EnemyParty);
			else if (ShouldTargetAllies(inputEvent, selectedParty)) selectedActors = _arrows.SwitchParty(_context.PlayerParty);
			else if (inputEvent.IsActionPressed(Direction.UI_LEFT)) selectedActors = _arrows.Prev();
			else if (inputEvent.IsActionPressed(Direction.UI_RIGHT)) selectedActors = _arrows.Next();
			_context.SelectedTargets = new Targets { CombatActors = selectedActors };
		}

		private bool ShouldTargetAllies(InputEvent inputEvent, Party selectedParty)
		{
			return inputEvent.IsActionPressed(Direction.UI_DOWN) && 
				   (_context.SelectedAction.TargetingPolicy.Groups.HasFlag(TargetGroups.Allies) || 
					_context.SelectedAction.TargetingPolicy.Groups.HasFlag(TargetGroups.Self)) &&
				   selectedParty == _context.EnemyParty;
		}
		
		private bool ShouldTargetEnemies(InputEvent inputEvent, Party selectedParty)
		{
			return inputEvent.IsActionPressed(Direction.UI_UP) &&
				   _context.SelectedAction.TargetingPolicy.Groups.HasFlag(TargetGroups.Opponents) &&
				   selectedParty == _context.PlayerParty;
		}
		
		public override void _Input(InputEvent inputEvent)
		{
			if (inputEvent.IsActionPressed("ui_cancel"))
			{
				_arrows.Clear();
				_context.Ui.OnCancelTargetPressed();
				GetViewport().SetInputAsHandled();
			}
			else if (inputEvent.IsActionPressed(Direction.UI_LEFT) ||
					 inputEvent.IsActionPressed(Direction.UI_RIGHT) ||
					 inputEvent.IsActionPressed(Direction.UI_UP) ||
					 inputEvent.IsActionPressed(Direction.UI_DOWN))
			{
				TargetSelectionInput(inputEvent);
			}
		}
	}
}
