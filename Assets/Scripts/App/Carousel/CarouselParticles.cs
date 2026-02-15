using AxGrid.Base;
using AxGrid.Path;
using UnityEngine;

namespace Assets.Scripts.App.Carousel
{
	public class CarouselParticles : MonoBehaviourExt
	{
		[SerializeField] private ParticleSystem[] _particles;

		[OnAwake]
		private void AwakeThis()
		{
			DisableAllParticles();
		}

		private void DisableAllParticles()
		{
			for (int i = 0; i < _particles.Length; i++)
			{
				var particle = _particles[i];
				particle.Stop();
			}
		}

		public void StartEmission(float time)
		{
			for (int i = 0; i < _particles.Length; i++)
			{
				var particle = _particles[i];
				var emission = particle.emission;
				emission.rateOverTime = 45;
				particle.Play();
			}

			_ = Path
			.Wait(time * 0.5f)
			.EasingLinear(time * 0.5f, 45, 0, value =>
			{
				for (int i = 0; i < _particles.Length; i++)
				{
					var particle = _particles[i];
					var emission = particle.emission;
					emission.rateOverTime = value;
				}
			})
			.Action(() =>
			{
				for (int i = 0; i < _particles.Length; i++)
				{
					var particle = _particles[i];
					var emission = particle.emission;
					emission.rateOverTime = 45;
					particle.Stop();
				}
			});
		}
	}
}
