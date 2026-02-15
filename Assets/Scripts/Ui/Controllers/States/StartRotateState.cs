using Assets.Scripts.App.Base;
using Assets.Scripts.App.Carousel;
using Assets.Scripts.App.Carousel.Base;
using AxGrid.FSM;

namespace Assets.Scripts.Ui.Controllers.States
{

	[State(CarouselStateNames.StartRotate)]
	public class StartRotateState : FSMState
	{
		[Enter]
		private void EnterThis()
		{
			Carousel.Model?.EventManager.Invoke(GlobalModelKeyNames.Event, CarouselEventNames.Rotate);
		}
	}
}
