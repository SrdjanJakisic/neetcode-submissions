public class Solution {
    public void SortColors(int[] nums) {
        List<int>[] buckets = new List<int>[3];

        for(int i = 0; i < 3; i++) buckets[i] = new List<int>();

        foreach(int num in nums) buckets[num].Add(num);

        int index = 0;
        foreach(List<int> bucket in buckets)
            foreach(int num in bucket)
                nums[index++] = num;
             
    }
}