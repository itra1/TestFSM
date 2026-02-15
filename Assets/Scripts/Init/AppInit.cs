using Assets.Scripts.App.Base;
using Assets.Scripts.App.States;
using Assets.Scripts.Ui;
using AxGrid;
using AxGrid.Base;
using AxGrid.FSM;
using UnityEngine;

namespace Assets.Scripts.Init
{
	public class AppInit : MonoBehaviourExtBind
	{
		[SerializeField] private RectTransform _windowParent;
		private UiProvider _uiProvider;

		[OnStart]
		private void StartThis()
		{
			_uiProvider = new UiProvider();
			UiProvider.windowParent = _windowParent;

			Settings.Fsm = new FSM();
			Settings.Fsm.Add(new InitState());
			Settings.Fsm.Add(new IdleState());
			Settings.Fsm.Add(new RotateState());

			Settings.Fsm.Start(AppStateNames.Init);
		}

		[OnUpdate]
		private void UpdateThis()
		{
			Settings.Fsm.Update(Time.deltaTime);
		}
	}
}
