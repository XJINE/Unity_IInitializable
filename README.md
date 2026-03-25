# Unity_IInitializable

IInitializable is a simple interface to implement initialize logic.

## Importing

You can use Package Manager or import it directly.

```
https://github.com/XJINE/Unity_IInitializable.git?path=Assets/Packages/IInitializable
```

## How to use

```csharp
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
```