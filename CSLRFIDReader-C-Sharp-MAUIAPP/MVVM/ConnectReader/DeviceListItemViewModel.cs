using System.ComponentModel;
using System.Runtime.CompilerServices;
using CSLibrary.NetFinder;
using Plugin.BLE.Abstractions.Contracts;
using static CSLibrary.RFIDDEVICE;

namespace CSLHandheldReader_C_Sharp_MAUIAPP.Maui.ViewModels
{
    public class DeviceListItemViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// The reader that the unified reader search of CSLibrary2026 has found. The search
        /// reports every reader of every interface - a Bluetooth LE reader and a TCP/IP
        /// reader - together with the protocol that the reader is driven with.
        /// </summary>
        public RFIDReaderInfo Reader { get; private set; }

        /// <summary>
        /// The Bluetooth LE device of the reader - null when the reader has been found
        /// over TCP/IP.
        /// </summary>
        public IDevice? Device => Reader.NativeHandle as IDevice;

        /// <summary>
        /// The address of the reader: the IP address of a TCP/IP reader and the identifier
        /// of the Bluetooth LE stack of a Bluetooth LE reader.
        /// </summary>
        public string IP => Reader.IPAddress ?? Reader.DeviceId ?? string.Empty;

        public string IdString
        {
            get
            {
                if (Reader.Interface == READERINTERFACE.NETWORK)
                    return IP;

                string idString = (Reader.DeviceId ?? string.Empty).ToUpper();

                if (idString.Length < 12)
                    return idString;

                string macString = idString.Substring(idString.Length - 12, 2) + ":";
                macString += idString.Substring(idString.Length - 10, 2) + ":";
                macString += idString.Substring(idString.Length - 8, 2) + ":";
                macString += idString.Substring(idString.Length - 6, 2) + ":";
                macString += idString.Substring(idString.Length - 4, 2) + ":";
                macString += idString.Substring(idString.Length - 2, 2);
                return macString;
            }
        }

        /// <summary>
        /// The model of the reader, when the search was able to determine it. The readers
        /// that answer over TCP/IP do not report their model at all, it is read from the
        /// OEM information of the reader after the connection has been established.
        /// </summary>
        public string Model => Reader.Model != MODEL.UNKNOWN ? Reader.Model.ToString() : "unknown";

        /// <summary>
        /// The protocol of the reader. The protocol decides how the reader is connected,
        /// so it is the value that the connect method of the library takes.
        /// </summary>
        public string Protocol => Reader.Protocol.ToString();

        /// <summary>
        /// The interface the reader has been found on.
        /// </summary>
        public string ReaderInterface => Reader.Interface.ToString();

        public bool IsConnected { get; private set; }

        /// <summary>
        /// The signal strength of the reader. It is empty for the readers that have been
        /// found over TCP/IP.
        /// </summary>
        public string Rssi => Reader.Interface == READERINTERFACE.BLUETOOTH ? $"{Reader.Rssi} dBm" : string.Empty;

        public string Name => Reader.DeviceName ?? string.Empty;

        public DeviceListItemViewModel(RFIDReaderInfo reader, bool isConnected = false)
        {
            this.Reader = reader;
            this.IsConnected = isConnected;
        }

        public void Update()
        {
            OnPropertyChanged(nameof(IsConnected));
            OnPropertyChanged(nameof(Rssi));
        }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
