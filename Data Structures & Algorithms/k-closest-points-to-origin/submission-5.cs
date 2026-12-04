public class Solution {
    public int[][] KClosest(int[][] points, int k) {
        QuickSelect(points, 0, points.Length-1, k);
        return points.Take(k).ToArray();
    }

    private void QuickSelect(int[][] points, int start, int end, int k)
    {
        if(start >= end) return;
        int left = start;
        int[] pivot = points[end];

        for(int i = start; i < end; i++)
        {
            if(Distance(points[i]) < Distance(pivot))
            {
                Swap(points, left, i);
                left++;
            }
        }

        Swap(points, left, end);

        if(left == k) return;
        if(left < k) QuickSelect(points, left + 1, end, k);
        else QuickSelect(points, start, left - 1, k);

    }

    private void Swap(int[][] points, int a, int b)
    {
        int[] temp = points[a];
        points[a] = points[b];
        points[b] = temp;
    }

    private int Distance(int[] p)
    {
        return p[0] * p[0] + p[1] * p[1];
    }

    

}
