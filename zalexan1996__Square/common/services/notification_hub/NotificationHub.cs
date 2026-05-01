using Godot;
using System;
using System.Collections;

public enum NotificationChannel
{
	UI,
	Sound,
	FX,
	Command
}

public partial class NotificationHub : IService
{
    public void Dispose()
    {
        throw new NotImplementedException();
    }
}