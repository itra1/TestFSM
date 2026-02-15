using Assets.Scripts.App.Base;
using Assets.Scripts.App.Carousel.Base;
using Assets.Scripts.Ui.Controllers;
using AxGrid;
using AxGrid.FSM;
using AxGrid.Model;

namespace Assets.Scripts.App.States
{
	[State(AppStateNames.Rotate)]
	public class RotateState : FSMState
	{
		private MainWindowController _mainWindowController;
		[Enter]
		private void EnterThis()
		{
			_ = Settings.GlobalModel.Set(GlobalModelKeyNames.StartButtonInteractable, false);
			_ = Settings.GlobalModel.Set(GlobalModelKeyNames.StopButtonInteractable, false);
			Carousel.Carousel.Fsm?.Invoke(CarouselEventNames.Start);
		}

		[Bind("OnBtn")]
		public void OnBtn(string buttonName)
		{
			if (buttonName != "Stop") return;
			Carousel.Carousel.Fsm?.Invoke(CarouselEventNames.Stop);
		}
	}
}
