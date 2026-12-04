using System;
using UnityEngine;

namespace Assets._ReusableScripts.Respiracion
{
	[CreateAssetMenu(fileName = "RespiracionConfigMap", menuName = "Objetos/Respiracion/RespiracionConfigMap")]
	public class RespiracionConfigMap : ScriptableObject
	{
		[Serializable]
		public class Smooth
		{
			public bool usar = true;

			[Range(0f, 1f)]
			public float distacia = 0.25f;

			public float powerIn = 1f;

			public float powerOut = 1f;

			public void Lerp(Smooth a, Smooth b, float t)
			{
				distacia = Mathf.Lerp(a.distacia, b.distacia, t);
				powerIn = Mathf.Lerp(a.powerIn, b.powerIn, t);
				powerOut = Mathf.Lerp(a.powerOut, b.powerOut, t);
			}

			public void Copy(Smooth other)
			{
				distacia = other.distacia;
				powerIn = other.powerIn;
				powerOut = other.powerOut;
			}
		}

		[Header("Velocidades")]
		public float velovidadMaximaLlenado = 1.75f;

		public float velovidadMaximaVaciado = 1.75f;

		[Header("Reposos")]
		public float reposoTimeDespuesDeIn = 0.05f;

		public float reposoTimeDespuesDeOut = 0.5f;

		[Header("Smooths")]
		public Smooth smoothInLlenado = new Smooth
		{
			distacia = 0.25f,
			powerOut = 1.5f
		};

		public Smooth smoothOutLlenado = new Smooth
		{
			distacia = 0.6f,
			powerOut = 1.5f
		};

		public Smooth smoothInVaciado = new Smooth
		{
			distacia = 0.2f,
			powerOut = 1.5f
		};

		public Smooth smoothOutVaciado = new Smooth
		{
			distacia = 0.8f,
			powerOut = 1.5f
		};

		public void Copy(RespiracionConfigMap other)
		{
			velovidadMaximaLlenado = other.velovidadMaximaLlenado;
			velovidadMaximaVaciado = other.velovidadMaximaVaciado;
			reposoTimeDespuesDeIn = other.reposoTimeDespuesDeIn;
			reposoTimeDespuesDeOut = other.reposoTimeDespuesDeOut;
			smoothInLlenado.Copy(other.smoothInLlenado);
			smoothOutLlenado.Copy(other.smoothOutLlenado);
			smoothInVaciado.Copy(other.smoothInVaciado);
			smoothOutVaciado.Copy(other.smoothOutVaciado);
		}

		public void Lerp(RespiracionConfigMap a, RespiracionConfigMap b, float t)
		{
			velovidadMaximaLlenado = Mathf.Lerp(a.velovidadMaximaLlenado, b.velovidadMaximaLlenado, t);
			velovidadMaximaVaciado = Mathf.Lerp(a.velovidadMaximaVaciado, b.velovidadMaximaVaciado, t);
			reposoTimeDespuesDeIn = Mathf.Lerp(a.reposoTimeDespuesDeIn, b.reposoTimeDespuesDeIn, t);
			reposoTimeDespuesDeOut = Mathf.Lerp(a.reposoTimeDespuesDeOut, b.reposoTimeDespuesDeOut, t);
			smoothInLlenado.Lerp(a.smoothInLlenado, b.smoothInLlenado, t);
			smoothOutLlenado.Lerp(a.smoothOutLlenado, b.smoothOutLlenado, t);
			smoothInVaciado.Lerp(a.smoothInVaciado, b.smoothInVaciado, t);
			smoothOutVaciado.Lerp(a.smoothOutVaciado, b.smoothOutVaciado, t);
		}
	}
}
