public interface IInitializationState
{
    bool IsInitialized { get; }
}

public interface IInitializable : IInitializationState
{
    bool Initialize();
}

public interface IInitializable<in T> : IInitializationState
{
    bool Initialize(T parameter);
}