from typing import List


class Solution:
    def longestCommonPrefix(self, strs: List[str]) -> str:
        if not strs:
            return ""

        prefix = strs[0]

        for s in strs[1:]:
            while not s.startswith(prefix):
                prefix = prefix[:-1]   # cắt bớt prefix
                if not prefix:
                    return ""

        return prefix
        
        

if __name__ == "__main__":
    #a 
    s = Solution()
    str = ["data", "flex", "flow", "flight"]
    print(f"{s.longestCommonPrefix(str)}")
    s = str[1:]
    ss = str[-1:]
    s2 = str[:-1]
    s3 = str[:1]
    a =1

