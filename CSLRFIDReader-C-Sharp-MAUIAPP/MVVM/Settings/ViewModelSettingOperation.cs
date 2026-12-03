using System;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CSLHandheldReader_C_Sharp_MAUIAPP.Services;
using CSLibrary.Constants;
using CSLibrary.Structures;
using static CSLibrary.RFIDDEVICE;

namespace CSLHandheldReader_C_Sharp_MAUIAPP.Maui.ViewModels
{
    public partial class ViewModelSettingOperation : SettingsViewModelBase
    {
        private const uint PowerMax = 320;
        private const uint InventoryDurationMax = 3000;
        private const uint CompactInventoryDelayMax = 15;
        private const uint IntraPacketDelayMax = 255;
        private const uint DuplicateEliminationRollingWindowMax = 255;
        private const uint TagPopulationMax = 8192;
        private const uint QMax = 15;

        private static readonly string[] FrequencyOrderOptions = { "Hopping", "Fixed" };
        private static readonly string[] SessionOptions = { "S0", "S1", "S2", "S3" };
        private static readonly string[] TargetOptions = { "A", "B", "Toggle A/B" };

        private string[] _profileList = Array.Empty<string>();
        private string[] _activeRegions = Array.Empty<string>();
        private string[] _activeFrequencyText = Array.Empty<string>();
        private bool _suppressFocusDefaults;

        [ObservableProperty]
        public partial string RegionText { get; set; } = "";

        [ObservableProperty]
        public partial string FrequencyOrderText { get; set; } = "Hopping";

        [ObservableProperty]
        public partial string FixedChannelText { get; set; } = "";

        [ObservableProperty]
        public partial string PowerText { get; set; } = "300";

        [ObservableProperty]
        public partial string InventoryDurationText { get; set; } = "2000";

        [ObservableProperty]
        public partial string CompactInventoryDelayText { get; set; } = "0";

        [ObservableProperty]
        public partial string IntraPacketDelayText { get; set; } = "0";

        [ObservableProperty]
        public partial string DuplicateEliminationRollingWindowText { get; set; } = "0";

        [ObservableProperty]
        public partial string SessionText { get; set; } = "S0";

        [ObservableProperty]
        public partial string TargetText { get; set; } = "A";

        [ObservableProperty]
        public partial bool Focus { get; set; }

        [ObservableProperty]
        public partial bool FastId { get; set; }

        [ObservableProperty]
        public partial bool PowerBoost { get; set; }

        [ObservableProperty]
        public partial string AlgorithmText { get; set; } = "DYNAMICQ";

        [ObservableProperty]
        public partial string TagPopulationText { get; set; } = "60";

        [ObservableProperty]
        public partial string QOverrideText { get; set; } = "7";

        [ObservableProperty]
        public partial string MaxQText { get; set; } = "15";

        [ObservableProperty]
        public partial string MinQText { get; set; } = "0";

        [ObservableProperty]
        public partial string MinQCycledText { get; set; } = "1";

        [ObservableProperty]
        public partial string NoEPCMaxQText { get; set; } = "0";

        [ObservableProperty]
        public partial bool QIncreaseUseQuery { get; set; }

        [ObservableProperty]
        public partial bool QDecreaseUseQuery { get; set; }

        [ObservableProperty]
        public partial string ProfileText { get; set; } = "";

        [ObservableProperty]
        public partial bool IsRegionEnabled { get; set; } = true;

        [ObservableProperty]
        public partial bool IsFrequencyOrderEnabled { get; set; }

        [ObservableProperty]
        public partial bool IsFixedChannelEnabled { get; set; }

        [ObservableProperty]
        public partial bool IsPowerAndDwellVisible { get; set; } = true;

        [ObservableProperty]
        public partial bool IsQOverrideEditable { get; set; }

        [ObservableProperty]
        public partial string QOverrideButtonText { get; set; } = "Override";

        [ObservableProperty]
        public partial bool IsSessionEnabled { get; set; } = true;

        [ObservableProperty]
        public partial bool IsTargetEnabled { get; set; } = true;

        [ObservableProperty]
        public partial bool IsCompactInventoryDelayEnabled { get; set; } = true;

        [ObservableProperty]
        public partial bool IsInventoryDurationEnabled { get; set; } = true;

        public ViewModelSettingOperation(IMauiDialogService dialog) : base(dialog)
        {
        }

        public override void OnAppearing()
        {
            base.OnAppearing();
            Load();
        }

