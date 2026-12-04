using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques.Modificadores
{
	[RequireComponent(typeof(IReproductorDeSonidoDeToques))]
	public abstract class ModificadorDeTouchingSound : CustomUpdatedMonobehaviourBase
	{
		private IReproductorDeSonidoDeToques m_Registrandor;

		[Range(0f, 1f)]
		public float volomenModificadorGeneral = 1f;

		[Range(0f, 1f)]
		public float pitchModificadorGeneral = 1f;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Registrandor = GetComponent<IReproductorDeSonidoDeToques>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Registrandor.registrandoToque += onRegistrando;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_Registrandor != null)
			{
				m_Registrandor.registrandoToque -= onRegistrando;
			}
		}

		private void onRegistrando(EstimuloTactil toque, SonidoProductor other, ref SonidoMods mods, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			OnRegistrando(toque, other, ref mods, ref abortarArg, sender);
			mods.volumen *= volomenModificadorGeneral;
			mods.pitch *= pitchModificadorGeneral;
		}

		protected abstract void OnRegistrando(EstimuloTactil toque, SonidoProductor other, ref SonidoMods mods, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender);

		public static float LerpAlMedio(float valueToMin, float valueToMedio, float valueToMax, float min, float medio, float max, float outPower, float inPower, float currentValue)
		{
			float x = MathfExtension.InverseLerpConMedio(valueToMin, valueToMedio, valueToMax, currentValue);
			x = x.OutPow(outPower);
			x = x.InPow(inPower);
			return MathfExtension.LerpConMedio(min, medio, max, x);
		}

		public static float Lerp(float valueToMin, float valueToMax, float min, float max, float outPower, float inPower, float currentValue)
		{
			float x = Mathf.InverseLerp(valueToMin, valueToMax, currentValue);
			x = x.OutPow(outPower);
			x = x.InPow(inPower);
			return Mathf.Lerp(min, max, x);
		}
	}
}
