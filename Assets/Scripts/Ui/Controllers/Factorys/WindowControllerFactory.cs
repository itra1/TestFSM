using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Ui.Controllers.Base;
using Assets.Scripts.Ui.Presenters.Factorys;

namespace Assets.Scripts.Ui.Controllers.Factorys
{
	public class WindowControllerFactory
	{
		private List<IWindowController> _instancesList = new();
		public WindowControllerFactory()
		{
			ReadControllers();
		}

		private void ReadControllers()
		{
			var presenterFactory = new WindowPresenterFactory();

			_instancesList.Clear();

			Type parentType = typeof(IWindowController);

			var childTypes = AppDomain.CurrentDomain.GetAssemblies()
					.SelectMany(s => s.GetTypes())
					.Where(type => typeof(IWindowController).IsAssignableFrom(type) && !type.IsAbstract);

			foreach (var item in childTypes)
			{
				var elem = Activator.CreateInstance(item) as IWindowController;
				elem.SetFactory(presenterFactory);
				_instancesList.Add(elem);
			}
		}

		public TType Get<TType>() where TType : IWindowController
		{
			var inst = _instancesList.Find(x => x is TType);
			return (TType) inst;
		}
	}
}
