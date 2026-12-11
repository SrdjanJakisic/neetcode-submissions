public class Solution {
    public int Search(int[] nums, int target) {
        var left = 0;
        var right = nums.Length-1;

        while(left <= right)
        {
            var mid = left + (right - left) / 2;
            if(target > nums[mid]) left = mid + 1;
            else if(target < nums[mid]) right = mid - 1;
            else return mid;
        }

        return -1;
    }
}
