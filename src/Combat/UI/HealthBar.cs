using Godot;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Controllers;
using MonsterCounty.Combat.Attributes;

namespace MonsterCounty.Combat.UI
{
	public partial class HealthBar : Container
	{
		[Export] private Label _name;
		[Export] private ProgressBar _bar;
		[Export] private Label _healthLabel;

		private IntAttribute _health;

		public void Bind(CombatActor actor)
		{
			CombatController combatController = actor.CombatController;
			if (!combatController.IsAlive)
			{
				Visible = false;
				return;
			}
			if (_health != null) _health.Changed -= OnHealthChanged;
			_health = combatController.Health;
			_name.Text = actor.Name;
			_bar.MaxValue = _health.BaseValue;
			OnHealthChanged(_health.CurrentValue);
			_health.Changed += OnHealthChanged;
		}

		private void OnHealthChanged(int value)
		{
			_bar.Value = value;
			_healthLabel.Text = value.ToString();
		}
		
		public override void _ExitTree()
		{
			if (_health == null) return;
			_health.Changed -= OnHealthChanged;
			_health = null;
		}
	}
}
