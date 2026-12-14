using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Nodes;
using System.Windows.Media;

namespace WaveWheels;

public abstract class Observable : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    protected bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value; Changed(name); return true;
    }
    public void Changed([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public sealed record OutputMuteIndicator(string Button,string Output,bool? Muted);

public sealed class Wheel : Observable
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    private string name = "New wheel", color = "#36BBD3", channelId = "", mixId = "";
    public string Name { get => name; set => Set(ref name, value ?? ""); }
    public string Color { get => color; set { if (Set(ref color, value ?? "")) Changed(nameof(Accent)); } }
    public string ChannelId { get => channelId; set => Set(ref channelId, value ?? ""); }
    public string MixId { get => mixId; set => Set(ref mixId, value ?? ""); }
    public static string[] ClickActions {get;}={"Mute channel","Mute output","Set volume","None"};
    private string leftClickAction="Mute channel",rightClickAction="None",leftClickOutput="",rightClickOutput="";
    private int leftClickVolume=50,rightClickVolume=50;
    private static string ValidAction(string? value)=>Array.IndexOf(ClickActions,value)>=0?value!:"None";
    public string LeftClickAction {get=>leftClickAction;set {if(Set(ref leftClickAction,ValidAction(value))){Changed(nameof(LeftUsesOutput));Changed(nameof(LeftUsesVolume));}}}
    public string RightClickAction {get=>rightClickAction;set {if(Set(ref rightClickAction,ValidAction(value))){Changed(nameof(RightUsesOutput));Changed(nameof(RightUsesVolume));}}}
    public string LeftClickOutput {get=>leftClickOutput;set=>Set(ref leftClickOutput,value??"");}
    public string RightClickOutput {get=>rightClickOutput;set=>Set(ref rightClickOutput,value??"");}
    public int LeftClickVolume {get=>leftClickVolume;set=>Set(ref leftClickVolume,Math.Clamp(value,0,100));}
    public int RightClickVolume {get=>rightClickVolume;set=>Set(ref rightClickVolume,Math.Clamp(value,0,100));}
    [JsonIgnore] public bool LeftUsesOutput=>LeftClickAction=="Mute output";
    [JsonIgnore] public bool RightUsesOutput=>RightClickAction=="Mute output";
    [JsonIgnore] public bool LeftUsesVolume=>LeftClickAction=="Set volume";
    [JsonIgnore] public bool RightUsesVolume=>RightClickAction=="Set volume";
    private OutputMuteIndicator[] outputMuteIndicators=Array.Empty<OutputMuteIndicator>();
    [JsonIgnore] public OutputMuteIndicator[] OutputMuteIndicators {get=>outputMuteIndicators;internal set=>Set(ref outputMuteIndicators,value);}
    public void ResetClicks(){LeftClickAction="Mute channel";RightClickAction="None";LeftClickOutput="";RightClickOutput="";LeftClickVolume=RightClickVolume=50;}
    private int maximumVolumePercent=100;
    public int MaximumVolumePercent { get=>maximumVolumePercent;set {if(Set(ref maximumVolumePercent,Math.Clamp(value,0,100)))Changed(nameof(MaximumVolumeLabel));} }
    [JsonIgnore] public string MaximumVolumeLabel=>MaximumVolumePercent+"% maximum";
    private double level;
    private bool muted, available;
    private string detail = "Choose a Wave Link channel";
    private int position;
    [JsonIgnore] public int Position { get => position; set { if (Set(ref position, value)) Changed(nameof(OrderLabel)); } }
    [JsonIgnore] public string OrderLabel => (Position + 1).ToString("00");
    [JsonIgnore] public double Level { get => level; set { if (Set(ref level, Math.Clamp(value, 0, 1))) Changed(nameof(VolumeLabel)); } }
    [JsonIgnore] public bool Muted { get => muted; set { if (Set(ref muted, value)) { Changed(nameof(MuteLabel)); Changed(nameof(VolumeLabel)); } } }
    [JsonIgnore] public bool Available { get => available; set { if (Set(ref available, value)) Changed(nameof(VolumeLabel)); } }
    [JsonIgnore] public string Detail { get => detail; set => Set(ref detail, value); }
    [JsonIgnore] public string VolumeLabel => Available ? $"{Math.Round(Level * 100):0}%{(Muted ? " · muted" : "")}" : "Unavailable";
    [JsonIgnore] public string MuteLabel => Muted ? "Unmute channel" : "Mute channel";
    [JsonIgnore] public Brush Accent
    {
        get { try { return new SolidColorBrush((Color)ColorConverter.ConvertFromString(Color)); } catch { return Brushes.DeepSkyBlue; } }
    }
}

public class WheelPresentation
{
    public bool ShowShiftMarkers { get; set; } = true;
    public bool ShowOutputMuteIndicators {get;set;}=true;
    public int WheelSizePercent { get; set; } = 100;
    public bool AnimateWheels { get; set; } = true;
    public EffectSettings Effects {get;set;}=new();
    public string ScreenEdge { get; set; } = "Left";
    public string MonitorId { get; set; } = "";
    public int PositionPercent { get; set; } = 50;
    public int WheelSpacing { get; set; }
    public int EdgeDistance { get; set; } = 32;
    internal void Normalize()
    {
        Effects ??= new();
        Effects.Normalize();
        WheelSizePercent = Math.Clamp(WheelSizePercent, 50, 180);
        if (ScreenEdge is not ("Left" or "Right" or "Top" or "Bottom")) ScreenEdge = "Left";
        MonitorId ??= "";
        PositionPercent = Math.Clamp(PositionPercent, 0, 100);
        WheelSpacing = Math.Clamp(WheelSpacing, 0, 36);
        EdgeDistance = Math.Clamp(EdgeDistance, 0, 200);
    }

    internal WheelPresentation Copy() => JsonSerializer.Deserialize<WheelPresentation>(
        JsonSerializer.SerializeToElement<WheelPresentation>(this))!;
}

public sealed class Preferences : WheelPresentation
{
    public int SchemaVersion { get; set; } = 1;
    public int EdgeWidth { get; set; } = 6;
    public int IdleMilliseconds { get; set; } = 1000;
    public int ScrollStepPercent { get; set; } = 1;
    public int ShiftStepPercent { get; set; } = 20;
    public bool UseMuteButton {get;set;}
    public bool ApplicationBlacklistEnabled {get;set;}=true;
    public List<string> BlacklistedApplications {get;set;}=new();
    public bool ScrollAccelerationEnabled { get; set; } = true;
    public bool AutomaticProfilesEnabled { get; set; }
    public string ManualProfileId { get; set; } = "";
    public int PortOverride { get; set; }
    public Wheel WindowsWheel {get;set;}=new(){Name="Windows Audio",Color="#63CEA4"};
    public string WaveLinkExecutable {get;set;}="";
    public bool CheckUpdatesAutomatically { get; set; } = true;
    public bool AutoInstallUpdates {get;set;}
    public bool UseWindowsAudio {get;set;}
    public ConfigurationPlacement? ConfigurationPlacement {get;set;}
    public string UpdateChannel { get; set; } = "Stable";
    public string LastNotifiedUpdate { get; set; } = "";
    public string ActiveProfileId { get; set; } = "";
    public List<WheelProfile> Profiles { get; set; } = new();
    public List<Wheel> Wheels { get; set; } = new() {
        new Wheel { Name = "Music", Color = "#36BBD3" },
        new Wheel { Name = "Game", Color = "#DA5DAD" },
        new Wheel { Name = "Voice", Color = "#A99AFF" }
    };
}

public sealed class WheelProfile : Observable
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    private string name="Default";
    public string Name { get=>name; set=>Set(ref name,string.IsNullOrWhiteSpace(value)?"Untitled":value); }
    private string applications="";
    public string Applications { get=>applications;set=>Set(ref applications,value??""); }
    public List<Wheel> Wheels { get; set; } = new();
    public bool UseCustomPresentation { get; set; }
    public WheelPresentation? Presentation { get; set; }
    internal void NormalizePresentation()
    {
        Presentation?.Normalize();
        if (Presentation == null) UseCustomPresentation = false;
    }
    public override string ToString()=>Name;
}