        /// <summary>
        /// Reads the operation configuration of the connected reader.
        /// </summary>
        public void Load()
        {
            var reader = GlobalVariable._reader;

            _profileList = SafeArray(() => reader.rfid.GetActiveLinkProfileName());
            _activeRegions = SafeArray(() => reader.rfid.GetActiveCountryNameList());
            _activeFrequencyText = SafeFrequencies(() => reader.rfid.GetAvailableFrequencyTable());

            IsRegionEnabled = _activeRegions.Length != 1;
            IsFrequencyOrderEnabled = false;
            IsPowerAndDwellVisible = SafeGetAntennaPort() == 1;

            var config = Config;
            if (config == null)
                return;

            RegionText = config.RFID_Region;
            FrequencyOrderText = config.RFID_FrequenceSwitch == 1 ? "Fixed" : "Hopping";
            UpdateFixedChannelEnabled();

            FixedChannelText = ResolveFixedChannelText(config.RFID_FixedChannel);

            PowerText = config.RFID_Antenna_Power[0].ToString();
            InventoryDurationText = config.RFID_Antenna_Dwell[0].ToString();
            CompactInventoryDelayText = config.RFID_CompactInventoryDelayTime.ToString();
            IntraPacketDelayText = config.RFID_IntraPacketDelayTime.ToString();
            DuplicateEliminationRollingWindowText = config.RFID_DuplicateEliminationRollingWindow.ToString();

            SessionText = config.RFID_TagGroup.session.ToString();
            TargetText = config.RFID_ToggleTarget ? "Toggle A/B" : config.RFID_TagGroup.target.ToString();

            // Load the focus flag without letting it overwrite the values read from the
            // configuration: the reader decides the focus defaults when focus is switched on.
            _suppressFocusDefaults = true;
            try
            {
                Focus = config.RFID_Focus;
            }
            finally
            {
                _suppressFocusDefaults = false;
            }

            ApplyFocusEnabledState();

            FastId = config.RFID_FastId;
            PowerBoost = config.RFID_PowerBoost;

            AlgorithmText = config.RFID_Algorithm == SingulationAlgorithm.FIXEDQ ? "FIXEDQ" : "DYNAMICQ";
            TagPopulationText = config.RFID_TagPopulation.ToString();

            IsQOverrideEditable = config.RFID_QOverride;
            QOverrideButtonText = IsQOverrideEditable ? "Reset" : "Override";

            MaxQText = config.RFID_DynamicQParms.maxQValue.ToString();
            MinQText = config.RFID_DynamicQParms.minQValue.ToString();
            MinQCycledText = config.RFID_DynamicQParms.MinQCycles.ToString();
            QIncreaseUseQuery = config.RFID_DynamicQParms.QIncreaseUseQuery;
            QDecreaseUseQuery = config.RFID_DynamicQParms.QDecreaseUseQuery;
            NoEPCMaxQText = config.RFID_DynamicQParms.NoEPCMaxQ.ToString();

            foreach (var profile in _profileList)
            {
                if (ParseProfileId(profile) == config.RFID_Profile)
                {
                    ProfileText = profile;
                    break;
                }
            }

            SetQValue();
        }

        [RelayCommand]
        private async Task SelectRegionAsync()
        {
            if (_activeRegions.Length == 0)
                return;

            var answer = await Dialog.ShowActionSheetAsync("Regions", "Cancel", null, _activeRegions);
            if (string.IsNullOrEmpty(answer) || answer == "Cancel")
                return;

            RegionText = answer;

            _activeFrequencyText = SafeFrequencies(() => GlobalVariable._reader.rfid.GetAvailableFrequencyTable(answer));
            FixedChannelText = _activeFrequencyText.Length > 0 ? _activeFrequencyText[0] : string.Empty;
        }

        [RelayCommand]
        private async Task SelectFrequencyOrderAsync()
        {
            var answer = await Dialog.ShowActionSheetAsync("Frequence Channel Order", "Cancel", null, FrequencyOrderOptions);
            if (!string.IsNullOrEmpty(answer) && answer != "Cancel")
                FrequencyOrderText = answer;

            UpdateFixedChannelEnabled();
        }

        [RelayCommand]
        private async Task SelectFixedChannelAsync()
        {
            if (_activeFrequencyText.Length == 0)
                return;

            var answer = await Dialog.ShowActionSheetAsync("Frequency Channel Order", "Cancel", null, _activeFrequencyText);
            if (!string.IsNullOrEmpty(answer) && answer != "Cancel")
                FixedChannelText = answer;
        }

