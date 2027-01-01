public class Solution {
	public int Search(int[] nums, int target) {
		// BASE CASE
		if (nums.Length == 1) {
			if (nums[0] == target)
				return 0;
			else
				return -1;
		}

		int l = 0;
		int r = nums.Length - 1;

		while (l <= r) {
			int rangeSize = (r - l);
			int m = l + (rangeSize / 2);

			// Found target
			if (nums[m] == target)
				return m;

			// Search left
			if (nums[m] > target)
				r = m - 1;
			// Search right
			else
				l = m + 1;
		}

		// Failed to find a match.
		return -1;
	}
}
