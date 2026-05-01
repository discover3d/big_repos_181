using Godot;

public partial class LoadGame : Control
{
    [Export]
    public Button Slot1Button { get; set; }
    
    [Export]
    public Button Slot2Button { get; set; }
    
    [Export]
    public Button Slot3Button { get; set; }

    [Signal]
    public delegate void LoadSlotEventHandler(int slot);

    [Signal]
    public delegate void BackEventHandler();

    private PersistenceService _persistenceService;
    public override void _Ready()
    {
        _persistenceService = AutoLoad.ServiceContainer.GetService<PersistenceService>();
        Reset();
    }

    public void Reset()
    {
        initSlot(1, Slot1Button);
        initSlot(2, Slot2Button);
        initSlot(3, Slot3Button);
    }

    private void initSlot(int slot, Button button)
    {
        var data = _persistenceService.Peek(slot);
        if (data is not null && button is not null)
        {
            button.Text = "LOAD";
        }
        else if (button is not null)
        {
            button.Text = "EMPTY";
        }
    }

    private void loadSlot(int slot)
    {
        EmitSignal(nameof(LoadSlot), slot);
    }

    private void deleteSlot(int slot)
    {
        _persistenceService.Delete(slot);
        Reset();
    }

    private void onSlot1Pressed()
    {
        onClick();
        loadSlot(1);
    }
    private void onSlot2Pressed()
    {
        onClick();
        loadSlot(2);
    }
    private void onSlot3Pressed()
    {
        onClick();
        loadSlot(3);
    }

    private void onBackPressed()
    {
        EmitSignal(nameof(Back));
    }

    private void onSlot1DeletePressed()
    {
        deleteSlot(1);
    }
    private void onSlot2DeletePressed()
    {
        deleteSlot(2);
    }
    private void onSlot3DeletePressed()
    {
        deleteSlot(3);
    }
    
    private void onHover() =>
        AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayHover();
    private void onClick() =>
        AutoLoad.ServiceContainer.GetService<MasterAudioService>().PlayClick();
}