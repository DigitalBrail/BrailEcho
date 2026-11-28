using System.Collections.ObjectModel;
using System.Net.Http;
using System.Speech.Synthesis;
using System.Speech.Recognition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BrailEcho.App.Models;
using BrailEcho.App.Services;

namespace BrailEcho.App;

public partial class MainWindow : Window
{
    private readonly SettingsStore _settingsStore = new();
    private readonly SecretStore _secretStore = new();
    private readonly CommandService _commands = new();
    private readonly WorkflowStore _workflowStore = new();
    private readonly ChatHistoryStore _chatHistoryStore = new();
    private readonly ConversationStore _conversationStore = new();
    private readonly ObservableCollection<ConversationSession> _conversations = [];
    private ConversationSession? _activeConversation;
    private readonly AutomationService _automationService;
    private readonly ObservableCollection<AutomationWorkflow> _workflows = [];
    private readonly ObservableCollection<WorkflowStep> _workflowSteps = [];
    private AutomationWorkflow? _editingWorkflow;
    private readonly HttpClient _httpClient = new() { Timeout = TimeSpan.FromSeconds(90) };
    private readonly SpeechSynthesizer _speech = new();
    private SpeechRecognitionEngine? _recognizer;
    private SpeechRecognitionEngine? _wakeRecognizer;
    private readonly ObservableCollection<ProviderProfile> _providers = [];
    private readonly List<ChatMessage> _history = [];
    private AppSettings _settings = new();
    private bool _sending;
    private bool _loadingSettings;
    private bool _shuttingDown;

    public MainWindow()
    {
        InitializeComponent();
        ProviderList.ItemsSource = _providers;
        ConversationList.ItemsSource = _conversations;
        WorkflowList.ItemsSource = _workflows;
        WorkflowStepsList.ItemsSource = _workflowSteps;
        _automationService = new AutomationService(_commands);
        Loaded += (_, _) => LoadSettings();
        Closed += (_, _) => { _shuttingDown = true; StopWakeWordMonitor(); StopListening(); _speech.Dispose(); _httpClient.Dispose(); };
    }

    private void LoadSettings()
    {
        _loadingSettings = true;
        _settings = _settingsStore.Load();
        foreach (var provider in _settings.Providers) _providers.Add(provider);
        foreach (var workflow in _workflowStore.Load()) _workflows.Add(workflow);
        foreach (var conversation in _conversationStore.Load()) _conversations.Add(conversation);
        if (_conversations.Count == 0)
        {
            var legacy = _chatHistoryStore.Load();
            _activeConversation = new ConversationSession { Title = legacy.Count == 0 ? "New conversation" : "Imported conversation", Messages = legacy };
            _conversations.Add(_activeConversation);
            _history.AddRange(legacy);
            SaveConversations();
        }
        else _activeConversation = _conversations.OrderByDescending(x => x.UpdatedAt).First();
        _history.Clear();
        _history.AddRange(_activeConversation.Messages);
        ConversationList.SelectedItem = _activeConversation;
        RenderCurrentConversation();
        SpeakResponsesCheck.IsChecked = _settings.SpeakResponses;
        PushToTalkCheck.IsChecked = _settings.PushToTalkEnabled;
        WakeWordCheck.IsChecked = _settings.WakeWordEnabled;
        _loadingSettings = false;
        RefreshProviderStatus();
        if (_providers.Count > 0) ProviderList.SelectedIndex = 0;
        MicrophoneButton.Content = _settings.PushToTalkEnabled ? "Hold to talk" : "Start listening";
        if (_settings.WakeWordEnabled) StartWakeWordMonitor();
    }

    private void SaveSettings() => _settingsStore.Save(_settings);

    private void SaveConversations()
    {
        if (_activeConversation is not null)
        {
            _activeConversation.Messages = _history.TakeLast(500).ToList();
            _activeConversation.UpdatedAt = DateTimeOffset.Now;
            if (_activeConversation.Title == "New conversation")
            {
                var first = _history.FirstOrDefault(m => m.Role == "user")?.Content;
                if (!string.IsNullOrWhiteSpace(first)) _activeConversation.Title = first.Length > 42 ? first[..42] + "…" : first;
            }
        }
        _conversationStore.Save(_conversations);
        ConversationList.Items.Refresh();
    }

