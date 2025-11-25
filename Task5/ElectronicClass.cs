using System.Collections.Generic;

public class ElectronicsStore
{
   
    private List<ElectronicDevice> inventory = new List<ElectronicDevice>();

   
    public void AddDevice(ElectronicDevice device)
    {
        inventory.Add(device);
        Console.WriteLine($"Store: Added {device.Brand} to inventory.");
    }

  
    public void RemoveDevice(ElectronicDevice device)
    {
        if (inventory.Remove(device))
        {
            Console.WriteLine($"Store: Removed {device.Brand} from inventory.");
        }
        else
        {
            Console.WriteLine("Store: Device not found.");
        }
    }

   
    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("Inventory Details");
        if (inventory.Count == 0)
        {
            Console.WriteLine("The store is empty.");
            return;
        }

        foreach (var device in inventory)
        {
            
            device.ShowInfo();

            if (device is Laptop laptop) 
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone smartphone) 
            {
                smartphone.EnableCamera();
            }
        }
    }
}