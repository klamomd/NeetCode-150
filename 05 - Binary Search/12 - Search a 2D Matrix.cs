using System.Diagnostics;

public class Solution {
	public bool SearchMatrix(int[][] matrix, int target) {
		int rows = matrix.Length;
		int cols = matrix[0].Length;

		// Skip searching the matrix if target is smaller than smallest cell, or larger than largest.
		if (matrix[0][0] > target || matrix[rows-1][cols-1] < target) {
			return false;
		}

		// Find the row potentially containing target (first cell <= target and last cell >= target).
		// If there is only 1 row, assume the target exists in that row.
		int rowContainingTarget = 0;
		if (rows > 1) {
			rowContainingTarget = FindRowPotentiallyContainingTarget(matrix, target);
		}

		// Sanity check - fail gracefully if we somehow don't find a row containing the target at this point.
		if (rowContainingTarget == -1) {
			Debug.WriteLine("Failed to find a row containing the target, despite checking first and last cells of matrix. Is matrix valid?");
			return false;
		}

		return DoesTargetExistInRow(matrix[rowContainingTarget], target);
	}

	// Returns the index of the row potentially containing the target, or -1 if no such row exists.
	private int FindRowPotentiallyContainingTarget(int[][] matrix, int target) {
		int cols = matrix[0].Length;

		// Top and bottom of search range.
		int t = 0;
		int b = matrix.Length - 1;

		while (t <= b) {
			int rangeSize = (b - t);
			int m = t + (rangeSize / 2);

			// Found row containing target.
			if (matrix[m][0] <= target && matrix[m][cols-1] >= target)
				return m;

			// Search top half of range.
			if (matrix[m][0] > target)
				b = m - 1;

			// Search bottom half of range.
			else
				t = m + 1;
		}

		// Failed to find a match.
		return -1;
	}

	// Returns the index of the row potentially containing the target, or -1 if no such row exists.
	private bool DoesTargetExistInRow(int[] matrix, int target) {
		// Left and right edges of search range.
		int l = 0;
		int r = matrix.Length - 1;

		while (l <= r) {
			int rangeSize = (r - l);
			int m = l + (rangeSize / 2);

			// Found target.
			if (matrix[m] == target)
				return true;

			// Search left half.
			if (matrix[m] > target)
				r = m - 1;

			// Search right
			else
				l = m + 1;
		}

		// Failed to find a match.
		return false;
	}
}
