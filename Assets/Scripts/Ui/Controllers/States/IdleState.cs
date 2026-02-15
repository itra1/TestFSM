using Assets.Scripts.App.Carousel.Base;
using AxGrid.FSM;
using AxGrid.Model;

namespace Assets.Scripts.Ui.Controllers.States
{
	[State(CarouselStateNames.Idle)]
	public class IdleState : FSMState
	{
		[Bind(CarouselEventNames.Start)]
		public void StartRotate()
		{
			Parent.Change(CarouselStateNames.StartRotate);
		}
	}
}