        [RelayCommand]
        private async Task SelectSessionAsync()
        {
            var answer = await Dialog.ShowActionSheetAsync("Session", "Cancel", null, SessionOptions);
            if (!string.IsNullOrEmpty(answer) && answer != "Cancel")
                SessionText = answer;
        }

        [RelayCommand]
        private async Task SelectTargetAsync()
        {
            var answer = await Dialog.ShowActionSheetAsync(null, "Cancel", null, TargetOptions);
            if (!string.IsNullOrEmpty(answer) && answer != "Cancel")
                TargetText = answer;
        }

        [RelayCommand]
        private async Task SelectAlgorithmAsync()
        {
            var isDynamicQ = await Dialog.ShowConfirmAsync("", "Algorithm", "DYNAMICQ", "FIXEDQ");
            AlgorithmText = isDynamicQ ? "DYNAMICQ" : "FIXEDQ";

            SetQValue();
        }

        [RelayCommand]
        private async Task SelectProfileAsync()
        {
            if (_profileList.Length == 0)
                return;

            var answer = await Dialog.ShowActionSheetAsync(null, "Cancel", null, _profileList);
            if (string.IsNullOrEmpty(answer) || answer == "Cancel")
                return;

            ProfileText = answer;

            var model = SafeGetModel();
            if (model == MODEL.CS108 && ParseProfileId(answer) == 3)
                CompactInventoryDelayText = "2";
            else if (model == MODEL.CS108)
                CompactInventoryDelayText = "0";
        }

