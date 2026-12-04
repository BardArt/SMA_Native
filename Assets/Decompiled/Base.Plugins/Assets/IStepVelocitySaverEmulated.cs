using System;
using UnityEngine;

namespace Assets
{
	public interface IStepVelocitySaverEmulated : IStepVelocitySaver
	{
		Vector3 velocidadEnDeltaTime { get; }

		[Obsolete("algunos objetos solo se mueven cada update y no cada fixed update, lo cual es propenso a generar errores", true)]
		Vector3 velocidadEnFixedDeltaTime { get; }

		Vector3 metrosPorSegundo { get; }
	}
}
