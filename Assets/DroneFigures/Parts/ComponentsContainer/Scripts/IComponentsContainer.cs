namespace DroneFigures.Parts.ComponentsContainer
{
    public interface IComponentsContainer
    {
        T GetGettableComponent<T>() where T : IGettableComponent;
    }
}