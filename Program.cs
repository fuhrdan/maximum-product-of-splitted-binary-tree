//*****************************************************************************
//** 1339. Maximum Product of Splitted Binary Tree                  leetcode **
//*****************************************************************************
//** Break Into New And Risky Yore                                           **
//** In branches split, their hidden sums appear                             **
//** Numbers climb as complements align                                      **
//** A single cut reveals the richest yield                                  **
//*****************************************************************************

/**
 * Definition for a binary tree node.
 * struct TreeNode {
 *     int val;
 *     struct TreeNode *left;
 *     struct TreeNode *right;
 * };
 */

#define MOD 1000000007

long long maxprod;

int findsum(struct TreeNode* root)
{
    if (!root)
    {
        return 0;
    }

    return root->val + findsum(root->left) + findsum(root->right);
}

int dfs(struct TreeNode* root, int totalsum)
{
    if (!root)
    {
        return 0;
    }

    int leftsum = dfs(root->left, totalsum);
    int rightsum = dfs(root->right, totalsum);

    long long subtreesum = leftsum + rightsum + root->val;
    long long complement = totalsum - subtreesum;
    long long product = subtreesum * complement;

    if (product > maxprod)
    {
        maxprod = product;
    }

    return (int)subtreesum;
}

int maxProduct(struct TreeNode* root) {
    int totalsum;

    maxprod = 0;

    totalsum = findsum(root);
    dfs(root, totalsum);

    return (int)(maxprod % MOD);
}

