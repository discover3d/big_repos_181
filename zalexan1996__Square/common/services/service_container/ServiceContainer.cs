using Godot;
using System;
using System.Collections.Generic;

public class ServiceNotRegisteredException : Exception
{
	public ServiceNotRegisteredException(Type attemptedServiceType)
	: base($"Attempted to get unregistered service: {attemptedServiceType.Name}")
	{
		AttemptedServiceType = attemptedServiceType;
	}

	public string AttemptedServiceName => AttemptedServiceType.Name;
	public Type AttemptedServiceType {get; set;}
}

public partial class ServiceContainer : IServiceContainer
{
	protected readonly IDictionary<Type, IService> _services = new Dictionary<Type, IService>();
	
	public ICollection<Type> RegisteredServices => _services.Keys;
	
	public bool HasService<TService>() where TService : IService
		=> _services.ContainsKey(typeof(TService));

	public void Register<TService>(TService service) where TService : IService
	{
		Unregister<TService>();
		_services[typeof(TService)] = service;
	}

	public void Unregister<TService>() where TService : IService
	{
		if (HasService<TService>())
		{
			_services[typeof(TService)].Dispose();
			_services[typeof(TService)] = null;
		}
	}

	public TService GetService<TService>() where TService : IService
	{
		if (!HasService<TService>())
		{
			throw new ServiceNotRegisteredException(typeof(TService));
		}

		return (TService)_services[typeof(TService)];
	}
	public IService GetService(Type type)
	{
		if (!_services.ContainsKey(type))
		{
			throw new ServiceNotRegisteredException(type);
		}

		return _services[type];
	}

	public new void Dispose()
	{
		foreach (var kvp in _services)
		{
			kvp.Value.Dispose();
		}

		_services.Clear();
	}
}
