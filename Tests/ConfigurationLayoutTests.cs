using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using WaveWheels;

internal static class ConfigurationLayoutTests
{
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr SendMessageW(IntPtr hwnd, uint message, IntPtr kind, IntPtr dpi);

    internal static void Run(MainViewModel vm,SettingsWindow window,FrameworkElement root,string directory)
    {
        if(((Image)window.FindName("HeaderAppIcon")).Source==null||window.Icon==null)throw new Exception("Header and window must use the packaged application icon.");
        using var iconStream=Application.GetResourceStream(new Uri("pack://application:,,,/WaveWheels;component/Assets/WaveWheels.ico"))!.Stream;
        var iconFrames = new IconBitmapDecoder(iconStream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad).Frames;
        if (!iconFrames.Any(f => f.PixelWidth == 256 && f.PixelHeight == 256))
            throw new Exception("The packaged icon must include a 256×256 frame for docks and large shortcuts.");
        var handle = new System.Windows.Interop.WindowInteropHelper(window).EnsureHandle();
        foreach (var kind in new[] { 0, 1, 2 })
        {
            var icon = SendMessageW(handle, 0x007F, (IntPtr)kind, (IntPtr)96);
            var iconSize = icon == IntPtr.Zero ? 0 :
                System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(icon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions()).PixelWidth;
            if (iconSize != 256) throw new Exception($"Window icon query {kind} returned {iconSize} pixels.");
        }
        var oldSize=vm.WheelSizePercent;var oldName=vm.SelectedWheel!.Name;var oldAnimations=vm.AnimateWheels;
        vm.SelectedWheel.Name="A LONG AUDIO CHANNEL LABEL 12345";
        ((Button)window.FindName("WheelsNav")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var stage=(FrameworkElement)window.FindName("WheelPreviewStage");var viewport=(Viewbox)window.FindName("WheelPreviewViewport");var preview=(WheelControl)window.FindName("SelectedPreview");
        foreach(var width in new[]{1000,1160})foreach(var size in new[]{50,100,180})
        {
            vm.WheelSizePercent=size;
            root.Measure(new Size(width,740));root.Arrange(new Rect(0,0,width,740));root.UpdateLayout();
            var frame=new DispatcherFrame();Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background,new Action(()=>frame.Continue=false));Dispatcher.PushFrame(frame);root.UpdateLayout();
            var bounds=((FrameworkElement)viewport.Child).TransformToAncestor(stage).TransformBounds(new Rect(0,0,((FrameworkElement)viewport.Child).ActualWidth,216));
            if(bounds.Left<-.1||bounds.Top<-.1||bounds.Right>stage.ActualWidth+.1||bounds.Bottom>stage.ActualHeight+.1)throw new Exception($"Padded preview must fit at {width}px and {size}%: {bounds}, stage {stage.ActualWidth}x{stage.ActualHeight}.");
            preview.BeginAnimation(WheelControl.DisplayLevelProperty,null);preview.DisplayLevel=.72;preview.UpdateLayout();
            var bitmap=new RenderTargetBitmap(width,740,96,96,PixelFormats.Pbgra32);bitmap.Render(root);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));using var output=File.Create(Path.Combine(directory,$"preview-layout-{width}-{size}.png"));encoder.Save(output);
        }
        vm.AnimateWheels=false;vm.SelectedWheel.Level=.37;preview.AdjustInput(1,true,9000);
        if(Math.Abs(preview.DisplayLevel-preview.Wheel!.Level)>1e-7)throw new Exception("Disabling animations must update the volume arc immediately.");
        vm.SelectedWheel.Name=oldName;vm.WheelSizePercent=oldSize;vm.AnimateWheels=oldAnimations;
        root.Measure(new Size(1000,740));root.Arrange(new Rect(0,0,1000,740));root.UpdateLayout();
        Console.WriteLine("PASS: packaged icon, padded preview containment at minimum/normal widths and 50–180% sizes, long labels, and disabled animation behavior.");
    }
}
