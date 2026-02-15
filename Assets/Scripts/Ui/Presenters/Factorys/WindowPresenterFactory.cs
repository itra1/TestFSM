using System;
using System.Collections.Generic;
using Assets.Scripts.Ui.Presenters.Base;
using UnityEngine;

namespace Assets.Scripts.Ui.Presenters.Factorys
{
	public class WindowPresenterFactory
	{
		private List<IWindowPresenter> _presenterPrefabs = new();
		private const string _resourcesPath = "Prefabs/Ui";
		public WindowPresenterFactory()
		{
			LoadResources();
		}

		private void LoadResources()
		{
			var windows = Resources.LoadAll<GameObject>(_resourcesPath);

			for (int i = 0; i < windows.Length; i++)
			{
				_presenterPrefabs.Add(windows[i].GetComponent<IWindowPresenter>());
			}
		}

		public IWindowPresenter GetInstance(Type typeName, Transform parent = null)
		{
			if (parent == null) parent = UiProvider.windowParent;

			IWindowPresenter prefab = _presenterPrefabs.Find(x => x.GetType() == typeName);

			GameObject instance = MonoBehaviour.Instantiate((prefab as Component).gameObject, parent);
			return instance.GetComponent<IWindowPresenter>();
		}
	}
}
