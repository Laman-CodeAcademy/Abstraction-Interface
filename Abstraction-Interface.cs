using System.Reflection;

internal class Program
{
    static void Main(string[] args)
    {

        Smartphone smartphone =new Smartphone("apple", "iphone11");
        smartphone.StartDevice();
        smartphone.DisplayInfo();
        smartphone.ConnectToWifi(); 
        smartphone.DisonnectToWifi(); 
       
        SmartWatch smartwatch =new SmartWatch("apple","watch");    

    }
}

 class  Device{
   public  string Brand { get; set; }
   public  string Model { get; set; }

    public void DisplayInfo()
    {
        Console.WriteLine();
    }
    public void StartDevice()
    {
        Console.WriteLine($"{Model} ise dusdu");
    }

}

 interface IConnectable
{
    void ConnectToWifi();

    void DisonnectToWifi();
}

class Smartphone: Device, IConnectable
{

    public Smartphone(string brand, string model)
    {
        Brand = brand;
        Model = model;
    }
    public void  DisplayInfo()
    {
        Console.WriteLine($"brand:{Brand},model:{Model}");
    }
    public void  StartDevice()
    {
        Console.WriteLine("started"); 
    }
    public void  ConnectToWifi()
    {
        Console.WriteLine("connected");
    }

    public void  DisonnectToWifi()
    {
        Console.WriteLine("disconnected");
    }
}

class SmartWatch : Device,IConnectable
{
    public SmartWatch(string brand, string model)
    {
        Brand = brand;
        Model = model;
    }
    

    public void  DisplayInfo()
    {
        Console.WriteLine($"brand:{Brand},model:{Model}");
    }
    public void  StartDevice()
    {
        Console.WriteLine("started");
    }
    public void  ConnectToWifi()
    {
        Console.WriteLine("connected");
    }

    public  void  DisonnectToWifi()
    {
        Console.WriteLine("disconnected");
    }
}