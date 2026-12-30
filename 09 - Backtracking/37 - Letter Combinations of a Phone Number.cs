public class Solution {
	// Singleton dictionary mapping each digit (in char form) to its corresponding list of letters.
	private static Dictionary<char, List<char>> _keyCharsMap;
	
	// Returns the key chars map, initializing it if necessary.
	private static Dictionary<char, List<char>> GetKeyCharsMap()
	{
		if (_keyCharsMap != null)
			return _keyCharsMap;
		
		_keyCharsMap = new();
		
		_keyCharsMap['2'] = new List<char> { 'a', 'b', 'c' };
		_keyCharsMap['3'] = new List<char> { 'd', 'e', 'f' };
		_keyCharsMap['4'] = new List<char> { 'g', 'h', 'i' };
		_keyCharsMap['5'] = new List<char> { 'j', 'k', 'l' };
		_keyCharsMap['6'] = new List<char> { 'm', 'n', 'o' };
		_keyCharsMap['7'] = new List<char> { 'p', 'q', 'r', 's' };
		_keyCharsMap['8'] = new List<char> { 't', 'u', 'v' };
		_keyCharsMap['9'] = new List<char> { 'w', 'x', 'y', 'z' };
		
		return _keyCharsMap;
	}
	
	public List<string> LetterCombinations(string digits) {
		// BASE CASE - Nothing to return.
		if (digits.Length == 0)
			return [];
		
		// This first queue contains the next set of base strings to append characters to.
		Queue<string> baseStrings = new([""]);
		
		// This second queue contains the resulting generated strings.
		Queue<string> generatedStrings = new();
		
		// Digits pointer.
		int d = 0;
		
		while (d < digits.Length)
		{
			// Go through all base strings and generate substrings with the current digit.
			while (baseStrings.Count > 0)
			{
				string bs = baseStrings.Dequeue();
				
				// Generate substrings and add them to our queue of generated strings.
				GenerateSubStrings(bs, digits[d], ref generatedStrings);
			}
			
			// Move all generated strings to our queue of base strings.
			baseStrings = generatedStrings;
			
			// Reset the queue of generated strings.
			generatedStrings = new();
			
			// Increment digits pointer.
			d++;
		}
		
		// The queue of base strings will contain our final results, so convert it to a list and return.
		return baseStrings.ToList();
	}
	
	// Given a base string and a digit, generates all strings that would be the result of appending that digit's characters. All generated strings are added to the queue that is passed.
	private void GenerateSubStrings(string baseString, char digit, ref Queue<string> stringQueue)
	{
		var map = GetKeyCharsMap();
		
		foreach (var c in map[digit])
		{
			stringQueue.Enqueue(baseString + c);
		}
	}
}
