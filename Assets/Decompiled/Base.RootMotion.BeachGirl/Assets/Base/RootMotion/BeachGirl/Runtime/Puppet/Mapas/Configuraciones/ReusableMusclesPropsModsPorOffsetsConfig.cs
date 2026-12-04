using Assets.Base.RootMotion.BeachGirl.Runtime.Puppet.Clases.Configuraciones;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Puppet.Mapas.Configuraciones
{
	[CreateAssetMenu(fileName = "MusclePropsModsPorOffsetsConfig", menuName = "CuChiCuChi/Configuraciones/ConfiguracionDeMusculosPropsModsPorOffsets")]
	public class ReusableMusclesPropsModsPorOffsetsConfig : ScriptableObject
	{
		public MusclesConfigPropModsSegunRotationOffsets configs = new MusclesConfigPropModsSegunRotationOffsets();
	}
}
