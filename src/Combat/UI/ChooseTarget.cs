using System;
using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Model;

namespace MonsterCounty.Combat.UI
{
	public partial class ChooseTarget : Control, CombatUiPhase
	{
		[Export] private Button _button;
		[Export] private Arrow _arrow;

		private CombatUiContext _context;
		private Action<InputEvent> _inputEvent;
		
		public void Load(CombatUiContext context)
		{
			_context = context;
			
			_button.Pressed += () => _context.Ui.OnActionSelected(_context.SelectedAction);
			_button.GrabFocus();
			
			int index = _arrow.LoadAndBind(_context.PossibleTargets);
			if (index != -1) _context.SelectedTarget = new Target { CombatActor = _arrow.Get(index) };
			_inputEvent = TargetSelectionInput;
		}

		private void TargetSelectionInput(InputEvent inputEvent)
		{
			Party selectedParty = _context.SelectedTarget.CombatActor is CombatPlayer
				? _context.PlayerParty
				: _context.EnemyParty;
			int index = _arrow.SelectedIndex;
			if (TargetEnemies(inputEvent, selectedParty)) index = _arrow.Reset(_context.EnemyParty);
			if (TargetAllies(inputEvent, selectedParty)) index = _arrow.Reset(_context.PlayerParty);
			if (inputEvent.IsActionPressed(Direction.UI_LEFT)) index = _arrow.Prev(selectedParty);
			if (inputEvent.IsActionPressed(Direction.UI_RIGHT)) index = _arrow.Next(selectedParty);
			_context.SelectedTarget = new Target { CombatActor = _arrow.Get(index) };
		}

		private bool TargetAllies(InputEvent inputEvent, Party selectedParty)
		{
			return inputEvent.IsActionPressed(Direction.UI_DOWN) &&
				   _context.SelectedAction.Targets.Allies &&
				   selectedParty == _context.EnemyParty;
		}
		
		private bool TargetEnemies(InputEvent inputEvent, Party selectedParty)
		{
			return inputEvent.IsActionPressed(Direction.UI_UP) &&
				   _context.SelectedAction.Targets.Enemies &&
				   selectedParty == _context.PlayerParty;
		}
		
		public override void _UnhandledKeyInput(InputEvent @event)
		{
			if (@event.IsActionPressed("ui_cancel"))
			{
				_context.Ui.OnCancelTargetPressed();
				GetViewport().SetInputAsHandled();
			}
		}
		
		public override void _UnhandledInput(InputEvent inputEvent) => _inputEvent?.Invoke(inputEvent);
	}
}
