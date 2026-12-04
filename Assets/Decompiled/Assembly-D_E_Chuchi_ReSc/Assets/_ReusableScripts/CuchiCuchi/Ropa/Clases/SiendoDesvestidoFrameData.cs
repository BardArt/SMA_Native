using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa.Clases
{
	[Serializable]
	public struct SiendoDesvestidoFrameData
	{
		public RopaCubre partesExpuestasEnAccion;

		public RopaCubre partesExpuestas;

		public bool flagToFail;

		public bool parcial;

		public bool soloUnaVez;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_puntoLocalDePiezaDesdeRoot;

		[ReadOnlyUI]
		[SerializeField]
		private Character m_por;

		[ReadOnlyUI]
		[SerializeField]
		private string m_piezaID;

		public Character por => m_por;

		public string piezaID => m_piezaID;

		public Vector3 puntoLocalDePiezaDesdeRoot => m_puntoLocalDePiezaDesdeRoot;

		public SiendoDesvestidoFrameData(Character porCharacter, string PiezaID, Character own, PiezaDeRopaBase pieza, bool esParcial, bool SoloUnaVez)
		{
			if (own == null)
			{
				throw new ArgumentNullException("own", "own null reference.");
			}
			if (pieza.skinnedMeshRenderer == null)
			{
				throw new ArgumentNullException("pieza.skinnedMeshRenderer", "pieza.skinnedMeshRenderer null reference.");
			}
			if (porCharacter == null)
			{
				throw new ArgumentNullException("porCharacter", "porCharacter null reference.");
			}
			if (string.IsNullOrWhiteSpace(PiezaID))
			{
				throw new InvalidOperationException();
			}
			m_por = porCharacter;
			m_piezaID = PiezaID;
			m_puntoLocalDePiezaDesdeRoot = own.rootBoneTransform.InverseTransformPoint(pieza.skinnedMeshRenderer.bounds.center);
			flagToFail = false;
			partesExpuestas = RopaCubre.None;
			partesExpuestasEnAccion = RopaCubre.None;
			parcial = esParcial;
			soloUnaVez = SoloUnaVez;
		}

		public SiendoDesvestidoFrameData(Character porCharacter, string PiezaID, Character own, PiezaDeRopaBase pieza, RopaCubre PartesExpuestasEnAccion, bool esParcial, bool SoloUnaVez)
			: this(porCharacter, PiezaID, own, pieza, esParcial, SoloUnaVez)
		{
			partesExpuestasEnAccion = PartesExpuestasEnAccion;
		}

		public static bool TryObtenerCharacter(UnityEngine.Object por, out Character result)
		{
			Character character = por as Character;
			if (character != null)
			{
				result = character;
				return true;
			}
			result = por.GetComponentEnRoot<Character>();
			if (result != null)
			{
				return true;
			}
			Debug.LogWarning(por.GetType().Name + " no es compatible para añadir a EstimuledBy", por);
			result = null;
			return false;
		}
	}
}
