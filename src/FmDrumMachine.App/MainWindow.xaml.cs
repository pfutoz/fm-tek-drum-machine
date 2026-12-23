using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using FmDrumMachine.Audio;
using FmDrumMachine.Audio.Dsp;
using FmDrumMachine.Audio.Dx7;
using FmDrumMachine.Audio.Export;
using FmDrumMachine.Audio.Midi;
using FmDrumMachine.Core.Dx7;
using FmDrumMachine.Core.Models;
using FmDrumMachine.Core.Presets;
using FmDrumMachine.Core.Storage;
using Microsoft.Win32;

namespace FmDrumMachine.App;

public partial class MainWindow : Window
{
    private const int VisibleSteps = 16;
    private static readonly string[] NoteNames = ["C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"];

    private readonly DrumAudioEngine _audioEngine;
    private readonly DispatcherTimer _uiTimer;

    private readonly List<Dx7Cartridge> _cartridges = [];
    private int _selectedCartridgeIndex;
    private readonly int[] _trackPatchIndex = new int[DrumTrackInfo.TrackCount];

    private DrumKit _currentKit;
    private DrumKit _baseKit;
    private DrumPattern _currentPattern;
    private int _selectedTrack;
    private int _currentPage;
    private int _lastHighlightedStep = -1;
    private bool _showingOperatorsTab;
    private bool _suppressUiEvents;

    private readonly Button[] _padButtons = new Button[DrumTrackInfo.TrackCount];
    private readonly Button[] _muteButtons = new Button[DrumTrackInfo.TrackCount];
    private readonly Button[] _soloButtons = new Button[DrumTrackInfo.TrackCount];
    private readonly Button[] _wavButtons = new Button[DrumTrackInfo.TrackCount];
    private readonly Border[] _trackRowBorders = new Border[DrumTrackInfo.TrackCount];
    private readonly Button[,] _stepButtons = new Button[DrumTrackInfo.TrackCount, VisibleSteps];
    private readonly TextBlock[] _stepHeaderLabels = new TextBlock[VisibleSteps];
    private readonly long[] _lastFlashCounters = new long[DrumTrackInfo.TrackCount];
    private readonly int[] _padFlashFrames = new int[DrumTrackInfo.TrackCount];
    private readonly SolidColorBrush[] _trackBrushes = new SolidColorBrush[DrumTrackInfo.TrackCount];

    private readonly Dictionary<string, (Slider Slider, TextBlock ValueText)> _paramControls = new();

    // 6-Op Inspector controls (indexed 0 = OP1 .. 5 = OP6 for natural top-to-bottom display)
    private readonly CheckBox[] _opEnabledChecks = new CheckBox[6];
    private readonly TextBlock[] _opRoleLabels = new TextBlock[6];
    private readonly Button[] _opModeButtons = new Button[6];
    private readonly Slider[] _opCoarseSliders = new Slider[6];
    private readonly TextBlock[] _opCoarseTexts = new TextBlock[6];
    private readonly Slider[] _opFineSliders = new Slider[6];
    private readonly TextBlock[] _opFineTexts = new TextBlock[6];
    private readonly Slider[] _opLevelSliders = new Slider[6];
    private readonly TextBlock[] _opLevelTexts = new TextBlock[6];
    private readonly Slider[] _opDecaySliders = new Slider[6];
    private readonly TextBlock[] _opDecayTexts = new TextBlock[6];

    private static readonly SolidColorBrush BrushStepOffEven = new(Color.FromRgb(0xEF, 0xEF, 0xF4));
    private static readonly SolidColorBrush BrushStepOffOdd = new(Color.FromRgb(0xE4, 0xE4, 0xEC));
    private static readonly SolidColorBrush BrushPlayheadBorder = new(Color.FromRgb(0x00, 0x7A, 0xFF));
    private static readonly SolidColorBrush BrushSubtleBorder = new(Color.FromRgb(0xD8, 0xD8, 0xE0));
    private static readonly SolidColorBrush BrushMuted = new(Color.FromRgb(0xFF, 0x3B, 0x30));
    private static readonly SolidColorBrush BrushSolo = new(Color.FromRgb(0xFF, 0xCC, 0x00));
    private static readonly SolidColorBrush BrushControl = new(Color.FromRgb(0xFF, 0xFF, 0xFF));
    private static readonly SolidColorBrush BrushSelectedRow = new(Color.FromRgb(0xF0, 0xF6, 0xFF));
    private static readonly SolidColorBrush BrushTextDark = new(Color.FromRgb(0x1D, 0x1D, 0x1F));
    private static readonly SolidColorBrush BrushTextMuted = new(Color.FromRgb(0x6E, 0x6E, 0x73));
    private static readonly SolidColorBrush BrushAppleBlue = new(Color.FromRgb(0x00, 0x7A, 0xFF));
    private static readonly SolidColorBrush BrushAppleGreen = new(Color.FromRgb(0x34, 0xC7, 0x59));

