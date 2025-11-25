namespace Task5;

class Program
{
    static void Main()
    {
        ElectronicsStore store = new ElectronicsStore();

        Laptop laptop01 = new Laptop("Dell", 1200);
        Laptop laptop02 = new Laptop("HP", 900);
        Smartphone phone1 = new Smartphone("Samsung", 800);
        Smartphone phone2 = new Smartphone("Apple", 1000);

        store.AddDevice(laptop01);
        store.AddDevice(laptop02);
        store.AddDevice(phone1);
        store.AddDevice(phone2);

        store.ShowAllDeviceDetails();

        store.RemoveDevice(phone1);

        store.ShowAllDeviceDetails();
    }
}