using Assets.Scripts.Ui.Controllers.Base;
using Assets.Scripts.Ui.Controllers.Factorys;
using UnityEngine;

namespace Assets.Scripts.Ui
{
	public class UiProvider
	{
		public static RectTransform windowParent;
		private static WindowControllerFactory _controllerFactory;

		public UiProvider()
		{
			_controllerFactory = new WindowControllerFactory();
		}

		public static T GetController<T>() where T : IWindowController
		{
			return _controllerFactory.Get<T>();
		}
	}
}
