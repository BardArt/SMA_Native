using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime.Globales
{
	public class MaterialesFieldsNombres : Singleton<MaterialesFieldsNombres>
	{
		public enum Tipo
		{
			None,
			uber,
			hdrp
		}

		[SerializeField]
		private MapaDeMaterialFields m_uber;

		[SerializeField]
		private MapaDeMaterialFields m_hdrp;

		[Header("Define el tipo de materiales filds de TODO el proyecto")]
		public Tipo tipo;

		public MapaDeMaterialFields uber => m_uber;

		public MapaDeMaterialFields hdrp => m_hdrp;

		[Obsolete("", true)]
		public MapaDeMaterialFields Obtener(Tipo tipo)
		{
			return tipo switch
			{
				Tipo.None => throw new InvalidOperationException("No se especifico el tipo de materials fields"), 
				Tipo.uber => m_uber, 
				Tipo.hdrp => m_hdrp, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		public MapaDeMaterialFields Obtener()
		{
			return tipo switch
			{
				Tipo.None => throw new InvalidOperationException("No se especifico el tipo de materials fields"), 
				Tipo.uber => m_uber, 
				Tipo.hdrp => m_hdrp, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}
	}
}
