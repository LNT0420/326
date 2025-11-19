// See https://aka.ms/new-console-template for more information
public class Solution
{
    public bool IsPowerOfThree(int n)
    {


        do
        {
            if (n <= 0)
            {
                return false;
            }
            else if (n == 1)
            {
                return true;
            }
            else if (n % 3 == 0)
            {
                n = n / 3;
            }
            else
            {
                return false;
            }
        } while (true);
    }
}
