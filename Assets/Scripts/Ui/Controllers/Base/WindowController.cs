using Assets.Scripts.Ui.Presenters.Base;
using Assets.Scripts.Ui.Presenters.Factorys;
using UnityEngine;

namespace Assets.Scripts.Ui.Controllers.Base
{
	public abstract class WindowController<TPresenter> : IWindowController
	where TPresenter : IWindowPresenter
	{
		private TPresenter _presenter;
		protected WindowPresenterFactory _factory;
		protected TPresenter Presenter
		{
			get
			{
				if (_presenter == null)
				{
					_presenter = (TPresenter) _factory.GetInstance(typeof(TPresenter), null);
					SetDisable();
				}
				return _presenter;
			}
		}
		public bool IsShow { get; private set; }

		public WindowPresenterFactory PresenterFactory { set => _factory = value; }

		public void SetFactory(WindowPresenterFactory factory)
		{
			_factory = factory;
		}

		public void Show()
		{
			if (IsShow) return;
			var component = (Presenter as Component);
			component.gameObject.SetActive(true);
			(component.transform as RectTransform).SetAsLastSibling();
			IsShow = true;
		}

		public void Hide()
		{
			if (!IsShow) return;
			IsShow = false;
			SetDisable();
		}

		private void SetDisable()
		{
			var component = (Presenter as Component);
			component.gameObject.SetActive(false);
			(component.transform as RectTransform).SetAsFirstSibling();
		}
	}
}
