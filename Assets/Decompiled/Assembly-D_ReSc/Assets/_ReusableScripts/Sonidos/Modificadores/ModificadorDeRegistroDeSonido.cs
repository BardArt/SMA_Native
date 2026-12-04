using UnityEngine;

namespace Assets._ReusableScripts.Sonidos.Modificadores
{
	[RequireComponent(typeof(ReproductorDeSonidos))]
	public abstract class ModificadorDeRegistroDeSonido : CustomUpdatedMonobehaviourBase
	{
		[Range(0f, 1f)]
		public float volomenModificadorGeneral = 1f;

		[Range(0f, 1f)]
		public float pitchModificadorGeneral = 1f;

		private ReproductorDeSonidos m_reproductor;

		public ReproductorDeSonidos reproductor => m_reproductor;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_reproductor = GetComponent<ReproductorDeSonidos>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_reproductor.registrandoPedido += onRegistrandoPedido;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_reproductor != null)
			{
				m_reproductor.registrandoPedido -= onRegistrandoPedido;
			}
		}

		private void onRegistrandoPedido(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
			OnRegistrandoPedido(ref pedido, ref abortarArg, sender);
			pedido.mods.volumen *= volomenModificadorGeneral;
			pedido.mods.pitch *= pitchModificadorGeneral;
		}

		protected abstract void OnRegistrandoPedido(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender);

		public static float Lerp(float valueToMin, float valueToMax, float min, float max, float outPower, float currentValue)
		{
			float x = Mathf.InverseLerp(valueToMin, valueToMax, currentValue);
			x = x.OutPow(outPower);
			return Mathf.Lerp(min, max, x);
		}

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
