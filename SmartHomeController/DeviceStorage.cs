using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {

        // private fields
        private string filePath;

        // public properties
        public string FilePath
        {
            get { return filePath; }
            set { filePath = value; }
        }

        // constructor
        public DeviceStorage(string csv_filePath)
        {
            FilePath = csv_filePath;
        }

        // methods
        public bool FileExists()
        {
            return File.Exists(filePath); // in System.IO namespace
        }

        public List<SmartDevice> Load()
        {
            List<SmartDevice> devices = new List<SmartDevice>();
            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                devices.Add(FromCSV(line));
            }

            return devices;
        }
                

        private SmartDevice FromCSV(string line)
        {
            string[] parts = line.Split(',');

            string deviceType = parts[0]; //.Trim();
            int id = int.Parse(parts[1]); //.Trim());
            string name = parts[2]; //.Trim());
            bool on = bool.Parse(parts[3]); //.Trim());

            switch (deviceType)
            {
                case "Light":
                    double brightness = double.Parse(parts[4]);
                    string colour = parts[5];
                    return new SmartLight(brightness, colour, id, name, on);
                case "Thermostat":
                    double current = double.Parse(parts[4]);
                    double target = double.Parse(parts[5]);
                    return new SmartThermostat(id, name, on, current, target);
                case "Speaker":
                    int volume = int.Parse(parts[4]);
                    bool playing = bool.Parse(parts[5]);
                    return new SmartSpeaker(volume, playing, id, name, on);
                case "Camera":
                    string resolution = parts[4];
                    bool recording = bool.Parse(parts[5]);
                    return new SmartSecurityCamera(id, name, on, resolution, recording);
                default:
                    throw new ArgumentException("Unknown device type: " + deviceType);
            }
        } 
    }
}
