using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;
using MonsterCounty.Actor.Actions.Combat;
using MonsterCounty.Actor.Combat;
using MonsterCounty.Actor.Combat.TurnResults;
using MonsterCounty.Actor.Decisions;
using MonsterCounty.Actor.Decisions.Combat;
using MonsterCounty.Actor.World;
using MonsterCounty.Combat;
using MonsterCounty.Combat.Attributes;
using MonsterCounty.Combat.Effects;
using MonsterCounty.Combat.Targeting;
using MonsterCounty.State;

namespace MonsterCounty.Actor.Controllers
{
	public abstract partial class CombatController : ActionController<List<CombatActor>, CombatActor, CombatAction, Targets>
	{
		public override Array<CombatAction> Actions { get; protected set; } = [];
		[Export] protected override Decision<
			ActionController<List<CombatActor>, CombatActor, CombatAction, Targets>, 
			List<CombatActor>, 
			CombatActor, 
			CombatAction, 
			Targets
		> Decision { get; set; } = new FirstDecision<
			ActionController<List<CombatActor>, CombatActor, CombatAction, Targets>,
			List<CombatActor>, 
			CombatActor, 
			CombatAction, 
			Targets>();
		[Export] public IntAttribute Health = new();
		[Export] public DiceAttribute Evasion = new();
		[Export] public CombatPosition CombatPosition;
		[Export] public Weapon Weapon = new();
		
		[Signal] public delegate void CurrentHealthChangedEventHandler(int health);

		public Party Party;
		public Party Opponents;
		public EffectInstances EffectInstances { get; } = new();
		public bool IsAlive => Health.CurrentValue > 0;
		public bool HasChangedPosition;
		public CombatControllerAttribute Focus = new();
		public BooleanAttribute IsStunned = new(); // todo not yet implemented, just adding for testing generalisability

		public override void Load(Actor actor)
		{
			base.Load(actor);
			MonsterCounty.Combat.Combat.ActorDying += OnActorDie;
		}

		protected override void LoadActions()
		{
			Actions.AddRange(Weapon.Actions);
			base.LoadActions();
		}

		public override void _ExitTree()
		{
			MonsterCounty.Combat.Combat.ActorDying -= OnActorDie;
		}
		
		public void LoadGameState(CombatActorState state)
		{
			CombatPosition = state.CombatPosition;
			Weapon = state.Weapon;
			Health = state.Health;
			Evasion = state.Evasion;
			Focus = state.Focus;
			IsStunned = state.IsStunned;
			LoadActions();
		}

		public void SaveGameState(List<CombatActorState> state, WorldActor worldActor=null)
		{
			state.Add(new CombatActorState(Actor, worldActor));
		}

		public virtual TurnResult StartTurn()
		{
			GD.Print("--------------------" + Actor.Name + "--------------------");
			HasChangedPosition = false;
			EffectInstances.Tick();
			return new PassResult(); // shouldn't be returned
		}
		
		public virtual TurnResult ResolveTurn(CombatActor source, CombatAction action, Targets targets) => null;
		
		public List<CombatActor> TakeTurn(CombatActor actor)
		{
			Targets targets = null;
			var decision = Decision.Choose(this);
			if (decision is CombatChoice combatDecision)
			{
				ChangePosition(combatDecision.CombatPosition);
				targets = combatDecision.Targets;
			}
			return decision.Action.Do(actor, targets);
		}
		
		public bool ChangePosition(CombatPosition position)
		{
			if (HasChangedPosition) return false;
			Party.ChangePosition(Actor, position);
			HasChangedPosition = true;
			return true;
		}

		public int RollToDefend()
		{
			return Evasion.CurrentValue.Roll();
		}

		private void OnActorDie(CombatActor actor)
		{
			LoseFocus(actor);
		}

		private void LoseFocus(CombatActor actor)
		{
			if (Focus.CurrentValue == actor.CombatController) Focus.CurrentValue = null;
		}

		private void StopHoldingTheLine(CombatActor actor)
		{
			if (actor == Actor && Party.HoldingTheLine == this)
			{
				GD.Print($"{Actor.Name} no longer holding the line");
				Party.HoldingTheLine = null;
			}
		}
		
		// todo i don't love that this relationship is defined here rather than by the types of Health, Evasion, etc.
		public INumericModifiable GetNumericAttribute(NumericAttributeType type)
		{
			return type switch
			{
				NumericAttributeType.Health => Health,
				NumericAttributeType.Evasion => Evasion,
				_ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
			};
		}

		public IBooleanModifiable GetBooleanAttribute(BooleanAttributeType type)
		{
			return type switch
			{
				BooleanAttributeType.IsStunned => IsStunned,
				_ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
			};
		}

		public ICombatControllerModifiable GetCombatControllerAttribute(CombatControllerAttributeType type)
		{
			return type switch
			{
				CombatControllerAttributeType.Focus => Focus,
				_ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
			};
		}
	}
}
