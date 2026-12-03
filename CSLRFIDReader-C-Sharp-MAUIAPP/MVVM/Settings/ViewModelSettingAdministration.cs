using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CSLHandheldReader_C_Sharp_MAUIAPP.Services;
using static CSLibrary.RFIDDEVICE;

namespace CSLHandheldReader_C_Sharp_MAUIAPP.Maui.ViewModels
{
    public partial class ViewModelSettingAdministration : SettingsViewModelBase
    {
        private static readonly string[] ShareDataFormatOptions = { "JSON", "CSV", "Excel CSV" };
        private const string CslCloudUrl = "https://democloud.convergence.com.hk:29090/WebServiceRESTs/1.0/req";

        [ObservableProperty]
        public partial string ReaderModelText { get; set; } = "Reader Model :";

        [ObservableProperty]
        public partial string ReaderName { get; set; } = "";

        [ObservableProperty]
        public partial string BatteryLevelFormatText { get; set; } = "Percentage";

        [ObservableProperty]
        public partial string ShareDataFormatText { get; set; } = "JSON";

        [ObservableProperty]
        public partial bool NewTagLocation { get; set; }

        [ObservableProperty]
        public partial bool InventoryAlertSound { get; set; }

        [ObservableProperty]
        public partial bool Vibration { get; set; }

        [ObservableProperty]
        public partial string VibrationWindow { get; set; } = "2";

        [ObservableProperty]
        public partial string VibrationTime { get; set; } = "300";

        [ObservableProperty]
        public partial bool KeepScreenOn { get; set; }

        [ObservableProperty]
        public partial bool RssiDBuV { get; set; }

        [ObservableProperty]
        public partial bool SaveToCloud { get; set; }

        [ObservableProperty]
        public partial bool HttpProtocol { get; set; }

        [ObservableProperty]
        public partial string ServerIP { get; set; } = "";

        [ObservableProperty]
        public partial string AuthServerURL { get; set; } = "";

        [ObservableProperty]
        public partial string VerificationEmail { get; set; } = "";

        [ObservableProperty]
        public partial string VerificationPassword { get; set; } = "";

        [ObservableProperty]
        public partial string Shortcut1FunctionText { get; set; } = "NONE";

        [ObservableProperty]
        public partial string Shortcut1MinTime { get; set; } = "0";

        [ObservableProperty]
        public partial string Shortcut1MaxTime { get; set; } = "0";

        [ObservableProperty]
        public partial string Shortcut2FunctionText { get; set; } = "NONE";

        [ObservableProperty]
        public partial string Shortcut2MinTime { get; set; } = "0";

        [ObservableProperty]
        public partial string Shortcut2MaxTime { get; set; } = "0";

        public ViewModelSettingAdministration(IMauiDialogService dialog) : base(dialog)
        {
        }

        public override void OnAppearing()
        {
            base.OnAppearing();
            Load();
        }

        /// <summary>
        /// Reads the administration configuration of the connected reader.
        /// </summary>
        public void Load()
        {
            var reader = GlobalVariable._reader;

            ReaderModelText = "Reader Model : " + SafeText(() => reader.rfid.GetFullModelName(), "Unknown");
            ReaderName = SafeText(() => reader.ReaderName, "");

            var config = Config;
            if (config == null)
                return;

            BatteryLevelFormatText = config.BatteryLevelIndicatorFormat == 0 ? "Voltage" : "Percentage";
            ShareDataFormatText = ShareDataFormatOptions[Math.Clamp(config.RFID_ShareFormat, 0, ShareDataFormatOptions.Length - 1)];

            InventoryAlertSound = config.RFID_InventoryAlertSound;
            NewTagLocation = config.RFID_NewTagLocation;
            Vibration = config.RFID_Vibration;
            VibrationWindow = config.RFID_VibrationWindow.ToString();
            VibrationTime = config.RFID_VibrationTime.ToString();
            KeepScreenOn = config._keepScreenOn;
            RssiDBuV = config.RFID_DBm;
            SaveToCloud = config.RFID_SavetoCloud;
            HttpProtocol = config.RFID_CloudProtocol != 0;
            ServerIP = config.RFID_IPAddress ?? string.Empty;
            AuthServerURL = config.Impinj_AuthenticateServerURL ?? string.Empty;
            VerificationEmail = config.Impinj_AuthenticateEmail ?? string.Empty;
            VerificationPassword = config.Impinj_AuthenticatePassword ?? string.Empty;

            if (config.RFID_Shortcut.Length >= 2)
            {
                Shortcut1FunctionText = config.RFID_Shortcut[0].Function.ToString();
                Shortcut1MinTime = config.RFID_Shortcut[0].DurationMin.ToString();
                Shortcut1MaxTime = config.RFID_Shortcut[0].DurationMax.ToString();
                Shortcut2FunctionText = config.RFID_Shortcut[1].Function.ToString();
                Shortcut2MinTime = config.RFID_Shortcut[1].DurationMin.ToString();
                Shortcut2MaxTime = config.RFID_Shortcut[1].DurationMax.ToString();
            }
        }

