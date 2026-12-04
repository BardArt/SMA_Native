namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IJointSuavisable
	{
		JointDrivesAdmin.Modificador AñadirModificador(string id);

		JointDrivesAdmin.Modificador AñadirModificador(int id);

		void RemoverModificador(int id);

		JointDrivesAdmin.Modificador ObtenerModificador(int id);
	}
}
