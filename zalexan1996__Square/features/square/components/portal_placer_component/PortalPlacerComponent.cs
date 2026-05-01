using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class PortalPlacerComponent : Node2D
{
	[Export]
	public PackedScene PortalScene { get; set; }

	private IList<Portal> placedPortals = new List<Portal>();

	public void PlacePortal(Vector2 location)
	{
		if (placedPortals.Count() >= 2)
		{
			ClearPortals();
		}

		var newPortal = PortalScene.Instantiate<Portal>();
		newPortal.Position = location;
		var instantiatedLevel = AutoLoad.ServiceContainer.GetService<LevelService>().GetCurrentInstantiatedLevel();

		if (instantiatedLevel is null)
		{
			return;
		}

		instantiatedLevel.AddChild(newPortal);

		placedPortals.Add(newPortal);

		if (placedPortals.Count() == 2)
		{
			placedPortals[0].LinksTo = placedPortals[1];
			placedPortals[1].LinksTo = placedPortals[0];
		}
	}

	public void ClearPortals()
	{
		foreach (var portal in placedPortals)
		{
			portal.QueueFree();
		}
		
		placedPortals.Clear();
	}
}
