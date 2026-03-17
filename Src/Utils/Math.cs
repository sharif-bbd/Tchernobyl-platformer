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

    public static uint SaturatingUpdate(uint fresh, uint old)
    {
        if (fresh == 0)
            return 0;
        else if (uint.MaxValue - fresh < old)
            return uint.MaxValue;
        else
            return fresh + old;
    }
}
