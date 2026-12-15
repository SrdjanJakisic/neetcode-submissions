public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        int low = 1;
        int high = piles.Max();
        int result = high;

        while(low <= high)
        {
            int k = low + (high - low) / 2;

            long totalTime = 0;
            foreach(int p in piles) totalTime += (int)Math.Ceiling((double)p / k);

            if(totalTime <= h)
            {
                result = k;
                high = k - 1;
            }
            else
            {
                low = k + 1;
            }
        }

        return result;
    }
}
