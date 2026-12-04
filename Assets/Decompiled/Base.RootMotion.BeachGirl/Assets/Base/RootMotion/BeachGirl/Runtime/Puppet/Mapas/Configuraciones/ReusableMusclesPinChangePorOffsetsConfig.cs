using Assets.Base.RootMotion.BeachGirl.Runtime.Puppet.Clases.Configuraciones;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Puppet.Mapas.Configuraciones
{
	[CreateAssetMenu(fileName = "MusclePinChangePorOffsetsConfig", menuName = "CuChiCuChi/Configuraciones/ConfiguracionDeMusculosPinChangePorOffsets")]
	public class ReusableMusclesPinChangePorOffsetsConfig : ScriptableObject
	{
		public MusclescConfigPinChangeSegunDistanceOffsets configs = new MusclescConfigPinChangeSegunDistanceOffsets();
	}
}
