using Assets.Scripts.Ui.Presenters.Factorys;

namespace Assets.Scripts.Ui.Controllers.Base
{
	public interface IWindowController
	{
		void SetFactory(WindowPresenterFactory factory);
	}
}