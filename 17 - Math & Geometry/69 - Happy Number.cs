public class Solution {
	private HashSet<int> seen;

	// Expose a public function, but use an inner function for recursion.
	// This allows us to reset the hashset of numbers we've seen, in-between calls.
	// Not designed to be concurrency safe, though.
	// Throw a "lock (seen) { }" around the call to "IsHappyRecurse" if that's what you're into.
	public bool IsHappy(int n) {
		seen = new HashSet<int>();

		return IsHappyRecurse(n);
	}

	// Use a separate method for recursion 
	private bool IsHappyRecurse(int n) {
		// Cyclical number - seen already.
		if (seen.Contains(n)) {
			return false;
		}

		// Mark as seen.
		seen.Add(n);

		int sumOfDigitsSquared = GetSumOfDigitsSquared(n);

		// Non-cyclical number
		if (sumOfDigitsSquared == 1) {
			return true;
		}

		// Recurse and return.
		return IsHappyRecurse(sumOfDigitsSquared);
	}

	// Separate a number into its digits, square them, and sum them together.
	private int GetSumOfDigitsSquared(int n)
	{
		int sum = 0;

		do
		{
			int digit = n % 10;
			sum += (digit * digit);

			n /= 10;
		}
		while (n > 0);

		return sum;
	}
}
