namespace Taller01;

public class Time
{
    // Fields
    private int _hour;
    private int _minute;
    private int _second;
    private int _millisecond;

    // Properties (como en el UML)
    public int Hour
    {
        get => _hour;
        set
        {
            if (!ValidHour(value)) throw new Exception($"The hour: {value}, is not valid.");
            _hour = value;
        }
    }

    public int Minute
    {
        get => _minute;
        set
        {
            if (!ValidMinute(value)) throw new Exception($"The minute: {value}, is not valid.");
            _minute = value;
        }
    }

    public int Second
    {
        get => _second;
        set
        {
            if (!ValidSecond(value)) throw new Exception($"The second: {value}, is not valid.");
            _second = value;
        }
    }

    public int Millisecond
    {
        get => _millisecond;
        set
        {
            if (!ValidMillisecond(value)) throw new Exception($"The millisecond: {value}, is not valid.");
            _millisecond = value;
        }
    }

    // Constructors (4 sobrecargas + completo)
    public Time() : this(0, 0, 0, 0) { }

    public Time(int hour) : this(hour, 0, 0, 0) { }

    public Time(int hour, int minute) : this(hour, minute, 0, 0) { }

    public Time(int hour, int minute, int second) : this(hour, minute, second, 0) { }

    public Time(int hour, int minute, int second, int millisecond)
    {
        Hour = hour;
        Minute = minute;
        Second = second;
        Millisecond = millisecond;
    }

    // Methods
    public int ToMilliseconds()
    {
        if (!ValidHour(_hour) || !ValidMinute(_minute) || !ValidSecond(_second) || !ValidMillisecond(_millisecond))
            return 0;

        return (((_hour * 60 + _minute) * 60 + _second) * 1000) + _millisecond;
    }

    public int ToSeconds()
    {
        int ms = ToMilliseconds();
        return ms == 0 ? 0 : ms / 1000;
    }

    public int ToMinutes()
    {
        int ms = ToMilliseconds();
        return ms == 0 ? 0 : ms / 60000;
    }

    public bool IsOtherDay(Time other)
    {
        int total = this.ToMilliseconds() + other.ToMilliseconds();
        return total >= 24 * 60 * 60 * 1000;
    }

    public Time Add(Time other)
    {
        int total = this.ToMilliseconds() + other.ToMilliseconds();
        int dayMs = 24 * 60 * 60 * 1000;
        total %= dayMs;

        int h = total / 3600000;
        total %= 3600000;

        int m = total / 60000;
        total %= 60000;

        int s = total / 1000;
        int ms = total % 1000;

        return new Time(h, m, s, ms);
    }

    public override string ToString()
    {
        string tt = _hour >= 12 ? "PM" : "AM";
        int hour12 = _hour % 12; // deja 00 para medianoche como en el ejemplo
        return $"{hour12:00}:{_minute:00}:{_second:00}.{_millisecond:000} {tt}";
    }

    // Validations
    public bool ValidHour(int hour) => hour >= 0 && hour <= 23;
    public bool ValidMinute(int minute) => minute >= 0 && minute <= 59;
    public bool ValidSecond(int second) => second >= 0 && second <= 59;
    public bool ValidMillisecond(int millisecond) => millisecond >= 0 && millisecond <= 999;
}