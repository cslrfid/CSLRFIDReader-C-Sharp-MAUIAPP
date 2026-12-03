using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CSLHandheldReader_C_Sharp_MAUIAPP.Services;

namespace CSLHandheldReader_C_Sharp_MAUIAPP.Maui.ViewModels
{
    /// <summary>
    /// One row of the power sequencing table.
    /// </summary>
    public partial class PowerSequencingLevel : ObservableObject
    {
        [ObservableProperty]
        public partial string Title { get; set; } = "Power";

        [ObservableProperty]
        public partial string Power { get; set; } = "300";

        [ObservableProperty]
        public partial string Dwell { get; set; } = "2000";

        [ObservableProperty]
        public partial bool IsVisible { get; set; }
    }

    public partial class ViewModelSettingPowerSequencing : SettingsViewModelBase
    {
        public const int MaxPowerLevels = 16;
        private const uint PowerMax = 320;
        private const uint DwellMax = 3000;

        private int _numberOfPower;

        public ObservableCollection<PowerSequencingLevel> Levels { get; } = new ObservableCollection<PowerSequencingLevel>();

        [ObservableProperty]
        public partial string NumberOfPowerText { get; set; } = "0";

        public ViewModelSettingPowerSequencing(IMauiDialogService dialog) : base(dialog)
        {
            for (int i = 0; i < MaxPowerLevels; i++)
            {
                Levels.Add(new PowerSequencingLevel { Title = $"Power {i + 1} :" });
            }
        }

        public override void OnAppearing()
        {
            base.OnAppearing();
            Load();
        }

        /// <summary>
        /// Reads the power sequencing configuration of the connected reader.
        /// </summary>
        public void Load()
        {
            var config = Config;
            if (config == null)
                return;

            _numberOfPower = Math.Clamp(config.RFID_PowerSequencing_NumberofPower, 0, MaxPowerLevels);
            NumberOfPowerText = _numberOfPower.ToString();

            for (int i = 0; i < MaxPowerLevels; i++)
            {
                Levels[i].Power = config.RFID_PowerSequencing_Level[i].ToString();
                Levels[i].Dwell = config.RFID_PowerSequencing_DWell[i].ToString();
            }

            UpdateVisibility();
        }

        partial void OnNumberOfPowerTextChanged(string value)
        {
            // React while typing, but only accept values that are already valid.
            if (int.TryParse(value, out var parsed) && parsed >= 0 && parsed <= MaxPowerLevels)
            {
                _numberOfPower = parsed;
                UpdateVisibility();
            }
        }

        /// <summary>
        /// Called when the "Number of Power Level" entry loses focus: clamps the value and
        /// reports an invalid entry to the user.
        /// </summary>
        public async Task ApplyNumberOfPowerAsync()
        {
            if (!int.TryParse(NumberOfPowerText, out var parsed))
            {
                NumberOfPowerText = _numberOfPower.ToString();
                await Dialog.ShowAlertAsync("Value not valid!!!", "", "OK");
                return;
            }

            if (parsed < 0 || parsed > MaxPowerLevels)
            {
                _numberOfPower = Math.Clamp(parsed, 0, MaxPowerLevels);
                NumberOfPowerText = _numberOfPower.ToString();
                UpdateVisibility();
                await Dialog.ShowAlertAsync($"Number of power level must be between 0 and {MaxPowerLevels}.", "", "OK");
                return;
            }

            _numberOfPower = parsed;
            UpdateVisibility();
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (!await RequireConfigAsync("save the power sequencing settings"))
                return;

            var config = Config!;
            var reader = GlobalVariable._reader;

            var levels = new uint[MaxPowerLevels];
            var dwells = new uint[MaxPowerLevels];

            for (int i = 0; i < MaxPowerLevels; i++)
            {
                if (!TryParseUInt(Levels[i].Power, 0, PowerMax, out levels[i], out var powerError))
                {
                    await Dialog.ShowAlertAsync(powerError, "Power Sequencing", "OK");
                    return;
                }

                if (!TryParseUInt(Levels[i].Dwell, 0, DwellMax, out dwells[i], out var dwellError))
                {
                    await Dialog.ShowAlertAsync(dwellError, "Power Sequencing", "OK");
                    return;
                }
            }

            config.RFID_PowerSequencing_NumberofPower = _numberOfPower;
            for (int i = 0; i < MaxPowerLevels; i++)
            {
                config.RFID_PowerSequencing_Level[i] = levels[i];
                config.RFID_PowerSequencing_DWell[i] = dwells[i];
            }

            config.Save();

            if (_numberOfPower == 0)
                reader.rfid.SetPowerSequencing(0);
            else
                reader.rfid.SetPowerSequencing(_numberOfPower, config.RFID_PowerSequencing_Level, config.RFID_PowerSequencing_DWell);

            await Dialog.ShowAlertAsync("Power sequencing settings saved successfully!", "Power Sequencing", "OK");
        }

        private void UpdateVisibility()
        {
            for (int i = 0; i < Levels.Count; i++)
            {
                Levels[i].IsVisible = _numberOfPower >= i + 1;
            }
        }
    }
}