    public MainWindow()
    {
        InitializeComponent();

        _cartridges.Add(BuiltInDx7Cartridge.Create());
        _baseKit = BuiltInKits.All[0].Clone();
        _currentKit = _baseKit.Clone();
        _currentPattern = BuiltInPatterns.All[0].Clone();

        for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
        {
            var color = (Color)ColorConverter.ConvertFromString(DrumTrackInfo.GetAccentHex((DrumTrackType)t));
            _trackBrushes[t] = new SolidColorBrush(color);
        }

        _audioEngine = new DrumAudioEngine(_currentKit, _currentPattern);
        DriverStatusText.Text = $"Audio: {_audioEngine.OutputDriverName}";

        BuildSequencerGrid();
        BuildVoiceParamControls();
        BuildSixOpInspector();
        PopulatePresetCombos();
        RefreshCartridgeCombo();
        RefreshAllUi();

        _uiTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(20) };
        _uiTimer.Tick += UiTimer_Tick;
        _uiTimer.Start();
    }

    private static string FormatMidiNote(int midi)
    {
        int note = Math.Clamp(midi, 0, 127);
        int octave = (note / 12) - 1;
        return $"{NoteNames[note % 12]}{octave}";
    }

    private void PopulatePresetCombos()
    {
        _suppressUiEvents = true;
        KitCombo.ItemsSource = BuiltInKits.All.Select(k => k.Name).ToList();
        KitCombo.SelectedIndex = 0;

        PatternCombo.ItemsSource = BuiltInPatterns.All.Select(p => $"{p.Name} ({p.Bpm:0})").ToList();
        PatternCombo.SelectedIndex = 0;
        _suppressUiEvents = false;
    }

    private void RefreshCartridgeCombo()
    {
        _suppressUiEvents = true;
        CartridgeCombo.ItemsSource = _cartridges.Select(c => $"{c.Name} ({c.Patches.Count})").ToList();
        _selectedCartridgeIndex = Math.Clamp(_selectedCartridgeIndex, 0, _cartridges.Count - 1);
        CartridgeCombo.SelectedIndex = _selectedCartridgeIndex;
        RefreshPatchCombo();
        _suppressUiEvents = false;
    }

    private void RefreshPatchCombo()
    {
        var cart = _cartridges[_selectedCartridgeIndex];
        PatchCombo.ItemsSource = cart.Patches.Select((p, i) => $"{i + 1:00}: {p.Name}").ToList();
        int idx = Math.Clamp(_trackPatchIndex[_selectedTrack], 0, Math.Max(0, cart.Patches.Count - 1));
        PatchCombo.SelectedIndex = idx;
    }

    private void BuildSequencerGrid()
    {
        StepHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(268) });
        for (int s = 0; s < VisibleSteps; s++)
        {
            StepHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var tb = new TextBlock
            {
                Text = (s + 1).ToString(),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 10,
                FontWeight = (s % 4 == 0) ? FontWeights.Bold : FontWeights.Normal,
                Foreground = (s % 4 == 0) ? BrushTextDark : BrushTextMuted
            };
            Grid.SetColumn(tb, s + 1);
            StepHeaderGrid.Children.Add(tb);
            _stepHeaderLabels[s] = tb;
        }

        var trackHeaderLabel = new TextBlock
        {
            Text = "DX7 Tracks (Drop .syx / .mid / .wav)",
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(6, 0, 0, 0),
            FontSize = 11,
            FontWeight = FontWeights.SemiBold,
            Foreground = BrushTextMuted
        };
        Grid.SetColumn(trackHeaderLabel, 0);
        StepHeaderGrid.Children.Add(trackHeaderLabel);

        for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
        {
            SequencerGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            int trackIndex = t;
            var rowBorder = new Border
            {
                CornerRadius = new CornerRadius(5),
                Margin = new Thickness(0, 1.5, 0, 1.5),
                Padding = new Thickness(2),
                AllowDrop = true,
                Background = Brushes.Transparent
            };
            rowBorder.DragOver += (s, e) =>
            {
                e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
                e.Handled = true;
            };
            rowBorder.Drop += (s, e) => OnTrackFileDrop(trackIndex, e);
            _trackRowBorders[t] = rowBorder;

            var rowGrid = new Grid();
            rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(264) });
            for (int s = 0; s < VisibleSteps; s++)
            {
                rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }

            var leftPanel = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            var padBtn = new Button
            {
                Width = 144,
                Height = 30,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(8, 2, 4, 2),
                Margin = new Thickness(0, 0, 4, 0),
                BorderBrush = _trackBrushes[t],
                BorderThickness = new Thickness(3, 1, 1, 1),
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                ToolTip = "Click to select & audition DX7 voice"
            };
            padBtn.Click += (s, e) =>
            {
                SelectTrack(trackIndex);
                _audioEngine.Sequencer.TriggerManual(trackIndex, 0.95);
            };
            _padButtons[t] = padBtn;
            leftPanel.Children.Add(padBtn);

            var muteBtn = new Button { Content = "M", Width = 24, Height = 28, Padding = new Thickness(0), Margin = new Thickness(0, 0, 3, 0), FontSize = 10, FontWeight = FontWeights.Bold, ToolTip = "Mute track" };
            muteBtn.Click += (s, e) =>
            {
                _currentKit.Voices[trackIndex].IsMuted = !_currentKit.Voices[trackIndex].IsMuted;
                RefreshTrackControls();
            };
            _muteButtons[t] = muteBtn;
            leftPanel.Children.Add(muteBtn);

            var soloBtn = new Button { Content = "S", Width = 24, Height = 28, Padding = new Thickness(0), Margin = new Thickness(0, 0, 3, 0), FontSize = 10, FontWeight = FontWeights.Bold, ToolTip = "Solo track" };
            soloBtn.Click += (s, e) =>
            {
                _currentKit.Voices[trackIndex].IsSolo = !_currentKit.Voices[trackIndex].IsSolo;
                RefreshTrackControls();
            };
            _soloButtons[t] = soloBtn;
            leftPanel.Children.Add(soloBtn);

            var wavBtn = new Button { Content = "WAV", Width = 32, Height = 28, Padding = new Thickness(0), Margin = new Thickness(0, 0, 3, 0), FontSize = 9, ToolTip = "Load WAV sample for track" };
            wavBtn.Click += (s, e) => LoadWavForTrackViaDialog(trackIndex);
            _wavButtons[t] = wavBtn;
            leftPanel.Children.Add(wavBtn);

            var diceBtn = new Button { Content = "🎲", Width = 24, Height = 28, Padding = new Thickness(0), FontSize = 11, ToolTip = "Randomize DX7 6-Op voice" };
            diceBtn.Click += (s, e) =>
            {
                SelectTrack(trackIndex);
                VoiceRandomizer.RandomizeVoice(_currentKit.Voices[trackIndex]);
                RefreshTrackControls();
                RefreshVoiceEditor();
                if (!_audioEngine.Sequencer.IsPlaying) _audioEngine.Sequencer.TriggerManual(trackIndex, 0.95);
            };
            leftPanel.Children.Add(diceBtn);

            Grid.SetColumn(leftPanel, 0);
            rowGrid.Children.Add(leftPanel);

            for (int s = 0; s < VisibleSteps; s++)
            {
                int colIndex = s;
                var stepBtn = new Button
                {
                    Margin = new Thickness(s % 4 == 0 ? 4 : 1.5, 2, 1.5, 2),
                    Padding = new Thickness(0),
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    BorderThickness = new Thickness(1)
                };
                stepBtn.PreviewMouseDown += (sender, args) => OnStepMouseDown(trackIndex, colIndex, args);
                Grid.SetColumn(stepBtn, s + 1);
                rowGrid.Children.Add(stepBtn);
                _stepButtons[t, s] = stepBtn;
            }

            rowBorder.Child = rowGrid;
            Grid.SetRow(rowBorder, t);
            SequencerGrid.Children.Add(rowBorder);
        }
    }

    private void BuildVoiceParamControls()
    {
        AddParamSlider("TriggerMidiNote", "Trigger Note", 24, 84, v => FormatMidiNote((int)Math.Round(v)), (p, v) => p.TriggerMidiNote = (int)Math.Round(v));
        AddParamSlider("GateMs", "Gate (ms)", 20, 1200, v => $"{v:0} ms", (p, v) => p.GateMs = v);
        AddParamSlider("Algorithm", "DX7 Algorithm", 1, 32, v => $"Algo {(int)Math.Round(v)}", (p, v) =>
        {
            p.Dx7.Algorithm = (int)Math.Round(v) - 1;
            UpdateAlgoDisplay();
        });
        AddParamSlider("Feedback", "Feedback", 0, 7, v => $"{(int)Math.Round(v)}", (p, v) => p.Dx7.Feedback = (int)Math.Round(v));
        AddParamSlider("ModDepthScale", "Brightness (Mod)", 0.2, 2.2, v => $"{v * 100:0}%", (p, v) => p.ModDepthScale = v);

        AddParamSlider("EgSpeedScale", "EG Speed", 0.3, 3.0, v => $"{v:0.00}x", (p, v) => p.EgSpeedScale = v);
        AddParamSlider("PitchShift", "Pitch Shift", -24, 24, v => $"{v:+0;-0;0} st", (p, v) => p.PitchShiftSemitones = Math.Round(v));
        AddParamSlider("Drive", "Drive", 0.0, 1.0, v => $"{v * 100:0}%", (p, v) => p.Drive = v);
        AddParamSlider("DuckAmount", "Duck (Kick)", 0.0, 1.0, v => $"{v * 100:0}%", (p, v) => p.DuckAmount = v);
        AddParamSlider("Level", "Track Level", 0.0, 1.0, v => $"{v * 100:0}%", (p, v) => p.Level = v);
    }

    private void AddParamSlider(string key, string label, double min, double max, Func<double, string> formatter, Action<DrumVoiceParams, double> setter)
    {
        var card = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(0xF7, 0xF7, 0xFA)),
            BorderBrush = new SolidColorBrush(Color.FromRgb(0xE4, 0xE4, 0xEA)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(7),
            Margin = new Thickness(3),
            Padding = new Thickness(9, 6, 9, 6)
        };

        var stack = new StackPanel();
        var header = new DockPanel { Margin = new Thickness(0, 0, 0, 4) };
        var lbl = new TextBlock { Text = label, FontSize = 11, Foreground = BrushTextMuted };
        var val = new TextBlock { Text = "0", FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = BrushTextDark, HorizontalAlignment = HorizontalAlignment.Right };
        DockPanel.SetDock(lbl, Dock.Left);
        DockPanel.SetDock(val, Dock.Right);
        header.Children.Add(lbl);
        header.Children.Add(val);

        var slider = new Slider { Minimum = min, Maximum = max };
        slider.ValueChanged += (s, e) =>
        {
            if (_suppressUiEvents) return;
            var voice = _currentKit.Voices[_selectedTrack];
            setter(voice, slider.Value);
            val.Text = formatter(slider.Value);
            RenderWaveformPreview();
        };

        stack.Children.Add(header);
        stack.Children.Add(slider);
        card.Child = stack;
        VoiceParamsGrid.Children.Add(card);
        _paramControls[key] = (slider, val);
    }

    private void BuildSixOpInspector()
    {
        OperatorsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(56) });   // OP1..6
        OperatorsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(46) });   // CAR/MOD
        OperatorsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(58) });   // Ratio/Fix
        OperatorsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Coarse
        OperatorsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Fine
        OperatorsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Level
        OperatorsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Decay R2

        for (int r = 0; r < 6; r++)
        {
            OperatorsGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            int opNum = r + 1;          // OP1..OP6
            int syxIdx = 6 - opNum;     // OP1 = index 5 .. OP6 = index 0

            var chk = new CheckBox { Content = $"OP{opNum}", VerticalAlignment = VerticalAlignment.Center, FontSize = 11, FontWeight = FontWeights.SemiBold };
            chk.Click += (s, e) =>
            {
                if (_suppressUiEvents) return;
                _currentKit.Voices[_selectedTrack].Dx7.Operators[syxIdx].Enabled = chk.IsChecked == true;
                RenderWaveformPreview();
            };
            Grid.SetRow(chk, r); Grid.SetColumn(chk, 0);
            OperatorsGrid.Children.Add(chk);
            _opEnabledChecks[r] = chk;

            var role = new TextBlock { Text = "CAR", VerticalAlignment = VerticalAlignment.Center, FontSize = 10, FontWeight = FontWeights.Bold };
            Grid.SetRow(role, r); Grid.SetColumn(role, 1);
            OperatorsGrid.Children.Add(role);
            _opRoleLabels[r] = role;

            var modeBtn = new Button { Content = "Ratio", Height = 20, Padding = new Thickness(4, 0, 4, 0), FontSize = 10, Margin = new Thickness(0, 1, 6, 1) };
            modeBtn.Click += (s, e) =>
            {
                var op = _currentKit.Voices[_selectedTrack].Dx7.Operators[syxIdx];
                op.OscMode = op.OscMode == 0 ? 1 : 0;
                RefreshSixOpInspector();
                RenderWaveformPreview();
            };
            Grid.SetRow(modeBtn, r); Grid.SetColumn(modeBtn, 2);
            OperatorsGrid.Children.Add(modeBtn);
            _opModeButtons[r] = modeBtn;

            (_opCoarseSliders[r], _opCoarseTexts[r]) = AddOpMiniSlider(r, 3, "Crs", 0, 31, (op, v) => op.FreqCoarse = (int)Math.Round(v), syxIdx);
            (_opFineSliders[r], _opFineTexts[r]) = AddOpMiniSlider(r, 4, "Fin", 0, 99, (op, v) => op.FreqFine = (int)Math.Round(v), syxIdx);
            (_opLevelSliders[r], _opLevelTexts[r]) = AddOpMiniSlider(r, 5, "Lvl", 0, 99, (op, v) => op.OutputLevel = (int)Math.Round(v), syxIdx);
            (_opDecaySliders[r], _opDecayTexts[r]) = AddOpMiniSlider(r, 6, "R2", 0, 99, (op, v) => op.EgRate2 = (int)Math.Round(v), syxIdx);
        }
    }

    private (Slider, TextBlock) AddOpMiniSlider(int row, int col, string prefix, double min, double max, Action<Dx7OperatorParams, double> setter, int syxIdx)
    {
        var panel = new DockPanel { Margin = new Thickness(4, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center };
        var txt = new TextBlock { Text = $"{prefix} 0", Width = 44, FontSize = 10, Foreground = BrushTextMuted, VerticalAlignment = VerticalAlignment.Center };
        var sl = new Slider { Minimum = min, Maximum = max };
        sl.ValueChanged += (s, e) =>
        {
            if (_suppressUiEvents) return;
            setter(_currentKit.Voices[_selectedTrack].Dx7.Operators[syxIdx], sl.Value);
            txt.Text = $"{prefix} {(int)Math.Round(sl.Value)}";
            RenderWaveformPreview();
        };
        DockPanel.SetDock(txt, Dock.Left);
        panel.Children.Add(txt);
        panel.Children.Add(sl);
        Grid.SetRow(panel, row);
        Grid.SetColumn(panel, col);
        OperatorsGrid.Children.Add(panel);
        return (sl, txt);
    }

    private void OnStepMouseDown(int trackIndex, int visibleCol, MouseButtonEventArgs e)
    {
        e.Handled = true;
        int stepIndex = _currentPage * VisibleSteps + visibleCol;
        if (stepIndex >= _currentPattern.StepCount) return;

        var cell = _currentPattern.Tracks[trackIndex][stepIndex];

        if (e.ChangedButton == MouseButton.Right)
        {
            cell.Velocity = 0; cell.SubSteps = 1; cell.Probability = 100;
        }
        else if (e.ChangedButton == MouseButton.Left)
        {
            if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
            {
                if (cell.Velocity == 0) cell.Velocity = 2;
                cell.SubSteps = (cell.SubSteps % 4) + 1;
            }
            else if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                if (cell.Velocity == 0) cell.Velocity = 2;
                cell.Probability = cell.Probability switch { >= 100 => 75, >= 75 => 50, >= 50 => 25, _ => 100 };
            }
            else
            {
                cell.Velocity = cell.Velocity switch { 0 => 2, 2 => 3, 3 => 1, _ => 0 };
                if (cell.Velocity == 0) { cell.SubSteps = 1; cell.Probability = 100; }
            }
        }

        SelectTrack(trackIndex);
        UpdateStepButtonVisual(trackIndex, visibleCol);
    }

    private void SelectTrack(int trackIndex)
    {
        if (trackIndex < 0 || trackIndex >= DrumTrackInfo.TrackCount) return;
        _selectedTrack = trackIndex;
        RefreshTrackControls();
        RefreshVoiceEditor();
    }

    private void RefreshAllUi()
    {
        _suppressUiEvents = true;
        BpmSlider.Value = _currentPattern.Bpm;
        BpmText.Text = $"{_currentPattern.Bpm:0}";
        SwingSlider.Value = _currentPattern.SwingPercent;
        SwingText.Text = $"{_currentPattern.SwingPercent:0}%";
        StepCountButton.Content = $"{_currentPattern.StepCount} Steps";

        if (_currentPattern.StepCount <= 16 && _currentPage > 0) _currentPage = 0;
        PageBButton.IsEnabled = _currentPattern.StepCount > 16;
        PageAButton.Background = _currentPage == 0 ? BrushControl : Brushes.Transparent;
        PageAButton.FontWeight = _currentPage == 0 ? FontWeights.SemiBold : FontWeights.Normal;
        PageBButton.Background = _currentPage == 1 ? BrushControl : Brushes.Transparent;
        PageBButton.FontWeight = _currentPage == 1 ? FontWeights.SemiBold : FontWeights.Normal;

        TabMacroButton.Background = !_showingOperatorsTab ? BrushControl : Brushes.Transparent;
        TabMacroButton.FontWeight = !_showingOperatorsTab ? FontWeights.SemiBold : FontWeights.Normal;
        TabOpsButton.Background = _showingOperatorsTab ? BrushControl : Brushes.Transparent;
        TabOpsButton.FontWeight = _showingOperatorsTab ? FontWeights.SemiBold : FontWeights.Normal;
        VoiceParamsGrid.Visibility = _showingOperatorsTab ? Visibility.Collapsed : Visibility.Visible;
        OperatorsPanel.Visibility = _showingOperatorsTab ? Visibility.Visible : Visibility.Collapsed;

        for (int s = 0; s < VisibleSteps; s++)
            _stepHeaderLabels[s].Text = (_currentPage * VisibleSteps + s + 1).ToString();

        _suppressUiEvents = false;

        RefreshTrackControls();
        RefreshStepGrid();
        RefreshVoiceEditor();
    }

    private void RefreshTrackControls()
    {
        for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
        {
            var vp = _currentKit.Voices[t];
            var shortName = DrumTrackInfo.GetShortName((DrumTrackType)t);
            _padButtons[t].Content = $"{shortName}  {vp.Dx7.Name}";
            _trackRowBorders[t].Background = (t == _selectedTrack) ? BrushSelectedRow : Brushes.Transparent;
            _muteButtons[t].Background = vp.IsMuted ? BrushMuted : BrushControl;
            _muteButtons[t].Foreground = vp.IsMuted ? Brushes.White : BrushTextDark;
            _soloButtons[t].Background = vp.IsSolo ? BrushSolo : BrushControl;
            _soloButtons[t].Foreground = BrushTextDark;

            bool hasSample = _audioEngine.Sequencer.GetVoiceSample(t) != null;
            _wavButtons[t].Background = hasSample ? BrushAppleGreen : BrushControl;
            _wavButtons[t].Foreground = hasSample ? Brushes.White : BrushTextDark;
        }
    }

    private void RefreshStepGrid()
    {
        for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
            for (int s = 0; s < VisibleSteps; s++)
                UpdateStepButtonVisual(t, s);
    }

    private void UpdateStepButtonVisual(int trackIndex, int visibleCol)
    {
        int stepIndex = _currentPage * VisibleSteps + visibleCol;
        var btn = _stepButtons[trackIndex, visibleCol];
        var cell = _currentPattern.Tracks[trackIndex][stepIndex];

        bool isPlayhead = _audioEngine.Sequencer.IsPlaying && _audioEngine.Sequencer.CurrentStep == stepIndex;
        btn.BorderBrush = isPlayhead ? BrushPlayheadBorder : BrushSubtleBorder;
        btn.BorderThickness = isPlayhead ? new Thickness(2) : new Thickness(1);

        if (cell.Velocity <= 0)
        {
            btn.Background = ((visibleCol / 4) % 2 == 0) ? BrushStepOffEven : BrushStepOffOdd;
            btn.Content = string.Empty;
            return;
        }

        Color baseColor = _trackBrushes[trackIndex].Color;
        double alpha = cell.Velocity switch { 1 => 0.35, 2 => 0.72, 3 => 1.00, _ => 0.0 };
        btn.Background = new SolidColorBrush(Color.FromArgb((byte)(alpha * 255), baseColor.R, baseColor.G, baseColor.B));
        btn.Foreground = cell.Velocity >= 2 ? Brushes.White : BrushTextDark;

        string label = string.Empty;
        if (cell.SubSteps > 1) label += $"{cell.SubSteps}x";
        if (cell.Probability < 100) label += (label.Length > 0 ? " " : "") + $"{cell.Probability}%";
        if (label.Length == 0 && cell.Velocity == 3) label = "▲";
        else if (label.Length == 0 && cell.Velocity == 1) label = "·";
        btn.Content = label;
    }

    private void RefreshVoiceEditor()
    {
        _suppressUiEvents = true;
        var vp = _currentKit.Voices[_selectedTrack];
        var trackType = (DrumTrackType)_selectedTrack;

        SelectedTrackBadge.Background = _trackBrushes[_selectedTrack];
        SelectedVoiceTitle.Text = $"{DrumTrackInfo.GetShortName(trackType)} — {vp.Dx7.Name}";
        RefreshPatchCombo();

        SourceModeCombo.SelectedIndex = (int)vp.SourceMode;
        var sample = _audioEngine.Sequencer.GetVoiceSample(_selectedTrack);
        SampleNameText.Text = sample != null ? sample.FileName : "Drop .syx / .mid / .wav";
        SampleNameText.ToolTip = sample != null ? sample.FilePath : "Drag & drop .syx, .mid, or .wav files";
        ClearWavButton.IsEnabled = sample != null;
        PrevWavButton.IsEnabled = sample != null;
        NextWavButton.IsEnabled = sample != null;

        SetSlider("TriggerMidiNote", vp.TriggerMidiNote, FormatMidiNote(vp.TriggerMidiNote));
        SetSlider("GateMs", vp.GateMs, $"{vp.GateMs:0} ms");
        SetSlider("Algorithm", vp.Dx7.Algorithm + 1, $"Algo {vp.Dx7.Algorithm + 1}");
        SetSlider("Feedback", vp.Dx7.Feedback, $"{vp.Dx7.Feedback}");
        SetSlider("ModDepthScale", vp.ModDepthScale, $"{vp.ModDepthScale * 100:0}%");
        SetSlider("EgSpeedScale", vp.EgSpeedScale, $"{vp.EgSpeedScale:0.00}x");
        SetSlider("PitchShift", vp.PitchShiftSemitones, $"{vp.PitchShiftSemitones:+0;-0;0} st");
        SetSlider("Drive", vp.Drive, $"{vp.Drive * 100:0}%");
        SetSlider("DuckAmount", vp.DuckAmount, $"{vp.DuckAmount * 100:0}%");
        SetSlider("Level", vp.Level, $"{vp.Level * 100:0}%");

        UpdateAlgoDisplay();
        RefreshSixOpInspector();
        _suppressUiEvents = false;
        RenderWaveformPreview();
    }

    private void UpdateAlgoDisplay()
    {
        var vp = _currentKit.Voices[_selectedTrack];
        var algo = Dx7Algorithms.Get(vp.Dx7.Algorithm);
        AlgoSummaryText.Text = $"Algo {algo.Number}: {algo.Summary}";
    }

    private void RefreshSixOpInspector()
    {
        var dx = _currentKit.Voices[_selectedTrack].Dx7;
        var algo = Dx7Algorithms.Get(dx.Algorithm);
        for (int r = 0; r < 6; r++)
        {
            int syxIdx = 5 - r; // r=0 -> OP1 (index 5)
            var op = dx.Operators[syxIdx];
            _opEnabledChecks[r].IsChecked = op.Enabled;
            bool isCar = algo.IsCarrier[syxIdx];
            _opRoleLabels[r].Text = isCar ? "CAR" : "MOD";
            _opRoleLabels[r].Foreground = isCar ? BrushAppleBlue : BrushTextMuted;
            _opModeButtons[r].Content = op.OscMode == 1 ? "Fixed" : "Ratio";

            _opCoarseSliders[r].Value = op.FreqCoarse;
            _opCoarseTexts[r].Text = $"Crs {op.FreqCoarse}";
            _opFineSliders[r].Value = op.FreqFine;
            _opFineTexts[r].Text = $"Fin {op.FreqFine}";
            _opLevelSliders[r].Value = op.OutputLevel;
            _opLevelTexts[r].Text = $"Lvl {op.OutputLevel}";
            _opDecaySliders[r].Value = op.EgRate2;
            _opDecayTexts[r].Text = $"R2 {op.EgRate2}";
        }
    }

    private void SetSlider(string key, double value, string formatted)
    {
        if (_paramControls.TryGetValue(key, out var ctrl))
        {
            ctrl.Slider.Value = Math.Clamp(value, ctrl.Slider.Minimum, ctrl.Slider.Maximum);
            ctrl.ValueText.Text = formatted;
        }
    }

    private void RenderWaveformPreview()
    {
        WaveformCanvas.Children.Clear();
        double w = WaveformCanvas.ActualWidth;
        double h = WaveformCanvas.ActualHeight;
        if (w < 10 || h < 10) return;

        var vp = _currentKit.Voices[_selectedTrack];
        var sample = _audioEngine.Sequencer.GetVoiceSample(_selectedTrack);
        int previewLen = (int)Math.Clamp(Dx7Voice.SampleRate * (vp.GateMs / 1000.0 + 0.14), 3000, 22050);
        float[] wave = Dx7Voice.RenderPreviewWaveform(vp, sample, previewLen);

        WaveformCanvas.Children.Add(new Line { X1 = 0, X2 = w, Y1 = h / 2.0, Y2 = h / 2.0, Stroke = BrushSubtleBorder, StrokeThickness = 1 });

        var poly = new Polyline { Stroke = _trackBrushes[_selectedTrack], StrokeThickness = 1.5 };
        int points = Math.Max(60, (int)w);
        double step = (double)wave.Length / points;
        for (int i = 0; i < points; i++)
        {
            int idx = Math.Min(wave.Length - 1, (int)(i * step));
            double x = (i / (double)(points - 1)) * w;
            double y = h / 2.0 - wave[idx] * (h * 0.44);
            poly.Points.Add(new Point(x, y));
        }

        WaveformCanvas.Children.Add(poly);
        WaveformHintText.Text = $"{vp.Dx7.Name} | Note {FormatMidiNote(vp.TriggerMidiNote)} | FB {vp.Dx7.Feedback}";
    }

    private void UiTimer_Tick(object? sender, EventArgs e)
    {
        int currentStep = _audioEngine.Sequencer.CurrentStep;
        if (currentStep != _lastHighlightedStep)
        {
            int prev = _lastHighlightedStep;
            _lastHighlightedStep = currentStep;

            if (prev >= 0 && prev / VisibleSteps == _currentPage)
            {
                int col = prev % VisibleSteps;
                for (int t = 0; t < DrumTrackInfo.TrackCount; t++) UpdateStepButtonVisual(t, col);
            }
            if (currentStep >= 0 && currentStep / VisibleSteps == _currentPage)
            {
                int col = currentStep % VisibleSteps;
                for (int t = 0; t < DrumTrackInfo.TrackCount; t++) UpdateStepButtonVisual(t, col);
            }
        }

        for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
        {
            long counter = _audioEngine.Sequencer.GetTrackFlashCounter(t);
            if (counter != _lastFlashCounters[t])
            {
                _lastFlashCounters[t] = counter;
                _padFlashFrames[t] = 5;
                _padButtons[t].Background = _trackBrushes[t];
                _padButtons[t].Foreground = Brushes.White;
            }
            else if (_padFlashFrames[t] > 0)
            {
                _padFlashFrames[t]--;
                if (_padFlashFrames[t] == 0)
                {
                    _padButtons[t].Background = BrushControl;
                    _padButtons[t].Foreground = BrushTextDark;
                }
            }
        }
    }

    private void TogglePlayStop()
    {
        if (_audioEngine.Sequencer.IsPlaying)
        {
            _audioEngine.Sequencer.Stop();
            PlayStopButton.Content = "▶  Play";
            PlayStopButton.Background = BrushAppleBlue;
            PlayStopButton.BorderBrush = BrushAppleBlue;
            PlayStopButton.Foreground = Brushes.White;
            RefreshStepGrid();
        }
        else
        {
            _audioEngine.Sequencer.Start();
            PlayStopButton.Content = "■  Stop";
            PlayStopButton.Background = BrushMuted;
            PlayStopButton.BorderBrush = BrushMuted;
            PlayStopButton.Foreground = Brushes.White;
        }
    }

    // Cartridge & Patch Live Browser Handlers
    private void CartridgeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressUiEvents || CartridgeCombo.SelectedIndex < 0) return;
        _selectedCartridgeIndex = CartridgeCombo.SelectedIndex;
        ApplyCartridgePatch(_selectedTrack, 0);
    }

    private void PrevCartButton_Click(object sender, RoutedEventArgs e)
    {
        if (_cartridges.Count <= 1) return;
        _selectedCartridgeIndex = (_selectedCartridgeIndex - 1 + _cartridges.Count) % _cartridges.Count;
        RefreshCartridgeCombo();
        ApplyCartridgePatch(_selectedTrack, 0);
    }

    private void NextCartButton_Click(object sender, RoutedEventArgs e)
    {
        if (_cartridges.Count <= 1) return;
        _selectedCartridgeIndex = (_selectedCartridgeIndex + 1) % _cartridges.Count;
        RefreshCartridgeCombo();
        ApplyCartridgePatch(_selectedTrack, 0);
    }

    private void PatchCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressUiEvents || PatchCombo.SelectedIndex < 0) return;
        ApplyCartridgePatch(_selectedTrack, PatchCombo.SelectedIndex);
    }

    private void PrevPatchButton_Click(object sender, RoutedEventArgs e)
    {
        var cart = _cartridges[_selectedCartridgeIndex];
        if (cart.Patches.Count == 0) return;
        int next = (_trackPatchIndex[_selectedTrack] - 1 + cart.Patches.Count) % cart.Patches.Count;
        ApplyCartridgePatch(_selectedTrack, next);
    }

    private void NextPatchButton_Click(object sender, RoutedEventArgs e)
    {
        var cart = _cartridges[_selectedCartridgeIndex];
        if (cart.Patches.Count == 0) return;
        int next = (_trackPatchIndex[_selectedTrack] + 1) % cart.Patches.Count;
        ApplyCartridgePatch(_selectedTrack, next);
    }

    private void ApplyCartridgePatch(int trackIndex, int patchIndex)
    {
        var cart = _cartridges[_selectedCartridgeIndex];
        if (patchIndex < 0 || patchIndex >= cart.Patches.Count) return;

        _trackPatchIndex[trackIndex] = patchIndex;
        var vp = _currentKit.Voices[trackIndex];
        vp.Dx7 = cart.Patches[patchIndex].Clone();
        if (vp.SourceMode == VoiceSourceMode.Sample) vp.SourceMode = VoiceSourceMode.FmSynth;

        RefreshTrackControls();
        RefreshVoiceEditor();
        if (!_audioEngine.Sequencer.IsPlaying)
        {
            _audioEngine.Sequencer.TriggerManual(trackIndex, 0.95);
        }
        StatusMessageText.Text = $"[{cart.Name}] {patchIndex + 1:00}: {vp.Dx7.Name} → {DrumTrackInfo.GetShortName((DrumTrackType)trackIndex)}";
    }

    private void LoadSyxFileButton_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "Load Yamaha DX7 SysEx Cartridge (.syx)",
            Filter = "DX7 SysEx Files (*.syx)|*.syx|All Files (*.*)|*.*",
            Multiselect = true
        };
        if (dlg.ShowDialog() == true)
        {
            LoadSyxFiles(dlg.FileNames);
        }
    }

    private void LoadSyxFolderButton_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFolderDialog { Title = "Select Folder Containing DX7 .syx Cartridges" };
        if (dlg.ShowDialog() == true)
        {
            var files = Directory.EnumerateFiles(dlg.FolderName, "*.syx", SearchOption.AllDirectories)
                .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                .Take(200)
                .ToArray();
            if (files.Length == 0)
            {
                MessageBox.Show("No .syx files found in the selected folder.", "DX7 Cartridge Folder", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            LoadSyxFiles(files);
        }
    }

    private void LoadSyxFiles(IEnumerable<string> paths)
    {
        int loaded = 0;
        int firstNewIndex = -1;
        foreach (string path in paths)
        {
            try
            {
                var cart = Dx7SysexParser.LoadFromFile(path);
                if (cart.Patches.Count > 0)
                {
                    if (firstNewIndex < 0) firstNewIndex = _cartridges.Count;
                    _cartridges.Add(cart);
                    loaded++;
                }
            }
            catch
            {
                // Skip invalid/non-DX7 syx files silently during batch folder loads
            }
        }

        if (loaded > 0)
        {
            _selectedCartridgeIndex = firstNewIndex;
            RefreshCartridgeCombo();
            ApplyCartridgePatch(_selectedTrack, 0);
            StatusMessageText.Text = $"Loaded {loaded} DX7 cartridge(s) ({_cartridges[_selectedCartridgeIndex].Patches.Count} patches ready — use Patch ◀ ▶ while looping!)";
        }
        else
        {
            MessageBox.Show("Could not parse any valid DX7 .syx files.", "DX7 SysEx Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void ExportSyxButton_Click(object sender, RoutedEventArgs e)
    {
        var vp = _currentKit.Voices[_selectedTrack];
        var dlg = new SaveFileDialog
        {
            Title = "Export DX7 Single Voice (.syx VCED)",
            Filter = "DX7 SysEx (*.syx)|*.syx",
            FileName = $"{vp.Dx7.Name.Trim().Replace(' ', '_')}.syx"
        };
        if (dlg.ShowDialog() == true)
        {
            File.WriteAllBytes(dlg.FileName, Dx7SysexParser.ExportVcedSingle(vp.Dx7));
            StatusMessageText.Text = $"Exported DX7 voice '{vp.Dx7.Name}' to {System.IO.Path.GetFileName(dlg.FileName)}";
        }
    }

    private void LoadMidiButton_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "Import Standard MIDI Drum Pattern (.mid)",
            Filter = "MIDI Files (*.mid;*.midi)|*.mid;*.midi|All Files (*.*)|*.*"
        };
        if (dlg.ShowDialog() == true)
        {
            LoadMidiFile(dlg.FileName);
        }
    }

    private void LoadMidiFile(string filePath)
    {
        try
        {
            _currentPattern = MidiDrumImporter.LoadFromFile(filePath);
            _audioEngine.Sequencer.SetPattern(_currentPattern);
            RefreshAllUi();
            StatusMessageText.Text = $"Imported MIDI '{System.IO.Path.GetFileName(filePath)}' ({_currentPattern.Bpm:0} BPM, {_currentPattern.StepCount} steps)";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to import MIDI file:\n{ex.Message}", "MIDI Import Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Window_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void Window_Drop(object sender, DragEventArgs e)
    {
        if (e.Data.GetData(DataFormats.FileDrop) is not string[] files || files.Length == 0) return;
        HandleDroppedFiles(files, _selectedTrack);
    }

    private void OnTrackFileDrop(int trackIndex, DragEventArgs e)
    {
        e.Handled = true;
        if (e.Data.GetData(DataFormats.FileDrop) is not string[] files || files.Length == 0) return;
        HandleDroppedFiles(files, trackIndex);
    }

    private void HandleDroppedFiles(string[] files, int targetTrack)
    {
        var syxFiles = files.Where(f => f.EndsWith(".syx", StringComparison.OrdinalIgnoreCase)).ToList();
        if (syxFiles.Count > 0)
        {
            SelectTrack(targetTrack);
            LoadSyxFiles(syxFiles);
            return;
        }

        string first = files[0];
        if (first.EndsWith(".mid", StringComparison.OrdinalIgnoreCase) || first.EndsWith(".midi", StringComparison.OrdinalIgnoreCase))
        {
            LoadMidiFile(first);
            return;
        }

        if (Directory.Exists(first))
        {
            var dirSyx = Directory.EnumerateFiles(first, "*.syx", SearchOption.AllDirectories).Take(200).ToList();
            if (dirSyx.Count > 0) { LoadSyxFiles(dirSyx); return; }
        }

        LoadSampleIntoTrack(targetTrack, first);
    }

    private void TabMacroButton_Click(object sender, RoutedEventArgs e) { _showingOperatorsTab = false; RefreshAllUi(); }
    private void TabOpsButton_Click(object sender, RoutedEventArgs e) { _showingOperatorsTab = true; RefreshAllUi(); }
    private void PlayStopButton_Click(object sender, RoutedEventArgs e) => TogglePlayStop();

    private void BpmSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_suppressUiEvents || _currentPattern == null) return;
        _currentPattern.Bpm = Math.Round(e.NewValue);
        BpmText.Text = $"{_currentPattern.Bpm:0}";
    }

    private void SwingSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_suppressUiEvents || _currentPattern == null) return;
        _currentPattern.SwingPercent = Math.Round(e.NewValue);
        SwingText.Text = $"{_currentPattern.SwingPercent:0}%";
    }

    private void MasterVolSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_audioEngine != null) _audioEngine.Sequencer.MasterVolume = e.NewValue;
    }

    private void StepCountButton_Click(object sender, RoutedEventArgs e)
    {
        _currentPattern.StepCount = _currentPattern.StepCount == 16 ? 32 : 16;
        if (_currentPattern.StepCount == 32)
        {
            bool bar2Empty = true;
            for (int t = 0; t < DrumTrackInfo.TrackCount && bar2Empty; t++)
                for (int s = 16; s < 32; s++)
                    if (_currentPattern.Tracks[t][s].Velocity > 0) { bar2Empty = false; break; }
            if (bar2Empty)
            {
                for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
                    for (int s = 0; s < 16; s++)
                        _currentPattern.Tracks[t][s + 16] = _currentPattern.Tracks[t][s].Clone();
            }
        }
        RefreshAllUi();
    }

    private void PageAButton_Click(object sender, RoutedEventArgs e) { _currentPage = 0; RefreshAllUi(); }
    private void PageBButton_Click(object sender, RoutedEventArgs e) { if (_currentPattern.StepCount > 16) { _currentPage = 1; RefreshAllUi(); } }

    private void KitCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressUiEvents || KitCombo.SelectedIndex < 0) return;
        _baseKit = BuiltInKits.All[KitCombo.SelectedIndex].Clone();
        _currentKit = _baseKit.Clone();
        _audioEngine.Sequencer.SetKit(_currentKit);
        RefreshAllUi();
        StatusMessageText.Text = $"Loaded DX7 Kit: {_currentKit.Name}";
    }

    private void PatternCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressUiEvents || PatternCombo.SelectedIndex < 0) return;
        _currentPattern = BuiltInPatterns.All[PatternCombo.SelectedIndex].Clone();
        _audioEngine.Sequencer.SetPattern(_currentPattern);
        RefreshAllUi();
        StatusMessageText.Text = $"Loaded Pattern: {_currentPattern.Name} ({_currentPattern.Bpm:0} BPM)";
    }

    private void RandomizeKitButton_Click(object sender, RoutedEventArgs e)
    {
        for (int t = 0; t < DrumTrackInfo.TrackCount; t++) VoiceRandomizer.RandomizeVoice(_currentKit.Voices[t]);
        RefreshTrackControls();
        RefreshVoiceEditor();
        StatusMessageText.Text = "Randomized all 10 DX7 6-Op drum voices!";
    }

    private void ClearPatternButton_Click(object sender, RoutedEventArgs e)
    {
        for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
            for (int s = 0; s < DrumPattern.MaxSteps; s++)
                _currentPattern.Tracks[t][s] = new StepCell();
        RefreshStepGrid();
    }

    private void SourceModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressUiEvents || SourceModeCombo.SelectedIndex < 0) return;
        _currentKit.Voices[_selectedTrack].SourceMode = (VoiceSourceMode)SourceModeCombo.SelectedIndex;
        RenderWaveformPreview();
    }

    private void AuditionVoiceButton_Click(object sender, RoutedEventArgs e) => _audioEngine.Sequencer.TriggerManual(_selectedTrack, 0.95);

    private void RandomizeSelectedVoiceButton_Click(object sender, RoutedEventArgs e)
    {
        VoiceRandomizer.RandomizeVoice(_currentKit.Voices[_selectedTrack]);
        RefreshTrackControls();
        RefreshVoiceEditor();
        if (!_audioEngine.Sequencer.IsPlaying) _audioEngine.Sequencer.TriggerManual(_selectedTrack, 0.95);
    }

    private void LoadVoiceWavButton_Click(object sender, RoutedEventArgs e) => LoadWavForTrackViaDialog(_selectedTrack);
    private void PrevWavFileButton_Click(object sender, RoutedEventArgs e) => StepFolderWavSample(_selectedTrack, -1);
    private void NextWavFileButton_Click(object sender, RoutedEventArgs e) => StepFolderWavSample(_selectedTrack, +1);

    private void ClearVoiceWavButton_Click(object sender, RoutedEventArgs e)
    {
        _audioEngine.ClearSampleForTrack(_selectedTrack);
        _currentKit.Voices[_selectedTrack].SamplePath = null;
        _currentKit.Voices[_selectedTrack].SourceMode = VoiceSourceMode.FmSynth;
        RefreshTrackControls();
        RefreshVoiceEditor();
    }

    private void StepFolderWavSample(int trackIndex, int delta)
    {
        var current = _audioEngine.Sequencer.GetVoiceSample(trackIndex);
        if (current == null) return;
        string? dir = System.IO.Path.GetDirectoryName(current.FilePath);
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;

        var audioExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".wav", ".mp3", ".aiff", ".aif" };
        var files = Directory.EnumerateFiles(dir).Where(f => audioExts.Contains(System.IO.Path.GetExtension(f)))
            .OrderBy(f => f, StringComparer.OrdinalIgnoreCase).ToList();
        if (files.Count <= 1) return;

        int idx = files.FindIndex(f => string.Equals(f, current.FilePath, StringComparison.OrdinalIgnoreCase));
        LoadSampleIntoTrack(trackIndex, files[((idx < 0 ? 0 : idx) + delta + files.Count) % files.Count]);
    }

    private void LoadWavForTrackViaDialog(int trackIndex)
    {
        var dlg = new OpenFileDialog
        {
            Title = $"Load Audio Sample for {DrumTrackInfo.GetDisplayName((DrumTrackType)trackIndex)}",
            Filter = "Audio Files (*.wav;*.mp3;*.aiff)|*.wav;*.mp3;*.aiff|All Files (*.*)|*.*"
        };
        if (dlg.ShowDialog() == true) LoadSampleIntoTrack(trackIndex, dlg.FileName);
    }

    private void LoadSampleIntoTrack(int trackIndex, string filePath)
    {
        try
        {
            var buf = _audioEngine.LoadSampleForTrack(trackIndex, filePath);
            var vp = _currentKit.Voices[trackIndex];
            vp.SamplePath = filePath;
            if (vp.SourceMode == VoiceSourceMode.FmSynth) vp.SourceMode = VoiceSourceMode.Hybrid;
            SelectTrack(trackIndex);
            if (!_audioEngine.Sequencer.IsPlaying) _audioEngine.Sequencer.TriggerManual(trackIndex, 0.95);
            StatusMessageText.Text = $"Loaded WAV '{buf.FileName}' ({vp.SourceMode})";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load audio sample:\n{ex.Message}", "Load Sample Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SaveJsonButton_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Title = "Save FM-TEK DX7 Project", Filter = "FM-TEK Project (*.json)|*.json", FileName = "fm-tek-dx7-project.json" };
        if (dlg.ShowDialog() == true)
        {
            PresetStorage.SaveProject(dlg.FileName, new ProjectPreset { Kit = _currentKit, Pattern = _currentPattern });
            StatusMessageText.Text = $"Saved project to {System.IO.Path.GetFileName(dlg.FileName)}";
        }
    }

    private void LoadJsonButton_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Title = "Load FM-TEK DX7 Project", Filter = "FM-TEK Project (*.json)|*.json" };
        if (dlg.ShowDialog() == true)
        {
            try
            {
                var preset = PresetStorage.LoadProject(dlg.FileName);
                _currentKit = preset.Kit;
                _baseKit = preset.Kit.Clone();
                _currentPattern = preset.Pattern;
                _audioEngine.Sequencer.SetKit(_currentKit);
                _audioEngine.Sequencer.SetPattern(_currentPattern);
                for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
                {
                    string? path = _currentKit.Voices[t].SamplePath;
                    if (!string.IsNullOrWhiteSpace(path) && File.Exists(path)) _audioEngine.LoadSampleForTrack(t, path);
                    else _audioEngine.ClearSampleForTrack(t);
                }
                RefreshAllUi();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load project:\n{ex.Message}", "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void ExportLoopWavButton_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Title = "Export Pattern Loop as WAV", Filter = "WAV Audio (*.wav)|*.wav", FileName = $"fmtek-dx7-{_currentPattern.Bpm:0}bpm.wav" };
        if (dlg.ShowDialog() == true)
        {
            var samples = Enumerable.Range(0, DrumTrackInfo.TrackCount).Select(i => _audioEngine.Sequencer.GetVoiceSample(i)).ToList();
            WavExporter.ExportPatternLoop(dlg.FileName, _currentKit, _currentPattern, samples, repeatCount: 2, masterVolume: MasterVolSlider.Value);
            StatusMessageText.Text = $"Exported WAV loop: {System.IO.Path.GetFileName(dlg.FileName)}";
        }
    }

    private void ExportHitWavButton_Click(object sender, RoutedEventArgs e)
    {
        var vp = _currentKit.Voices[_selectedTrack];
        var dlg = new SaveFileDialog { Title = "Export DX7 One-Shot WAV", Filter = "WAV Audio (*.wav)|*.wav", FileName = $"dx7-{vp.Dx7.Name.Trim().Replace(' ', '_')}.wav" };
        if (dlg.ShowDialog() == true)
        {
            WavExporter.ExportVoiceOneShot(dlg.FileName, vp, _audioEngine.Sequencer.GetVoiceSample(_selectedTrack));
            StatusMessageText.Text = $"Exported WAV one-shot: {System.IO.Path.GetFileName(dlg.FileName)}";
        }
    }

    private void HelpButton_Click(object sender, RoutedEventArgs e) => OpenHelp();

    private void OpenHelp()
    {
        string baseDir = AppContext.BaseDirectory;
        string helpPath = System.IO.Path.Combine(baseDir, "Help", "index.html");
        if (!File.Exists(helpPath))
        {
            string? devRoot = Directory.GetParent(baseDir)?.Parent?.Parent?.Parent?.FullName;
            if (devRoot != null)
            {
                string alt = System.IO.Path.Combine(devRoot, "Help", "index.html");
                if (File.Exists(alt)) helpPath = alt;
            }
        }
        if (File.Exists(helpPath))
        {
            Process.Start(new ProcessStartInfo(helpPath) { UseShellExecute = true });
        }
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        string[] args = Environment.GetCommandLineArgs();
        int idx = Array.IndexOf(args, "--capture-help");
        if (idx >= 0 && idx + 1 < args.Length)
        {
            await CaptureHelpScreenshotsAsync(args[idx + 1]);
            Application.Current.Shutdown(0);
        }
    }

    private async Task CaptureHelpScreenshotsAsync(string outDir)
    {
        Directory.CreateDirectory(outDir);
        await Task.Delay(300);

        void SaveElement(FrameworkElement element, string fileName)
        {
            element.UpdateLayout();
            var dpi = VisualTreeHelper.GetDpi(element);
            double w = element.ActualWidth;
            double h = element.ActualHeight;
            int pxW = Math.Max(1, (int)Math.Round(w * dpi.DpiScaleX));
            int pxH = Math.Max(1, (int)Math.Round(h * dpi.DpiScaleY));

            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xF5, 0xF5, 0xF7)), null, new Rect(0, 0, w, h));
                dc.DrawRectangle(new VisualBrush(element) { Stretch = Stretch.None }, null, new Rect(0, 0, w, h));
            }
            var rtb = new RenderTargetBitmap(pxW, pxH, dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
            rtb.Render(dv);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));
            using var fs = File.Create(System.IO.Path.Combine(outDir, fileName));
            encoder.Save(fs);
        }

        KitCombo.SelectedIndex = 0;
        PatternCombo.SelectedIndex = 0;
        SelectTrack(0);
        await Task.Delay(150);
        SaveElement((FrameworkElement)Content, "01-overview.png");
        SaveElement(TransportBarBorder, "02-transport-bar.png");
        SaveElement(SequencerSectionBorder, "03-sequencer-techno.png");
        SaveElement(VoiceEditorBorder, "04-fm-editor-kick.png");

        // 5. 6-Op Inspector tab view!
        _showingOperatorsTab = true;
        RefreshAllUi();
        await Task.Delay(120);
        SaveElement(VoiceEditorBorder, "05-fm-editor-hat.png");
        _showingOperatorsTab = false;
        RefreshAllUi();

        // 6. IDM / Glitch FM rolls
        PatternCombo.SelectedIndex = 9;
        await Task.Delay(120);
        SaveElement(SequencerSectionBorder, "06-sequencer-idm-rolls.png");

        // 7. 32-step Page B
        PatternCombo.SelectedIndex = 0;
        PageBButton_Click(this, new RoutedEventArgs());
        await Task.Delay(120);
        SaveElement(SequencerSectionBorder, "07-sequencer-32steps.png");
        PageAButton_Click(this, new RoutedEventArgs());

        // 8. DX7 Hyper Zap perc editor
        SelectTrack((int)DrumTrackType.FmPerc);
        await Task.Delay(120);
        SaveElement(VoiceEditorBorder, "08-fm-editor-perc-md.png");

        // 9. Hybrid WAV Sample mode
        SelectTrack((int)DrumTrackType.Snare);
        _currentKit.Voices[(int)DrumTrackType.Snare].SourceMode = VoiceSourceMode.Hybrid;
        RefreshVoiceEditor();
        SampleNameText.Text = "fm8_snare.wav";
        await Task.Delay(100);
        SaveElement(VoiceEditorBorder, "09-hybrid-sample.png");

        // 10. Full view: Industrial Metal DX7 kit
        KitCombo.SelectedIndex = 2;
        PatternCombo.SelectedIndex = 3;
        _currentKit.Voices[(int)DrumTrackType.Clap].IsMuted = true;
        _currentKit.Voices[(int)DrumTrackType.Kick].IsSolo = true;
        SelectTrack((int)DrumTrackType.Cowbell);
        RefreshAllUi();
        await Task.Delay(120);
        SaveElement((FrameworkElement)Content, "10-industrial-kit.png");
    }

    private void WaveformCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => RenderWaveformPreview();

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F1) { OpenHelp(); e.Handled = true; return; }
        if (e.Key == Key.Space) { TogglePlayStop(); e.Handled = true; return; }

        int? track = e.Key switch
        {
            Key.D1 => 0, Key.D2 => 1, Key.D3 => 2, Key.D4 => 3, Key.D5 => 4,
            Key.D6 => 5, Key.D7 => 6, Key.D8 => 7, Key.D9 => 8, Key.D0 => 9,
            _ => null
        };
        if (track.HasValue)
        {
            SelectTrack(track.Value);
            _audioEngine.Sequencer.TriggerManual(track.Value, 0.95);
            e.Handled = true;
        }
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _uiTimer.Stop();
        _audioEngine.Dispose();
    }
}
