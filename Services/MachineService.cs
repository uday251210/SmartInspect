using System.Collections.Generic;
using SmartInspect.Models;

namespace SmartInspect.Services
{
    public class MachineService
    {
        private readonly Random random = new();
        private readonly List<Machine> machines = new()
        {
            new Machine { MachineId = 1, MachineName = "Motor A", Temperature = 45, Vibration = 2, Pressure = 50 },
            new Machine { MachineId = 2, MachineName = "Pump B", Temperature = 75, Vibration = 3, Pressure = 45 },
            new Machine { MachineId = 3, MachineName = "Compressor C", Temperature = 95, Vibration = 9, Pressure = 15 },
            new Machine { MachineId = 4, MachineName = "Motor D", Temperature = 55, Vibration = 4, Pressure = 40 },
            new Machine { MachineId = 5, MachineName = "Pump E", Temperature = 80, Vibration = 6, Pressure = 25 },
            new Machine { MachineId = 6, MachineName = "Motor F", Temperature = 40, Vibration = 2, Pressure = 55 },
            new Machine { MachineId = 7, MachineName = "Fan G", Temperature = 92, Vibration = 9, Pressure = 18 },
            new Machine { MachineId = 8, MachineName = "Pump H", Temperature = 60, Vibration = 3, Pressure = 45 },
            new Machine { MachineId = 9, MachineName = "Motor I", Temperature = 72, Vibration = 5, Pressure = 35 },
            new Machine { MachineId = 10, MachineName = "Fan J", Temperature = 50, Vibration = 2, Pressure = 50 }
        };

        public List<Machine> GetMachines() => machines;

        public void SimulateReadings()
        {
            foreach (Machine machine in machines)
            {
                machine.Temperature = Math.Clamp(machine.Temperature + NextChange(-3, 3), 20, 120);
                machine.Vibration = Math.Round(Math.Clamp(machine.Vibration + NextChange(-0.8, 0.8), 0, 12), 1);
                machine.Pressure = Math.Clamp(machine.Pressure + NextChange(-3, 3), 0, 100);
            }
        }

        private double NextChange(double minimum, double maximum) =>
            minimum + random.NextDouble() * (maximum - minimum);
    }
}
