namespace Gamelab.Utils;

public static class Math
{
    public static float Chase(float current, float target, float step)
    {
        if (current > target)
        {
            if (current - target <= step)
            {
                return target;
            }
            return current - step;
        }
        else
        {
            if (target - current <= step)
            {
                return target;
            }
            return current + step;
        }
    }

    public static int SaturatingUpdate(int fresh, int old)
    {
        if (fresh == 0)
            return 0;
        try
        {
            return checked(fresh + old);
        }
        catch (System.OverflowException)
        {
            return fresh > 0 ? int.MaxValue : int.MinValue;
        }
    }
}
