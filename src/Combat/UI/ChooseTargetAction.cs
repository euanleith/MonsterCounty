using Godot;
using MonsterCounty.Actor.Actions.Combat;
using MonsterCounty.UI;

namespace MonsterCounty.Combat.UI
{
    public partial class ChooseTargetAction : Control, CombatUiPhase
    {
        [Export] private ButtonContainer _targetActionButtons;
        [Export] private Arrow _playerArrow;

        private CombatUiContext _context;

        public void Load(CombatUiContext context)
        {
            _context = context;
            _targetActionButtons.Load(LoadTargetActionButton, RebindTargetActionButton);
            _targetActionButtons.Rebind();
            _targetActionButtons.GrabFocus();
            
            _playerArrow.Load();
            _playerArrow.Rebind(_context.CurrentPlayer);
        }

        private void LoadTargetActionButton(Button button, int index)
        {
            TargetAction[] actions = _context.CurrentPlayer.CombatController.Weapon.Actions;
            if (index < actions.Length)
            {
                TargetAction action = actions[index];
                button.Pressed += () => _context.Ui.OnTargetActionPressed(action);
                button.Disabled = false;
            }
        }

        private void RebindTargetActionButton(Button button, int index)
        {
            TargetAction[] actions = _context.CurrentPlayer.CombatController.Weapon.Actions;
            if (index < actions.Length)
            {
                button.Text = actions[index].Name;
            }
        }
        
        public override void _UnhandledKeyInput(InputEvent @event)
        {
            if (@event.IsActionPressed("ui_cancel"))
            {
                _context.Ui.OnCancelTargetActionPressed();
                GetViewport().SetInputAsHandled();
            }
        }
    }
}