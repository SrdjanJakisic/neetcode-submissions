public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        int left = 1;
        int right = piles.Max();
        int result = right;
        
        while(left <= right)
        {
            long hours = 0;
            int k = left + ((right - left) / 2);
            
            foreach(int p in piles)
                hours += (int)Math.Ceiling((double) p / k);

            if(hours <= h)
            {
                result = k;
                right = k - 1;
            }
            else left = k + 1;
        }

        return result;
    }
} 
