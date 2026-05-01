using System;
using System.Collections.Generic;

public interface IServiceContainer : IService
{
	public ICollection<Type> RegisteredServices {get;}
	public bool HasService<TService>() where TService : IService;
	public void Register<TService>(TService service) where TService : IService;
	public void Unregister<TService>() where TService : IService;
	public TService GetService<TService>() where TService : IService;
	public IService GetService(Type type);
}