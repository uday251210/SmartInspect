using SmartInspect.Models;

namespace SmartInspect.Services
{
    public class InspectionService
    {
        public string CheckMachine(Machine machine)
        {
            if (machine.Temperature >= 90 ||
                machine.Vibration >= 8 ||
                machine.Pressure < 20)
            {
                return "Critical";
            }

            if (machine.Temperature >= 70 ||
                machine.Vibration >= 5 ||
                machine.Pressure < 30)
            {
                return "Warning";
            }

            return "Healthy";
        }
    }
}
