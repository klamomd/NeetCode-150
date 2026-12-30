public class Solution {
	public int[] PlusOne(int[] digits) {
		for (int i = digits.Length - 1; i >= 0; i--)
		{
			// Once we've found any digit that is not 9, we can add 1 to it and return the result (no further carry).
			if (digits[i] != 9)
			{
				digits[i]++;
				return digits;
			}
			
			// Otherwise, roll this digit over to a 0 and continue looping.
			digits[i] = 0;
		}
		
		// If we've not returned yet, then all digits were 9s, so return a new array representing the result.
		int[] result = new int[digits.Length + 1];
		result[0] = 1;
		
		return result;
	}
}