    private void RenderCurrentConversation()
    {
        ChatMessages.Children.Clear();
        if (_history.Count == 0) AddChatBubble("BRAIL ECHO", "Hello! I'm ready. Configure an AI provider for cloud chat, or try a built-in local command.", false);
        foreach (var message in _history) AddChatBubble(message.Role == "user" ? "YOU" : "BRAIL ECHO", message.Content, message.Role == "user");
    }

    private void NewConversation_Click(object sender, RoutedEventArgs e)
    {
        if (_sending) return;
        SaveConversations();
        var conversation = new ConversationSession();
        _conversations.Insert(0, conversation);
        _activeConversation = conversation;
        _history.Clear();
        ConversationList.SelectedItem = conversation;
        SaveConversations();
        RenderCurrentConversation();
        PromptInput.Focus();
    }

    private void ConversationList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loadingSettings || ConversationList.SelectedItem is not ConversationSession selected || ReferenceEquals(selected, _activeConversation)) return;
        if (_sending) { ConversationList.SelectedItem = _activeConversation; return; }
        SaveConversations();
        _activeConversation = selected;
        _history.Clear();
        _history.AddRange(selected.Messages);
        RenderCurrentConversation();
    }

    private ProviderProfile? ActiveProvider =>
        _providers.FirstOrDefault(p => p.Id == _settings.ActiveProviderId);

    private void RefreshProviderStatus()
    {
        var active = ActiveProvider;
        ProviderStatus.Text = active is null ? "●  OFFLINE MODE" : $"●  {active.Name.ToUpperInvariant()}";
        DashboardProvider.Text = active is null ? "Not configured" : $"{active.Name} · {active.Model}";
    }

    private void ShowPage(string page, string title, string subtitle)
    {
        OverviewPage.Visibility = page == "overview" ? Visibility.Visible : Visibility.Collapsed;
        AssistantPage.Visibility = page == "assistant" ? Visibility.Visible : Visibility.Collapsed;
        ActionsPage.Visibility = page == "actions" ? Visibility.Visible : Visibility.Collapsed;
        ProvidersPage.Visibility = page == "providers" ? Visibility.Visible : Visibility.Collapsed;
        AutomationPage.Visibility = page == "automation" ? Visibility.Visible : Visibility.Collapsed;
        SettingsPage.Visibility = page == "settings" ? Visibility.Visible : Visibility.Collapsed;
        PageTitle.Text = title;
        PageSubtitle.Text = subtitle;
    }

    private void Overview_Click(object sender, RoutedEventArgs e) => ShowPage("overview", "Overview", "Your private desktop assistant.");
    private void Assistant_Click(object sender, RoutedEventArgs e) => ShowPage("assistant", "AI Assistant", "Chat with your configured model or run local commands.");
    private void Actions_Click(object sender, RoutedEventArgs e) => ShowPage("actions", "Quick Actions", "A small set of safe, registered Windows actions.");
    private void Providers_Click(object sender, RoutedEventArgs e) => ShowPage("providers", "API Providers", "Bring your own key. Choose your endpoint and model.");
    private void Automation_Click(object sender, RoutedEventArgs e) => ShowPage("automation", "Automation Studio", "Build and run safe, local action sequences.");
    private void Settings_Click(object sender, RoutedEventArgs e) => ShowPage("settings", "Settings", "Privacy, security, and application information.");

    private void ProviderList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProviderList.SelectedItem is not ProviderProfile provider) return;
        ProviderName.Text = provider.Name;
        ProviderUrl.Text = provider.BaseUrl;
        ProviderModel.Text = provider.Model;
        ProviderKey.Clear();
        ProviderFeedback.Text = "Selected provider. Leave API key blank to keep its saved credential.";
    }

    private void SaveProvider_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var name = ProviderName.Text.Trim();
            var url = ProviderUrl.Text.Trim();
            var model = ProviderModel.Text.Trim();
            if (name.Length == 0 || model.Length == 0 || !Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttps && uri.Host is not "localhost" and not "127.0.0.1"))
                throw new InvalidOperationException("Enter a provider name, model, and valid HTTPS API URL (HTTP only for localhost).");

            var selected = ProviderList.SelectedItem as ProviderProfile;
            var provider = selected ?? new ProviderProfile();
            provider.Name = name;
            provider.BaseUrl = url.TrimEnd('/');
            provider.Model = model;
            if (!string.IsNullOrWhiteSpace(ProviderKey.Password))
            {
                if (string.IsNullOrWhiteSpace(provider.SecretId)) provider.SecretId = Guid.NewGuid().ToString("N");
                _secretStore.Save(provider.SecretId, ProviderKey.Password);
            }
            else if (selected is null)
            {
                throw new InvalidOperationException("Enter an API key before saving a new provider.");
            }

            if (selected is null) _providers.Add(provider);
            if (_settings.ActiveProviderId is null) _settings.ActiveProviderId = provider.Id;
            SaveSettings();
            ProviderList.SelectedItem = provider;
            ProviderKey.Clear();
            RefreshProviderStatus();
            ProviderFeedback.Text = "Provider saved. Your API key is encrypted for this Windows user.";
        }
        catch (Exception ex) { ProviderFeedback.Text = ex.Message; }
    }


    private async void TestProvider_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var provider = new ProviderProfile
            {
                Name = ProviderName.Text.Trim(),
                BaseUrl = ProviderUrl.Text.Trim(),
                Model = ProviderModel.Text.Trim()
            };
            var key = ProviderKey.Password;
            if (string.IsNullOrWhiteSpace(key) && ProviderList.SelectedItem is ProviderProfile selected)
                key = _secretStore.Read(selected.SecretId) ?? "";
            if (string.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException("Enter an API key to test this provider.");

            ProviderFeedback.Text = "Testing connection…";
            var client = new OpenAiCompatibleClient(_httpClient);
            var answer = await client.SendAsync(provider, key, [ChatMessage.User("Reply with OK only.")]);
            ProviderFeedback.Text = $"Connection successful. Model response: {answer}";
        }
        catch (Exception ex) { ProviderFeedback.Text = "Connection test failed: " + ex.Message; }
    }

    private void ActivateProvider_Click(object sender, RoutedEventArgs e)
    {
        if (ProviderList.SelectedItem is not ProviderProfile provider)
        {
            ProviderFeedback.Text = "Select a provider first.";
            return;
        }
        _settings.ActiveProviderId = provider.Id;
        SaveSettings();
        RefreshProviderStatus();
        ProviderFeedback.Text = $"{provider.Name} is now your active AI provider.";
    }

    private void DeleteProvider_Click(object sender, RoutedEventArgs e)
    {
        if (ProviderList.SelectedItem is not ProviderProfile provider) return;
        if (MessageBox.Show($"Delete {provider.Name} and its saved API key?", "Delete provider", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        _secretStore.Delete(provider.SecretId);
        _providers.Remove(provider);
        if (_settings.ActiveProviderId == provider.Id) _settings.ActiveProviderId = _providers.FirstOrDefault()?.Id;
        SaveSettings();
        RefreshProviderStatus();
        ProviderFeedback.Text = "Provider deleted.";
        ProviderKey.Clear();
    }

    private async void Send_Click(object sender, RoutedEventArgs e) => await SendPromptAsync();

    private async void PromptInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control)
        {
            e.Handled = true;
            await SendPromptAsync();
        }
    }

    private async Task SendPromptAsync()
    {
        var prompt = PromptInput.Text.Trim();
        if (_sending || prompt.Length == 0) return;
        PromptInput.Clear();
        AddChatBubble("YOU", prompt, true);
        _history.Add(ChatMessage.User(prompt));
        SaveConversations();

        if (_commands.TryExecute(prompt, out var localResponse))
        {
            _history.Add(ChatMessage.Assistant(localResponse));
            SaveConversations();
            AddChatBubble("BRAIL ECHO", localResponse, false);
            Speak(localResponse);
            return;
        }

        var provider = ActiveProvider;
        if (provider is null)
        {
            const string offline = "No AI provider is active. Open API Providers to add your own API key. You can still use local commands such as “open calculator”, “open notepad”, “open browser”, “time”, and “help”.";
            _history.Add(ChatMessage.Assistant(offline)); SaveConversations();
            AddChatBubble("BRAIL ECHO", offline, false);
            return;
        }

        _sending = true;
        try
        {
            var key = _secretStore.Read(provider.SecretId);
            if (string.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException("The saved API key is missing. Re-enter it in API Providers.");
            var client = new OpenAiCompatibleClient(_httpClient);
            var answer = await client.SendAsync(provider, key, _history.TakeLast(40).ToList());
            _history.Add(ChatMessage.Assistant(answer));
            SaveConversations();
            AddChatBubble("BRAIL ECHO · " + provider.Model, answer, false);
            Speak(answer);
        }
        catch (Exception ex)
        {
            if (_history.Count > 0 && _history[^1].Role == "user") _history.RemoveAt(_history.Count - 1);
            SaveConversations();
            AddChatBubble("CONNECTION ERROR", ex.Message, false);
        }
        finally { _sending = false; }
    }


    private void ClearChat_Click(object sender, RoutedEventArgs e)
    {
        if (ChatMessages.Children.Count <= 1 && _history.Count == 0) return;
        if (MessageBox.Show("Clear the conversation shown in Brail Echo and delete its saved AI history?", "Clear chat",
            MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

        _history.Clear();
        SaveConversations();
        ChatMessages.Children.Clear();
        AddChatBubble("BRAIL ECHO", "Conversation cleared. What would you like to work on?", false);
    }

    private void AddChatBubble(string heading, string message, bool isUser)
    {
        var border = new Border
        {
            Background = isUser ? System.Windows.Media.Brushes.DarkSlateBlue :
                new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#17283B")),
            CornerRadius = new CornerRadius(14),
            Padding = new Thickness(16),
            Margin = new Thickness(0, 0, 0, 12),
            HorizontalAlignment = isUser ? HorizontalAlignment.Right : HorizontalAlignment.Left,
            MaxWidth = 760
        };
        var stack = new StackPanel();
        stack.Children.Add(new TextBlock { Text = heading, Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#64E7F2")), FontSize = 10, FontWeight = FontWeights.Bold });
        stack.Children.Add(new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0), Foreground = System.Windows.Media.Brushes.White });
        border.Child = stack;
        ChatMessages.Children.Add(border);
        ChatScroll.ScrollToEnd();
    }

    private void MicrophoneButton_Click(object sender, RoutedEventArgs e)
    {
        if (_settings.PushToTalkEnabled) return;
        if (_recognizer is null) StartListening(); else StopListening();
    }

    private void MicrophoneButton_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_settings.PushToTalkEnabled) StartListening();
    }

    private void MicrophoneButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_settings.PushToTalkEnabled) StopListening();
    }

    private void MicrophoneButton_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (_settings.PushToTalkEnabled && e.Key == Key.Space && _recognizer is null) { e.Handled = true; StartListening(); }
    }

    private void MicrophoneButton_PreviewKeyUp(object sender, KeyEventArgs e)
    {
        if (_settings.PushToTalkEnabled && e.Key == Key.Space) { e.Handled = true; StopListening(); }
    }

    private void PushToTalkChanged(object sender, RoutedEventArgs e)
    {
        if (_loadingSettings || !IsLoaded) return;
        _settings.PushToTalkEnabled = PushToTalkCheck.IsChecked == true;
        SaveSettings();
        MicrophoneButton.Content = _settings.PushToTalkEnabled ? "Hold to talk" : "Start listening";
    }

    private void WakeWordChanged(object sender, RoutedEventArgs e)
    {
        if (_loadingSettings || !IsLoaded) return;
        _settings.WakeWordEnabled = WakeWordCheck.IsChecked == true;
        SaveSettings();
        if (_settings.WakeWordEnabled) StartWakeWordMonitor(); else StopWakeWordMonitor();
    }

    private void StartWakeWordMonitor()
    {
        if (_shuttingDown || !_settings.WakeWordEnabled || _wakeRecognizer is not null || _recognizer is not null) return;
        try
        {
            var info = SpeechRecognitionEngine.InstalledRecognizers().FirstOrDefault()
                ?? throw new InvalidOperationException("No Windows speech recognizer is installed. Add an offline speech language in Windows Settings.");
            var engine = new SpeechRecognitionEngine(info);
            engine.LoadGrammar(new Grammar(new GrammarBuilder(new Choices("Brail Echo"))));
            engine.SetInputToDefaultAudioDevice();
            engine.SpeechRecognized += (_, args) =>
            {
                if (args.Result.Confidence < 0.72) return;
                Dispatcher.BeginInvoke(() =>
                {
                    if (!ReferenceEquals(_wakeRecognizer, engine)) return;
                    StopWakeWordMonitor();
                    StartListening();
                    MicrophoneStatus.Text = "WAKE WORD DETECTED · SPEAK NOW";
                });
            };
            _wakeRecognizer = engine;
            engine.RecognizeAsync(RecognizeMode.Multiple);
            MicrophoneStatus.Text = "WAKE WORD ARMED · SAY ‘BRAIL ECHO’";
        }
        catch (Exception ex)
        {
            StopWakeWordMonitor();
            WakeWordCheck.IsChecked = false;
            _settings.WakeWordEnabled = false;
            SaveSettings();
            MicrophoneStatus.Text = "WAKE WORD UNAVAILABLE";
            MessageBox.Show(ex.Message, "Wake word unavailable", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void StopWakeWordMonitor()
    {
        var engine = _wakeRecognizer;
        _wakeRecognizer = null;
        if (engine is null) return;
        try { engine.RecognizeAsyncCancel(); } catch (InvalidOperationException) { }
        engine.Dispose();
    }

    private void StartListening()
    {
        StopWakeWordMonitor();
        try
        {
            var installed = SpeechRecognitionEngine.InstalledRecognizers();
            var recognizerInfo = installed.FirstOrDefault()
                ?? throw new InvalidOperationException("No Windows speech recognizer is installed. Add a speech language in Windows Settings.");
            var recognizer = new SpeechRecognitionEngine(recognizerInfo);
            recognizer.LoadGrammar(new DictationGrammar());
            recognizer.SetInputToDefaultAudioDevice();
            recognizer.SpeechRecognized += (_, args) =>
            {
                if (args.Result.Confidence < 0.45 || string.IsNullOrWhiteSpace(args.Result.Text)) return;
                Dispatcher.BeginInvoke(() =>
                {
                    PromptInput.Text = args.Result.Text;
                    PromptInput.CaretIndex = PromptInput.Text.Length;
                    PromptInput.Focus();
                    MicrophoneStatus.Text = "HEARD · REVIEW BEFORE SENDING";
                });
            };
            recognizer.RecognizeCompleted += (_, _) => Dispatcher.BeginInvoke(() =>
            {
                if (!ReferenceEquals(_recognizer, recognizer)) return;
                _recognizer = null;
                recognizer.Dispose();
                MicrophoneButton.Content = _settings.PushToTalkEnabled ? "Hold to talk" : "Start listening";
                MicrophoneStatus.Text = "MICROPHONE OFF";
                if (_settings.WakeWordEnabled && !_shuttingDown) StartWakeWordMonitor();
            });
            _recognizer = recognizer;
            recognizer.RecognizeAsync(RecognizeMode.Multiple);
            MicrophoneButton.Content = _settings.PushToTalkEnabled ? "Listening… release to stop" : "Stop listening";
            MicrophoneStatus.Text = _settings.PushToTalkEnabled ? "● PUSH TO TALK · RELEASE TO STOP" : "● LISTENING · CLICK STOP WHEN FINISHED";
            MicrophoneStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#64E7F2"));
        }
        catch (Exception ex)
        {
            _recognizer?.Dispose();
            _recognizer = null;
            MicrophoneButton.Content = _settings.PushToTalkEnabled ? "Hold to talk" : "Start listening";
            MicrophoneStatus.Text = "MICROPHONE OFF";
            if (_settings.WakeWordEnabled && !_shuttingDown) StartWakeWordMonitor();
            MessageBox.Show(ex.Message, "Microphone unavailable", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void StopListening()
    {
        var recognizer = _recognizer;
        _recognizer = null;
        if (recognizer is not null)
        {
            try { recognizer.RecognizeAsyncCancel(); }
            catch (InvalidOperationException) { }
            recognizer.Dispose();
        }
        if (MicrophoneButton is not null)
        {
            MicrophoneButton.Content = _settings.PushToTalkEnabled ? "Hold to talk" : "Start listening";
            MicrophoneStatus.Text = _settings.WakeWordEnabled ? "WAKE WORD ARMED · SAY ‘BRAIL ECHO’" : "MICROPHONE OFF";
            MicrophoneStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#8299B3"));
        }
        if (_settings.WakeWordEnabled && !_shuttingDown) StartWakeWordMonitor();
    }


    private void WorkflowList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (WorkflowList.SelectedItem is not AutomationWorkflow workflow) return;
        _editingWorkflow = workflow;
        WorkflowName.Text = workflow.Name;
        _workflowSteps.Clear();
        foreach (var step in workflow.Steps) _workflowSteps.Add(new WorkflowStep { ActionId = step.ActionId, Name = step.Name });
        WorkflowFeedback.Text = $"Editing {workflow.Name}.";
    }

    private void NewWorkflow_Click(object sender, RoutedEventArgs e)
    {
        _editingWorkflow = null;
        WorkflowList.SelectedItem = null;
        WorkflowName.Text = "New workflow";
        _workflowSteps.Clear();
        WorkflowFeedback.Text = "Add one or more actions, then save your workflow.";
    }

    private void AddWorkflowStep_Click(object sender, RoutedEventArgs e)
    {
        if (AutomationActionPicker.SelectedItem is not ComboBoxItem item || item.Tag is not string actionId) return;
        var name = item.Content?.ToString() ?? actionId;
        _workflowSteps.Add(new WorkflowStep { ActionId = actionId, Name = name });
    }

    private void SaveWorkflow_Click(object sender, RoutedEventArgs e)
    {
        var name = WorkflowName.Text.Trim();
        if (name.Length == 0) { WorkflowFeedback.Text = "Enter a workflow name."; return; }
        if (_workflowSteps.Count == 0) { WorkflowFeedback.Text = "Add at least one action before saving."; return; }
        if (_editingWorkflow is null)
        {
            _editingWorkflow = new AutomationWorkflow();
            _workflows.Add(_editingWorkflow);
        }
        _editingWorkflow.Name = name;
        _editingWorkflow.Steps = _workflowSteps.Select(s => new WorkflowStep { ActionId = s.ActionId, Name = s.Name }).ToList();
        _workflowStore.Save(_workflows);
        WorkflowList.Items.Refresh();
        WorkflowList.SelectedItem = _editingWorkflow;
        WorkflowFeedback.Text = "Workflow saved locally.";
    }

    private void RunWorkflow_Click(object sender, RoutedEventArgs e)
    {
        if (_editingWorkflow is null)
        {
            SaveWorkflow_Click(sender, e);
            if (_editingWorkflow is null) return;
        }
        try
        {
            _editingWorkflow.Name = WorkflowName.Text.Trim();
            _editingWorkflow.Steps = _workflowSteps.Select(s => new WorkflowStep { ActionId = s.ActionId, Name = s.Name }).ToList();
            _workflowStore.Save(_workflows);
            var results = _automationService.Run(_editingWorkflow.Steps);
            WorkflowFeedback.Text = "Completed: " + string.Join(" ", results);
        }
        catch (Exception ex) { WorkflowFeedback.Text = "Workflow stopped: " + ex.Message; }
    }

    private void DeleteWorkflow_Click(object sender, RoutedEventArgs e)
    {
        if (WorkflowList.SelectedItem is not AutomationWorkflow workflow) return;
        if (MessageBox.Show($"Delete workflow '{workflow.Name}'?", "Delete workflow", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        _workflows.Remove(workflow);
        if (_editingWorkflow?.Id == workflow.Id) _editingWorkflow = null;
        _workflowStore.Save(_workflows);
        _workflowSteps.Clear();
        WorkflowName.Text = "New workflow";
        WorkflowFeedback.Text = "Workflow deleted.";
    }

    private void Speak(string text)
    {
        if (!_settings.SpeakResponses) return;
        try { _speech.SpeakAsyncCancelAll(); _speech.SpeakAsync(text); }
        catch { /* Speech output is optional; text remains available. */ }
    }

    private void SpeakResponsesChanged(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded) return;
        _settings.SpeakResponses = SpeakResponsesCheck.IsChecked == true;
        SaveSettings();
    }

    private void Calculator_Click(object sender, RoutedEventArgs e) => RunLocal("open calculator");
    private void Notepad_Click(object sender, RoutedEventArgs e) => RunLocal("open notepad");
    private void Browser_Click(object sender, RoutedEventArgs e) => RunLocal("open browser");

    private void RunLocal(string command)
    {
        try
        {
            _commands.TryExecute(command, out var response);
            ActionFeedback.Text = response;
        }
        catch (Exception ex) { ActionFeedback.Text = ex.Message; }
    }
}
