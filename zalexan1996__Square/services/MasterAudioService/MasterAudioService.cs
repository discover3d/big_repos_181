
using Godot;

public partial class MasterAudioService : Node, IService
{
	[Export]
	public AudioStreamPlayer AudioStreamPlayer { get; set; }

	[Export]
	public AudioStream HoverStream { get; set; }
	
	[Export]
	public AudioStream ClickStream { get; set; }

	public MasterAudioService()
	{
		AudioStreamPlayer = new();
		AddChild(AudioStreamPlayer);
	}

	public void PlayStream(AudioStream stream)
	{
		AudioStreamPlayer.Stop();
		AudioStreamPlayer.Stream = stream;
		AudioStreamPlayer.Play();
	}
	public void PlayHover()
	{
		PlayStream(HoverStream);
	}
	public void PlayClick()
	{
		PlayStream(ClickStream);
	}
}
