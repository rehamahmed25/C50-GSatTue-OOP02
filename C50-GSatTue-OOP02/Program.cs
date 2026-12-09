namespace C50_GSatTue_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            Console.ReadLine(deliveryCenter.AddShipment);


            StandardShipment standardShipment = new StandardShipment();
            ExpressShipment expressShipment = new ExpressShipment();
            InternationalShipment internationalShipment = new InternationalShipment();


            DeliveryAddress delivery =new DeliveryAddress("assuit", "elmadan", 6886);

            StandardShipment standard = new StandardShipment(".net", "program", 9,56, delivery);


            DeliveryAddress delivery2 = new DeliveryAddress("Cairo", "Nasr City", 15);


            ExpressShipment express = new ExpressShipment("expres", "math", 3, 70, delivery2, 85);
        }
}
