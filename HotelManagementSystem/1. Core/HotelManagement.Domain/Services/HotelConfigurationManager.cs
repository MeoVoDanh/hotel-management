namespace HotelManagement.Domain.Services;

public class HotelConfigurationManager
{
    private static HotelConfigurationManager? _instance;
    private static readonly object _lock = new object();

    public string HotelName { get; private set; }
    public decimal VatRate { get; private set; }
    public string StandardCheckInTime { get; private set; }

    private HotelConfigurationManager()
    {
        HotelName = "Grand Continental Hotel";
        VatRate = 0.10m; // 10%
        StandardCheckInTime = "14:00";
    }

    public static HotelConfigurationManager Instance
    {
        get
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new HotelConfigurationManager();
                }
                return _instance;
            }
        }
    }
}
