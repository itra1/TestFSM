using Assets.Scripts.App.Base;
using AxGrid;
using AxGrid.FSM;
using AxGrid.Model;

namespace Assets.Scripts.App.States
{
	[State(AppStateNames.Idle)]
	public class IdleState : FSMState
	{

		[Enter]
		private void EnterThis()
		{
			_ = Settings.GlobalModel.Set(GlobalModelKeyNames.StartButtonInteractable, true);
			_ = Settings.GlobalModel.Set(GlobalModelKeyNames.StopButtonInteractable, false);
		}

		[Bind("OnBtn")]
		public void OnBtn(string buttonName)
		{
			if (buttonName != "Start") return;

			Parent.Change(AppStateNames.Rotate);
		}
	}
}
