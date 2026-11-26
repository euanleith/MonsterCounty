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
		[Export] public Attribute Health = new();
		[Export] public CombatPosition CombatPosition;
		[Export] public Weapon Weapon = new();
		
		[Signal] public delegate void CurrentHealthChangedEventHandler(int health);

		public Party Party;
		public Party Opponents;
		public System.Collections.Generic.Dictionary<AttributeType, Attribute> Attributes { get; private set; }
		public bool IsAlive => Health.CurrentValue > 0;
		public bool HasChangedPosition;
		public bool IsDefending { get; set; }
		public CombatController Focus;

		public override void Load(Actor actor)
		{
			base.Load(actor);
			LoadAttributes();
			MonsterCounty.Combat.Combat.ActorDying += OnActorDie;
		}

		private void LoadAttributes()
		{
			Attributes = [];
			Attributes.Add(AttributeType.Health, Health);
			foreach (var attribute in Attributes)
			{
				attribute.Value.Reset();
			}
		}

		public override void _ExitTree()
		{
			MonsterCounty.Combat.Combat.ActorDying -= OnActorDie;
		}
		
		public void LoadGameState(CombatActorState state)
		{
			Attributes = state.Attributes;
			Health = state.Attributes[AttributeType.Health];
			Actions = [];
			foreach (var path in state.ActionResourcePaths)
			{
				CombatAction action = GD.Load<CombatAction>(path).Duplicate(true) as CombatAction;
				action.SetMeta(META_INSTANCE_RESOURCE_PATH, path);
				Actions.Add(action);
			}
			CombatPosition = state.CombatPosition;
			Weapon = state.Weapon;
			LoadActions();
		}

		public void SaveGameState(List<CombatActorState> state, WorldActor worldActor=null)
		{
			state.Add(new CombatActorState(Actor, worldActor));
		}

		public virtual TurnResult StartTurn()
		{
			HasChangedPosition = false;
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
			int nDice = 1;
			if (IsDefending) nDice++;
			IsDefending = false;
			return Dice.Roll(nDice, 8);
		}

		private void OnActorDie(CombatActor actor)
		{
			LoseFocus(actor);
		}

		private void LoseFocus(CombatActor actor)
		{
			if (Focus == actor.CombatController) Focus = null;
		}

		private void StopHoldingTheLine(CombatActor actor)
		{
			if (actor == Actor && Party.HoldingTheLine == this)
			{
				GD.Print($"{Actor.Name} no longer holding the line");
				Party.HoldingTheLine = null;
			}
		}

		public Attribute Get(AttributeType attributeType)
		{
			return Attributes[attributeType];
		}

		public void ApplyEffects(CombatController target)
		{
			foreach (Effect effect in Weapon.Effects)
			{
				effect.Apply(this, target);
			}
		}
	}
}
