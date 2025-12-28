class Solution:
    def strStr(self, haystack: str, needle: str) -> int:
        if len(haystack) < len(needle):
            return -1
        
        for idx in range(0, len(haystack)):
            counter = 0
            for n in needle:
                if idx + counter < len(haystack) and n == haystack[idx + counter]:
                    counter += 1
            if counter == len(needle):
                return idx 
        
        return -1    

if __name__ == '__main__':
    s = Solution()
    print(s.strStr("hello", "ell"))    
    print(s.strStr("sadbutsad", "sad"))    
        