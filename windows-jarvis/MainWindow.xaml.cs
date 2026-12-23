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
  private const byte VkLWin = 0x5B, VkD = 0x44;

  public MainWindow() {
   InitializeComponent();
   speaker.Rate = 0;
   CommandBox.Focus();
   AiStatusText.Text = "AI LINK • CHECKING WHEN USED";
   AddMessage("JARVIS", "Moni! Ndakonzeka. Lembani kapena dinani START VOICE. Mutha kundifunsa mafunso kapena kunena kuti open Notepad, Calculator, File Explorer, Browser, Paint, Task Manager, kapena Settings.");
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

   if (Has(c, "open notepad", "tsegula notepad", "notepad")) { Launch("notepad.exe", "Notepad"); return; }
   if (Has(c, "open calculator", "calculator", "calc", "tsegula calculator")) { Launch("calc.exe", "Calculator"); return; }
   if (Has(c, "open file explorer", "file explorer", "open explorer", "mafoda")) { Launch("explorer.exe", "File Explorer"); return; }
   if (Has(c, "open browser", "open chrome", "open internet", "browser", "chrome")) { Launch("https://www.google.com", "Browser"); return; }
   if (Has(c, "open settings", "windows settings", "settings")) { Launch("ms-settings:", "Windows Settings"); return; }
   if (Has(c, "open paint", "microsoft paint", "paint")) { Launch("mspaint.exe", "Paint"); return; }
   if (Has(c, "open task manager", "task manager")) { Launch("taskmgr.exe", "Task Manager"); return; }
   if (Has(c, "open downloads", "downloads")) { Launch(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"), "Downloads folder"); return; }
   if (Has(c, "show desktop", "minimize all windows")) { keybd_event(VkLWin,0,0,UIntPtr.Zero); keybd_event(VkD,0,0,UIntPtr.Zero); keybd_event(VkD,0,KeyUp,UIntPtr.Zero); keybd_event(VkLWin,0,KeyUp,UIntPtr.Zero); Reply("Desktop is now visible."); return; }
   if (Has(c, "lock computer", "lock pc", "lock my pc")) { Reply("Locking Windows now."); LockWorkStation(); return; }
   if (Has(c, "stop listening")) { StopListening(); Reply("Voice listening stopped."); return; }
   if (Has(c, "help", "what can you do", "commands")) {
    Reply("Nditha kucheza nanu pogwiritsa ntchito AI, kutsegula Notepad, Calculator, File Explorer, Browser, Settings, Paint, Task Manager, ndi Downloads. Ndingasonyezenso desktop kapena kutseka PC yanu. Zochita zoopsa kapena zosintha mafayilo sizichitika popanda chilolezo."); return;
   }

   await AskAi(raw);
  }

  private bool Has(string value, params string[] terms) {
   foreach (string term in terms) if (value.Contains(term)) return true;
   return false;
  }

  private void Launch(string target, string label) {
   try {
    Process.Start(new ProcessStartInfo { FileName = target, UseShellExecute = true });
    Reply(label + " opened.");
   } catch (Exception ex) { Reply("Sindingathe kutsegula " + label + ". " + ex.Message); }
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
    Reply("Pepani bro, sindinalumikizane ndi AI server pano. Yang'anani internet kapena Vercel backend. " + ex.Message, false);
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
   request.Timeout = 35000;
   request.ReadWriteTimeout = 35000;
   using (Stream stream = request.GetRequestStream()) stream.Write(bytes,0,bytes.Length);
   using (var response = (HttpWebResponse)request.GetResponse())
   using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8)) {
    var data = json.Deserialize<Dictionary<string,object>>(reader.ReadToEnd());
    if (data != null && data.ContainsKey("reply")) return Convert.ToString(data["reply"]);
    throw new Exception("AI server sinabweze yankho.");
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