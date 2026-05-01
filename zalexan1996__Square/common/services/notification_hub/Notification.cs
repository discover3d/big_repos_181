

public interface INotification
{}

public interface INotificationHandler
{
    public void Invoke<TNotification>(TNotification notification) where TNotification : INotification;
}