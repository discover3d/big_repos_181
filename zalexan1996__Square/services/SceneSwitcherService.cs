using System.Collections.Generic;
using Godot;

public partial class SceneSwitcherService : Node, IService
{
    public class SceneSwitcherDefaultParams
    {
        public int Mode { get; set; }
    }
    object _params;

    public void ChangeScene<TParams>(PackedScene nextScene, TParams parameters) where TParams : class
    {
        _params = parameters;
        GetTree().ChangeSceneToPacked(nextScene);
    }

    public TParams GetParams<TParams>() where TParams : class
    {
        return _params as TParams;
    }
    
    public void Dispose()
    {
    }
}