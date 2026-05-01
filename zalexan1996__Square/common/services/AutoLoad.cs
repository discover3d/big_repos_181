using Godot;

public partial class AutoLoad : Node
{
	protected static AutoLoad instance = null;
	private readonly IServiceContainer _serviceContainer;

	[Export]
	public PackedScene MasterAudioServiceScene {get; set;}
	public AutoLoad()
	{
		_serviceContainer = new ServiceContainer();
		_serviceContainer.Register(new LevelService());
		_serviceContainer.Register(new PersistenceService());
		_serviceContainer.Register(new SceneSwitcherService());
		_serviceContainer.Register(new ScoreService());
	}
	public override void _Ready()
	{
		_serviceContainer.Register(MasterAudioServiceScene.Instantiate<MasterAudioService>());
		instance = this;
		AddServicesToTree();
	}

	private void AddServicesToTree()
	{
		foreach (var serviceType in _serviceContainer.RegisteredServices)
		{
			var serviceInstance = _serviceContainer.GetService(serviceType) as Node;

			if (serviceInstance is null || GetChildren().Contains(serviceInstance))
			{
				continue;
			}
			
			AddChild(serviceInstance);
		}
	}

	public static IServiceContainer ServiceContainer => instance._serviceContainer;
}
