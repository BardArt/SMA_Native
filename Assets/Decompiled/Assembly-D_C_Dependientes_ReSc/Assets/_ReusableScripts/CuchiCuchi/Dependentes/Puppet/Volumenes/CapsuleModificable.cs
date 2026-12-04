using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Volumenes
{
	[Serializable]
	public class CapsuleModificable
	{
		private CapsuleCollider m_collider;

		public ValorFlotante centerX = new ValorFlotante();

		public ValorFlotante centerY = new ValorFlotante();

		public ValorFlotante centerZ = new ValorFlotante();

		public ValorFlotante radius = new ValorFlotante();

		public ValorFlotante height = new ValorFlotante();

		public CapsuleModificable(CapsuleCollider collider)
		{
			if (collider == null)
			{
				throw new ArgumentNullException("collider", "collider null reference.");
			}
			m_collider = collider;
			Vector3 center = m_collider.center;
			centerX.@base = center.x;
			centerY.@base = center.y;
			centerZ.@base = center.z;
			radius.@base = collider.radius;
			height.@base = collider.height;
		}

		public void Fix()
		{
			m_collider.center = new Vector3(centerX.@base, centerY.@base, centerZ.@base);
			m_collider.radius = radius.@base;
			m_collider.height = height.@base;
		}

		public void Actualizar()
		{
			m_collider.radius = radius.valorMidifcado;
			m_collider.height = height.valorMidifcado;
			m_collider.center = new Vector3(centerX.valorMidifcado, centerY.valorMidifcado, centerZ.valorMidifcado);
		}
	}
}