        [RelayCommand]
        private void ToggleQOverride()
        {
            if (IsQOverrideEditable)
            {
                IsQOverrideEditable = false;
                QOverrideButtonText = "Override";
                RecalculateQOverride();
            }
            else
            {
                IsQOverrideEditable = true;
                QOverrideButtonText = "Reset";
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (!await RequireConfigAsync("save the operation settings"))
                return;

            var config = Config!;
            var reader = GlobalVariable._reader;

            if (!TryParseUInt(PowerText, 0, PowerMax, out var power, out var powerError))
            {
                await Dialog.ShowAlertAsync(powerError, "Power", "OK");
                return;
            }

            if (!TryParseUInt(InventoryDurationText, 0, InventoryDurationMax, out var dwell, out var dwellError))
            {
                await Dialog.ShowAlertAsync(dwellError, "", "OK");
                return;
            }

            if (!TryParseUInt(CompactInventoryDelayText, 0, CompactInventoryDelayMax, out var compactDelay, out var compactError))
            {
                await Dialog.ShowAlertAsync(compactError, "", "OK");
                return;
            }

            if (!TryParseUInt(IntraPacketDelayText, 0, IntraPacketDelayMax, out var intraPacketDelay, out var intraError))
            {
                await Dialog.ShowAlertAsync(intraError, "", "OK");
                return;
            }

            if (!TryParseUInt(DuplicateEliminationRollingWindowText, 0, DuplicateEliminationRollingWindowMax, out var rollingWindow, out var rollingError))
            {
                await Dialog.ShowAlertAsync(rollingError, "", "OK");
                return;
            }

            if (!TryParseUInt(TagPopulationText, 1, TagPopulationMax, out var tagPopulation, out var populationError))
            {
                await Dialog.ShowAlertAsync(populationError, "", "OK");
                return;
            }

            if (!TryParseUInt(QOverrideText, 0, QMax, out var qValue, out var qError))
            {
                await Dialog.ShowAlertAsync(qError, "", "OK");
                return;
            }

            if (!TryParseUInt(MaxQText, 0, QMax, out var maxQ, out var maxQError))
            {
                await Dialog.ShowAlertAsync(maxQError, "", "OK");
                return;
            }

            if (!TryParseUInt(MinQText, 0, QMax, out var minQ, out var minQError))
            {
                await Dialog.ShowAlertAsync(minQError, "", "OK");
                return;
            }

            if (!TryParseUInt(MinQCycledText, 0, uint.MaxValue, out var minQCycled, out var cyclesError))
            {
                await Dialog.ShowAlertAsync(cyclesError, "", "OK");
                return;
            }

            if (!TryParseUInt(NoEPCMaxQText, 0, QMax, out var noEpcMaxQ, out var noEpcError))
            {
                await Dialog.ShowAlertAsync(noEpcError, "", "OK");
                return;
            }

            // Region / frequency
            config.RFID_Region = Array.IndexOf(_activeRegions, RegionText) >= 0 ? RegionText : "UNKNOWN";
            config.RFID_FrequenceSwitch = FrequencyOrderText == "Fixed" ? 1 : 0;

            var channelIndex = Array.IndexOf(_activeFrequencyText, FixedChannelText);
            config.RFID_FixedChannel = channelIndex >= 0 ? channelIndex : 0;

            // Power / dwell
            config.RFID_Antenna_Power[0] = power;
            config.RFID_Antenna_Dwell[0] = dwell;
            config.RFID_CompactInventoryDelayTime = (int)compactDelay;
            config.RFID_IntraPacketDelayTime = (int)intraPacketDelay;
            config.RFID_DuplicateEliminationRollingWindow = (byte)rollingWindow;

            // Session / target
            config.RFID_TagGroup.session = ParseSession(SessionText);
            switch (TargetText)
            {
                case "A":
                    config.RFID_ToggleTarget = false;
                    config.RFID_TagGroup.target = SessionTarget.A;
                    config.RFID_FixedQParms.toggleTarget = 0;
                    config.RFID_DynamicQParms.toggleTarget = 0;
                    break;

                case "B":
                    config.RFID_ToggleTarget = false;
                    config.RFID_TagGroup.target = SessionTarget.B;
                    config.RFID_FixedQParms.toggleTarget = 0;
                    config.RFID_DynamicQParms.toggleTarget = 0;
                    break;

                default:
                    config.RFID_ToggleTarget = true;
                    config.RFID_TagGroup.target = SessionTarget.A;
                    config.RFID_DynamicQParms.toggleTarget = 1;
                    config.RFID_FixedQParms.toggleTarget = 1;
                    break;
            }

            config.RFID_Focus = Focus;
            config.RFID_FastId = FastId;
            config.RFID_PowerBoost = PowerBoost;

            // Query algorithm
            config.RFID_Algorithm = AlgorithmText == "FIXEDQ" ? SingulationAlgorithm.FIXEDQ : SingulationAlgorithm.DYNAMICQ;
            config.RFID_TagPopulation = tagPopulation;
            config.RFID_QOverride = IsQOverrideEditable;
            config.RFID_DynamicQParms.startQValue = qValue;
            config.RFID_DynamicQParms.maxQValue = maxQ;
            config.RFID_DynamicQParms.minQValue = minQ;
            config.RFID_DynamicQParms.MinQCycles = minQCycled;
            config.RFID_DynamicQParms.QIncreaseUseQuery = QIncreaseUseQuery;
            config.RFID_DynamicQParms.QDecreaseUseQuery = QDecreaseUseQuery;
            config.RFID_DynamicQParms.NoEPCMaxQ = noEpcMaxQ;
            config.RFID_FixedQParms.qValue = qValue;

            var profileId = ParseProfileId(ProfileText);
            if (profileId.HasValue)
                config.RFID_Profile = profileId.Value;

            config.Save();

            // Apply to the reader. The remaining parameters (tag group, Q algorithm, power and
            // dwell) are taken from the configuration when an inventory is started.
            reader.rfid.SetCountry(config.RFID_Region, config.RFID_FixedChannel);
            reader.rfid.SetPowerBoost(config.RFID_PowerBoost);
            reader.rfid.SetCurrentLinkProfile(config.RFID_Profile);

            await Dialog.ShowAlertAsync("Settings saved successfully!", "Settings", "OK");
        }

        #region Entry validation (called from the code-behind when an entry loses focus)

        public async Task ValidatePowerAsync()
        {
            if (TryParseUInt(PowerText, 0, PowerMax, out var value, out _))
            {
                PowerText = value.ToString();
                return;
            }

            await Dialog.ShowAlertAsync("Power can only be set to 320 or below", "Power", "OK");
            PowerText = "300";
        }

        public async Task ValidateInventoryDurationAsync()
        {
            if (TryParseUInt(InventoryDurationText, 0, InventoryDurationMax, out var value, out _))
            {
                InventoryDurationText = value.ToString();
                return;
            }

            await Dialog.ShowAlertAsync("Value not valid!!!", "", "OK");
            InventoryDurationText = "0";
        }

        public async Task ValidateCompactInventoryDelayAsync()
        {
            if (TryParseUInt(CompactInventoryDelayText, 0, CompactInventoryDelayMax, out var value, out _))
            {
                CompactInventoryDelayText = value.ToString();
                return;
            }

            await Dialog.ShowAlertAsync("Value not valid!!!", "", "OK");
            CompactInventoryDelayText = "0";
        }

        public async Task ValidateIntraPacketDelayAsync()
        {
            if (TryParseUInt(IntraPacketDelayText, 0, IntraPacketDelayMax, out var value, out _))
            {
                IntraPacketDelayText = value.ToString();
                return;
            }

            await Dialog.ShowAlertAsync("Value not valid!!!", "", "OK");
            IntraPacketDelayText = "0";
        }

        public async Task ValidateDuplicateEliminationRollingWindowAsync()
        {
            if (TryParseUInt(DuplicateEliminationRollingWindowText, 0, DuplicateEliminationRollingWindowMax, out var value, out _))
            {
                DuplicateEliminationRollingWindowText = value.ToString();
                return;
            }

            await Dialog.ShowAlertAsync("Value not valid!!!", "", "OK");
            DuplicateEliminationRollingWindowText = "0";
        }

        public async Task ValidateTagPopulationAsync()
        {
            if (TryParseUInt(TagPopulationText, 1, TagPopulationMax, out var value, out _))
            {
                TagPopulationText = value.ToString();
            }
            else
            {
                await Dialog.ShowAlertAsync("Value not valid!!!", "", "OK");
                TagPopulationText = "60";
            }

            RecalculateQOverride();
        }

        public async Task ValidateQOverrideAsync()
        {
            if (TryParseUInt(QOverrideText, 0, QMax, out var value, out _))
            {
                QOverrideText = value.ToString();
                return;
            }

            await Dialog.ShowAlertAsync("Value not valid!!!", "", "OK");
            QOverrideText = "7";
        }

        #endregion

        #region Property change handlers

        partial void OnFocusChanged(bool value)
        {
            if (_suppressFocusDefaults)
            {
                ApplyFocusEnabledState();
                return;
            }

            if (value)
            {
                // Focus mode forces session S1, target A and fixed inventory timings.
                SessionText = "S1";
                TargetText = "A";
                CompactInventoryDelayText = "0";
                InventoryDurationText = "2000";
            }

            ApplyFocusEnabledState();
        }

        partial void OnTagPopulationTextChanged(string value)
        {
            if (uint.TryParse(value, out var population) && population > 0)
                RecalculateQOverride();
        }

        partial void OnAlgorithmTextChanged(string value)
        {
            SetQValue();
        }

        #endregion

        private void ApplyFocusEnabledState()
        {
            IsSessionEnabled = !Focus;
            IsTargetEnabled = !Focus;
            IsCompactInventoryDelayEnabled = !Focus;
            IsInventoryDurationEnabled = !Focus;
        }

        private void UpdateFixedChannelEnabled()
        {
            IsFixedChannelEnabled = FrequencyOrderText == "Fixed";
        }

        private void RecalculateQOverride()
        {
            if (IsQOverrideEditable)
                return;

            if (uint.TryParse(TagPopulationText, out var population) && population > 0)
                QOverrideText = ((uint)Math.Log(population * 2, 2) + 1).ToString();
        }

        private void SetQValue()
        {
            var config = Config;
            if (config == null)
                return;

            if (AlgorithmText == "FIXEDQ")
                QOverrideText = config.RFID_FixedQParms.qValue.ToString();
            else
                QOverrideText = config.RFID_DynamicQParms.startQValue.ToString();
        }

        private string ResolveFixedChannelText(int fixedChannel)
        {
            if (_activeFrequencyText.Length == 0)
                return string.Empty;

            if (fixedChannel < 0 || fixedChannel >= _activeFrequencyText.Length)
                return _activeFrequencyText[0];

            return _activeFrequencyText[fixedChannel];
        }

        private static Session ParseSession(string text)
        {
            return text switch
            {
                "S1" => Session.S1,
                "S2" => Session.S2,
                "S3" => Session.S3,
                _ => Session.S0,
            };
        }

        private static uint? ParseProfileId(string profile)
        {
            if (string.IsNullOrEmpty(profile))
                return null;

            var colonIndex = profile.IndexOf(':');
            var idText = colonIndex > 0 ? profile.Substring(0, colonIndex) : profile;

            return uint.TryParse(idText, out var id) ? id : null;
        }

        private static string[] SafeArray(Func<string[]> getter)
        {
            try
            {
                return getter() ?? Array.Empty<string>();
            }
            catch (Exception)
            {
                return Array.Empty<string>();
            }
        }

        private static string[] SafeFrequencies(Func<double[]> getter)
        {
            try
            {
                var table = getter();
                if (table == null || table.Length == 0)
                    return Array.Empty<string>();

                return table.Select(f => f.ToString() + " MHz").ToArray();
            }
            catch (Exception)
            {
                return Array.Empty<string>();
            }
        }

        private static int SafeGetAntennaPort()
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
