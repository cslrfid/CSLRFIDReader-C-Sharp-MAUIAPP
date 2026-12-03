using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CSLHandheldReader_C_Sharp_MAUIAPP.Services;
using static CSLibrary.RFIDDEVICE;

namespace CSLHandheldReader_C_Sharp_MAUIAPP.Maui.ViewModels
{
    public partial class ViewModelSettingAntenna : SettingsViewModelBase
    {
        private const uint PowerMax = 320;
        private const uint DwellMax = 3000;

        [ObservableProperty]
        public partial string Antenna1Text { get; set; } = "Antenna 1";

        [ObservableProperty]
        public partial string Antenna2Text { get; set; } = "Antenna 2";

        [ObservableProperty]
        public partial bool IsAntenna2Visible { get; set; } = true;

        [ObservableProperty]
        public partial bool IsAntenna34Visible { get; set; } = true;

        [ObservableProperty]
        public partial bool Antenna1Enabled { get; set; }

        [ObservableProperty]
        public partial bool Antenna2Enabled { get; set; }

        [ObservableProperty]
        public partial bool Antenna3Enabled { get; set; }

        [ObservableProperty]
        public partial bool Antenna4Enabled { get; set; }

        [ObservableProperty]
        public partial string Antenna1Power { get; set; } = "300";

        [ObservableProperty]
        public partial string Antenna2Power { get; set; } = "300";

        [ObservableProperty]
        public partial string Antenna3Power { get; set; } = "300";

        [ObservableProperty]
        public partial string Antenna4Power { get; set; } = "300";

        [ObservableProperty]
        public partial string Antenna1Dwell { get; set; } = "2000";

        [ObservableProperty]
        public partial string Antenna2Dwell { get; set; } = "2000";

        [ObservableProperty]
        public partial string Antenna3Dwell { get; set; } = "2000";

        [ObservableProperty]
        public partial string Antenna4Dwell { get; set; } = "2000";

        public ViewModelSettingAntenna(IMauiDialogService dialog) : base(dialog)
        {
        }

        public override void OnAppearing()
        {
            base.OnAppearing();
            Load();
        }

        /// <summary>
        /// Reads the antenna configuration of the connected reader.
        /// </summary>
        public void Load()
        {
            var reader = GlobalVariable._reader;

            var portCount = SafeGetAntennaPort();
            IsAntenna2Visible = portCount >= 2;
            IsAntenna34Visible = portCount >= 4;

            if (SafeGetModel() == MODEL.CS203XL)
            {
                Antenna1Text = "Antenna 1 (External)";
                Antenna2Text = "Antenna 2 (Internal)";
            }

            var config = Config;
            if (config == null)
                return;

            Antenna1Enabled = config.RFID_AntennaEnable[0];
            Antenna2Enabled = config.RFID_AntennaEnable[1];
            Antenna3Enabled = config.RFID_AntennaEnable[2];
            Antenna4Enabled = config.RFID_AntennaEnable[3];

            Antenna1Power = config.RFID_Antenna_Power[0].ToString();
            Antenna2Power = config.RFID_Antenna_Power[1].ToString();
            Antenna3Power = config.RFID_Antenna_Power[2].ToString();
            Antenna4Power = config.RFID_Antenna_Power[3].ToString();

            Antenna1Dwell = config.RFID_Antenna_Dwell[0].ToString();
            Antenna2Dwell = config.RFID_Antenna_Dwell[1].ToString();
            Antenna3Dwell = config.RFID_Antenna_Dwell[2].ToString();
            Antenna4Dwell = config.RFID_Antenna_Dwell[3].ToString();
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (!await RequireConfigAsync("save the antenna settings"))
                return;

            var config = Config!;
            var reader = GlobalVariable._reader;

            var powers = new uint[4];
            var dwells = new uint[4];

            var powerTexts = new[] { Antenna1Power, Antenna2Power, Antenna3Power, Antenna4Power };
            var dwellTexts = new[] { Antenna1Dwell, Antenna2Dwell, Antenna3Dwell, Antenna4Dwell };

            for (int i = 0; i < 4; i++)
            {
                if (!TryParseUInt(powerTexts[i], 0, PowerMax, out powers[i], out var powerError))
                {
                    await Dialog.ShowAlertAsync(powerError, "Antenna Settings", "OK");
                    return;
                }

                if (!TryParseUInt(dwellTexts[i], 0, DwellMax, out dwells[i], out var dwellError))
                {
                    await Dialog.ShowAlertAsync(dwellError, "Antenna Settings", "OK");
                    return;
                }
            }

            config.RFID_AntennaEnable[0] = Antenna1Enabled;
            config.RFID_AntennaEnable[1] = Antenna2Enabled;
            config.RFID_AntennaEnable[2] = Antenna3Enabled;
            config.RFID_AntennaEnable[3] = Antenna4Enabled;

            for (int i = 0; i < 4; i++)
            {
                config.RFID_Antenna_Power[i] = powers[i];
                config.RFID_Antenna_Dwell[i] = dwells[i];
            }

            config.Save();

            var portCount = SafeGetAntennaPort();
            for (int cnt = 0; cnt < portCount && cnt < 4; cnt++)
            {
                reader.rfid.SetAntennaPortState((uint)cnt,
                    config.RFID_AntennaEnable[cnt] ? CSLibrary.Constants.AntennaPortState.ENABLED : CSLibrary.Constants.AntennaPortState.DISABLED);
                reader.rfid.SetPowerLevel(config.RFID_Antenna_Power[cnt], cnt);
                reader.rfid.SetInventoryDuration(config.RFID_Antenna_Dwell[cnt], (uint)cnt);
            }

            await Dialog.ShowAlertAsync("Antenna settings saved successfully!", "Antenna Settings", "OK");
        }

        private int SafeGetAntennaPort()
        {
            try
            {
                return GlobalVariable._reader.rfid.GetAntennaPort();
            }
            catch (Exception)
            {
                return 1;
            }
        }

        private static MODEL SafeGetModel()
        {
            try
            {
                return GlobalVariable._reader.rfid.GetModel();
            }
            catch (Exception)
            {
                return MODEL.UNKNOWN;
            }
        }
    }
}
