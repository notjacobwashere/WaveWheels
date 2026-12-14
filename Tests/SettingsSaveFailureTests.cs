using System;
using System.IO;
using System.Text.Json.Nodes;
using WaveWheels;

internal static class SettingsSaveFailureTests
{
    internal static void Run()
    {
        InTempDirectory(BlockedCompatibilityTemp);
        InTempDirectory(BlockedCompatibilityDestination);
        InTempDirectory(BlockedPrimaryTemp);
    }

    private static void InTempDirectory(Action<string> test)
    {
        var directory = Directory.CreateTempSubdirectory("wavewheels-save-");
        try { test(directory.FullName); }
        finally { directory.Delete(recursive: true); }
    }

    private static void BlockedCompatibilityTemp(string directory)
    {
        var store = new SettingsStore(directory);
        store.Save(new Preferences());
        var compatibilityPath = Path.Combine(directory, "settings-compatibility.json");
        var previousBackup = File.ReadAllText(compatibilityPath);
        var blocker = compatibilityPath + ".tmp";
        Directory.CreateDirectory(blocker);

        var preferences = store.Load();
        preferences.Wheels[0].Name = "Saved with blocked backup";
        preferences.Wheels[0].RightClickAction = "Mute output";
        preferences.Wheels[0].RightClickOutput = "stream";
        store.Save(preferences);
        var saved = new SettingsStore(directory).Load();
        Assert(saved.Wheels[0].Name == preferences.Wheels[0].Name &&
            saved.Wheels[0].RightClickOutput == "stream",
            "A failed backup temp write must not block saving the current settings.");
        Assert(File.ReadAllText(compatibilityPath) == previousBackup,
            "A failed backup temp write must preserve the previous downgrade copy.");

        Directory.Delete(blocker);
        store.Save(saved);
        Assert(File.ReadAllText(compatibilityPath) == File.ReadAllText(store.FilePath),
            "A later successful save must refresh the downgrade copy.");

        var olderSettings = JsonNode.Parse(File.ReadAllText(store.FilePath))!.AsObject();
        var olderWheels = olderSettings["Profiles"]![0]!["Wheels"]!.AsArray();
        olderWheels.RemoveAt(1);
        var olderWheel = olderWheels[0]!.AsObject();
        olderWheel.Remove("RightClickAction");
        olderWheel.Remove("RightClickOutput");
        olderWheel["Name"] = "Edited after downgrade";
        File.WriteAllText(store.FilePath, olderSettings.ToJsonString());
        var recovered = new SettingsStore(directory).Load();
        Assert(recovered.Wheels.Count == olderWheels.Count &&
            recovered.Wheels[0].Name == "Edited after downgrade" &&
            recovered.Wheels[0].RightClickAction == "Mute output" &&
            recovered.Wheels[0].RightClickOutput == "stream",
            "After retrying the backup, downgrade recovery must restore missing fields without undoing edits or deletions.");
        Console.WriteLine("PASS: blocked backup temp write, retry, and subsequent downgrade recovery.");
    }

    private static void BlockedCompatibilityDestination(string directory)
    {
        Directory.CreateDirectory(Path.Combine(directory, "settings-compatibility.json"));
        var store = new SettingsStore(directory);
        var preferences = new Preferences { EdgeWidth = 11 };
        store.Save(preferences);
        Assert(new SettingsStore(directory).Load().EdgeWidth == 11,
            "A failed backup rename must not block a first save of the current settings.");
        Console.WriteLine("PASS: blocked backup rename does not prevent the first settings save.");
    }

    private static void BlockedPrimaryTemp(string directory)
    {
        var store = new SettingsStore(directory);
        store.Save(new Preferences { EdgeWidth = 10 });
        var compatibilityPath = Path.Combine(directory, "settings-compatibility.json");
        var previousSettings = File.ReadAllText(store.FilePath);
        var previousBackup = File.ReadAllText(compatibilityPath);
        Directory.CreateDirectory(store.FilePath + ".tmp");
        var failed = false;
        try { store.Save(new Preferences { EdgeWidth = 12 }); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { failed = true; }
        Assert(failed, "Save must report a failure if the current settings could not be written.");
        Assert(File.ReadAllText(store.FilePath) == previousSettings &&
            File.ReadAllText(compatibilityPath) == previousBackup,
            "A failed primary save must leave both previously saved files unchanged.");
        Console.WriteLine("PASS: primary write failure is reported and preserves both saved files.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
