public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {

        var count = new Dictionary<int, int>();
        foreach(int num in nums)
        {
            if(count.ContainsKey(num)) count[num]++;
            else count[num] = 1;
        }

        List<int>[] buckets = new List<int>[nums.Length + 1];
        for(int i = 0; i < nums.Length + 1; i++)
        {
            buckets[i] = new List<int>();
        }

        foreach(var pair in count)
        {
            buckets[pair.Value].Add(pair.Key);
        }

        int[] result = new int[k];
        int index = 0;
        for(int i = buckets.Length - 1; i > 0 && index < k; i--)
        {
            foreach(int num in buckets[i])
            {
                result[index++] = num;
                if(index == k) break;
            }
        }

        return result;
    }
}
