using DroneFigures.Parts;
using DroneFigures.Parts.ComponentsContainer;

namespace DroneFigures.PlayerLogic.Components
{
	public interface IPlayerBodyTypeController : IGettableComponent
	{
		void SetActiveBodyType(BodyType type);
	}
}