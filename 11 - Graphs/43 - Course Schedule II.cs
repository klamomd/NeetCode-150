public class Solution {
	public int[] FindOrder(int numCourses, int[][] prerequisites) {
		// Optimization - skip doing any work if there are no prerequisites.
		if (prerequisites.Length == 0) {
			return Enumerable.Range(0, numCourses).ToArray();
		}

		Dictionary<int, List<int>> prereqMap = prerequisites
			.GroupBy(p => p[0])
			.ToDictionary(
				g => g.Key,
				g => g.Select(p => p[1]).ToList()
			);
		
		// Track course nodes we are visiting during our DFS.
		HashSet<int> currentPath = [];

		// Visited contains courses already checked.
		var visited = new HashSet<int>();

		// Lists to track course order for the current post-order path (during DFS), as well as for the complete ordering.
		var currentPostOrderPathList = new List<int>();
		var completeOrderList = new List<int>();
		
		// Determine if a course can be completed by running a DFS.
		bool CanCourseBeCompletedDFS(int course)
		{
			// Course already seen on current path - loop found! Course CANNOT be completed.
			if (currentPath.Contains(course))
				return false;

			// Already confirmed this course is not part of a cycle.
			if (visited.Contains(course))
				return true;
			
			// No courses required! Course can be completed. Mark as visited and add to post-order path list.
			if (!prereqMap.ContainsKey(course)) {
				visited.Add(course);
				currentPostOrderPathList.Add(course);
				return true;
			}
			
			// Mark course as part of current path.
			currentPath.Add(course);
			
			// Recurse on all prereqs.
			foreach (int p in prereqMap[course])
			{
				// If this prereq can't be completed, then our course can't be completed.
				if (!CanCourseBeCompletedDFS(p))
					return false;
			}
			
			// Remove course from current path, and mark as visited.
			currentPath.Remove(course);
			visited.Add(course);
			
			// Empty the prereqs for this course so we don't have to recalculate them.
			prereqMap[course] = new List<int>();

			// Add the current character to the post-order path list.
			currentPostOrderPathList.Add(course);
			
			// Course can be completed.
			return true;
		}
		
		// Iterate from 0 to (N - 1) and check that each course can be completed.
		for (int course = 0; course < numCourses; course++)
		{
			// Skip completed courses.
			if (visited.Contains(course))
				continue;
			
			// Fail out if any course cannot be completed.
			if (!CanCourseBeCompletedDFS(course))
				return new int[0];

			// Add the current post-order path list to the complete order list.
			completeOrderList.AddRange(currentPostOrderPathList);

			// Reset the post-order path list.
			currentPostOrderPathList = new ();
		}
		
		// All courses can be completed.
		return completeOrderList.ToArray();
	}
}
