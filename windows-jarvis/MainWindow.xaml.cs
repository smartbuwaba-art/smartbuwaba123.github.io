using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SmartBuwabaJarvis {
 public partial class MainWindow : Window {
  private const string AiEndpoint = "https://smart-buwaba-ai-theta.vercel.app/api/chat";
  private SpeechRecognitionEngine recognizer;
  private readonly SpeechSynthesizer speaker = new SpeechSynthesizer();
  private readonly List<Dictionary<string,string>> history = new List<Dictionary<string,string>>();
  private bool listening;
  private readonly JavaScriptSerializer json = new JavaScriptSerializer();

  [DllImport("user32.dll")] private static extern bool LockWorkStation();
  [DllImport("user32.dll")] private static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
  private const uint KeyUp = 0x0002;
  private const byte VkLWin = 0x5B, VkShift = 0x10, VkD = 0x44, VkS = 0x53, VkF5 = 0x74;
  private const byte VkVolumeMute = 0xAD, VkVolumeDown = 0xAE, VkVolumeUp = 0xAF;
  private const byte VkMediaNext = 0xB0, VkMediaPrevious = 0xB1, VkMediaPlayPause = 0xB3;

  public MainWindow() {
   InitializeComponent();
   speaker.Rate = 0;
   CommandBox.Focus();
   AiStatusText.Text = "AI LINK • CHECKING WHEN USED";
   AddMessage("JARVIS", "Moni! Ndakonzeka. Lembani kapena dinani START VOICE. Nditha kucheza nanu ndi AI, kutsegula mapulogalamu ndi ma folder, kusintha volume, kuwongolera media, kujambula screenshot, ndi kutsegula masetting ambiri a Windows. Nenani HELP kuti muone malamulo.");
  }

  private void AddMessage(string who, string message) {
   var panel = new Border {
    Background = who == "YOU" ? new SolidColorBrush(Color.FromRgb(13,48,69)) : new SolidColorBrush(Color.FromRgb(16,36,58)),
    BorderBrush = new SolidColorBrush(Color.FromRgb(28,69,96)), BorderThickness = new Thickness(1),
    CornerRadius = new CornerRadius(11), Padding = new Thickness(13), Margin = new Thickness(0,0,0,10)
   };
   var stack = new StackPanel();
   stack.Children.Add(new TextBlock { Text = who, Foreground = who == "YOU" ? new SolidColorBrush(Color.FromRgb(232,189,105)) : new SolidColorBrush(Color.FromRgb(67,217,255)), FontSize = 10, FontWeight = FontWeights.Bold, Margin = new Thickness(0,0,0,6) });
   stack.Children.Add(new TextBlock { Text = message, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, FontSize = 13, LineHeight = 20 });
   panel.Child = stack; ChatPanel.Children.Add(panel);
  }

  private void SetStatus(string value, bool online) {
   StatusText.Text = "● " + value;
   StatusText.Foreground = online ? new SolidColorBrush(Color.FromRgb(107,231,176)) : new SolidColorBrush(Color.FromRgb(232,189,105));
  }

  private void Speak(string text) {
   try {
    if (String.IsNullOrWhiteSpace(text)) return;
    speaker.SpeakAsyncCancelAll();
    speaker.SpeakAsync(text.Length > 700 ? text.Substring(0,700) : text);
   } catch { }
  }

  private void Reply(string message, bool speak = true) {
   AddMessage("JARVIS", message);
   if (speak) Speak(message);
  }

  private async void ProcessInput(string raw) {
   if (String.IsNullOrWhiteSpace(raw)) return;
   AddMessage("YOU", raw);
   string c = raw.Trim().ToLowerInvariant();

   // Common Windows programs
   if (Has(c, "open notepad", "tsegula notepad", "notepad")) { Launch("notepad.exe", "Notepad"); return; }
   if (Has(c, "open calculator", "calculator", "calc", "tsegula calculator")) { Launch("calc.exe", "Calculator"); return; }
   if (Has(c, "open file explorer", "file explorer", "open explorer", "mafoda")) { Launch("explorer.exe", "File Explorer"); return; }
   if (Has(c, "open browser", "open chrome", "open internet", "browser", "chrome")) { Launch("https://www.google.com", "Browser"); return; }
   if (Has(c, "open paint", "microsoft paint", "paint")) { Launch("mspaint.exe", "Paint"); return; }
   if (Has(c, "open task manager", "task manager")) { Launch("taskmgr.exe", "Task Manager"); return; }
   if (Has(c, "open word", "microsoft word")) { Launch("winword.exe", "Microsoft Word"); return; }
   if (Has(c, "open excel", "microsoft excel")) { Launch("excel.exe", "Microsoft Excel"); return; }
   if (Has(c, "open powerpoint", "microsoft powerpoint")) { Launch("powerpnt.exe", "Microsoft PowerPoint"); return; }
   if (Has(c, "open control panel", "control panel")) { Launch("control.exe", "Control Panel"); return; }
   if (Has(c, "open system information", "system information", "system info")) { Launch("msinfo32.exe", "System Information"); return; }
   if (Has(c, "open resource monitor", "resource monitor")) { Launch("resmon.exe", "Resource Monitor"); return; }
   if (Has(c, "open on screen keyboard", "on screen keyboard")) { Launch("osk.exe", "On-Screen Keyboard"); return; }
   if (Has(c, "open magnifier", "magnifier")) { Launch("magnify.exe", "Magnifier"); return; }
   if (Has(c, "open downloads", "downloads")) { OpenFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"), "Downloads"); return; }
   if (Has(c, "open documents", "my documents", "documents")) { OpenFolder(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Documents"); return; }
   if (Has(c, "open pictures", "my pictures", "pictures")) { OpenFolder(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "Pictures"); return; }
   if (Has(c, "open music", "my music", "music folder")) { OpenFolder(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), "Music"); return; }
   if (Has(c, "open videos", "my videos", "videos folder")) { OpenFolder(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "Videos"); return; }
   if (Has(c, "open desktop folder", "desktop folder")) { OpenFolder(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Desktop folder"); return; }
   if (Has(c, "open recycle bin", "recycle bin")) { Launch("shell:RecycleBinFolder", "Recycle Bin"); return; }
   if (Has(c, "open this pc", "my computer", "this pc")) { Launch("shell:MyComputerFolder", "This PC"); return; }

   // Windows settings pages
   if (Has(c, "open settings", "windows settings", "settings")) { Launch("ms-settings:", "Windows Settings"); return; }
   if (Has(c, "open wifi settings", "wifi settings", "open network settings", "network settings")) { Launch("ms-settings:network-wifi", "Wi-Fi and Network Settings"); return; }
   if (Has(c, "open bluetooth", "bluetooth settings")) { Launch("ms-settings:bluetooth", "Bluetooth Settings"); return; }
   if (Has(c, "open display settings", "display settings", "brightness settings")) { Launch("ms-settings:display", "Display Settings"); return; }
   if (Has(c, "open sound settings", "sound settings", "audio settings")) { Launch("ms-settings:sound", "Sound Settings"); return; }
   if (Has(c, "open personalization", "personalization settings", "wallpaper settings")) { Launch("ms-settings:personalization", "Personalization Settings"); return; }
   if (Has(c, "open apps settings", "installed apps", "apps and features")) { Launch("ms-settings:appsfeatures", "Apps and Features"); return; }
   if (Has(c, "open startup apps", "startup apps")) { Launch("ms-settings:startupapps", "Startup Apps Settings"); return; }
   if (Has(c, "open windows update", "windows update")) { Launch("ms-settings:windowsupdate", "Windows Update"); return; }
   if (Has(c, "open privacy settings", "privacy settings")) { Launch("ms-settings:privacy", "Privacy Settings"); return; }
   if (Has(c, "open storage settings", "storage settings")) { Launch("ms-settings:storagesense", "Storage Settings"); return; }
   if (Has(c, "open power settings", "power settings", "sleep settings")) { Launch("ms-settings:powersleep", "Power and Sleep Settings"); return; }
   if (Has(c, "open date and time", "date and time settings")) { Launch("ms-settings:dateandtime", "Date and Time Settings"); return; }
   if (Has(c, "open language settings", "language settings")) { Launch("ms-settings:regionlanguage", "Language Settings"); return; }
   if (Has(c, "open accessibility", "accessibility settings")) { Launch("ms-settings:easeofaccess", "Accessibility Settings"); return; }
   if (Has(c, "about this pc", "about pc", "pc information")) { Launch("ms-settings:about", "About This PC"); return; }
   if (Has(c, "network connections", "open network connections")) { Launch("ncpa.cpl", "Network Connections"); return; }
   if (Has(c, "sound control panel", "audio devices")) { Launch("mmsys.cpl", "Sound Control Panel"); return; }

   // Volume and media controls use dedicated multimedia keys; no shell commands are run.
   if (Has(c, "volume up", "increase volume", "onjezera volume", "kweza volume")) { Press(VkVolumeUp); Reply("Volume increased."); return; }
   if (Has(c, "volume down", "decrease volume", "chepetsa volume", "tsitsa volume")) { Press(VkVolumeDown); Reply("Volume decreased."); return; }
   if (Has(c, "mute volume", "mute sound", "turn sound off", "zimitsa mawu")) { Press(VkVolumeMute); Reply("Mute button toggled."); return; }
   if (Has(c, "unmute", "turn sound on", "yatsa mawu")) { Press(VkVolumeMute); Reply("Mute button toggled. Check the speaker icon if sound remains muted."); return; }
   if (Has(c, "play pause", "pause music", "resume music", "play music")) { Press(VkMediaPlayPause); Reply("Media play/pause toggled."); return; }
   if (Has(c, "next song", "next track")) { Press(VkMediaNext); Reply("Next track."); return; }
   if (Has(c, "previous song", "previous track")) { Press(VkMediaPrevious); Reply("Previous track."); return; }

   // Desktop shortcuts and accessibility
   if (Has(c, "show desktop", "minimize all windows", "onetsani desktop")) { WinCombo(VkD); Reply("Desktop is now visible."); return; }
   if (Has(c, "open start menu", "start menu")) { Press(VkLWin); Reply("Start menu opened."); return; }
   if (Has(c, "open search", "windows search", "search pc")) { WinCombo(VkS); Reply("Windows Search opened. Type what you want to find."); return; }
   if (Has(c, "take screenshot", "screen shot", "screenshot", "capture screen")) { ScreenshotShortcut(); Reply("Screenshot tool opened. Select the area of the screen you want to capture."); return; }
   if (Has(c, "refresh window", "refresh screen", "refresh")) { Press(VkF5); Reply("Refresh key sent."); return; }
   if (Has(c, "lock computer", "lock pc", "lock my pc", "lock windows")) { Reply("Locking Windows now."); LockWorkStation(); return; }
   if (Has(c, "stop listening")) { StopListening(); Reply("Voice listening stopped."); return; }
   if (Has(c, "open youtube")) { Launch("https://www.youtube.com", "YouTube"); return; }
   if (Has(c, "open gmail")) { Launch("https://mail.google.com", "Gmail"); return; }
   if (Has(c, "open facebook")) { Launch("https://www.facebook.com", "Facebook"); return; }

   if (Has(c, "help", "what can you do", "commands")) {
    Reply("Malamulo anga: open Notepad, Calculator, File Explorer, Browser, Paint, Task Manager, Word, Excel, PowerPoint, Control Panel, System Information, Resource Monitor, Downloads, Documents, Pictures, Music, Videos, Desktop folder, This PC, kapena Recycle Bin. Tsegulani Wi-Fi, Bluetooth, Display, Sound, Privacy, Storage, Power, Windows Update, Language kapena Startup settings. Nenani volume up/down, mute, play pause, next song, previous song, take screenshot, open search, show desktop, lock PC, kapena open YouTube/Gmail/Facebook. Mawu ena aliwonse ndingayankhe pogwiritsa ntchito AI. Sindiyendetsa malamulo aliwonse a terminal kapena kufufuta/kusintha zinthu zofunika popanda chitetezo.");
    return;
   }

   await AskAi(raw);
  }

  private bool Has(string value, params string[] terms) {
   foreach (string term in terms) if (value.Contains(term)) return true;
   return false;
  }

  private static void Press(byte key) {
   keybd_event(key, 0, 0, UIntPtr.Zero);
   keybd_event(key, 0, KeyUp, UIntPtr.Zero);
  }

  private static void WinCombo(byte key) {
   keybd_event(VkLWin, 0, 0, UIntPtr.Zero);
   Press(key);
   keybd_event(VkLWin, 0, KeyUp, UIntPtr.Zero);
  }

  private static void ScreenshotShortcut() {
   keybd_event(VkLWin, 0, 0, UIntPtr.Zero);
   keybd_event(VkShift, 0, 0, UIntPtr.Zero);
   Press(VkS);
   keybd_event(VkShift, 0, KeyUp, UIntPtr.Zero);
   keybd_event(VkLWin, 0, KeyUp, UIntPtr.Zero);
  }

  private void OpenFolder(string path, string label) {
   if (String.IsNullOrWhiteSpace(path) || !Directory.Exists(path)) { Reply(label + " folder sinapezeke pa PC iyi."); return; }
   Launch(path, label);
  }

  private void Launch(string target, string label) {
   try {
    Process.Start(new ProcessStartInfo { FileName = target, UseShellExecute = true });
    Reply(label + " opened.");
   } catch (Exception ex) { Reply("Sindingathe kutsegula " + label + ". Onetsetsani kuti pulogalamuyo ilipo. " + ex.Message); }
  }

  private async Task AskAi(string message) {
   SetStatus("AI THINKING", false);
   AiStatusText.Text = "AI LINK • CONNECTING";
   try {
    string answer = await Task.Run(() => SendToAi(message));
    history.Add(new Dictionary<string,string> { { "role", "user" }, { "content", message } });
    history.Add(new Dictionary<string,string> { { "role", "assistant" }, { "content", answer } });
    while (history.Count > 12) history.RemoveAt(0);
    Reply(answer);
    SetStatus("AI CONNECTED", true);
    AiStatusText.Text = "AI LINK • ONLINE";
   } catch (Exception ex) {
    Reply("Pepani, sindinalumikizane ndi AI server pano. Yang'anani internet kapena AI backend. " + ex.Message, false);
    SetStatus("AI OFFLINE", false);
    AiStatusText.Text = "AI LINK • OFFLINE";
   }
  }

  private string SendToAi(string message) {
   var payload = new Dictionary<string,object>();
   payload["message"] = message;
   payload["history"] = history;
   byte[] bytes = Encoding.UTF8.GetBytes(json.Serialize(payload));
   var request = (HttpWebRequest)WebRequest.Create(AiEndpoint);
   request.Method = "POST";
   request.ContentType = "application/json; charset=utf-8";
   request.Accept = "application/json";
   request.Timeout = 45000;
   request.ReadWriteTimeout = 45000;
   try {
    using (Stream stream = request.GetRequestStream()) stream.Write(bytes,0,bytes.Length);
    using (var response = (HttpWebResponse)request.GetResponse())
    using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8)) {
     string body = reader.ReadToEnd();
     var data = json.Deserialize<Dictionary<string,object>>(body);
     if (data != null && data.ContainsKey("reply") && data["reply"] != null)
      return Convert.ToString(data["reply"]);
     string detail = data != null && data.ContainsKey("detail") ? Convert.ToString(data["detail"]) :
                     data != null && data.ContainsKey("error") ? Convert.ToString(data["error"]) : "Server sinabweze yankho.";
     throw new Exception(detail);
    }
   } catch (WebException ex) {
    string detail = ex.Message;
    try {
     if (ex.Response != null) using (var reader = new StreamReader(ex.Response.GetResponseStream(), Encoding.UTF8)) {
      string body = reader.ReadToEnd();
      var data = json.Deserialize<Dictionary<string,object>>(body);
      if (data != null) {
       if (data.ContainsKey("detail")) detail = Convert.ToString(data["detail"]);
       else if (data.ContainsKey("error")) detail = Convert.ToString(data["error"]);
      }
     }
    } catch { }
    throw new Exception("AI server: " + detail, ex);
   }
  }

  private void SubmitText() {
   string value = CommandBox.Text;
   CommandBox.Clear();
   ProcessInput(value);
  }
  private void Send_Click(object sender, RoutedEventArgs e) { SubmitText(); }
  private void CommandBox_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) { SubmitText(); e.Handled = true; } }
  private void Notepad_Click(object sender, RoutedEventArgs e) { ProcessInput("open notepad"); }
  private void Calculator_Click(object sender, RoutedEventArgs e) { ProcessInput("open calculator"); }
  private void Explorer_Click(object sender, RoutedEventArgs e) { ProcessInput("open file explorer"); }
  private void Browser_Click(object sender, RoutedEventArgs e) { ProcessInput("open browser"); }
  private void Settings_Click(object sender, RoutedEventArgs e) { ProcessInput("open settings"); }

  private void Voice_Click(object sender, RoutedEventArgs e) {
   if (listening) { StopListening(); return; }
   try {
    recognizer = new SpeechRecognitionEngine();
    recognizer.LoadGrammar(new DictationGrammar());
    recognizer.SetInputToDefaultAudioDevice();
    recognizer.SpeechRecognized += (s, args) => {
     if (args.Result.Confidence >= 0.55) Dispatcher.BeginInvoke(new Action(() => ProcessInput(args.Result.Text)));
    };
    recognizer.SpeechRecognitionRejected += (s,args) => { };
    recognizer.RecognizeAsync(RecognizeMode.Multiple);
    listening = true;
    VoiceButton.Content = "■   STOP LISTENING";
    StatusText.Text = "● MICROPHONE ACTIVE";
    StatusText.Foreground = new SolidColorBrush(Color.FromRgb(53,216,255));
    Reply("Ndikumvetsera. Lankhulani momveka bwino.", false);
   } catch (Exception ex) {
    StopListening();
    Reply("Voice sinayambe. Onetsetsani kuti microphone yalumikizidwa ndipo Windows speech recognition language yaikidwa. " + ex.Message, false);
   }
  }

  private void StopListening() {
   listening = false;
   try { if (recognizer != null) { recognizer.RecognizeAsyncCancel(); recognizer.Dispose(); recognizer = null; } } catch { }
   if (VoiceButton != null) VoiceButton.Content = "🎙   START VOICE";
   if (StatusText != null) SetStatus("SYSTEM READY", true);
  }

  protected override void OnClosed(EventArgs e) {
   StopListening();
   try { speaker.SpeakAsyncCancelAll(); speaker.Dispose(); } catch { }
   base.OnClosed(e);
  }
 }
}