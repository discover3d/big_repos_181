using System;
using System.Collections.Generic;
using Godot;

public class SaveFile
{
    public IDictionary<int, int> ScoreMap { get; set; }

    public string Serialize() => System.Text.Json.JsonSerializer.Serialize(this);
    public static SaveFile Deserialize(string json)
        => System.Text.Json.JsonSerializer.Deserialize<SaveFile>(json);
}

public partial class PersistenceService : Node, IService
{
    private int _currentSlot;
    private ScoreService _scoreService;

    public override void _Ready()
    {
        _scoreService = AutoLoad.ServiceContainer.GetService<ScoreService>();
    }
    
    public SaveFile BuildSaveFile() =>
        new SaveFile()
        {
            ScoreMap = _scoreService.GetScoreMap()
        };

    public void Delete(int slot)
    {
        var dir = DirAccess.Open("user://");
        if (dir is not null)
        {
            dir.Remove(GetSaveFileName(slot));
        }
    }

    protected void Save(int slot)
    {
        var saveFile = FileAccess.Open(GetSaveFilePath(slot), FileAccess.ModeFlags.Write);

        var json = BuildSaveFile()
            .Serialize();

        saveFile.StoreLine(json);
        saveFile.Close();
    }

    public void Save()
    {
        Save(_currentSlot);
    }

    public void Load(int slot)
    {
        _currentSlot = slot;
        var saveFile = Peek(slot);

        _scoreService.Load(saveFile?.ScoreMap ?? null);
    }

    public SaveFile Peek(int slot)
    {
        if (!SlotExists(slot))
        {
            return null;
        }

        var saveFile = FileAccess.Open(GetSaveFilePath(slot), FileAccess.ModeFlags.Read);
        try
        {
            var deserialized = SaveFile.Deserialize(saveFile.GetLine());
            return deserialized;
        }
        catch (Exception)
        {

        }
        finally
        {
            saveFile.Close();
        }

        return null;
    }

    public string GetSaveFilePath(int slot) => $"user://{GetSaveFileName(slot)}";
    public string GetSaveFileName(int slot) => $"save{slot}.save";
    public bool SlotExists(int slot) => FileAccess.FileExists(GetSaveFilePath(slot));

}