        [RelayCommand]
        private async Task SelectBatteryLevelFormatAsync()
        {
            var answer = await Dialog.ShowActionSheetAsync("View Battery Level Format", "Cancel", null, "Voltage", "Percentage");
            if (!string.IsNullOrEmpty(answer) && answer != "Cancel")
                BatteryLevelFormatText = answer;
        }

        [RelayCommand]
        private async Task SelectShareDataFormatAsync()
        {
            var answer = await Dialog.ShowActionSheetAsync("Share Data Format", "Cancel", null, ShareDataFormatOptions);
            if (!string.IsNullOrEmpty(answer) && answer != "Cancel")
                ShareDataFormatText = answer;
        }

        [RelayCommand]
        private async Task SelectShortcut1FunctionAsync()
        {
            var answer = await Dialog.ShowActionSheetAsync("Shortcut 1 Function", "Cancel", null, "NONE", "INVENTORY", "BARCODE");
            if (!string.IsNullOrEmpty(answer) && answer != "Cancel")
                Shortcut1FunctionText = answer;
        }

        [RelayCommand]
        private async Task SelectShortcut2FunctionAsync()
        {
            var answer = await Dialog.ShowActionSheetAsync("Shortcut 2 Function", "Cancel", null, "NONE", "INVENTORY", "BARCODE");
            if (!string.IsNullOrEmpty(answer) && answer != "Cancel")
                Shortcut2FunctionText = answer;
        }

        [RelayCommand]
        private void SetToCSLCloud()
        {
            HttpProtocol = false;
            ServerIP = CslCloudUrl;
        }

        [RelayCommand]
        private async Task BarcodeResetAsync()
        {
            var reader = GlobalVariable._reader;

            if (reader.barcode.state == CSLibrary.BarcodeReader.STATE.NOTVALID)
            {
                await Dialog.ShowAlertAsync("Barcode module not exists", "", "OK");
                return;
            }

            reader.barcode.FactoryReset();

            await Dialog.ShowAlertAsync("Barcode reset completed", "", "OK");
        }

        [RelayCommand]
        private async Task ConfigResetAsync()
        {
            if (!await RequireConfigAsync("reset the configuration"))
                return;

            var config = Config!;
            var reader = GlobalVariable._reader;

            config.Reset();
            reader.rfid.SetDefaultChannel();

            if (reader.rfid.IsFixedChannel())
            {
                config.RFID_FrequenceSwitch = 1;
                config.RFID_FixedChannel = reader.rfid.GetCurrentFrequencyChannel();
            }
            else
            {
                config.RFID_FrequenceSwitch = 0; // Hopping
            }

            config.Save();

            var macAddress = SafeText(() => reader.GetMacAddress(), string.Empty);
            if (macAddress.Length >= 6)
            {
                var suffix = macAddress.Substring(macAddress.Length - 6);
                var model = reader.rfid.GetModel();

                if (model == MODEL.CS108)
                {
                    reader.bluetoothIC.SetDeviceName("CS108Reader" + suffix);
                    await Dialog.ShowAlertAsync("New Reader Name effective after reset CS108", "", "OK");
                }
                else if (model == MODEL.CS710S)
                {
                    reader.bluetoothIC.SetDeviceName("CS710SReader" + suffix);
                    await Dialog.ShowAlertAsync("New Reader Name effective after reset CS710S", "", "OK");
                }
            }

            Load();

            await Dialog.ShowAlertAsync("Configuration reset to default settings", "Configuration Reset", "OK");
        }

