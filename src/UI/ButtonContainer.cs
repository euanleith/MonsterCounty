using System;
using Godot;
using static MonsterCounty.Utilities.ButtonUtilities;

namespace MonsterCounty.UI
{
	[GlobalClass]
	public partial class ButtonContainer : StaticContainer<Button>
	{
		public override void Load(Action<Button, int> loadElement, Action<Button, int> rebindElement)
		{
			base.Load(loadElement, rebindElement);
			for (int i = 0; i < Array.Count; i++)
			{
				if (i != 0) Array[i].FocusNeighborTop = Array[i - 1].GetPath();
				if (i != Array.Count - 1) Array[i].FocusNeighborBottom = Array[i + 1].GetPath();
			}
		}
		
		public void Enable()
		{
			foreach (var button in Array)
			{
				EnableButton(button);
			}
		}

		public void Disable()
		{
			foreach (var button in Array)
			{
				DisableButton(button);
			}
		}

		public new bool GrabFocus() => GrabFocus(0);

		public bool GrabFocus(int index)
		{
			if (index < 0 || index >= Array.Count) return false;
			Array[index].GrabFocus();
			return true;
		}
	}
}
