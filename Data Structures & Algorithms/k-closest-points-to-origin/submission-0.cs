public class Solution {
    public int[][] KClosest(int[][] points, int k) {
        QuickSelect(points, 0, points.Length-1, k);
        return points.Take(k).ToArray();
    }

    public void QuickSelect(int[][] points, int start, int end, int k)
    {
        if(start >= end) return;

        int left = start;
        int[] pivot = points[end];

        for(int i = start; i < end; i++)
        {
            if(Dist(points[i]) < Dist(pivot))
            {
                int[] temp = points[left];
                points[left] = points[i];
                points[i] = temp;
                left++;
            }
        }

        points[end] = points[left];
        points[left] = pivot;

        if(left == k) return;
        if(left < k) QuickSelect(points, left+1, end, k);
        if(left > k) QuickSelect(points, start, left-1, k);
    }

    private int Dist(int[] p)
    {
        return p[0] * p[0] + p[1] * p[1];
    }
}
