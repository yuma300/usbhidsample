using HidSharp;

class Program
{
    static void Main()
    {
        var loader = new HidDeviceLoader();
        var devices = loader.GetDevices();

        foreach (var device in devices)
        {
            Console.WriteLine($"Device: {device.ProductName} (VID={device.VendorID:X4}, PID={device.ProductID:X4})");
        }
    }
}
