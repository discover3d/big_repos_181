using Godot;

public partial class PauseMenu : CanvasLayer
{
	[Signal]
	public delegate void RetryLevelEventHandler();
	[Signal]
	public delegate void CloseEventHandler();
	[Signal]
	public delegate void QuitGameEventHandler();

	private void onRetryPressed()
	{
		onClick();
		EmitSignal(nameof(RetryLevel));
	}
	private void onResumePressed()
	{
		onClick();
		EmitSignal(nameof(Close));
	}
	private void onQuitGamePressed()
	{
		onClick();
		EmitSignal(nameof(QuitGame));
	}
	
	private void onHover() =>
		AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayHover();
	private void onClick() =>
		AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayClick();
}