public sealed class SettingsStore
{
    private readonly string directory;
    private readonly JsonSerializerOptions options = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    public string? Warning { get; private set; }
    internal string? CompatibilitySaveWarning { get; private set; }
    public string FilePath => Path.Combine(directory, "settings.json");
    private string CompatibilityPath => Path.Combine(directory, "settings-compatibility.json");
    public SettingsStore(string directory) { this.directory = directory; }
    public Preferences Load()
    {
        try
        {
            var p = ReadPreferences();
            p.Wheels ??= new();
            p.WindowsWheel??=new(){Name="Windows Audio",Color="#63CEA4"};p.WaveLinkExecutable??="";
            p.Normalize();
            p.UpdateChannel=p.UpdateChannel=="Beta"?"Beta":"Stable";
            p.Wheels = p.Wheels.Where(w => w != null).Take(12).ToList();
            if (p.Wheels.Count == 0) p.Wheels.Add(new Wheel());
            var ids = new HashSet<string>();
            foreach (var w in p.Wheels) if (string.IsNullOrEmpty(w.Id) || !ids.Add(w.Id)) { w.Id = Guid.NewGuid().ToString("N"); ids.Add(w.Id); }
            p.Profiles ??= new();
            p.Profiles=p.Profiles.Where(x=>x!=null).Take(20).ToList();
            if(p.Profiles.Count==0)p.Profiles.Add(new WheelProfile { Wheels=p.Wheels });
            var profileIds=new HashSet<string>();
            foreach(var profile in p.Profiles)
            {
                if(string.IsNullOrEmpty(profile.Id)||!profileIds.Add(profile.Id)) { profile.Id=Guid.NewGuid().ToString("N");profileIds.Add(profile.Id); }
                profile.NormalizePresentation();
                profile.Wheels=(profile.Wheels??new()).Where(w=>w!=null).Take(12).ToList();
                if(profile.Wheels.Count==0)profile.Wheels.Add(new Wheel());
                var wheelIds=new HashSet<string>();
                foreach(var wheel in profile.Wheels)if(string.IsNullOrEmpty(wheel.Id)||!wheelIds.Add(wheel.Id)) { wheel.Id=Guid.NewGuid().ToString("N");wheelIds.Add(wheel.Id); }
            }
            var active=p.Profiles.FirstOrDefault(x=>x.Id==p.ActiveProfileId)??p.Profiles[0];
            p.ActiveProfileId=active.Id;p.Wheels=active.Wheels;
            p.EdgeWidth = Math.Clamp(p.EdgeWidth, 2, 32);
            p.IdleMilliseconds = Math.Clamp(p.IdleMilliseconds, 500, 5000);
            p.ScrollStepPercent=Math.Clamp(p.ScrollStepPercent,1,10);
            p.ShiftStepPercent=Math.Clamp(p.ShiftStepPercent,5,50);
            p.BlacklistedApplications=(p.BlacklistedApplications??new()).Select(ApplicationBlacklist.Normalize).Where(x=>x!=null).Select(x=>x!).Distinct(StringComparer.OrdinalIgnoreCase).Take(50).ToList();
            if(!p.Profiles.Any(x=>x.Id==p.ManualProfileId))p.ManualProfileId=active.Id;
            p.PortOverride = p.PortOverride is >= 1024 and <= 65535 ? p.PortOverride : 0;
            return p;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            // Keep an unreadable settings file as evidence instead of silently overwriting it.
            if (File.Exists(FilePath)) { try { File.Copy(FilePath, FilePath + ".recovery-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"), false); } catch { } }
            Warning = "Settings could not be read. A fresh layout is loaded; the original file has been preserved where possible.";
            return new();
        }
    }
    private Preferences ReadPreferences()
    {
        if (!File.Exists(FilePath)) return new();
        var nodeOptions = new JsonNodeOptions { PropertyNameCaseInsensitive = true };
        var current = JsonNode.Parse(File.ReadAllText(FilePath), nodeOptions);
        if (current is JsonObject settings && File.Exists(CompatibilityPath))
        {
            try
            {
                if (JsonNode.Parse(File.ReadAllText(CompatibilityPath), nodeOptions) is JsonObject backup)
                {
                    var hadProfiles = settings.ContainsKey("Profiles");
                    var legacyWheels = settings["Wheels"] as JsonArray;
                    RestoreMissingSettings(settings, backup);
                    if (!hadProfiles && legacyWheels != null && settings["Profiles"] is JsonArray restoredProfiles)
                    {
                        var activeProfile = restoredProfiles.OfType<JsonObject>().FirstOrDefault(profile =>
                            JsonNode.DeepEquals(profile["Id"], settings["ActiveProfileId"]));
                        if (activeProfile != null) activeProfile["Wheels"] = legacyWheels.DeepClone();
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                // An unreadable compatibility copy must not prevent loading the active settings.
            }
        }
        return current.Deserialize<Preferences>(options) ?? new();
    }

    private static void RestoreMissingSettings(JsonObject current, JsonObject backup)
    {
        foreach (var (key, saved) in backup)
        {
            if (!current.TryGetPropertyValue(key, out var value))
                current[key] = saved?.DeepClone();
            else if (value is JsonObject currentObject && saved is JsonObject savedObject)
                RestoreMissingSettings(currentObject, savedObject);
            else if ((key.Equals("Wheels", StringComparison.OrdinalIgnoreCase) ||
                      key.Equals("Profiles", StringComparison.OrdinalIgnoreCase)) &&
                     value is JsonArray currentItems && saved is JsonArray savedItems)
                RestoreMissingItems(currentItems, savedItems);
        }
    }

    private static void RestoreMissingItems(JsonArray current, JsonArray backup)
    {
        // Never restore removed rows or match by position after an older release reorders them.
        foreach (var item in current.OfType<JsonObject>())
        {
            if (item["Id"] is not JsonValue id || !id.TryGetValue<string>(out var key) || string.IsNullOrEmpty(key))
                continue;
            var saved = backup.OfType<JsonObject>().FirstOrDefault(candidate =>
                candidate["Id"] is JsonValue savedId && savedId.TryGetValue<string>(out var savedKey) && savedKey == key);
            if (saved != null) RestoreMissingSettings(item, saved);
        }
    }

    public void Save(Preferences preferences)
    {
        CompatibilitySaveWarning = null;
        Directory.CreateDirectory(directory);
        var json = JsonSerializer.Serialize(preferences, options);
        WriteAtomically(FilePath, json);
        // The downgrade copy is optional and must only reflect a successful primary save.
        try
        {
            WriteAtomically(CompatibilityPath, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            CompatibilitySaveWarning = ex.Message;
        }
    }

    private static void WriteAtomically(string path, string contents)
    {
        var temp = path + ".tmp";
        File.WriteAllText(temp, contents);
        File.Move(temp, path, true);
    }
}

public sealed record Mix(string Id, string Name);
public sealed record ChannelMix(string Id, double Level, bool Muted);
public sealed record Channel(string Id, string Name, double Level, bool Muted, bool Available, IReadOnlyList<ChannelMix> Mixes, bool HasOverallLevel = true);
public sealed record MixerSnapshot(bool Connected, string Status, string Protocol, IReadOnlyList<Channel> Channels, IReadOnlyList<Mix> Mixes);
public sealed record Choice(string Id, string Name) { public override string ToString() => Name; }
public readonly record struct Target(string ChannelId, string MixId);
