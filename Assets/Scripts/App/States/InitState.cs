using Assets.Scripts.App.Base;
using Assets.Scripts.Ui;
using Assets.Scripts.Ui.Controllers;
using AxGrid;
using AxGrid.FSM;

namespace Assets.Scripts.App.States
{
	[State(AppStateNames.Init)]
	public class InitState : FSMState
	{
		[Enter]
		private void EnterThis()
		{
			var mainWindowController = UiProvider.GetController<MainWindowController>();
			if (!mainWindowController.IsShow)
				mainWindowController.Show();
			_ = Settings.GlobalModel.Set(GlobalModelKeyNames.StartButtonInteractable, false);
			_ = Settings.GlobalModel.Set(GlobalModelKeyNames.StopButtonInteractable, false);
		}

		[One(0.01f)]
		private void ChangeState()
		{
			Parent.Change(AppStateNames.Idle);
		}
	}
}
