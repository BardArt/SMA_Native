using UnityEngine;

namespace Assets._ReusableScripts.Sonidos
{
	public interface ISonido
	{
		bool enabled { get; set; }

		bool invertido { get; set; }

		float weight { get; set; }

		bool startFormRandomTime { get; set; }

		float fadeInSpeed { get; set; }

		float fadeOutSpeed { get; set; }

		float volumen { get; set; }

		float pitch { get; set; }

		bool autoActualizandose { get; }

		Vector3 position { get; set; }

		void Actualizar(float volMod = 1f, float pitchMod = 1f);
	}
}
