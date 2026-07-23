public class CarData
{
    public int Speed;
    public bool SeatbeltFastened;
    public DateTime Date;
    public CarType CarType ;
    public CarData(int speed,bool seatbeltFastened,DateTime date,CarType type)
    {
        Speed = speed;
        SeatbeltFastened = seatbeltFastened;
        Date = date;
        CarType = type;
    }
}