using Assets.Scripts.App.Base;
using Assets.Scripts.App.Carousel.Base;
using AxGrid;
using AxGrid.Base;
using AxGrid.FSM;
using AxGrid.Model;

namespace Assets.Scripts.Ui.Controllers.States
{
	[State(CarouselStateNames.IdleRotate)]
	public class IdleRotateState : FSMState
	{
		[Enter]
		private void EnterThis()
		{
			_ = Settings.GlobalModel.Set(GlobalModelKeyNames.StartButtonInteractable, false);
			_ = Settings.GlobalModel.Set(GlobalModelKeyNames.StopButtonInteractable, true);
		}

		[Bind(CarouselEventNames.Stop)]
		public void StopRotate()
		{
			Parent.Change(CarouselStateNames.StopRotate);
		}

		[OnDestroy]
		private void ExitThis()
		{
		}
	}
}
