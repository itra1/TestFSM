using Assets.Scripts.App.Base;
using Assets.Scripts.App.Carousel.Base;
using Assets.Scripts.Ui.Controllers.States;
using AxGrid;
using AxGrid.Base;
using AxGrid.FSM;
using AxGrid.Model;
using AxGrid.Path;
using UnityEngine;

namespace Assets.Scripts.App.Carousel
{
	public class Carousel : MonoBehaviourExt
	{
		public const string CarouselStart = "CarouselStart";

		[SerializeField] private CarouselItem[] _items;
		[SerializeField] private CarouselParticles _particles;
		[SerializeField] private RectTransform _rectTransform;
		private bool _isRotate = false;
		private float _maxSpeed = 3000;
		private float _speed = 0;
		private float _offset = 500;

		public static FSM Fsm;
		public static DynamicModel Model;

		[OnStart]
		private void StartThis()
		{
			Model ??= new SimpleModel();
			Fsm = new FSM();
			Fsm.Add(new IdleState());
			Fsm.Add(new StartRotateState());
			Fsm.Add(new IdleRotateState());
			Fsm.Add(new StopRotateState());
			Fsm.Start(CarouselStateNames.Idle);

			_offset = _rectTransform.rect.width;
			_maxSpeed = _rectTransform.rect.width * 5;

			for (int i = 0; i < _items.Length; i++)
			{
				RectTransform itemRect = _items[i].transform as RectTransform;
				var anchor = itemRect.anchoredPosition;
				anchor.y = -_offset + (i * _offset);
				itemRect.anchoredPosition = anchor;
			}
		}

		[OnEnable]
		private void EnableThis()
		{
			Model ??= new SimpleModel();
			Model.EventManager.AddAction(GlobalModelKeyNames.Event, OnCarouselActiveChange);
		}

		[OnDisable]
		private void DisableThis()
		{
			Model.EventManager.RemoveAction(GlobalModelKeyNames.Event, OnCarouselActiveChange);
		}

		private void OnCarouselActiveChange(params object[] array)
		{
			var eventName = array[0].ToString();

			if (eventName == CarouselEventNames.Rotate)
			{
				SetStart();
			}
			if (eventName == CarouselEventNames.StopRotate)
			{
				SetStop();
			}
		}

		public void SetFsmState(string stateName)
		{
			Fsm.Change(stateName);
		}

		[OnUpdate]
		private void UpdateThis()
		{
			Fsm.Update(Time.deltaTime);

			if (!_isRotate) return;

			Rotate();
		}

		public void SetStart()
		{
			_isRotate = true;
			float timeAnimation = 1.5f;

			float timeBeforeChangeState = Mathf.Max(0, 3 - timeAnimation);

			_ = Path.EasingLinear(timeAnimation, 0, _maxSpeed, value =>
			{
				_speed = value;
			})
			.Wait(timeBeforeChangeState)
			.Action(() =>
			{
				Fsm.Change(CarouselStateNames.IdleRotate);
			});
		}

		private void SetStop()
		{
			float timeAnimation = 2f;
			_speed = _maxSpeed;
			_ = Path.EasingLinear(timeAnimation, _maxSpeed, 0, value =>
			{
				_speed = value;
			}).Action(() =>
			{
				CorrectPosition();
			});
		}

		private void CorrectPosition()
		{
			float targetDistance = float.MaxValue;

			for (int i = 0; i < _items.Length; i++)
			{

				RectTransform itemRect = _items[i].transform as RectTransform;
				if (Mathf.Abs(itemRect.anchoredPosition.y) < Mathf.Abs(targetDistance))
				{
					targetDistance = itemRect.anchoredPosition.y;
				}
			}

			float targetDistanceSign = Mathf.Sign(targetDistance);
			float targetDistanceAbs = Mathf.Abs(targetDistance);
			float beforeValue = 0;

			float timeAnimation = targetDistanceAbs / _rectTransform.rect.width;

			_ = Path.EasingCubicEaseIn(timeAnimation, 0, targetDistanceAbs, value =>
			{
				var deltaOffset = value - beforeValue;
				beforeValue = value;
				ItemsOffset(deltaOffset * -targetDistanceSign);
			}).Action(() =>
			{
				_particles.StartEmission(1.5f);
			})
			.Wait(1.5f)
			.Action(() =>
			{
				_isRotate = false;
				Settings.Fsm?.Change(AppStateNames.Idle);
				Fsm?.Change(CarouselStateNames.Idle);
			});
		}

		private void Rotate()
		{
			ItemsOffset(-_speed * Time.deltaTime);
		}

		private void ItemsOffset(float delta)
		{
			for (int i = 0; i < _items.Length; i++)
			{
				var item = _items[i];
				RectTransform itemRect = item.transform as RectTransform;
				Vector2 itemAnchor = itemRect.anchoredPosition;
				itemAnchor.y += delta;

				if (itemAnchor.y < -_offset)
				{
					itemAnchor.y = (_offset * 2) + (itemAnchor.y + _offset);
				}

				itemRect.anchoredPosition = itemAnchor;
			}
		}
	}
}
