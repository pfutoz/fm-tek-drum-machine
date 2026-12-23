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
using FmDrumMachine.Audio.Export;
using FmDrumMachine.Core.Models;
using FmDrumMachine.Core.Presets;
using FmDrumMachine.Core.Storage;
using Microsoft.Win32;

namespace FmDrumMachine.App;

public partial class MainWindow : Window
{
    private const int VisibleSteps = 16;

    private readonly DrumAudioEngine _audioEngine;
    private readonly DispatcherTimer _uiTimer;

    private DrumKit _currentKit;
    private DrumKit _baseKit;
    private DrumPattern _currentPattern;
    private int _selectedTrack;
    private int _currentPage; // 0 = steps 0..15, 1 = steps 16..31
    private int _lastHighlightedStep = -1;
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
    private readonly int[] _selectedVoicePresetIndex = new int[DrumTrackInfo.TrackCount];

    private readonly Dictionary<string, (Slider Slider, TextBlock ValueText)> _paramControls = new();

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
        PopulatePresetCombos();
        RefreshAllUi();

        _uiTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(20) };
        _uiTimer.Tick += UiTimer_Tick;
        _uiTimer.Start();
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

    private void BuildSequencerGrid()
    {
        StepHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(250) });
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
                Foreground = (s % 4 == 0)
                    ? BrushTextDark
                    : BrushTextMuted
            };
            Grid.SetColumn(tb, s + 1);
            StepHeaderGrid.Children.Add(tb);
            _stepHeaderLabels[s] = tb;
        }

        var trackHeaderLabel = new TextBlock
        {
            Text = "Tracks (Drop .WAV)",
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
            var trackType = (DrumTrackType)t;

            var rowBorder = new Border
            {
                CornerRadius = new CornerRadius(4),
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
            rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(246) });
            for (int s = 0; s < VisibleSteps; s++)
            {
                rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }

            // Left control strip per track
            var leftPanel = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            var padBtn = new Button
            {
                Content = $"{DrumTrackInfo.GetShortName(trackType)}  {DrumTrackInfo.GetDisplayName(trackType)}",
                Width = 128,
                Height = 30,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(8, 2, 4, 2),
                Margin = new Thickness(0, 0, 4, 0),
                BorderBrush = _trackBrushes[t],
                BorderThickness = new Thickness(3, 1, 1, 1),
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                ToolTip = "Click to select & audition voice"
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

            var wavBtn = new Button { Content = "WAV", Width = 32, Height = 28, Padding = new Thickness(0), Margin = new Thickness(0, 0, 3, 0), FontSize = 9, ToolTip = "Load custom WAV sample" };
            wavBtn.Click += (s, e) => LoadWavForTrackViaDialog(trackIndex);
            _wavButtons[t] = wavBtn;
            leftPanel.Children.Add(wavBtn);

            var diceBtn = new Button { Content = "🎲", Width = 24, Height = 28, Padding = new Thickness(0), FontSize = 11, ToolTip = "Randomize this FM voice" };
            diceBtn.Click += (s, e) =>
            {
                SelectTrack(trackIndex);
                VoiceRandomizer.RandomizeVoice(_currentKit.Voices[trackIndex]);
                RefreshVoiceEditor();
                _audioEngine.Sequencer.TriggerManual(trackIndex, 0.95);
            };
            leftPanel.Children.Add(diceBtn);

            Grid.SetColumn(leftPanel, 0);
            rowGrid.Children.Add(leftPanel);

            // 16 step buttons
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
        AddParamSlider("PitchHz", "Pitch (Hz)", 30, 1400, v => $"{v:0} Hz", (p, v) => p.PitchHz = v, p => p.PitchHz);
        AddParamSlider("DecayMs", "Decay (ms)", 15, 1200, v => $"{v:0} ms", (p, v) => p.DecayMs = v, p => p.DecayMs);
        AddParamSlider("PitchEnvAmount", "Pitch Env", 0, 48, v => $"{v:0} st", (p, v) => p.PitchEnvAmount = v, p => p.PitchEnvAmount);
        AddParamSlider("PitchEnvDecayMs", "P.Env Decay", 5, 200, v => $"{v:0} ms", (p, v) => p.PitchEnvDecayMs = v, p => p.PitchEnvDecayMs);
        AddParamSlider("FmRatio", "FM Ratio", 0.25, 8.0, v => $"{v:0.00}x", (p, v) => p.FmRatio = v, p => p.FmRatio);
        AddParamSlider("FmDepth", "FM Depth", 0.0, 12.0, v => $"{v:0.0}", (p, v) => p.FmDepth = v, p => p.FmDepth);

        AddParamSlider("FmDecayMs", "FM Decay", 5, 800, v => $"{v:0} ms", (p, v) => p.FmDecayMs = v, p => p.FmDecayMs);
        AddParamSlider("NoiseMix", "Noise Mix", 0.0, 1.0, v => $"{v * 100:0}%", (p, v) => p.NoiseMix = v, p => p.NoiseMix);
        AddParamSlider("FilterCutoff", "Tone / Filter", 0.05, 0.98, v => $"{v * 100:0}%", (p, v) => p.FilterCutoff = v, p => p.FilterCutoff);
        AddParamSlider("Drive", "Drive", 0.0, 1.0, v => $"{v * 100:0}%", (p, v) => p.Drive = v, p => p.Drive);
        AddParamSlider("DuckAmount", "Duck (Kick)", 0.0, 1.0, v => $"{v * 100:0}%", (p, v) => p.DuckAmount = v, p => p.DuckAmount);
        AddParamSlider("Level", "Track Level", 0.0, 1.0, v => $"{v * 100:0}%", (p, v) => p.Level = v, p => p.Level);
    }

    private void AddParamSlider(
        string key,
        string label,
        double min,
        double max,
        Func<double, string> formatter,
        Action<DrumVoiceParams, double> setter,
        Func<DrumVoiceParams, double> getter)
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

    private void OnStepMouseDown(int trackIndex, int visibleCol, MouseButtonEventArgs e)
    {
        e.Handled = true;
        int stepIndex = _currentPage * VisibleSteps + visibleCol;
        if (stepIndex >= _currentPattern.StepCount) return;

        var cell = _currentPattern.Tracks[trackIndex][stepIndex];

        if (e.ChangedButton == MouseButton.Right)
        {
            cell.Velocity = 0;
            cell.SubSteps = 1;
            cell.Probability = 100;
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
                cell.Probability = cell.Probability switch
                {
                    >= 100 => 75,
                    >= 75 => 50,
                    >= 50 => 25,
                    _ => 100
                };
            }
            else
            {
                // Cycle: Off -> Normal -> Accent -> Ghost -> Off
                cell.Velocity = cell.Velocity switch
                {
                    0 => 2,
                    2 => 3,
                    3 => 1,
                    _ => 0
                };
                if (cell.Velocity == 0)
                {
                    cell.SubSteps = 1;
                    cell.Probability = 100;
                }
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

        if (_currentPattern.StepCount <= 16 && _currentPage > 0)
        {
            _currentPage = 0;
        }
        PageBButton.IsEnabled = _currentPattern.StepCount > 16;
        PageAButton.Background = _currentPage == 0 ? BrushControl : Brushes.Transparent;
        PageAButton.FontWeight = _currentPage == 0 ? FontWeights.SemiBold : FontWeights.Normal;
        PageBButton.Background = _currentPage == 1 ? BrushControl : Brushes.Transparent;
        PageBButton.FontWeight = _currentPage == 1 ? FontWeights.SemiBold : FontWeights.Normal;

        for (int s = 0; s < VisibleSteps; s++)
        {
            _stepHeaderLabels[s].Text = (_currentPage * VisibleSteps + s + 1).ToString();
        }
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
        {
            for (int s = 0; s < VisibleSteps; s++)
            {
                UpdateStepButtonVisual(t, s);
            }
        }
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
        double alpha = cell.Velocity switch
        {
            1 => 0.35, // Ghost
            2 => 0.72, // Normal
            3 => 1.00, // Accent
            _ => 0.0
        };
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
        SelectedVoiceTitle.Text = $"{DrumTrackInfo.GetShortName(trackType)} — {DrumTrackInfo.GetDisplayName(trackType)}";

        var voicePresets = BuiltInVoicePresets.GetForTrack(trackType);
        VoicePresetCombo.ItemsSource = voicePresets.Select(x => x.Name).ToList();
        VoicePresetCombo.SelectedIndex = Math.Clamp(_selectedVoicePresetIndex[_selectedTrack], 0, voicePresets.Count - 1);

        SourceModeCombo.SelectedIndex = (int)vp.SourceMode;

        var sample = _audioEngine.Sequencer.GetVoiceSample(_selectedTrack);
        SampleNameText.Text = sample != null ? sample.FileName : "Drop .wav";
        SampleNameText.ToolTip = sample != null ? sample.FilePath : "Drag & drop a .wav/.mp3/.aiff file onto any track";
        ClearWavButton.IsEnabled = sample != null;
        PrevWavButton.IsEnabled = sample != null;
        NextWavButton.IsEnabled = sample != null;

        SetSlider("PitchHz", vp.PitchHz, $"{vp.PitchHz:0} Hz");
        SetSlider("DecayMs", vp.DecayMs, $"{vp.DecayMs:0} ms");
        SetSlider("PitchEnvAmount", vp.PitchEnvAmount, $"{vp.PitchEnvAmount:0} st");
        SetSlider("PitchEnvDecayMs", vp.PitchEnvDecayMs, $"{vp.PitchEnvDecayMs:0} ms");
        SetSlider("FmRatio", vp.FmRatio, $"{vp.FmRatio:0.00}x");
        SetSlider("FmDepth", vp.FmDepth, $"{vp.FmDepth:0.0}");
        SetSlider("FmDecayMs", vp.FmDecayMs, $"{vp.FmDecayMs:0} ms");
        SetSlider("NoiseMix", vp.NoiseMix, $"{vp.NoiseMix * 100:0}%");
        SetSlider("FilterCutoff", vp.FilterCutoff, $"{vp.FilterCutoff * 100:0}%");
        SetSlider("Drive", vp.Drive, $"{vp.Drive * 100:0}%");
        SetSlider("DuckAmount", vp.DuckAmount, $"{vp.DuckAmount * 100:0}%");
        SetSlider("Level", vp.Level, $"{vp.Level * 100:0}%");

        _suppressUiEvents = false;
        RenderWaveformPreview();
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
        int previewLen = (int)Math.Clamp(FmDrumVoice.SampleRate * (vp.DecayMs / 1000.0 + 0.08), 2205, 22050);
        float[] wave = FmDrumVoice.RenderPreviewWaveform(vp, sample, previewLen);

        // Center axis
        WaveformCanvas.Children.Add(new Line
        {
            X1 = 0,
            X2 = w,
            Y1 = h / 2.0,
            Y2 = h / 2.0,
            Stroke = BrushSubtleBorder,
            StrokeThickness = 1
        });

        var poly = new Polyline
        {
            Stroke = _trackBrushes[_selectedTrack],
            StrokeThickness = 1.5
        };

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
        WaveformHintText.Text = $"{vp.SourceMode} | {vp.PitchHz:0} Hz | Ratio {vp.FmRatio:0.00}x | Depth {vp.FmDepth:0.0}";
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
                for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
                    UpdateStepButtonVisual(t, col);
            }
            if (currentStep >= 0 && currentStep / VisibleSteps == _currentPage)
            {
                int col = currentStep % VisibleSteps;
                for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
                    UpdateStepButtonVisual(t, col);
            }
        }

        // Pad flash animations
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
        if (_audioEngine != null)
        {
            _audioEngine.Sequencer.MasterVolume = e.NewValue;
        }
    }

    private void StepCountButton_Click(object sender, RoutedEventArgs e)
    {
        _currentPattern.StepCount = _currentPattern.StepCount == 16 ? 32 : 16;
        if (_currentPattern.StepCount == 32)
        {
            // Copy bar 1 to bar 2 if bar 2 is empty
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
        StatusMessageText.Text = $"Loaded kit: {_currentKit.Name} — {_currentKit.Description}";
    }

    private void PatternCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressUiEvents || PatternCombo.SelectedIndex < 0) return;
        _currentPattern = BuiltInPatterns.All[PatternCombo.SelectedIndex].Clone();
        _audioEngine.Sequencer.SetPattern(_currentPattern);
        RefreshAllUi();
        StatusMessageText.Text = $"Loaded pattern: {_currentPattern.Name} ({_currentPattern.Genre}, {_currentPattern.Bpm:0} BPM)";
    }

    private void RandomizeKitButton_Click(object sender, RoutedEventArgs e)
    {
        for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
        {
            VoiceRandomizer.RandomizeVoice(_currentKit.Voices[t]);
        }
        RefreshVoiceEditor();
        StatusMessageText.Text = "Randomized all 10 FM drum voices!";
    }

    private void ClearPatternButton_Click(object sender, RoutedEventArgs e)
    {
        for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
        {
            for (int s = 0; s < DrumPattern.MaxSteps; s++)
            {
                _currentPattern.Tracks[t][s] = new StepCell();
            }
        }
        RefreshStepGrid();
        StatusMessageText.Text = "Pattern cleared.";
    }

    private void VoicePresetCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressUiEvents || VoicePresetCombo.SelectedIndex < 0) return;
        ApplyVoicePreset(_selectedTrack, VoicePresetCombo.SelectedIndex);
    }

    private void PrevVoicePresetButton_Click(object sender, RoutedEventArgs e)
    {
        var list = BuiltInVoicePresets.GetForTrack((DrumTrackType)_selectedTrack);
        int nextIdx = (_selectedVoicePresetIndex[_selectedTrack] - 1 + list.Count) % list.Count;
        ApplyVoicePreset(_selectedTrack, nextIdx);
    }

    private void NextVoicePresetButton_Click(object sender, RoutedEventArgs e)
    {
        var list = BuiltInVoicePresets.GetForTrack((DrumTrackType)_selectedTrack);
        int nextIdx = (_selectedVoicePresetIndex[_selectedTrack] + 1) % list.Count;
        ApplyVoicePreset(_selectedTrack, nextIdx);
    }

    private void ApplyVoicePreset(int trackIndex, int presetIndex)
    {
        var trackType = (DrumTrackType)trackIndex;
        var list = BuiltInVoicePresets.GetForTrack(trackType);
        if (presetIndex < 0 || presetIndex >= list.Count) return;

        _selectedVoicePresetIndex[trackIndex] = presetIndex;
        var current = _currentKit.Voices[trackIndex];
        var next = list[presetIndex].Params.Clone();

        // Preserve live mixer & sample routing so hot-swapping while looping is seamless
        next.IsMuted = current.IsMuted;
        next.IsSolo = current.IsSolo;
        next.SamplePath = current.SamplePath;
        next.SampleMix = current.SampleMix;
        next.SourceMode = current.SourceMode == VoiceSourceMode.Sample ? VoiceSourceMode.FmSynth : current.SourceMode;

        _currentKit.Voices[trackIndex] = next;
        RefreshVoiceEditor();

        // Audition immediately if stopped; if already looping, it hot-swaps seamlessly into the groove
        if (!_audioEngine.Sequencer.IsPlaying)
        {
            _audioEngine.Sequencer.TriggerManual(trackIndex, 0.95);
        }
        StatusMessageText.Text = $"{DrumTrackInfo.GetDisplayName(trackType)} → {list[presetIndex].Name}";
    }

    private void PrevWavFileButton_Click(object sender, RoutedEventArgs e) => StepFolderWavSample(_selectedTrack, -1);
    private void NextWavFileButton_Click(object sender, RoutedEventArgs e) => StepFolderWavSample(_selectedTrack, +1);

    private void StepFolderWavSample(int trackIndex, int delta)
    {
        var current = _audioEngine.Sequencer.GetVoiceSample(trackIndex);
        if (current == null) return;

        string? dir = System.IO.Path.GetDirectoryName(current.FilePath);
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;

        var audioExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".wav", ".mp3", ".aiff", ".aif" };
        var files = Directory.EnumerateFiles(dir)
            .Where(f => audioExts.Contains(System.IO.Path.GetExtension(f)))
            .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (files.Count <= 1) return;

        int idx = files.FindIndex(f => string.Equals(f, current.FilePath, StringComparison.OrdinalIgnoreCase));
        int nextIdx = ((idx < 0 ? 0 : idx) + delta + files.Count) % files.Count;
        LoadSampleIntoTrack(trackIndex, files[nextIdx]);
    }

    private void SourceModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressUiEvents || SourceModeCombo.SelectedIndex < 0) return;
        _currentKit.Voices[_selectedTrack].SourceMode = (VoiceSourceMode)SourceModeCombo.SelectedIndex;
        RenderWaveformPreview();
    }

    private void AuditionVoiceButton_Click(object sender, RoutedEventArgs e)
    {
        _audioEngine.Sequencer.TriggerManual(_selectedTrack, 0.95);
    }

    private void RandomizeSelectedVoiceButton_Click(object sender, RoutedEventArgs e)
    {
        VoiceRandomizer.RandomizeVoice(_currentKit.Voices[_selectedTrack]);
        RefreshVoiceEditor();
        _audioEngine.Sequencer.TriggerManual(_selectedTrack, 0.95);
    }

    private void ResetVoiceButton_Click(object sender, RoutedEventArgs e)
    {
        _currentKit.Voices[_selectedTrack] = _baseKit.Voices[_selectedTrack].Clone();
        RefreshVoiceEditor();
        _audioEngine.Sequencer.TriggerManual(_selectedTrack, 0.95);
    }

    private void LoadVoiceWavButton_Click(object sender, RoutedEventArgs e)
    {
        LoadWavForTrackViaDialog(_selectedTrack);
    }

    private void ClearVoiceWavButton_Click(object sender, RoutedEventArgs e)
    {
        _audioEngine.ClearSampleForTrack(_selectedTrack);
        _currentKit.Voices[_selectedTrack].SamplePath = null;
        _currentKit.Voices[_selectedTrack].SourceMode = VoiceSourceMode.FmSynth;
        RefreshTrackControls();
        RefreshVoiceEditor();
    }

    private void LoadWavForTrackViaDialog(int trackIndex)
    {
        var dlg = new OpenFileDialog
        {
            Title = $"Load Audio Sample for {DrumTrackInfo.GetDisplayName((DrumTrackType)trackIndex)}",
            Filter = "Audio Files (*.wav;*.mp3;*.aiff)|*.wav;*.mp3;*.aiff|All Files (*.*)|*.*"
        };
        if (dlg.ShowDialog() == true)
        {
            LoadSampleIntoTrack(trackIndex, dlg.FileName);
        }
    }

    private void OnTrackFileDrop(int trackIndex, DragEventArgs e)
    {
        if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
        {
            LoadSampleIntoTrack(trackIndex, files[0]);
        }
    }

    private void LoadSampleIntoTrack(int trackIndex, string filePath)
    {
        try
        {
            var buf = _audioEngine.LoadSampleForTrack(trackIndex, filePath);
            var vp = _currentKit.Voices[trackIndex];
            vp.SamplePath = filePath;
            if (vp.SourceMode == VoiceSourceMode.FmSynth)
            {
                vp.SourceMode = VoiceSourceMode.Hybrid;
            }
            SelectTrack(trackIndex);
            if (!_audioEngine.Sequencer.IsPlaying)
            {
                _audioEngine.Sequencer.TriggerManual(trackIndex, 0.95);
            }
            StatusMessageText.Text = $"Loaded sample '{buf.FileName}' into {DrumTrackInfo.GetDisplayName((DrumTrackType)trackIndex)} ({vp.SourceMode} mode).";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load audio sample:\n{ex.Message}", "Load Sample Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SaveJsonButton_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog
        {
            Title = "Save FM Drum Project",
            Filter = "FM Drum Project (*.json)|*.json",
            FileName = "my-fm-drum-project.json"
        };
        if (dlg.ShowDialog() == true)
        {
            PresetStorage.SaveProject(dlg.FileName, new ProjectPreset { Kit = _currentKit, Pattern = _currentPattern });
            StatusMessageText.Text = $"Saved project to {System.IO.Path.GetFileName(dlg.FileName)}";
        }
    }

    private void LoadJsonButton_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "Load FM Drum Project",
            Filter = "FM Drum Project (*.json)|*.json"
        };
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

                // Reload any referenced user samples if present on disk
                for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
                {
                    string? path = _currentKit.Voices[t].SamplePath;
                    if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                    {
                        _audioEngine.LoadSampleForTrack(t, path);
                    }
                    else
                    {
                        _audioEngine.ClearSampleForTrack(t);
                    }
                }

                RefreshAllUi();
                StatusMessageText.Text = $"Loaded project from {System.IO.Path.GetFileName(dlg.FileName)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load project:\n{ex.Message}", "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void ExportLoopWavButton_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog
        {
            Title = "Export Pattern Loop as WAV (2 Bars)",
            Filter = "WAV Audio (*.wav)|*.wav",
            FileName = $"fm-loop-{_currentPattern.Bpm:0}bpm.wav"
        };
        if (dlg.ShowDialog() == true)
        {
            var samples = Enumerable.Range(0, DrumTrackInfo.TrackCount)
                .Select(i => _audioEngine.Sequencer.GetVoiceSample(i))
                .ToList();
            WavExporter.ExportPatternLoop(dlg.FileName, _currentKit, _currentPattern, samples, repeatCount: 2, masterVolume: MasterVolSlider.Value);
            StatusMessageText.Text = $"Exported 2-bar WAV loop: {System.IO.Path.GetFileName(dlg.FileName)}";
        }
    }

    private void ExportHitWavButton_Click(object sender, RoutedEventArgs e)
    {
        var trackType = (DrumTrackType)_selectedTrack;
        var dlg = new SaveFileDialog
        {
            Title = $"Export {DrumTrackInfo.GetDisplayName(trackType)} One-Shot WAV",
            Filter = "WAV Audio (*.wav)|*.wav",
            FileName = $"fm-{DrumTrackInfo.GetShortName(trackType).ToLowerInvariant()}.wav"
        };
        if (dlg.ShowDialog() == true)
        {
            WavExporter.ExportVoiceOneShot(dlg.FileName, _currentKit.Voices[_selectedTrack], _audioEngine.Sequencer.GetVoiceSample(_selectedTrack));
            StatusMessageText.Text = $"Exported one-shot WAV: {System.IO.Path.GetFileName(dlg.FileName)}";
        }
    }

    private void WaveformCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => RenderWaveformPreview();

    private void HelpButton_Click(object sender, RoutedEventArgs e) => OpenHelp();

    private void OpenHelp()
    {
        string baseDir = AppContext.BaseDirectory;
        string helpPath = System.IO.Path.Combine(baseDir, "Help", "index.html");
        if (!File.Exists(helpPath))
        {
            // Fallback when running from IDE or nested bin folder
            string? devRoot = Directory.GetParent(baseDir)?.Parent?.Parent?.Parent?.FullName;
            if (devRoot != null)
            {
                string alt = System.IO.Path.Combine(devRoot, "Help", "index.html");
                if (File.Exists(alt)) helpPath = alt;
            }
        }

        if (!File.Exists(helpPath))
        {
            MessageBox.Show($"Help file not found:\n{helpPath}", "Help", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(helpPath) { UseShellExecute = true });
            StatusMessageText.Text = "Opened HTML Help in default browser (F1).";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not open help:\n{ex.Message}", "Help Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        string[] args = Environment.GetCommandLineArgs();
        int idx = Array.IndexOf(args, "--capture-help");
        if (idx >= 0 && idx + 1 < args.Length)
        {
            string outDir = args[idx + 1];
            await CaptureHelpScreenshotsAsync(outDir);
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

        // 1. Full overview (FM Techno + 4-on-the-Floor Techno)
        KitCombo.SelectedIndex = 0;
        PatternCombo.SelectedIndex = 0;
        SelectTrack(0);
        await Task.Delay(150);
        SaveElement((FrameworkElement)Content, "01-overview.png");

        // 2. Top transport & preset bar close-up
        SaveElement(TransportBarBorder, "02-transport-bar.png");

        // 3. Sequencer close-up (Techno pattern)
        SaveElement(SequencerSectionBorder, "03-sequencer-techno.png");

        // 4. FM Voice Editor: BD - FM Kick
        SaveElement(VoiceEditorBorder, "04-fm-editor-kick.png");

        // 5. FM Voice Editor: CH - Closed Hat (metallic 6-op FM)
        SelectTrack((int)DrumTrackType.ClosedHat);
        await Task.Delay(100);
        SaveElement(VoiceEditorBorder, "05-fm-editor-hat.png");

        // 6. Sequencer: IDM / Glitch FM (rolls 2x/3x + probability %)
        PatternCombo.SelectedIndex = 8; // IDM / Glitch FM
        await Task.Delay(150);
        SaveElement(SequencerSectionBorder, "06-sequencer-idm-rolls.png");

        // 7. 32-step mode Page B (steps 17-32)
        PatternCombo.SelectedIndex = 0;
        StepCountButton_Click(this, new RoutedEventArgs());
        PageBButton_Click(this, new RoutedEventArgs());
        await Task.Delay(150);
        SaveElement(SequencerSectionBorder, "07-sequencer-32steps.png");
        // Restore 16-step mode
        StepCountButton_Click(this, new RoutedEventArgs());

        // 8. MD / Chiptune FM kit + FM Perc / Zap editor
        KitCombo.SelectedIndex = 2; // MD / Chiptune FM
        SelectTrack((int)DrumTrackType.FmPerc);
        await Task.Delay(150);
        SaveElement(VoiceEditorBorder, "08-fm-editor-perc-md.png");

        // 9. Hybrid WAV Sample mode preview
        SelectTrack((int)DrumTrackType.Snare);
        _currentKit.Voices[(int)DrumTrackType.Snare].SourceMode = VoiceSourceMode.Hybrid;
        RefreshVoiceEditor();
        SampleNameText.Text = "WAV: fm8_snare_crisp.wav (Hybrid Mix)";
        await Task.Delay(100);
        SaveElement(VoiceEditorBorder, "09-hybrid-sample.png");

        // 10. Full view: Industrial Metal kit + Hard Acid / Industrial pattern + Mute/Solo active
        KitCombo.SelectedIndex = 3; // Industrial Metal
        PatternCombo.SelectedIndex = 1; // Hard Acid / Industrial
        _currentKit.Voices[(int)DrumTrackType.Clap].IsMuted = true;
        _currentKit.Voices[(int)DrumTrackType.Kick].IsSolo = true;
        SelectTrack((int)DrumTrackType.Cowbell);
        RefreshAllUi();
        await Task.Delay(150);
        SaveElement((FrameworkElement)Content, "10-industrial-kit.png");
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F1)
        {
            OpenHelp();
            e.Handled = true;
            return;
        }

        if (e.Key == Key.Space)
        {
            TogglePlayStop();
            e.Handled = true;
            return;
        }

        // Number keys 1..9, 0 audition tracks 0..9
        int? track = e.Key switch
        {
            Key.D1 => 0,
            Key.D2 => 1,
            Key.D3 => 2,
            Key.D4 => 3,
            Key.D5 => 4,
            Key.D6 => 5,
            Key.D7 => 6,
            Key.D8 => 7,
            Key.D9 => 8,
            Key.D0 => 9,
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
