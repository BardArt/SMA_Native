using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[Serializable]
	public class PenisPartHit : ILimpiarPenisHit, IPoblarPenisHit
	{
		public bool isValid
		{
			get
			{
				if (hit.HasValue)
				{
					return penis != null;
				}
				return false;
			}
		}

		public PenisPart penisPart { get; private set; }

		public Penetrador penis => penisPart?.penis;

		public float profundidad { get; private set; }

		public float maxProfundidad { get; private set; }

		public Vector3 worldHitPosition { get; private set; }

		public Vector3 worldHitNormal { get; private set; }

		public RaycastHit? hit { get; private set; }

		internal PenisPartHit()
		{
		}

		void ILimpiarPenisHit.Limpiar()
		{
			penisPart = null;
			hit = null;
			profundidad = 0f;
			maxProfundidad = 0f;
		}

		bool IPoblarPenisHit.Poblar(RaycastHit hit, PenisPart parte, float largoAgujero)
		{
			this.hit = hit;
			penisPart = parte;
			float distance = hit.distance;
			maxProfundidad = largoAgujero;
			profundidad = largoAgujero - distance;
			if (profundidad < 0f)
			{
				profundidad = 0f;
			}
			worldHitPosition = hit.point;
			worldHitNormal = hit.normal;
			return profundidad > 0f;
		}
	}
}
