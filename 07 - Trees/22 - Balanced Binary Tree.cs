/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
	public bool IsBalanced(TreeNode root) {
		// Edge case - no root provided. Default to true.
		if (root == null) {
			return true;
		}

		return CheckForBalance(root).isBalanced;
	}

	// Determines whether the given TreeNode is balanced.
	// Returns a tuple containing a boolean indicating balance, and an int representing the height of the current node (which is only set if the node is balanced).
	private (bool isBalanced, int height) CheckForBalance(TreeNode root) {
		int leftHeight = 0;
		int rightHeight = 0;

		if (root.left != null) {
			var result = CheckForBalance(root.left);
			
			// If we have an unbalanced tree, stop processing.
			if (!result.isBalanced) {
				return (false, 0);
			}

			leftHeight = result.height;
		}

		if (root.right != null) {
			var result = CheckForBalance(root.right);
			
			// If we have an unbalanced tree, stop processing.
			if (!result.isBalanced) {
				return (false, 0);
			}

			rightHeight = result.height;
		}

		// Unbalanced tree.
		if (Math.Abs(leftHeight - rightHeight) > 1) {
			return (false, 0);
		}

		// Report that this tree is balanced, and return the height of the current node (add 1 to the height of the deeper tree).
		return (true, 1 + Math.Max(leftHeight, rightHeight));
	}
}
