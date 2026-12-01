using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SmartInspect.Models
{
    public class Machine : INotifyPropertyChanged
    {
        private string machineName = string.Empty;
        private double temperature;
        private double vibration;
        private double pressure;
        private string status = "Unknown";

        public int MachineId { get; set; }

        public string MachineName
        {
            get => machineName;
            set => SetField(ref machineName, value);
        }

        public double Temperature
        {
            get => temperature;
            set => SetField(ref temperature, value);
        }

        public double Vibration
        {
            get => vibration;
            set => SetField(ref vibration, value);
        }

        public double Pressure
        {
            get => pressure;
            set => SetField(ref pressure, value);
        }

        public string Status
        {
            get => status;
            set => SetField(ref status, value);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
