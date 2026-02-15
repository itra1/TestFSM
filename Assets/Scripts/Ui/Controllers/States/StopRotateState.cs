using Assets.Scripts.App.Base;
using Assets.Scripts.App.Carousel;
using Assets.Scripts.App.Carousel.Base;
using AxGrid;
using AxGrid.FSM;

namespace Assets.Scripts.Ui.Controllers.States
{
	[State(CarouselStateNames.StopRotate)]
	public class StopRotateState : FSMState
	{
		[Enter]
		private void EnterThis()
		{
			_ = Settings.GlobalModel.Set(GlobalModelKeyNames.StartButtonInteractable, false);
			_ = Settings.GlobalModel.Set(GlobalModelKeyNames.StopButtonInteractable, false);
			Carousel.Model?.EventManager.Invoke(GlobalModelKeyNames.Event, CarouselEventNames.StopRotate);
		}

	}
}
