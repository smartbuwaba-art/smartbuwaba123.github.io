using System;
using System.Diagnostics;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SmartBuwabaJarvis {
 public partial class MainWindow : Window {
  private SpeechRecognitionEngine recognizer;
  private readonly SpeechSynthesizer speaker = new SpeechSynthesizer();
  private bool listening;

  public MainWindow() {
   InitializeComponent();
   CommandBox.Text = "";
   CommandBox.Focus();
   speaker.Rate = 0;
   AddMessage("Jarvis", "Ndakonzeka. Try: open Notepad, open Calculator, open File Explorer, or open browser.");
  }

  private void AddMessage(string who, string message) {
   var panel = new Border { Background = who == "You" ? new SolidColorBrush(Color.FromRgb(19,55,77)) : new SolidColorBrush(Color.FromRgb(20,38,58)), CornerRadius = new CornerRadius(11), Padding = new Thickness(12), Margin = new Thickness(0,0,0,9) };
   var stack = new StackPanel();
   stack.Children.Add(new TextBlock { Text = who.ToUpperInvariant(), Foreground = who == "You" ? Brushes.Gold : new SolidColorBrush(Color.FromRgb(55,200,255)), FontSize = 10, FontWeight = FontWeights.Bold, Margin = new Thickness(0,0,0,5) });
   stack.Children.Add(new TextBlock { Text = message, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap });
   panel.Child = stack; ChatPanel.Children.Add(panel);
  }

  private void Reply(string message, bool speak = true) {
   AddMessage("Jarvis", message);
   if (speak) { try { speaker.SpeakAsyncCancelAll(); speaker.SpeakAsync(message); } catch { } }
  }

  private void RunCommand(string raw) {
   if (String.IsNullOrWhiteSpace(raw)) return;
   AddMessage("You", raw);
   string c = raw.Trim().ToLowerInvariant();
   if (c.Contains("notepad") || c.Contains("tsegula notepad")) { Launch("notepad.exe", "Notepad"); return; }
   if (c.Contains("calculator") || c.Contains("calc") || c.Contains("tsegula calculator")) { Launch("calc.exe", "Calculator"); return; }
   if (c.Contains("file explorer") || c.Contains("explorer") || c.Contains("mafoda")) { Launch("explorer.exe", "File Explorer"); return; }
   if (c.Contains("browser") || c.Contains("chrome") || c.Contains("internet")) { Launch("https://www.google.com", "Browser"); return; }
   if (c == "help" || c.Contains("what can you do") || c.Contains("thandize")) {
    Reply("I can open Notepad, Calculator, File Explorer and your browser. More PC controls will be added in safe stages."); return;
   }
   if (c.Contains("stop listening")) { StopListening(); Reply("Voice listening stopped."); return; }
   Reply("Sindinamvetse lamulo limenelo. Type or say 'help' to see available commands.");
  }

  private void Launch(string target, string label) {
   try { Process.Start(new ProcessStartInfo { FileName = target, UseShellExecute = true }); Reply(label + " opened."); }
   catch (Exception ex) { Reply("I could not open " + label + ". " + ex.Message); }
  }

  private void Send_Click(object sender, RoutedEventArgs e) { SubmitText(); }
  private void CommandBox_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) { SubmitText(); e.Handled = true; } }
  private void SubmitText() { string value = CommandBox.Text; CommandBox.Clear(); RunCommand(value); }
  private void Notepad_Click(object sender, RoutedEventArgs e) { RunCommand("open notepad"); }
  private void Calculator_Click(object sender, RoutedEventArgs e) { RunCommand("open calculator"); }
  private void Explorer_Click(object sender, RoutedEventArgs e) { RunCommand("open file explorer"); }
  private void Browser_Click(object sender, RoutedEventArgs e) { RunCommand("open browser"); }

  private void Voice_Click(object sender, RoutedEventArgs e) {
   if (listening) { StopListening(); return; }
   try {
    recognizer = new SpeechRecognitionEngine();
    var choices = new Choices("open notepad", "open calculator", "open file explorer", "open browser", "open chrome", "help", "stop listening", "tsegula notepad", "tsegula calculator", "tsegula mafoda");
    var grammar = new Grammar(new GrammarBuilder(choices));
    recognizer.LoadGrammar(grammar);
    recognizer.SetInputToDefaultAudioDevice();
    recognizer.SpeechRecognized += (s, args) => Dispatcher.Invoke(() => RunCommand(args.Result.Text));
    recognizer.RecognizeCompleted += (s, args) => Dispatcher.Invoke(() => { if (listening) StopListening(); });
    recognizer.RecognizeAsync(RecognizeMode.Multiple);
    listening = true; VoiceButton.Content = "■ Stop listening"; StatusText.Text = "● LISTENING";
    Reply("I’m listening. Say an available command.", false);
   } catch (Exception ex) {
    StopListening();
    Reply("Voice setup failed. Check that a microphone and a Windows speech recognition language are available. " + ex.Message, false);
   }
  }

  private void StopListening() {
   listening = false;
   try { if (recognizer != null) { recognizer.RecognizeAsyncCancel(); recognizer.Dispose(); recognizer = null; } } catch { }
   VoiceButton.Content = "🎙 Start listening"; StatusText.Text = "● READY";
  }

  protected override void OnClosed(EventArgs e) { StopListening(); speaker.Dispose(); base.OnClosed(e); }
 }
}