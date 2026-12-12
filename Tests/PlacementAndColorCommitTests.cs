using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WaveWheels;

internal static class PlacementAndColorCommitTests
{
    private static void Assert(bool value,string message){if(!value)throw new Exception(message);}
    private static void Flush()
    {
        var frame = new System.Windows.Threading.DispatcherFrame();
        System.Windows.Threading.Dispatcher.CurrentDispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() => frame.Continue = false));
        System.Windows.Threading.Dispatcher.PushFrame(frame);
    }
    internal static void Run(string directory)
    {
        var saved=new ConfigurationPlacement("saved-monitor",120,80,1100,760,96,true);
        var work=new Rect(-2560,0,2560,1440);var fit=saved.Fit(work,96);
        Assert(fit==new Rect(-2440,80,1100,760),"Window restoration must retain monitor-relative location and size.");
        var scaled=saved.Fit(new Rect(1920,0,3840,2160),144);Assert(scaled.Width==1650&&scaled.Height==1140&&scaled.X==2100&&scaled.Y==120,"Window placement must scale with display DPI without choosing a different display.");
        var small=saved.Fit(new Rect(0,0,800,600),144);Assert(small.Left>=0&&small.Top>=0&&small.Right<=800&&small.Bottom<=600,"Changed resolutions must keep the restored window reachable.");
        Assert(!(saved with{X=double.NaN}).Valid&&!(saved with{Width=-1}).Valid,"Invalid saved geometry must not be used.");
        var store=new SettingsStore(Path.Combine(directory,"placement-and-color"));store.Save(new Preferences{MonitorId="saved-overlay-monitor",ScreenEdge="Right",PositionPercent=31,EdgeDistance=46,WheelSpacing=12});
        var model=new MainViewModel(store,true);model.RememberConfigurationPlacement(saved);model.Save();
        var read=store.Load();Assert(read.ConfigurationPlacement==saved&&read.MonitorId=="saved-overlay-monitor"&&read.ScreenEdge=="Right"&&read.PositionPercent==31&&read.EdgeDistance==46&&read.WheelSpacing==12,"Saving configuration window placement must not reset wheel placement or monitor preferences.");
        model.Update(new MixerSnapshot(true,"Fixture","Wave Link 3",Array.Empty<Channel>(),Array.Empty<Mix>()));
        var window=new SettingsWindow(model);var box=(TextBox)window.FindName("ColorBox");box.DataContext=model; Flush();
        var palette = (System.Windows.Controls.Primitives.UniformGrid)((Grid)((FrameworkElement)box.Parent).Parent).Children[0];
        ((Button)palette.Children[1]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Flush();
        Assert(model.EditorWheel!.Color == "#DA5DAD" && box.Text == "#DA5DAD", "Preset color must update the wheel and custom hex field.");
        box.SetCurrentValue(TextBox.TextProperty, "#12");
        Assert(model.EditorWheel.Color == "#DA5DAD", "Incomplete hex must preserve the current color.");
        box.SetCurrentValue(TextBox.TextProperty, "#123456");
        Assert(model.EditorWheel.Color == "#123456", "Valid wheel hex must apply immediately.");
        foreach (var name in new[] { "NormalColor", "MutedColor", "MutedButtonColor" })
        {
            var property = typeof(EffectSettings).GetProperty(name)!;
            var field = (TextBox)window.FindName(name + "Box");
            field.DataContext = model;
            field.SetCurrentValue(TextBox.TextProperty, "#654321");
            Assert((string)property.GetValue(model.Effects)! == "#654321", "Valid effect colors must apply immediately.");
        }
        model.Dispose();
        Console.WriteLine("PASS: saved configuration geometry/DPI/work-area recovery, independent wheel placement persistence, immediate preset and hex colors, with invalid input ignored.");
    }
}