        [RelayCommand]
        private async Task GetSerialNumberAsync()
        {
            var reader = GlobalVariable._reader;
            string? serialNumber = null;

            void OnAccessCompleted(object? sender, CSLibrary.SiliconLabIC.Events.OnAccessCompletedEventArgs e)
            {
                if (e.type == CSLibrary.SiliconLabIC.Constants.AccessCompletedCallbackType.SERIALNUMBER)
                    serialNumber = e.info as string;
            }

            reader.siliconlabIC.OnAccessCompleted += OnAccessCompleted;
            try
            {
                reader.siliconlabIC.GetSerialNumber();
            }
            catch (Exception)
            {
                // ignore, the alert below reports the failure
            }
            finally
            {
                reader.siliconlabIC.OnAccessCompleted -= OnAccessCompleted;
            }

            if (string.IsNullOrEmpty(serialNumber))
                serialNumber = SafeText(() => reader.siliconlabIC.GetSerialNumberSync(), "Unknown");

            await Dialog.ShowAlertAsync("Serial Number: " + serialNumber, "Serial Number", "OK");
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (!await RequireConfigAsync("save the settings"))
                return;

            var config = Config!;
            var reader = GlobalVariable._reader;

            config.BatteryLevelIndicatorFormat = BatteryLevelFormatText == "Voltage" ? 0 : 1;
            config.RFID_InventoryAlertSound = InventoryAlertSound;
            config.RFID_NewTagLocation = NewTagLocation;
            config.RFID_DBm = RssiDBuV;
            config.RFID_SavetoCloud = SaveToCloud;
            config.RFID_CloudProtocol = HttpProtocol ? 1 : 0;
            config.RFID_IPAddress = ServerIP;
            config.RFID_Vibration = Vibration;
            config._keepScreenOn = KeepScreenOn;

            config.Impinj_AuthenticateServerURL = AuthServerURL;
            config.Impinj_AuthenticateEmail = VerificationEmail;
            config.Impinj_AuthenticatePassword = VerificationPassword;

            var shareFormat = Array.IndexOf(ShareDataFormatOptions, ShareDataFormatText);
            if (shareFormat >= 0)
                config.RFID_ShareFormat = shareFormat;

            if (!TryParseUInt(VibrationWindow, 0, uint.MaxValue, out var vibrationWindow, out var windowError))
            {
                await Dialog.ShowAlertAsync(windowError, "Settings", "OK");
                return;
            }
            config.RFID_VibrationWindow = vibrationWindow;

            if (!TryParseUInt(VibrationTime, 0, uint.MaxValue, out var vibrationTime, out var timeError))
            {
                await Dialog.ShowAlertAsync(timeError, "Settings", "OK");
                return;
            }
            config.RFID_VibrationTime = vibrationTime;

            if (config.RFID_Shortcut.Length >= 2)
            {
                ApplyShortcut(config.RFID_Shortcut[0], Shortcut1FunctionText, Shortcut1MinTime, Shortcut1MaxTime);
                ApplyShortcut(config.RFID_Shortcut[1], Shortcut2FunctionText, Shortcut2MinTime, Shortcut2MaxTime);
            }

            config.Save();

            if (!string.IsNullOrEmpty(ReaderName) && ReaderName != reader.ReaderName)
            {
                reader.bluetoothIC.SetDeviceName(ReaderName);
                await Dialog.ShowAlertAsync("New Reader Name effective after reset CS108", "", "OK");
            }

            await Dialog.ShowAlertAsync("Settings saved successfully!", "Settings", "OK");
        }

        private static void ApplyShortcut(CONFIG.MAINMENUSHORTCUT shortcut, string function, string minTime, string maxTime)
        {
            if (Enum.TryParse<CONFIG.MAINMENUSHORTCUT.FUNCTION>(function, out var parsedFunction))
                shortcut.Function = parsedFunction;

            if (uint.TryParse(minTime, out var min))
                shortcut.DurationMin = min;

            if (uint.TryParse(maxTime, out var max))
                shortcut.DurationMax = max;
        }

        private static string SafeText(Func<string> getter, string fallback)
        {
            try
            {
                var value = getter();
                return value ?? fallback;
            }
            catch (Exception)
            {
                return fallback;
            }
        }
    }
}
