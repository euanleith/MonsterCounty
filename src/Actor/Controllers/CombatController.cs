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
using MonsterCounty.State;
using MonsterCounty.Utilities;
using static MonsterCounty.Utilities.SceneUtilities;

namespace MonsterCounty.Actor.Controllers
{
	public abstract partial class CombatController : ActionController<CombatActor, CombatActor, CombatAction, Target>
	{
		[Export] public override Array<CombatAction> Actions { get; protected set; } = [];
		[Export] protected override Decision<
			ActionController<CombatActor, CombatActor, CombatAction, Target>, 
			CombatActor, 
			CombatActor, 
			CombatAction, 
			Target
		> Decision { get; set; } = new FirstDecision<
			ActionController<CombatActor, CombatActor, CombatAction, Target>,
			CombatActor, 
			CombatActor, 
			CombatAction, 
			Target>();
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
		public bool IsDefending { get; set; }
		public CombatControllerAttribute Focus = new();
		public BooleanAttribute IsStunned = new(); // todo not yet implemented, just adding for testing generalisability

		public override void Load(Actor actor)
		{
			base.Load(actor);
			MonsterCounty.Combat.Combat.ActorDying += OnActorDie;
		}

		public override void _ExitTree()
		{
			MonsterCounty.Combat.Combat.ActorDying -= OnActorDie;
		}
		
		public void LoadGameState(CombatActorState state)
		{
			Actions = [];
			foreach (var path in state.ActionResourcePaths)
			{
				CombatAction action = GD.Load<CombatAction>(path).Duplicate(true) as CombatAction;
				action.SetMeta(META_INSTANCE_RESOURCE_PATH, path);
				Actions.Add(action);
			}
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
		
		public virtual TurnResult ResolveTurn(CombatAction action, Target target) => null;
		
		public CombatActor TakeTurn()
		{
			Target target = null;
			var decision = Decision.Choose(this);
			if (decision is CombatChoice combatDecision)
			{
				ChangePosition(combatDecision.CombatPosition);
				target = combatDecision.Target;
			}
			return decision.Action.Do(target);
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
			// todo IsDefending should be replaced with a StatusEffect to add Die(1, 6) to Evasion
			//		current value should be reset on the next turn, not here. but that will be fixed by switching to StatusEffect
			Die toDefend = new(1, 6);
			if (IsDefending) Evasion.CurrentValue += toDefend;
			int result = Evasion.CurrentValue.Roll();
			if (IsDefending) Evasion.CurrentValue -= toDefend;
			IsDefending = false;
			return result;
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
